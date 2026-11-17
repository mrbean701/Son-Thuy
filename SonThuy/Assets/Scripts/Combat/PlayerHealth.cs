using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// Player hit points, the post-hit invulnerability window and the hurtstun that follows a hit
    /// (GDD 2.2 :114 and :215, :529-530: max 100 hp, 600 ms of i-frames, 0.25 s of pinned movement).
    /// Lives in the Combat assembly on purpose: Combat already references SonThuy.Player, while a
    /// Player-assembly component that had to know about DamageInfo would close a reference cycle.
    ///
    /// Knockback arrives as <see cref="DamageInfo.Knockback"/> and is fed to
    /// <see cref="PlayerMotor8Way.ApplyImpulse(Vector2)"/> - an impulse on the motor velocity, never an
    /// AddForce (D-009: the CharacterController is only ever moved by the motor).
    ///
    /// Death is a flag plus a log for now: GDD :217 locks input for 1.5 s with a 1.0 s fade phase, but the
    /// death screen itself is P3.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor8Way))]
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        /// <summary>GDD 2.2: the player pool is 100 hp.</summary>
        public const int DefaultMaxHealth = 100;

        /// <summary>GDD :215: 600 ms of invulnerability after a hit.</summary>
        public const float DefaultInvulnerableSeconds = 0.6f;

        /// <summary>GDD :215: 0.25 s of hurtstun, i.e. 0.25 s at speed 0.</summary>
        public const float DefaultHurtStunSeconds = 0.25f;

        /// <summary>GDD :217: input stays locked for 1.5 s after death.</summary>
        public const float DefaultDeathLockSeconds = 1.5f;

        /// <summary>GDD :217: the first 1.0 s of the death lock is the fade phase.</summary>
        public const float DefaultDeathFadeSeconds = 1f;

        [Header("Health")]
        [Tooltip("Hit points the player starts with (GDD 2.2 :114: 100).")]
        [SerializeField, Min(1)] private int maxHealth = DefaultMaxHealth;

        [Header("Invulnerability window")]
        [Tooltip("How long incoming damage is ignored after a hit, in seconds (GDD :215: 0.6 s).")]
        [SerializeField, Min(0f)] private float invulnerableSeconds = DefaultInvulnerableSeconds;

        [Tooltip("How long movement is pinned after a hit, in seconds (GDD :215: 0.25 s).")]
        [SerializeField, Min(0f)] private float hurtStunSeconds = DefaultHurtStunSeconds;

        [Header("Death")]
        [Tooltip("How long input stays locked after the pool reaches 0, in seconds (GDD :217: 1.5 s).")]
        [SerializeField, Min(0f)] private float deathLockSeconds = DefaultDeathLockSeconds;

        [Tooltip("First part of the death lock, the fade phase, in seconds (GDD :217: 1.0 s). Logged only: the death screen is P3.")]
        [SerializeField, Min(0f)] private float deathFadeSeconds = DefaultDeathFadeSeconds;

        [Header("Hit feedback")]
        [Tooltip("Tint pushed through a MaterialPropertyBlock for the hurt flash; the shared material asset is never written.")]
        [SerializeField] private Color hurtFlashColor = new Color(1f, 0.3f, 0.22f, 1f);

        [Tooltip("How long the hurt tint stays on, in seconds.")]
        [SerializeField, Min(0f)] private float hurtFlashSeconds = 0.2f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private PlayerMotor8Way _motor;
        private PlayerAttack _attack;
        private Renderer _renderer;
        private MaterialPropertyBlock _block;
        private bool _initialised;
        private int _health;
        private float _invulnerableFrom = float.NegativeInfinity;
        private float _invulnerableUntil = float.NegativeInfinity;
        private float _stunUntil = float.NegativeInfinity;
        private float _hurtFlashUntil = float.NegativeInfinity;
        private float _deathAt = float.NegativeInfinity;
        private bool _stunned;

        /// <summary>
        /// Clock behind every window in this component. Kept virtual so an EditMode test can step time
        /// without entering play mode; runtime behaviour is plain <see cref="Time.time"/>.
        /// </summary>
        protected virtual float Now => Time.time;

        /// <summary>Full pool (GDD 2.2 :114: 100).</summary>
        public int MaxHealth => maxHealth;

        /// <summary>Current hit points; never negative and never above <see cref="MaxHealth"/>.</summary>
        public int Health
        {
            get
            {
                EnsureInitialised();
                return _health;
            }
        }

        /// <summary>True once the pool reached 0. Input is locked from that moment on.</summary>
        public bool IsDead
        {
            get
            {
                EnsureInitialised();
                return _health <= 0;
            }
        }

        /// <summary>True inside an invulnerability window (a hit's window, or a dash's explicit one).</summary>
        public bool IsInvulnerable => Now >= _invulnerableFrom && Now < _invulnerableUntil;

        /// <summary>Clock value the current invulnerability window starts at.</summary>
        public float InvulnerableFrom => _invulnerableFrom;

        /// <summary>Clock value the invulnerability window ends at.</summary>
        public float InvulnerableUntil => _invulnerableUntil;

        /// <summary>
        /// Opens an explicit invulnerability window. The dash calls this (GDD 2.5, docs/GDD-v0.1.md:166: the
        /// i-frame runs from 20 ms to 140 ms after the press) instead of the window being inferred from the
        /// speed multiplier or from a hidden flag. The window only ever grows, so a dash can never cut the
        /// post-hit invulnerability short.
        /// </summary>
        public void StartInvulnerability(float seconds, float delaySeconds = 0f, string reason = null)
        {
            EnsureInitialised();

            float start = Now + Mathf.Max(0f, delaySeconds);
            float end = start + Mathf.Max(0f, seconds);

            if (end > _invulnerableUntil)
            {
                _invulnerableFrom = start;
                _invulnerableUntil = end;
            }

            Debug.LogFormat("[PlayerHealth] IFRAME_ON by={0} secs={1:0.###} from={2:0.###} until={3:0.###}",
                string.IsNullOrEmpty(reason) ? "script" : reason, seconds, _invulnerableFrom, _invulnerableUntil);
        }

        /// <summary>True while the hurtstun is pinning movement.</summary>
        public bool IsHurtStunned => _stunned && Now < _stunUntil;

        /// <summary>Clock value the hurtstun ends at.</summary>
        public float HurtStunUntil => _stunUntil;

        /// <summary>True while the hurt flash tint is on the visual.</summary>
        public bool IsHurtFlashVisible => Now < _hurtFlashUntil;

        /// <summary>Clock value the death input lock ends at.</summary>
        public float DeathLockUntil => _deathAt + deathLockSeconds;

        /// <summary>Clock value the fade phase of the death lock ends at.</summary>
        public float DeathFadeUntil => _deathAt + DeathFadeSeconds;

        /// <summary>Configured death input lock, in seconds.</summary>
        public float DeathLockSeconds => deathLockSeconds;

        /// <summary>Effective fade length, clamped to the death lock.</summary>
        public float DeathFadeSeconds => Mathf.Min(deathFadeSeconds, deathLockSeconds);

        /// <summary>Hits that landed on the pool (blocked hits are not counted).</summary>
        public int HitCount { get; private set; }

        /// <summary>Hits refused by the invulnerability window.</summary>
        public int BlockedHitCount { get; private set; }

        /// <summary>Motor this component drives; resolved on first use so EditMode reads work before Awake.</summary>
        public PlayerMotor8Way Motor
        {
            get
            {
                EnsureInitialised();
                return _motor;
            }
        }

        private void Awake()
        {
            EnsureInitialised();
        }

        private void OnEnable()
        {
            // Entering play mode with a saved-in multiplier of 0 would look like a permanent hurtstun.
            if (_motor != null && !IsDead)
            {
                _motor.SpeedMultiplier = 1f;
                _motor.ActionLocked = false;
            }
        }

        /// <summary>
        /// Takes one hit. Inside the invulnerability window the hit is logged and ignored; otherwise it
        /// subtracts the damage, opens the window, pins movement for the hurtstun, pushes the knockback
        /// into the motor and cancels a swing in progress.
        /// </summary>
        public void ApplyDamage(in DamageInfo info)
        {
            EnsureInitialised();

            if (IsDead)
            {
                BlockedHitCount++;
                Debug.LogFormat("[PlayerHealth] IFRAME_BLOCK dmg={0:0.##} hp={1} reason=dead", info.Amount, _health);
                return;
            }

            if (IsInvulnerable)
            {
                BlockedHitCount++;
                Debug.LogFormat("[PlayerHealth] IFRAME_BLOCK dmg={0:0.##} hp={1} remaining={2:0.###}s",
                    info.Amount, _health, Mathf.Max(0f, _invulnerableUntil - Now));
                return;
            }

            int applied = Mathf.Max(0, Mathf.RoundToInt(info.Amount));
            _health = Mathf.Max(0, _health - applied);
            HitCount++;
            _invulnerableFrom = Now;
            _invulnerableUntil = Now + invulnerableSeconds;

            Debug.LogFormat(
                "[PlayerHealth] HIT dmg={0:0.##} hp={1} applied={2} iframe={3:0.###}s stun={4:0.###}s knockback=({5:0.##},{6:0.##})",
                info.Amount, _health, applied, invulnerableSeconds, hurtStunSeconds, info.Knockback.x, info.Knockback.y);

            // A swing loses to the hit: it stops dealing damage immediately and its recovery is skipped.
            if (_attack != null && _attack.IsAttacking)
                _attack.CancelAttack();

            // D-009: knockback is an impulse on the motor velocity, not a Rigidbody force.
            if (_motor != null)
                _motor.ApplyImpulse(info.Knockback);

            EnterHurtStun();
            ShowHurtFlash();

            if (_health <= 0)
                Die();
        }

        /// <summary>Clears the hurt tint immediately. Runtime clears it on its own.</summary>
        public void ClearHurtFlash()
        {
            _hurtFlashUntil = float.NegativeInfinity;

            if (_renderer != null)
                _renderer.SetPropertyBlock(null);
        }

        private void Update()
        {
            float now = Now;

            if (_stunned && now >= _stunUntil)
                ExitHurtStun();

            if (IsDead)
            {
                LockMovement();
                return;
            }

            if (_stunned)
            {
                // The stun owns the motor flags, so a buffered swing cannot slip a multiplier in mid-stun.
                LockMovement();
                return;
            }

            if (_hurtFlashUntil > float.NegativeInfinity && now >= _hurtFlashUntil)
                ClearHurtFlash();
        }

        private void EnterHurtStun()
        {
            _stunned = true;
            _stunUntil = Now + hurtStunSeconds;
            LockMovement();
        }

        private void ExitHurtStun()
        {
            _stunned = false;

            if (_motor == null || IsDead)
                return;

            // A swing that started during the stun keeps its own multiplier; otherwise hand locomotion back.
            if (_attack != null && _attack.IsAttacking)
                return;

            _motor.SpeedMultiplier = 1f;
            _motor.ActionLocked = false;
        }

        private void LockMovement()
        {
            if (_motor == null)
                return;

            _motor.SpeedMultiplier = 0f; // GDD :215: speed 0 for the whole hurtstun
            _motor.ActionLocked = true;  // and facing is held with it
        }

        private void ShowHurtFlash()
        {
            _hurtFlashUntil = Now + hurtFlashSeconds;

            if (_renderer == null)
                return;

            if (_block == null)
                _block = new MaterialPropertyBlock();

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, hurtFlashColor);
            _block.SetColor(ColorId, hurtFlashColor);
            _renderer.SetPropertyBlock(_block);
        }

        private void Die()
        {
            _deathAt = Now;
            _stunned = false;
            LockMovement();

            Debug.LogFormat(
                "[PlayerHealth] DEATH hp={0} inputLock={1:0.###}s fade={2:0.###}s fadeUntil={3:0.###} lockUntil={4:0.###}",
                _health, deathLockSeconds, DeathFadeSeconds, DeathFadeUntil, DeathLockUntil);
        }

        private void EnsureInitialised()
        {
            if (_initialised)
                return;

            // Set the flag first: GetComponent below must not re-enter while the pool is still 0.
            _initialised = true;
            _health = maxHealth;
            _motor = GetComponent<PlayerMotor8Way>();
            _attack = GetComponent<PlayerAttack>();
            _renderer = GetComponentInChildren<Renderer>();
        }

        private void Reset()
        {
            maxHealth = DefaultMaxHealth;
            invulnerableSeconds = DefaultInvulnerableSeconds;
            hurtStunSeconds = DefaultHurtStunSeconds;
            deathLockSeconds = DefaultDeathLockSeconds;
            deathFadeSeconds = DefaultDeathFadeSeconds;
        }
    }
}

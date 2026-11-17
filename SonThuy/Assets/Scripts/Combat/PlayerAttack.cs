using System;
using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// The player's three-hit spear combo (GDD 2.4). A small explicit state machine -
    /// Idle -> Windup -> Active -> Recovery -> Idle - with a combo index that walks 0, 1, 2 and wraps.
    /// <para>
    /// Input arrives through <see cref="RequestAttack"/> only: this class never reads a device, so the
    /// input map stays in one place (GDD 2.3 module "Game Core/Input") and tests can drive the combo
    /// without synthesising keystrokes. A press inside a swing is buffered for
    /// <see cref="InputBufferSeconds"/> and consumed when the swing ends (GDD 2.3).
    /// </para>
    /// <para>
    /// While a swing runs the motor is throttled to <see cref="AttackSpeedMultiplier"/> (GDD 2.2) and its
    /// explicit <see cref="PlayerMotor8Way.ActionLocked"/> flag is raised, so the motor stops re-deriving
    /// its facing from input: the facing captured at windup start is the facing for the whole swing - the
    /// "facing khoá trong lúc đánh" rule of GDD 2.4. Speed and lock are separate on purpose: a hurt stun
    /// (PlayerHealth) also clamps the speed but must not silently lock the facing.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor8Way))]
    public class PlayerAttack : MonoBehaviour
    {
        public enum AttackState
        {
            Idle = 0,
            Windup = 1,
            Active = 2,
            Recovery = 3,
        }

        /// <summary>Frame data of one hit, in the units the GDD table uses (milliseconds, metres, degrees).</summary>
        [Serializable]
        public struct AttackStep
        {
            public float Damage;
            public float WindupSeconds;
            public float ActiveSeconds;
            public float RecoverySeconds;
            public float Reach;
            public float ArcDegrees;

            /// <summary>
            /// Push in METRES, straight out of the GDD table - not the m/s of <see cref="DamageInfo.Knockback"/>. The
            /// name carries the unit on purpose (D-014): producers convert with <see cref="KnockbackSpeed.FromMetres"/>.
            /// </summary>
            public float KnockbackMetres;

            public AttackStep(float damage, float windupMs, float activeMs, float recoveryMs, float reach, float arcDegrees, float knockbackMetres)
            {
                Damage = damage;
                WindupSeconds = windupMs / 1000f;
                ActiveSeconds = activeMs / 1000f;
                RecoverySeconds = recoveryMs / 1000f;
                Reach = reach;
                ArcDegrees = arcDegrees;
                KnockbackMetres = knockbackMetres;
            }

            /// <summary>Windup + active + recovery (300 / 300 / 540 ms for the three hits, 1140 ms for a full chain - GDD 2.4).</summary>
            public float TotalSeconds => WindupSeconds + ActiveSeconds + RecoverySeconds;
        }

        // GDD 2.4 frame data, straight from the table. Kept in code rather than in the scene: a copy in
        // YAML can drift from the doc without anyone noticing, and combat numbers are balance-critical.
        private static readonly AttackStep[] Combo =
        {
            new AttackStep(12f, 80f, 60f, 160f, 1.8f, 120f, 0.4f),   // 1 - thrust:  300 ms (80+60+160), 120 deg cone
            new AttackStep(12f, 80f, 60f, 160f, 2.0f, 140f, 0.6f),   // 2 - sweep:   300 ms (80+60+160), wider cone
            new AttackStep(20f, 140f, 100f, 300f, 2.4f, 90f, 3.0f),  // 3 - lunge:   540 ms (140+100+300), long + narrow, heavy knockback
        };

        /// <summary>GDD 2.2: movement while attacking is scaled by this.</summary>
        public const float AttackSpeedMultiplier = 0.4f;

        /// <summary>GDD 2.3: a press is remembered this long and fires when the current swing allows it.</summary>
        public const float InputBufferSeconds = 0.15f;

        /// <summary>GDD 2.4: after this long with no attack the combo resets to hit 1.</summary>
        public const float ChainResetSeconds = 0.45f;

        [Tooltip("Layers a swing can hit. Defaults to Everything; set it to the EnemyHurtbox layer once that layer exists (GDD 2.4).")]
        [SerializeField] private LayerMask hitMask = ~0;

        private PlayerMotor8Way _motor;
        private AttackState _state = AttackState.Idle;
        private float _stateSeconds;
        private float _swingSeconds;
        private int _comboIndex = -1;
        private bool _bufferedRequest;
        private float _bufferedAt;
        private float _chainExpiresAt = float.NegativeInfinity;
        private Vector2 _lockedDirection = Vector2.down;
        private Facing8 _lockedFacing = Facing8.South;
        private int _lastSwingHits;

        /// <summary>Current phase of the swing.</summary>
        public AttackState State => _state;

        /// <summary>True from the first windup frame until the last recovery frame.</summary>
        public bool IsAttacking => _state != AttackState.Idle;

        /// <summary>
        /// Seconds since the current swing started, 0 while idle. GDD 2.7 (docs/GDD-v0.1.md:202) opens the
        /// "Attack -> Skill" window at 80 ms of the <b>swing</b>, so this counter must not reset when the state
        /// moves from windup to active - <see cref="_stateSeconds"/> does, and is a different question.
        /// </summary>
        public float SwingSeconds => _state == AttackState.Idle ? 0f : _swingSeconds;

        /// <summary>Index of the swing that is running or ran last (0, 1, 2). -1 before the first attack.</summary>
        public int ComboIndex => _comboIndex;

        /// <summary>Facing captured when the running swing started; held for the whole swing.</summary>
        public Facing8 LockedFacing => _lockedFacing;

        /// <summary>Unit direction of the running swing (from <see cref="LockedFacing"/>).</summary>
        public Vector2 LockedDirection => _lockedDirection;

        /// <summary>How many distinct damageables the last active window hit.</summary>
        public int LastSwingHitCount => _lastSwingHits;

        /// <summary>Number of hits in the combo (3 in GDD 2.4).</summary>
        public static int ComboLength => Combo.Length;

        /// <summary>Frame data for one hit of the combo, for tests and debug overlays.</summary>
        public static AttackStep Step(int index)
        {
            return Combo[Mathf.Clamp(index, 0, Combo.Length - 1)];
        }

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor8Way>();
        }

        private void OnEnable()
        {
            // The scene may be entered with a stale multiplier or a stale action lock if the asset was saved
            // mid-swing; clear both so locomotion and facing are free until the next swing starts.
            if (_motor != null)
            {
                _motor.SpeedMultiplier = 1f;
                _motor.ActionLocked = false;
            }
        }

        private void OnDisable()
        {
            if (_motor != null)
            {
                _motor.SpeedMultiplier = 1f;
                _motor.ActionLocked = false;
            }
        }

        /// <summary>
        /// Request a swing. Called by the input layer (or by a test). Starts a swing when idle, otherwise
        /// stores the press in the input buffer so it can chain straight into the next hit.
        /// </summary>
        public void RequestAttack()
        {
            if (!isActiveAndEnabled)
                return;

            if (_state == AttackState.Idle)
            {
                BeginSwing(NextComboIndex());
                return;
            }

            _bufferedRequest = true;
            _bufferedAt = Time.time;
        }

        /// <summary>
        /// Aborts the running swing and returns to Idle; when idle it only drops a buffered press. PlayerHealth
        /// calls this when the player is hit and PlayerDash calls it when the dash beats a swing (GDD 2.5), so
        /// the swing stops dealing damage at once. A cancelled swing also releases the two flags it owned
        /// (<see cref="PlayerMotor8Way.SpeedMultiplier"/> and <see cref="PlayerMotor8Way.ActionLocked"/>), which
        /// keeps a cancelled swing from leaving the player stuck at the attack speed; a hurtstun takes both flags
        /// back immediately afterwards.
        /// </summary>
        public void CancelAttack()
        {
            bool wasSwinging = _state != AttackState.Idle;

            _state = AttackState.Idle;
            _stateSeconds = 0f;
            _swingSeconds = 0f;
            _bufferedRequest = false;
            _chainExpiresAt = Time.time + ChainResetSeconds;

            if (!wasSwinging)
                return;

            Debug.Log("[Combat] swing cancelled");

            if (_motor != null)
            {
                _motor.SpeedMultiplier = 1f;
                _motor.ActionLocked = false;
            }
        }

        private void Update()
        {
            if (_state == AttackState.Idle)
            {
                ConsumeBufferedRequest();
                return;
            }

            AttackStep step = Combo[_comboIndex];
            _stateSeconds += Time.deltaTime;
            _swingSeconds += Time.deltaTime;

            switch (_state)
            {
                case AttackState.Windup:
                    if (_stateSeconds >= step.WindupSeconds)
                        EnterActive(step);
                    break;

                case AttackState.Active:
                    if (_stateSeconds >= step.ActiveSeconds)
                        EnterRecovery();
                    break;

                case AttackState.Recovery:
                    if (_stateSeconds >= step.RecoverySeconds)
                        FinishSwing();
                    break;
            }
        }

        private void ConsumeBufferedRequest()
        {
            if (!_bufferedRequest)
                return;

            bool fresh = Time.time - _bufferedAt <= InputBufferSeconds;
            _bufferedRequest = false;
            if (fresh)
                BeginSwing(NextComboIndex());
        }

        /// <summary>Next hit of the chain: advance while the chain window is open, otherwise restart at hit 1.</summary>
        private int NextComboIndex()
        {
            if (_comboIndex >= 0 && Time.time <= _chainExpiresAt)
                return (_comboIndex + 1) % Combo.Length;

            return 0;
        }

        private void BeginSwing(int comboIndex)
        {
            _comboIndex = comboIndex;
            _state = AttackState.Windup;
            _stateSeconds = 0f;
            _swingSeconds = 0f;
            _lastSwingHits = 0;

            // Lock the swing direction now and tell the motor to stop re-deriving its facing: the explicit
            // ActionLocked flag owns the facing for exactly this swing (the speed multiplier stays a pure
            // speed knob, so any other slow effect can never freeze the facing by accident).
            _lockedFacing = _motor != null ? _motor.Facing : Facing8.South;
            _lockedDirection = Facing8Util.ToDirection(_lockedFacing);

            if (_motor != null)
            {
                _motor.SpeedMultiplier = AttackSpeedMultiplier;
                _motor.ActionLocked = true;
            }
        }

        private void EnterActive(AttackStep step)
        {
            _state = AttackState.Active;
            _stateSeconds = 0f;

            Vector2 origin = transform.position;

            // Exactly one query per swing (GDD 2.4): the cone is resolved once when the hitbox opens, and
            // ArcHitbox deduplicates, so a target can never be hit twice by the same hit.
            var targets = ArcHitbox.Query(origin, _lockedDirection, step.Reach, step.ArcDegrees, hitMask, transform);
            _lastSwingHits = targets.Count;

            // GDD 2.4 states a swing's push in METRES, while DamageInfo carries the impulse velocity the receiver's
            // motor expects (D-014), so the strip goes through the one shared conversion - with the motor's real
            // bleed rate, never a copy of 40.
            float impulseSpeed = KnockbackSpeed.FromMetres(step.KnockbackMetres, _motor);
            Vector2 knockback = _lockedDirection * impulseSpeed;
            for (int i = 0; i < targets.Count; i++)
            {
                DamageInfo info = new DamageInfo(step.Damage, origin, knockback);
                targets[i].ApplyDamage(in info);
            }

            Debug.LogFormat("[Combat] swing={0} dmg={1:0.##} reach={2:0.##} arc={3:0.##} targets={4}", _comboIndex + 1, step.Damage, step.Reach, step.ArcDegrees, targets.Count);
        }

        private void EnterRecovery()
        {
            _state = AttackState.Recovery;
            _stateSeconds = 0f;
        }

        private void FinishSwing()
        {
            _state = AttackState.Idle;
            _stateSeconds = 0f;
            _swingSeconds = 0f;
            _chainExpiresAt = Time.time + ChainResetSeconds;

            if (_motor != null)
            {
                _motor.SpeedMultiplier = 1f;
                _motor.ActionLocked = false;
            }

            // A press made during the swing chains immediately into the next hit.
            if (_bufferedRequest && Time.time - _bufferedAt <= InputBufferSeconds)
            {
                _bufferedRequest = false;
                BeginSwing(NextComboIndex());
                return;
            }

            _bufferedRequest = false;
        }
    }
}

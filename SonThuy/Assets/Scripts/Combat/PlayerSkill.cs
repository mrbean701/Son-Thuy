using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// Skill "Linh Khi Rong" - throws the spear of Dong as a teal spirit projectile (GDD 2.6, docs/GDD-v0.1.md:176-194).
    /// <para>
    /// Every number here is the GDD table verbatim: 35 damage, 8.0 s cooldown counted from the start of the cast,
    /// 6.0 m of flight at 14 m/s, up to 3 targets with each further target taking 25% less (35 / 26.25 / 19.6875),
    /// 0.5 s stagger, and a 250 ms cast that cuts movement to x0.20. The cast grants <b>no</b> i-frame (:189) - the
    /// only invulnerability the player has is the dash window owned by <see cref="PlayerHealth"/>.
    /// </para>
    /// <para>
    /// Cancel windows implemented, and only these (GDD 2.7, docs/GDD-v0.1.md:196-206):
    /// <list type="bullet">
    /// <item>Skill cast -> Dash, open from 0 ms until the cast ends at 250 ms (:205).</item>
    /// <item>Attack 1/2/3 -> Skill, open from 80 ms of the swing until its recovery ends (:202).</item>
    /// </list>
    /// OPEN, deliberately not faked: the arrows we do not own yet (Skill cast -> Attack has no row in the table at
    /// all, Dash -> Skill is gated by the dash's i-frame in :204, and Hurt -> Dash is explicitly never open in :206).
    /// Those belong to a player state machine that does not exist; this component only refuses what its own two rows
    /// say it must refuse, and never invents a rule for the rest.
    /// </para>
    /// <para>
    /// The spear is a runtime <see cref="SpearProjectile"/>: it flies, hits, and then the weapon is "out" for
    /// <see cref="ReturnSeconds"/>; while it is out the normal attack is <b>not</b> locked (:191), which is why this
    /// component never touches the attack's flags after the cast.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor8Way))]
    public class PlayerSkill : MonoBehaviour
    {
        /// <summary>Damage of the first target hit (GDD :182).</summary>
        public const float Damage = 35f;

        /// <summary>Each further target takes 75% of the previous one (GDD :186).</summary>
        public const float DamageFalloff = 0.75f;

        /// <summary>Cooldown in seconds, counted from the start of the cast (GDD :183).</summary>
        public const float CooldownSeconds = 8f;

        /// <summary>Flight distance in metres (GDD :184).</summary>
        public const float RangeMeters = 6f;

        /// <summary>Projectile speed in m/s (GDD :185).</summary>
        public const float ProjectileSpeed = 14f;

        /// <summary>How many distinct targets one spear can pierce (GDD :186).</summary>
        public const int MaxTargets = 3;

        /// <summary>Stagger the spear applies (GDD :187). Nothing can be staggered yet - no enemy AI exists.</summary>
        public const float StaggerSeconds = 0.5f;

        /// <summary>Cast time in seconds (GDD :188).</summary>
        public const float CastSeconds = 0.25f;

        /// <summary>Movement multiplier for the whole cast (GDD :188).</summary>
        public const float CastSpeedMultiplier = 0.2f;

        /// <summary>How long the spear is away before the weapon is back in hand (GDD :191).</summary>
        public const float ReturnSeconds = 1.2f;

        /// <summary>Earliest moment of a swing at which the skill may cancel it (GDD :202, the start of the active frames).</summary>
        public const float SkillCancelsAttackAtSeconds = 0.08f;

        /// <summary>Flight time implied by the GDD numbers: 6 m / 14 m/s = 0.4286 s.</summary>
        public const float FlightSeconds = RangeMeters / ProjectileSpeed;

        [SerializeField] private LayerMask hitMask = ~0;

        private PlayerMotor8Way _motor;
        private PlayerAttack _attack;
        private PlayerHealth _health;

        private bool _casting;
        private float _castStartedAt;
        private float _castEndsAt;
        private Vector2 _lockedDirection = Vector2.down;
        private Facing8 _lockedFacing = Facing8.South;
        private float _cooldownUntil = float.NegativeInfinity;
        private bool _spearOut;
        private float _returnAt = float.NegativeInfinity;
        private int _castCount;
        private SpearProjectile _lastProjectile;

        /// <summary>Damage of the <paramref name="hitIndex"/>-th target of one spear, 1-based: 35, 26.25, 19.6875.</summary>
        public static float DamageFor(int hitIndex)
        {
            if (hitIndex <= 1)
                return Damage;

            return Damage * Mathf.Pow(DamageFalloff, hitIndex - 1);
        }

        /// <summary>Distance one spear covers at a given speed for a given time: 14 m/s for 0.4286 s = 6.0 m.</summary>
        public static float DistanceFor(float seconds, float speed = ProjectileSpeed)
        {
            return Mathf.Max(0f, speed) * Mathf.Max(0f, seconds);
        }

        /// <summary>Pure cooldown test, so the 8 s gate is unit-testable without a scene.</summary>
        public static bool CooldownReady(float now, float cooldownUntil)
        {
            return now >= cooldownUntil;
        }

        /// <summary>
        /// Pure cancel-window test for GDD 2.7 row "Attack 1/2/3 -> Skill": the window opens 80 ms into the swing,
        /// measured from the start of the swing rather than from the start of the current attack state.
        /// </summary>
        public static bool CanCancelAttackAt(float swingSeconds)
        {
            return swingSeconds >= SkillCancelsAttackAtSeconds;
        }

        /// <summary>True while the 250 ms cast is running and the spear has not been thrown yet.</summary>
        public bool IsCasting
        {
            get { return _casting; }
        }

        /// <summary>True from the moment the spear is thrown until it is back in hand (1.2 s).</summary>
        public bool IsSpearOut
        {
            get { return _spearOut; }
        }

        /// <summary>When the cooldown expires, as a <see cref="Time.time"/> stamp.</summary>
        public float CooldownUntil
        {
            get { return _cooldownUntil; }
        }

        /// <summary>When the running cast ends, as a <see cref="Time.time"/> stamp.</summary>
        public float CastEndsAt
        {
            get { return _castEndsAt; }
        }

        /// <summary>When the running cast started, as a <see cref="Time.time"/> stamp.</summary>
        public float CastStartedAt
        {
            get { return _castStartedAt; }
        }

        /// <summary>Facing captured when the cast started; the spear flies that way even if the stick moves.</summary>
        public Facing8 LockedFacing
        {
            get { return _lockedFacing; }
        }

        /// <summary>Direction captured when the cast started.</summary>
        public Vector2 LockedDirection
        {
            get { return _lockedDirection; }
        }

        /// <summary>How many casts this component has finished (a cancelled cast does not count).</summary>
        public int CastCount
        {
            get { return _castCount; }
        }

        /// <summary>The spear of the most recent cast, so tests and the capture can read what it hit.</summary>
        public SpearProjectile LastProjectile
        {
            get { return _lastProjectile; }
        }

        /// <summary>Motor this skill slows down; resolved lazily so EditMode reads work before Awake.</summary>
        public PlayerMotor8Way Motor
        {
            get
            {
                EnsureReferences();
                return _motor;
            }
        }

        /// <summary>Pure readiness check: not casting, not dead, and off cooldown.</summary>
        public bool CanCast
        {
            get
            {
                EnsureReferences();
                if (_casting)
                    return false;
                if (_health != null && _health.IsDead)
                    return false;
                return CooldownReady(Time.time, _cooldownUntil);
            }
        }

        /// <summary>
        /// Asks to cast the spear. Returns false (and explains in the log) when a cast is already running, while the
        /// cooldown is up, when the player is dead, or when a swing is too young to be cancelled (GDD 2.7: the
        /// Attack -> Skill window opens at 80 ms). A successful cast starts the cooldown on the spot and spawns the
        /// projectile only when the 250 ms cast ends.
        /// </summary>
        public bool TryCast()
        {
            EnsureReferences();

            if (_casting)
            {
                Debug.Log("[PlayerSkill] BLOCKED_CAST a cast is already running");
                return false;
            }

            if (_health != null && _health.IsDead)
            {
                Debug.Log("[PlayerSkill] BLOCKED_DEAD the dead cannot cast");
                return false;
            }

            if (!CooldownReady(Time.time, _cooldownUntil))
            {
                Debug.LogFormat("[PlayerSkill] COOLDOWN remaining={0:0.###}s cooldownUntil={1:0.###}",
                    _cooldownUntil - Time.time, _cooldownUntil);
                return false;
            }

            if (_attack != null && _attack.IsAttacking && !CanCancelAttackAt(_attack.SwingSeconds))
            {
                Debug.LogFormat("[PlayerSkill] BLOCKED_ATTACK swing={0:0.###}s window={1:0.###}s GDD 2.7: Attack -> Skill opens at 80 ms",
                    _attack.SwingSeconds, SkillCancelsAttackAtSeconds);
                return false;
            }

            // GDD :202 - from 80 ms the skill beats the swing; the swing's own flags are released by CancelAttack and
            // the cast then owns them for its 250 ms.
            if (_attack != null && _attack.IsAttacking)
            {
                _attack.CancelAttack();
                Debug.Log("[PlayerSkill] CANCEL_ATTACK the skill beat the swing");
            }

            _lockedFacing = _motor != null ? _motor.Facing : Facing8.South;
            _lockedDirection = Facing8Util.ToDirection(_lockedFacing);
            if (_motor != null && _motor.HasInput)
                _lockedDirection = _motor.InputDirection;
            if (_lockedDirection.sqrMagnitude < 1e-6f)
                _lockedDirection = Facing8Util.ToDirection(_lockedFacing);
            _lockedDirection = _lockedDirection.normalized;

            _casting = true;
            _castStartedAt = Time.time;
            _castEndsAt = Time.time + CastSeconds;
            // GDD :183 - the cooldown is counted from the start of the cast, so a cancelled cast still pays for it.
            _cooldownUntil = Time.time + CooldownSeconds;

            // GDD :188 - movement is cut to x0.20 for the cast; :189 - no i-frame is opened here, ever.
            if (_motor != null)
            {
                _motor.SpeedMultiplier = CastSpeedMultiplier;
                _motor.ActionLocked = true;
            }

            Debug.LogFormat("[PlayerSkill] CAST cooldownUntil={0:0.###} speedMultiplier={1:0.##} cast={2:0.###}s facing={3} dir=({4:0.##},{5:0.##}) iframe=none",
                _cooldownUntil, CastSpeedMultiplier, CastSeconds, _lockedFacing, _lockedDirection.x, _lockedDirection.y);

            return true;
        }

        /// <summary>
        /// Aborts a running cast without throwing the spear. PlayerDash calls this from 0 ms (GDD :205). The cooldown
        /// stays spent on purpose: refunding it would let a dash cancel every cast for free.
        /// </summary>
        public void CancelCast(string reason)
        {
            if (!_casting)
                return;

            _casting = false;
            _castEndsAt = 0f;
            RestoreMovement();

            Debug.LogFormat("[PlayerSkill] CAST_CANCELLED by={0} cooldownUntil={1:0.###}",
                string.IsNullOrEmpty(reason) ? "unknown" : reason, _cooldownUntil);
        }

        private void Awake()
        {
            EnsureReferences();
        }

        private void OnEnable()
        {
            EnsureReferences();
            _casting = false;
            _spearOut = false;
        }

        private void OnDisable()
        {
            if (_casting)
            {
                _casting = false;
                RestoreMovement();
            }
        }

        private void Update()
        {
            if (_casting && Time.time >= _castEndsAt)
                FinishCast();

            if (_spearOut && Time.time >= _returnAt)
            {
                _spearOut = false;
                Debug.LogFormat("[PlayerSkill] RETURN after={0:0.##}s", ReturnSeconds);
            }
        }

        private void FinishCast()
        {
            _casting = false;
            RestoreMovement();

            Vector3 origin = FeetPosition();
            _lastProjectile = SpearProjectile.Spawn(origin, _lockedDirection, transform, hitMask, RangeMeters, ProjectileSpeed, MaxTargets, this);
            _castCount++;
            _spearOut = true;
            _returnAt = Time.time + ReturnSeconds;

            Debug.LogFormat("[PlayerSkill] SPAWN dir=({0:0.##},{1:0.##}) dmg={2:0.##} range={3:0.##}m speed={4:0.##}m/s maxTargets={5} from=({6:0.##},{7:0.##}) return={8:0.##}s",
                _lockedDirection.x, _lockedDirection.y, Damage, RangeMeters, ProjectileSpeed, MaxTargets,
                origin.x, origin.y, ReturnSeconds);
        }

        /// <summary>
        /// Gives the two movement flags back, unless somebody else owns them right now: a hurtstun (PlayerHealth
        /// re-asserts both every frame) or a swing that started during the cast.
        /// </summary>
        private void RestoreMovement()
        {
            if (_motor == null)
                return;
            if (_health != null && (_health.IsHurtStunned || _health.IsDead))
                return;
            if (_attack != null && _attack.IsAttacking)
                return;

            _motor.SpeedMultiplier = 1f;
            _motor.ActionLocked = false;
        }

        /// <summary>Every actor's pivot is its feet on the XY plane (D-010), so the spear starts there and stays at z = 0.</summary>
        private Vector3 FeetPosition()
        {
            Vector3 position = transform.position;
            return new Vector3(position.x, position.y, 0f);
        }

        private void EnsureReferences()
        {
            if (_motor == null)
                _motor = GetComponent<PlayerMotor8Way>();
            if (_attack == null)
                _attack = GetComponent<PlayerAttack>();
            if (_health == null)
                _health = GetComponent<PlayerHealth>();
        }
    }
}

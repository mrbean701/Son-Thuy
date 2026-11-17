using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// Ground dash with charges and a dash-only invulnerability window (GDD 2.5, docs/GDD-v0.1.md:158-174).
    /// <para>
    /// The numbers are design constants and are not serialized: 3.5 m in 0.18 s (19.4 m/s), 2 charges that
    /// come back one at a time every 1.20 s, and invulnerability only from 20 ms to 140 ms after the press
    /// (120 ms of i-frame). The dash direction is the held input; with no input it is the facing, exactly as
    /// the GDD table says.
    /// </para>
    /// <para>
    /// A dash cancels a swing in windup or recovery (:167 "huỷ được recovery của đòn đánh, windup đòn đánh")
    /// but never a hurtstun (:168) - while the player is stunned the request is refused and logged as
    /// BLOCKED_STUN. The dash deals no damage: the optional Gióng blessing that turns it into a 10 damage
    /// hit (:172) is not implemented.
    /// </para>
    /// <para>
    /// OPEN, deliberately not faked: "xuyên qua quái thường, không xuyên boss/elite" (GDD 2.5). There are no
    /// enemies yet, so there is no pass-through rule to implement - the dash moves through the world with the
    /// normal CharacterController sweep, which means a wall still stops it.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor8Way))]
    public class PlayerDash : MonoBehaviour
    {
        /// <summary>Dashes travel exactly this far (GDD 2.5).</summary>
        public const float DashDistance = 3.5f;

        /// <summary>...in exactly this long.</summary>
        public const float DashDuration = 0.18f;

        /// <summary>Implied speed, 19.44 m/s. The GDD rounds it to "≈ 19.4 m/s".</summary>
        public const float DashSpeed = DashDistance / DashDuration;

        /// <summary>Charges available at full (GDD 2.5).</summary>
        public const int MaxCharges = 2;

        /// <summary>One charge comes back per this many seconds.</summary>
        public const float ChargeRechargeSeconds = 1.2f;

        /// <summary>Invulnerability starts this long after the press (GDD :166 "từ 20 ms").</summary>
        public const float InvulnerableDelay = 0.02f;

        /// <summary>...and lasts this long, ending at 140 ms after the press (GDD :166 "đến 140 ms").</summary>
        public const float InvulnerableSeconds = 0.12f;

        private PlayerMotor8Way _motor;
        private PlayerAttack _attack;
        private PlayerHealth _health;
        private PlayerSkill _skill;

        private int _charges = MaxCharges;
        private float _rechargeElapsed;

        private bool _dashing;
        private float _dashEndsAt;
        private Vector3 _dashStart;
        private Vector2 _dashDirection;

        /// <summary>Charges currently banked, 0..<see cref="MaxCharges"/>.</summary>
        public int Charges
        {
            get
            {
                EnsureReferences();
                return _charges;
            }
        }

        /// <summary>True while a dash is being driven.</summary>
        public bool IsDashing
        {
            get
            {
                EnsureReferences();
                return _dashing;
            }
        }

        /// <summary>Direction of the dash in progress (or of the last dash once it finished).</summary>
        public Vector2 DashDirection => _dashDirection;

        /// <summary>Where the last (or current) dash started.</summary>
        public Vector3 DashStart => _dashStart;

        /// <summary>Distance the last dash actually covered - a wall can cut a dash short.</summary>
        public float LastDashDistance { get; private set; }

        /// <summary>True when a dash request would be accepted right now.</summary>
        public bool CanDash
        {
            get
            {
                EnsureReferences();
                if (_dashing || _charges <= 0)
                    return false;
                if (_health != null && (_health.IsDead || _health.IsHurtStunned))
                    return false;
                return true;
            }
        }

        /// <summary>Motor this dash drives; resolved lazily so EditMode reads work before Awake.</summary>
        public PlayerMotor8Way Motor
        {
            get
            {
                EnsureReferences();
                return _motor;
            }
        }

        /// <summary>
        /// Pure charge maths: how many charges are banked after <paramref name="elapsedSeconds"/> of recharge
        /// since the timer restarted. Kept static so the 1.20 s rule is testable without a scene.
        /// </summary>
        public static int ChargesAfter(int charges, float elapsedSeconds, float rechargeSeconds, int maxCharges)
        {
            if (charges >= maxCharges || elapsedSeconds <= 0f)
                return charges < 0 ? 0 : charges;

            if (rechargeSeconds <= 0f)
                return maxCharges;

            int regained = Mathf.FloorToInt(elapsedSeconds / rechargeSeconds);
            return Mathf.Min(maxCharges, charges + regained);
        }

        /// <summary>
        /// Pure window test: is the dash invulnerability up <paramref name="secondsSincePress"/> after the
        /// press? The window is [20 ms, 140 ms) - the same half-open shape PlayerHealth uses, so a hit at 10 ms
        /// lands, a hit at 100 ms is swallowed and a hit at 150 ms lands again.
        /// </summary>
        public static bool IsInvulnerableAt(float secondsSincePress)
        {
            return secondsSincePress >= InvulnerableDelay &&
                   secondsSincePress < InvulnerableDelay + InvulnerableSeconds;
        }

        /// <summary>Distance a dash covers from a duration: 0.18 s yields 3.5 m.</summary>
        public static float DistanceFor(float seconds)
        {
            return DashSpeed * Mathf.Max(0f, seconds);
        }

        /// <summary>
        /// Asks for a dash. Returns false (and explains in the log) when a dash is already running, when no
        /// charge is banked, or when the player is stunned or dead.
        /// </summary>
        public bool RequestDash()
        {
            EnsureReferences();

            if (_dashing)
            {
                Debug.Log("[PlayerDash] BUSY a dash is already running");
                return false;
            }

            if (_health != null && (_health.IsDead || _health.IsHurtStunned))
            {
                Debug.LogFormat("[PlayerDash] BLOCKED_STUN stunned={0} dead={1} GDD 2.5: a dash cannot cancel a hurtstun",
                    _health.IsHurtStunned, _health.IsDead);
                return false;
            }

            if (_charges <= 0)
            {
                Debug.LogFormat("[PlayerDash] NO_CHARGE charges=0/{0} recharge={1:0.###}s", MaxCharges, ChargeRechargeSeconds);
                return false;
            }

            Vector2 direction = _motor != null && _motor.HasInput
                ? _motor.InputDirection
                : Facing8Util.ToDirection(_motor != null ? _motor.Facing : Facing8.South);

            if (direction.sqrMagnitude < 1e-6f)
                direction = Vector2.down;
            direction = direction.normalized;

            // Recharge only ticks while a charge is missing, so it starts counting the moment the pool leaves full.
            if (_charges == MaxCharges)
                _rechargeElapsed = 0f;
            _charges--;

            _dashDirection = direction;
            _dashStart = transform.position;
            _dashEndsAt = Time.time + DashDuration;
            _dashing = true;

            // GDD :167 - a dash beats a swing: windup and recovery are cancelled. Cancelling also releases the
            // swing's speed multiplier and facing lock (PlayerAttack owns them for exactly one swing).
            if (_attack != null && _attack.State != PlayerAttack.AttackState.Idle)
            {
                _attack.CancelAttack();
                Debug.Log("[PlayerDash] CANCEL_ATTACK the dash beat the swing");
            }

            // GDD :205 - Skill cast -> Dash opens at 0 ms and closes when the cast ends at 250 ms. The cast is
            // dropped without throwing the spear; it keeps its spent cooldown, so a dash cannot refund a cast.
            if (_skill != null && _skill.IsCasting)
            {
                _skill.CancelCast("dash");
                Debug.Log("[PlayerDash] CANCEL_SKILL the dash beat the skill cast");
            }

            if (_motor != null)
            {
                // The dash owns the facing for its own window, and the scripted channel keeps the distance exact.
                _motor.ActionLocked = true;
                _motor.DriveScripted(direction * DashSpeed, DashDuration, DashDistance);
            }

            // GDD :166 - invulnerability is an explicit window on PlayerHealth, never inferred from the speed
            // multiplier or from a hidden flag.
            if (_health != null)
                _health.StartInvulnerability(InvulnerableSeconds, InvulnerableDelay, "dash");

            return true;
        }

        private void Awake()
        {
            EnsureReferences();
        }

        private void OnEnable()
        {
            EnsureReferences();
            _dashing = false;

            if (_motor != null)
                _motor.ClearScriptedVelocity();
        }

        private void OnDisable()
        {
            if (_motor == null)
                return;

            _motor.ClearScriptedVelocity();
            if (_health == null || !_health.IsHurtStunned)
                _motor.ActionLocked = false;

            _dashing = false;
        }

        private void Update()
        {
            RechargeCharges();

            if (!_dashing)
                return;

            // The motor's distance budget is the authoritative end of a dash; the extra half second is only a
            // safety net for a motor that could not spend it (blocked, disabled or destroyed mid-dash).
            if (_motor == null || !_motor.IsScripted || Time.time >= _dashEndsAt + 0.5f)
                FinishDash();
        }

        private void RechargeCharges()
        {
            if (_charges >= MaxCharges)
                return;

            _rechargeElapsed += Time.deltaTime;

            int next = ChargesAfter(_charges, _rechargeElapsed, ChargeRechargeSeconds, MaxCharges);
            if (next == _charges)
                return;

            _rechargeElapsed -= ChargeRechargeSeconds * (next - _charges);
            _charges = next;

            if (_charges >= MaxCharges)
                _rechargeElapsed = 0f;

            Debug.LogFormat("[PlayerDash] CHARGE charges={0}/{1}", _charges, MaxCharges);
        }

        private void FinishDash()
        {
            _dashing = false;

            if (_motor != null)
            {
                _motor.ClearScriptedVelocity();
                if (_health == null || !_health.IsHurtStunned)
                    _motor.ActionLocked = false;
            }

            Vector3 end = transform.position;
            LastDashDistance = Vector2.Distance(
                new Vector2(_dashStart.x, _dashStart.y),
                new Vector2(end.x, end.y));

            Debug.LogFormat(
                "[PlayerDash] DASH dir=({0:0.##},{1:0.##}) dist={2:0.###} dur={3:0.###} chargesLeft={4} iframe=20-140ms start=({5:0.##},{6:0.##}) end=({7:0.##},{8:0.##})",
                _dashDirection.x, _dashDirection.y, LastDashDistance, DashDuration, _charges,
                _dashStart.x, _dashStart.y, end.x, end.y);
        }

        private void EnsureReferences()
        {
            if (_motor == null)
                _motor = GetComponent<PlayerMotor8Way>();
            if (_attack == null)
                _attack = GetComponent<PlayerAttack>();
            if (_skill == null)
                _skill = GetComponent<PlayerSkill>();
            if (_health == null)
                _health = GetComponent<PlayerHealth>();
        }
    }
}

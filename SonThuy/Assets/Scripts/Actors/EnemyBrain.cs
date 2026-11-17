using System.Collections.Generic;
using UnityEngine;
using SonThuy.Combat;

namespace SonThuy.Actors
{
    /// <summary>
    /// Which beat of the combat loop an <see cref="EnemyBrain"/> is in. The names are the ones the GDD
    /// uses for the enemy timeline (GDD 3.3), so a log line and a test read the same vocabulary.
    /// </summary>
    public enum EnemyState
    {
        Idle = 0,
        Alert = 1,
        Approach = 2,
        Telegraph = 3,
        Attack = 4,
        Recover = 5,
        Reposition = 6,
        Stagger = 7,
        Death = 8
    }

    /// <summary>
    /// Shared enemy state machine for the Sơn Thủy roster. It walks on the world XY plane, keeps its depth
    /// locked (D-008) and drives a CharacterController (D-009) with the same foot-disc convention as the
    /// player (D-010: radius 0.35, height 0.70, centre on the origin, so transform.position is the FEET).
    /// <para>
    /// The numbers are owned by the concrete archetype (see <see cref="ThuyBinhBrain"/>); this class only
    /// owns the shape of the loop: Idle -> Alert -> Approach -> Telegraph -> Attack -> Recover -> Reposition
    /// and the two interrupts Stagger and Death. The direction is snapshotted when the telegraph starts and
    /// never re-read afterwards, so a player who walks around a wind-up is not tracked (GDD 3.3).
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(EnemyHealth))]
    public class EnemyBrain : MonoBehaviour
    {
        [Header("Movement (GDD 3.1)")]
        [Tooltip("Walk speed in metres per second while approaching (Thủy Binh: 2.2).")]
        [SerializeField, Min(0f)] protected float moveSpeed = 2.2f;

        [Tooltip("The player is noticed inside this radius (Thủy Binh: 8 m).")]
        [SerializeField, Min(0f)] protected float aggroRange = 8f;

        [Tooltip("Distance the enemy settles at before swinging (Thủy Binh: 1.4 m).")]
        [SerializeField, Min(0f)] protected float keepDistance = 1.4f;

        [Header("Attack (GDD 3.3)")]
        [Tooltip("Wind-up before the blade lands (Thủy Binh: 0.50 s).")]
        [SerializeField, Min(0f)] protected float telegraphSeconds = 0.5f;

        [Tooltip("How long the hitbox stays live (Thủy Binh: 0.12 s).")]
        [SerializeField, Min(0f)] protected float activeSeconds = 0.12f;

        [Tooltip("Recovery after the swing (Thủy Binh: 0.35 s).")]
        [SerializeField, Min(0f)] protected float recoverSeconds = 0.35f;

        [Tooltip("Reach of the cone in metres, measured feet to feet (Thủy Binh: 1.6).")]
        [SerializeField, Min(0f)] protected float attackReach = 1.6f;

        [Tooltip("Full opening angle of the cone in degrees (Thủy Binh: 60).")]
        [SerializeField, Min(0f)] protected float attackArcDegrees = 60f;

        [Tooltip("Damage one swing deals (Thủy Binh: 8).")]
        [SerializeField, Min(0f)] protected float attackDamage = 8f;

        [Tooltip("Knockback of one swing in METRES (Thủy Binh: 2). Converted to a motor impulse speed, D-009.")]
        [SerializeField, Min(0f)] protected float knockbackMetres = 2f;

        [Tooltip("Fallback bleed rate (m/s^2), used only when the target carries no PlayerMotor8Way. The real value is read from that motor (PlayerMotor8Way.ImpulseDamping), so retuning the motor cannot drift away from this brain.")]
        [SerializeField, Min(0.01f)] protected float motorImpulseDamping = 40f;

        [Tooltip("How fast this actor's own knockback bleeds off, in units per second squared. The same linear-bleed mechanism the player motor uses (D-009), applied on the enemy side (D-013).")]
        [SerializeField, Min(0.01f)] protected float knockbackDamping = 40f;

        [Tooltip("Who a swing can hit. The attacker's own colliders are filtered out by ArcHitbox regardless (D-011).")]
        [SerializeField] protected LayerMask targetMask = ~0;

        [Header("Reposition (GDD 3.1)")]
        [Tooltip("Shortest pause between two swings (Thủy Binh: 1.2 s).")]
        [SerializeField, Min(0f)] protected float cooldownMin = 1.2f;

        [Tooltip("Longest pause between two swings (Thủy Binh: 2.4 s).")]
        [SerializeField, Min(0f)] protected float cooldownMax = 2.4f;

        [Header("Look")]
        [Tooltip("Tint worn during the telegraph, so a wind-up is readable on screen (Thủy Binh: #FF7A1A).")]
        [SerializeField] private Color telegraphColor = new Color(1f, 0.47843137f, 0.101960786f, 1f);

        [Tooltip("Log prefix of this archetype. EnemyHealth uses the same label, so a log grep finds the whole actor.")]
        [SerializeField] protected string actorLabel = "ThuyBinh";

        /// <summary>D-010 foot disc: the enemy occupies the same shape the player does.</summary>
        private const float FootprintRadius = 0.35f;
        private const float FootprintHeight = 0.7f;
        private const float FootprintCenterY = 0f;

        /// <summary>Slack for distance comparisons, in metres.</summary>
        private const float Tolerance = 1e-3f;

        /// <summary>
        /// D-013 hard cap: the heaviest swing (GDD 2.4: 3.0 m) would sling a 40 HP body off the arena floor, so any
        /// knockback is clipped to this many metres of travel and the clip is logged.
        /// </summary>
        public const float MaxKnockbackMetres = 2f;

        /// <summary>How long the Alert beat lasts before the walk starts.</summary>
        private const float AlertSeconds = 0.15f;

        /// <summary>Distance kept while repositioning is a hair wider than the attack distance.</summary>
        private const float StrafeSpeedScale = 0.5f;

        // ---- Obstacle handling (t44) -------------------------------------------------------------------------
        // A seek-only body wedges on the first block it meets: every frame it pushes into the face, the controller
        // slides it 8 mm and the walk stalls (measured in t40: 1.67 m walked, then STUCK). The block is now detected
        // from the numbers - distance actually covered against distance asked for - and the body follows the face
        // until the way to the target is clear again. Nothing here touches the attack, the telegraph or facing.

        /// <summary>Length of one measurement window, in seconds.</summary>
        private const float BlockSampleSeconds = 0.15f;

        /// <summary>A window counts as blocked when less than this share of the asked distance was covered.</summary>
        private const float BlockedFraction = 0.4f;

        /// <summary>Consecutive blocked windows before the body gives up on the straight line.</summary>
        private const int BlockedSamplesForDetour = 2;

        /// <summary>How far the two side probes reach when the detour picks a side, in metres.</summary>
        private const float SideProbeDistance = 2f;

        /// <summary>Gap kept between the body and the face it walks along, in metres (t44 design note).</summary>
        public const float FollowClearance = 0.45f;

        /// <summary>Two side changes closer together than this are refused, so the body cannot flap (t44).</summary>
        private const float DetourFlipCooldown = 0.8f;

        /// <summary>Angular step of the whisker scan that rounds a corner without pressing into it, in degrees.</summary>
        private const float DetourStepDegrees = 25f;

        /// <summary>How many whisker steps the scan takes away from the face before it gives up.</summary>
        private const int DetourProbeSteps = 4;

        /// <summary>A detour older than this re-picks its side (a body can be boxed into a corner).</summary>
        private const float DetourTimeoutSeconds = 6f;

        /// <summary>The line to the target is swept with the body radius plus the controller skin width.</summary>
        private const float BodyProbeRadius = 0.43f;

        /// <summary>Whiskers cast from the body's centre line, with the follow gap added to the reach.</summary>
        private const float WhiskerReach = 0.45f + 0.35f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private CharacterController _controller;
        private EnemyHealth _health;
        private PlayerHealth _targetHealth;
        private Transform _target;
        private Renderer _visual;
        private MaterialPropertyBlock _block;

        private float _stateSeconds;
        private Vector2 _knockbackVelocity;
        private Vector2 _lockedDirection = Vector2.down;
        private float _cooldownRemaining;
        private bool _tinted;

        // Obstacle handling (t44). A seek-only body wedges on the first block it meets, so the walk keeps its own
        // books: what it asked for, what it actually covered, and which way it is going around.
        private float _sampleSeconds;
        private Vector2 _sampleStart;
        private float _sampleExpected;
        private int _blockedSamples;
        private bool _detouring;
        private int _detourSide = 1;
        private int _detourFlips;
        private int _detours;
        private float _detourSeconds;
        private float _lastFlipAt = float.NegativeInfinity;

        /// <summary>Current beat of the loop.</summary>
        public EnemyState State { get; private set; } = EnemyState.Idle;

        /// <summary>Seconds spent in the current beat.</summary>
        public float SecondsInState => _stateSeconds;

        /// <summary>Direction snapshotted when the telegraph started; frozen until the swing resolves.</summary>
        public Vector2 LockedDirection => _lockedDirection;

        /// <summary>telegraph + active + recover, in seconds (Thủy Binh: 0.97).</summary>
        public float AttackCycleSeconds => AttackCycle(telegraphSeconds, activeSeconds, recoverSeconds);

        /// <summary>Log prefix shared with EnemyHealth.</summary>
        public string ActorLabel => actorLabel;

        /// <summary>True while the wind-up is running.</summary>
        public bool IsTelegraphing => State == EnemyState.Telegraph;

        /// <summary>True while the telegraph tint is on the visual.</summary>
        public bool HasTelegraphTint => _tinted;

        /// <summary>The player this brain is hunting (null before the player exists).</summary>
        public Transform Target => _target;

        /// <summary>The concrete health component, so a test can read hit points without a second lookup.</summary>
        public EnemyHealth Health => _health;

        public float MoveSpeed => moveSpeed;
        public float AggroRange => aggroRange;
        public float KeepDistance => keepDistance;
        public float TelegraphSeconds => telegraphSeconds;
        public float ActiveSeconds => activeSeconds;
        public float RecoverSeconds => recoverSeconds;
        public float AttackReach => attackReach;
        public float AttackArcDegrees => attackArcDegrees;
        public float AttackDamage => attackDamage;
        public float KnockbackMetres => knockbackMetres;

        /// <summary>Knockback velocity still riding on the body, in units per second (zero when nothing is pushing).</summary>
        public Vector2 KnockbackVelocity => _knockbackVelocity;

        /// <summary>Bleed rate of an enemy knockback, in units per second squared (D-013).</summary>
        public float KnockbackDamping => knockbackDamping;

        public float CooldownMin => cooldownMin;
        public float CooldownMax => cooldownMax;

        /// <summary>True while the body is walking around a block instead of straight at the target (t44).</summary>
        public bool IsDetouring => _detouring;

        /// <summary>Which way the current detour goes: +1 left of the target line, -1 right.</summary>
        public int DetourSide => _detourSide;

        /// <summary>How many times the current detour swapped sides; the anti-flap rule allows one change per 0.8 s.</summary>
        public int DetourFlips => _detourFlips;

        /// <summary>How many times this body ever had to walk around something (zero on open floor).</summary>
        public int DetourCount => _detours;

        /// <summary>Seconds the current detour has been running.</summary>
        public float DetourSeconds => _detourSeconds;

        /// <summary>"left", "right" or "none" (never detoured) - the word the logs use.</summary>
        public string DetourSideName => _detours == 0 ? "none" : (_detourSide > 0 ? "left" : "right");

        /// <summary>
        /// Whole wind-up + active + recovery window of one swing. Pure maths so the GDD timeline can be
        /// asserted without a scene.
        /// </summary>
        public static float AttackCycle(float telegraph, float active, float recover)
        {
            return Mathf.Max(0f, telegraph) + Mathf.Max(0f, active) + Mathf.Max(0f, recover);
        }

        /// <summary>
        /// t44 rule: one measurement window counts as blocked when less than 40% of the asked distance was covered.
        /// Pure maths, so the threshold can be asserted without a scene.
        /// </summary>
        public static bool CountsAsBlocked(float expectedMetres, float actualMetres)
        {
            if (expectedMetres <= 1e-4f)
                return false;

            return actualMetres < BlockedFraction * expectedMetres;
        }

        /// <summary>t44 side probes reach the follow gap plus the body radius ahead of the feet.</summary>
        public static float SideProbeLength(float bodyRadius)
        {
            return SideProbeDistance + Mathf.Max(0f, bodyRadius);
        }

        /// <summary>
        /// t44 side rule: the side with more room wins; a near tie is broken by the side whose probe ends closer to
        /// the middle of the floor, so two identical probes cannot make the body dither at the centre of the room.
        /// Returns +1 for left of the target line, -1 for right.
        /// </summary>
        public static int ChooseDetourSide(float leftClearance, float rightClearance, float leftCentreDistance, float rightCentreDistance)
        {
            if (Mathf.Abs(leftClearance - rightClearance) > 0.05f)
                return leftClearance > rightClearance ? 1 : -1;

            return leftCentreDistance <= rightCentreDistance ? 1 : -1;
        }

        /// <summary>t44 anti-flap rule: at most one side change per 0.8 s.</summary>
        public static bool FlipAllowed(float now, float lastFlipAt)
        {
            return now - lastFlipAt >= DetourFlipCooldown;
        }

        /// <summary>
        /// Turns the metres of knockback the GDD asks for into the impulse velocity PlayerMotor8Way needs.
        /// The motor bleeds an impulse linearly at its damping, so travel = v^2 / (2 * damping) and
        /// v = sqrt(2 * damping * metres). D-009: knockback is an impulse on the motor velocity, never a force.
        /// </summary>
        public static float ImpulseSpeedFor(float metres, float damping)
        {
            // D-014: one conversion for the whole project, so the melee archetypes and the player's spear strip can
            // never disagree about whether a knockback number is metres or metres per second.
            return KnockbackSpeed.FromMetres(metres, damping);
        }

        /// <summary>
        /// Same conversion, but the damping is read from the motor that will actually carry the impulse, so the
        /// brain never keeps a copy of a number the motor owns. The fallback only matters when the target has no
        /// motor at all (a destructible prop, a code-built dummy).
        /// </summary>
        public static float ImpulseSpeedFor(float metres, PlayerMotor8Way motor, float fallbackDamping)
        {
            return KnockbackSpeed.FromMetres(metres, motor, fallbackDamping);
        }

        /// <summary>
        /// Concrete archetypes stamp their numbers here; the base implementation keeps the Thủy Binh
        /// values, so a component added from code still gets a complete actor.
        /// </summary>
        protected virtual void ConfigureArchetype()
        {
        }

        private void Awake()
        {
            ConfigureArchetype();

            _controller = GetComponent<CharacterController>();
            if (_controller == null)
                _controller = gameObject.AddComponent<CharacterController>();

            // D-010: the same foot disc the player walks on, so distances between actors are feet to feet.
            _controller.height = FootprintHeight;
            _controller.radius = FootprintRadius;
            _controller.center = new Vector3(0f, FootprintCenterY, 0f);
            _controller.slopeLimit = 0f;
            _controller.stepOffset = 0f;
            _controller.minMoveDistance = 0f;

            _health = GetComponent<EnemyHealth>();
            _visual = GetComponentInChildren<Renderer>();
            _block = new MaterialPropertyBlock();

            LockDepth();
            AcquireTarget();
            _cooldownRemaining = Random.Range(cooldownMin, cooldownMax);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // D-013: a hit pushes the body in every state - stagger, telegraph and recovery included - so the
            // knockback is stepped before the state machine and before any of its early returns.
            StepKnockback(dt);

            if (_health != null && _health.IsDead)
            {
                if (State != EnemyState.Death)
                    EnterDeath();
                return;
            }

            if (_target == null)
                AcquireTarget();

            // Poise: one hit fills the pool (GDD 3.2), so a hit interrupts a wind-up instead of trading.
            if (_health != null && _health.IsStaggered && State != EnemyState.Stagger)
            {
                EnterStagger();
                return;
            }

            _stateSeconds += dt;

            switch (State)
            {
                case EnemyState.Idle:
                    if (IsTargetInAggro())
                        SetState(EnemyState.Alert);
                    break;

                case EnemyState.Alert:
                    if (_stateSeconds >= AlertSeconds)
                        SetState(EnemyState.Approach);
                    break;

                case EnemyState.Approach:
                    TickApproach(dt);
                    break;

                case EnemyState.Telegraph:
                    // Deliberately no tracking in the base loop: the swing keeps the direction it was called in.
                    // A ranged archetype that shows an aim line tracks inside TickTelegraph and locks on its own.
                    TickTelegraph(dt);

                    if (_stateSeconds >= telegraphSeconds)
                        EnterAttack();
                    break;

                case EnemyState.Attack:
                    if (_stateSeconds >= activeSeconds)
                        EnterRecover();
                    break;

                case EnemyState.Recover:
                    if (_stateSeconds >= recoverSeconds)
                        EnterReposition();
                    break;

                case EnemyState.Reposition:
                    HoldDistance(dt);

                    if (_stateSeconds >= _cooldownRemaining)
                        SetState(EnemyState.Approach);
                    break;

                case EnemyState.Stagger:
                    if (_health == null || !_health.IsStaggered)
                        SetState(EnemyState.Approach);
                    break;
            }
        }

        /// <summary>
        /// The Approach beat: close the distance until the attack range, then start the wind-up. An archetype that
        /// owns a distance band (Thủy Xạ keeps 5-7 m) overrides this to walk in, hold or retreat - the loop, the
        /// interrupts and the knockback stay here.
        /// </summary>
        protected virtual void TickApproach(float dt)
        {
            if (!HasTarget())
                return;

            if (DistanceToTarget() > aggroRange)
            {
                SetState(EnemyState.Idle);
                return;
            }

            if (DistanceToTarget() <= keepDistance + Tolerance)
            {
                EnterTelegraph();
                return;
            }

            StepTowardsTarget(dt, keepDistance);
        }

        /// <summary>
        /// Per-frame hook for the wind-up, called before the telegraph timer is checked. The base implementation
        /// does nothing at all: the melee swing is committed the moment the telegraph starts (GDD 3.3).
        /// </summary>
        protected virtual void TickTelegraph(float dt)
        {
        }

        /// <summary>Starts the wind-up and snapshots the direction it will be thrown in.</summary>
        protected virtual void EnterTelegraph()
        {
            _lockedDirection = DirectionToTarget();
            Debug.LogFormat("[{0}] TELEGRAPH start dir=({1:0.##},{2:0.##})", actorLabel, _lockedDirection.x, _lockedDirection.y);
            ApplyTelegraphTint(true);
            SetState(EnemyState.Telegraph);
        }

        /// <summary>Resolves the strike once the wind-up has run out.</summary>
        protected virtual void EnterAttack()
        {
            Vector2 origin = FeetPosition();
            List<IDamageable> hits = ArcHitbox.Query(origin, _lockedDirection, attackReach, attackArcDegrees, targetMask, transform);

            // D-009: the hit pushes velocity through the motor. PlayerHealth owns that path, so the brain only
            // has to say how hard the push is - and the GDD states it in metres, hence the conversion.
            float impulse = ImpulseSpeedFor(knockbackMetres, TargetMotor(), motorImpulseDamping);
            Vector2 knockback = _lockedDirection * impulse;

            for (int i = 0; i < hits.Count; i++)
            {
                var info = new DamageInfo(attackDamage, origin, knockback);
                hits[i].ApplyDamage(in info);
            }

            float playerHp = _targetHealth != null ? _targetHealth.Health : -1f;
            Debug.LogFormat("[{0}] ATTACK hits={1} playerHp={2:0.##}", actorLabel, hits.Count, playerHp);

            SetState(EnemyState.Attack);
        }

        /// <summary>Drops the telegraph tell and starts the recovery beat.</summary>
        protected virtual void EnterRecover()
        {
            ApplyTelegraphTint(false);
            Debug.LogFormat("[{0}] RECOVER {1:0.##}s", actorLabel, recoverSeconds);
            SetState(EnemyState.Recover);
        }

        /// <summary>Picks the pause the Reposition beat waits out before the next Approach.</summary>
        protected virtual void EnterReposition()
        {
            SetCooldown(Random.Range(Mathf.Min(cooldownMin, cooldownMax), Mathf.Max(cooldownMin, cooldownMax)));
            SetState(EnemyState.Reposition);
        }

        private void EnterStagger()
        {
            ApplyTelegraphTint(false);
            Debug.LogFormat("[{0}] STAGGER {1:0.##}s", actorLabel, _health != null ? _health.StaggerSeconds : 0f);
            SetState(EnemyState.Stagger);
        }

        private void EnterDeath()
        {
            ApplyTelegraphTint(false);
            SetState(EnemyState.Death);
        }

        /// <summary>Enters a beat from the top: the timer resets and the presentation hook fires.</summary>
        protected void SetState(EnemyState next)
        {
            EnemyState previous = State;
            State = next;
            _stateSeconds = 0f;

            // A wind-up, a stagger or a death interrupts the walk: whatever the body was going around is history.
            if (next != EnemyState.Approach && next != EnemyState.Reposition)
                ResetAvoidance();

            OnStateChanged(previous, next);
        }

        /// <summary>
        /// Runs after every transition, including a re-entry of the same beat. Archetypes hang their own tells
        /// here (Thủy Xạ hides its aim line the moment it leaves the wind-up, whatever the reason).
        /// </summary>
        protected virtual void OnStateChanged(EnemyState previous, EnemyState next)
        {
        }

        /// <summary>Sets the pause the Reposition beat waits out before going back to Approach.</summary>
        protected void SetCooldown(float seconds)
        {
            _cooldownRemaining = Mathf.Max(0f, seconds);
        }

        /// <summary>The pause currently being waited out in Reposition.</summary>
        protected float CooldownRemaining => _cooldownRemaining;

        /// <summary>
        /// Freezes the attack direction. A melee wind-up snapshots it once; a ranged wind-up tracks and then locks
        /// (GDD 3.4), so it needs to write the same field the strike reads.
        /// </summary>
        protected void SetLockedDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude > 1e-8f)
                _lockedDirection = direction.normalized;
        }

        private void HoldDistance(float dt)
        {
            if (!HasTarget())
                return;

            float distance = DistanceToTarget();
            if (distance > keepDistance + Tolerance)
            {
                StepTowardsTarget(dt, keepDistance);
                return;
            }

            if (distance < keepDistance - Tolerance)
            {
                StepAwayFromTarget(dt, keepDistance);
                return;
            }

            // Standing at the right range: drift sideways instead of standing perfectly still, so the next
            // swing does not come from the same pixel every time.
            Vector2 direction = DirectionToTarget();
            Vector2 strafe = new Vector2(-direction.y, direction.x);
            Move(strafe * (moveSpeed * StrafeSpeedScale * dt));
        }

        /// <summary>Walk towards the target but never inside <paramref name="stopAt"/> metres of it.</summary>
        protected void StepTowardsTarget(float dt, float stopAt)
        {
            StepTowardsTarget(dt, stopAt, moveSpeed);
        }

        /// <summary>
        /// Same walk at an explicit speed (Thủy Xạ walks in at 1.8 m/s but backs off at 2.4). The heading goes
        /// through <see cref="SteerAroundBlocks"/> first, which returns the wanted direction unchanged whenever the
        /// line is clear - open floor moves exactly as it did before t44.
        /// </summary>
        protected void StepTowardsTarget(float dt, float stopAt, float speed)
        {
            Vector2 position = FeetPosition();
            Vector2 toTarget = TargetPosition() - position;
            float distance = toTarget.magnitude;
            if (distance <= 1e-4f)
                return;

            float allowed = distance - stopAt;
            if (allowed <= 0f)
                return;

            float step = Mathf.Min(speed * dt, allowed);
            Vector2 direction = SteerAroundBlocks(dt, toTarget / distance);
            if (direction.sqrMagnitude <= 1e-8f)
                return;

            Move(direction * step);
            TrackProgress(dt, step);
        }

        /// <summary>Back away until <paramref name="stopAt"/> metres, at the archetype walk speed.</summary>
        protected void StepAwayFromTarget(float dt, float stopAt)
        {
            StepAwayFromTarget(dt, stopAt, moveSpeed);
        }

        /// <summary>Same retreat at an explicit speed.</summary>
        protected void StepAwayFromTarget(float dt, float stopAt, float speed)
        {
            Vector2 position = FeetPosition();
            Vector2 fromTarget = position - TargetPosition();
            float distance = fromTarget.magnitude;
            if (distance <= 1e-4f)
                return;

            float wanted = stopAt - distance;
            Move(fromTarget / distance * Mathf.Min(speed * dt, wanted));
        }

        /// <summary>
        /// Turns the wanted heading into the heading the body can actually take (t44). Clear line: the asked
        /// direction, untouched - open floor moves exactly as it always did. A line measured blocked twice: pick a
        /// side, follow the face with a whisker scan, and hand control back the moment the swept line opens.
        /// </summary>
        private Vector2 SteerAroundBlocks(float dt, Vector2 desired)
        {
            if (!HasTarget() || desired.sqrMagnitude <= 1e-8f)
            {
                EndDetour();
                return desired;
            }

            if (!_detouring)
            {
                if (_blockedSamples >= BlockedSamplesForDetour && DirectLineBlocked(desired))
                    BeginDetour(desired);

                return _detouring ? DetourDirection(desired) : desired;
            }

            _detourSeconds += dt;

            if (DirectLineBlocked(desired) && _detourSeconds < DetourTimeoutSeconds)
                return DetourDirection(desired);

            EndDetour();
            return desired;
        }

        /// <summary>Picks the side with more room and starts the walk around the block (t44).</summary>
        private void BeginDetour(Vector2 desired)
        {
            Vector2 position = FeetPosition();
            Vector2 left = new Vector2(-desired.y, desired.x);
            float leftClearance = Clearance(position, left);
            float rightClearance = Clearance(position, -left);
            float leftCentre = Vector2.Distance(position + left * SideProbeDistance, Vector2.zero);
            float rightCentre = Vector2.Distance(position - left * SideProbeDistance, Vector2.zero);

            _detourSide = ChooseDetourSide(leftClearance, rightClearance, leftCentre, rightCentre);
            _detouring = true;
            _detourSeconds = 0f;
            _detourFlips = 0;
            _detours++;
            _blockedSamples = 0;
            _sampleSeconds = 0f;
            _sampleExpected = 0f;

            Vector2 target = TargetPosition();
            Debug.LogFormat("[{0}] PATH_AROUND begin side={1} leftClear={2:0.00}m rightClear={3:0.00}m at=({4:0.##},{5:0.##}) target=({6:0.##},{7:0.##})",
                actorLabel, DetourSideName, leftClearance, rightClearance, position.x, position.y, target.x, target.y);
        }

        private void EndDetour()
        {
            if (!_detouring)
                return;

            string side = DetourSideName;
            int flips = _detourFlips;
            Vector2 position = FeetPosition();

            _detouring = false;
            _detourSeconds = 0f;
            _blockedSamples = 0;
            _sampleSeconds = 0f;
            _sampleExpected = 0f;

            Debug.LogFormat("[{0}] PATH_OPEN side={1} flips={2} at=({3:0.##},{4:0.##})", actorLabel, side, flips, position.x, position.y);
        }

        /// <summary>
        /// The walk-around heading. The face-following direction is tried first, then progressively swung back
        /// toward the target, so a body rounds a corner instead of pressing into it (t44).
        /// </summary>
        private Vector2 DetourDirection(Vector2 desired)
        {
            Vector2 left = new Vector2(-desired.y, desired.x);
            Vector2 alongFace = left * _detourSide;

            for (int i = 0; i <= DetourProbeSteps; i++)
            {
                Vector2 candidate = Rotate(alongFace, -i * DetourStepDegrees * _detourSide);
                if (!ProbeBlocked(candidate, WhiskerReach))
                    return candidate;
            }

            // Both sides of the chosen heading are walled off. Swap sides, but never faster than the anti-flap rule.
            if (FlipAllowed(Time.time, _lastFlipAt))
            {
                _detourSide = -_detourSide;
                _detourFlips++;
                _lastFlipAt = Time.time;

                Vector2 position = FeetPosition();
                Debug.LogFormat("[{0}] PATH_FLIP side={1} flips={2} at=({3:0.##},{4:0.##})", actorLabel, DetourSideName, _detourFlips, position.x, position.y);
                return left * _detourSide;
            }

            return alongFace;
        }

        /// <summary>
        /// Keeps the books on one window of walking: distance asked for against distance the controller actually
        /// covered. Two blocked windows in a row are the signal that the straight line is a lie (t44).
        /// </summary>
        private void TrackProgress(float dt, float expected)
        {
            if (_sampleSeconds <= 0f)
                _sampleStart = FeetPosition();

            _sampleSeconds += dt;
            _sampleExpected += expected;

            if (_sampleSeconds < BlockSampleSeconds)
                return;

            float covered = Vector2.Distance(_sampleStart, FeetPosition());
            bool blocked = CountsAsBlocked(_sampleExpected, covered);

            _sampleSeconds = 0f;
            _sampleExpected = 0f;

            // A detour is curved on purpose, so straight-line travel is not the yardstick while it runs.
            if (_detouring)
                return;

            _blockedSamples = blocked ? _blockedSamples + 1 : 0;
        }

        /// <summary>True when a body-radius sweep to the target runs into something that is not an actor.</summary>
        private bool DirectLineBlocked(Vector2 desired)
        {
            if (!HasTarget())
                return false;

            float reach = DistanceToTarget() - keepDistance;
            if (reach <= 0.05f)
                return false;

            return BlockerDistance(FeetPosition(), desired, reach, BodyProbeRadius) >= 0f;
        }

        private bool ProbeBlocked(Vector2 direction, float distance)
        {
            return BlockerDistance(FeetPosition(), direction, distance, 0f) >= 0f;
        }

        private float Clearance(Vector2 origin, Vector2 direction)
        {
            float blocker = BlockerDistance(origin, direction, SideProbeDistance, 0f);
            return blocker < 0f ? SideProbeDistance : blocker;
        }

        /// <summary>
        /// First non-actor surface ahead, or -1 when the way is clear. Actors are what the walk points AT, not what
        /// it walks around, so the player and the other enemies are filtered out of every probe.
        /// </summary>
        private float BlockerDistance(Vector2 origin, Vector2 direction, float maxDistance, float radius)
        {
            if (direction.sqrMagnitude <= 1e-8f || maxDistance <= 0f)
                return -1f;

            var from = new Vector3(origin.x, origin.y, 0f);
            var ray = new Vector3(direction.x, direction.y, 0f);
            RaycastHit[] hits = Physics.SphereCastAll(from, radius, ray, maxDistance, targetMask, QueryTriggerInteraction.Ignore);

            float nearest = -1f;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null)
                    continue;

                if (collider.transform == transform || collider.transform.IsChildOf(transform))
                    continue;

                if (collider.GetComponentInParent<PlayerHealth>() != null)
                    continue;

                if (collider.GetComponentInParent<EnemyBrain>() != null)
                    continue;

                if (nearest < 0f || hits[i].distance < nearest)
                    nearest = hits[i].distance;
            }

            return nearest;
        }

        /// <summary>Rotates a heading counter-clockwise on the gameplay plane.</summary>
        private static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }

        /// <summary>A wind-up, a stagger or a death ends the walk; the next Approach starts from a clean slate.</summary>
        private void ResetAvoidance()
        {
            _detouring = false;
            _detourSeconds = 0f;
            _blockedSamples = 0;
            _sampleSeconds = 0f;
            _sampleExpected = 0f;
        }

        /// <summary>
        /// D-013: a hit pushes an enemy the same way it pushes the player (D-009) - an impulse on the motion, bled
        /// off linearly - but the push is clipped to <see cref="MaxKnockbackMetres"/> so the third swing of a combo
        /// cannot sling the body out of the room. The locked attack direction is never touched: a knockback moves
        /// the body, it does not turn the head.
        /// </summary>
        public void ApplyKnockback(Vector2 impulse)
        {
            if (_health != null && _health.IsDead)
                return;

            float speed = impulse.magnitude;
            if (speed <= 1e-4f)
                return;

            float damping = Mathf.Max(0.01f, knockbackDamping);
            float requested = speed * speed / (2f * damping);
            float maxSpeed = ImpulseSpeedFor(MaxKnockbackMetres, damping);
            bool capped = speed > maxSpeed;
            float applied = capped ? maxSpeed : speed;
            float travel = KnockbackSpeed.TravelMetres(applied, damping);

            Vector2 direction = impulse / speed;
            _knockbackVelocity = direction * applied;

            Debug.LogFormat("[{0}] KNOB dir=({1:0.##},{2:0.##}) requested={3:0.###}m travel={4:0.###}m speed={5:0.###}",
                actorLabel, direction.x, direction.y, requested, travel, applied);

            if (capped)
            {
                Debug.LogFormat("[{0}] KNOB_CAPPED requested={1:0.###}m travel={2:0.###}m cap={3:0.##}m speed={4:0.###}->{5:0.###}",
                    actorLabel, requested, travel, MaxKnockbackMetres, speed, applied);
            }
        }

        /// <summary>Bleeds the knockback impulse off and moves the controller by whatever is left.</summary>
        private void StepKnockback(float dt)
        {
            if (_knockbackVelocity.sqrMagnitude <= 0f)
                return;

            _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, knockbackDamping * dt);
            if (_knockbackVelocity.sqrMagnitude <= 0f)
                return;

            Move(_knockbackVelocity * dt);
        }

        /// <summary>The motor the GDD distances are converted with: the target's own, so both sides agree.</summary>
        private PlayerMotor8Way TargetMotor()
        {
            return _targetHealth != null ? _targetHealth.Motor : null;
        }

        /// <summary>Moves the controller on the gameplay plane and re-locks the depth (D-009).</summary>
        protected void Move(Vector2 delta)
        {
            if (_controller == null || !_controller.enabled)
                return;

            _controller.Move(new Vector3(delta.x, delta.y, 0f));
            LockDepth();
        }

        /// <summary>Keeps the actor on the single XY gameplay plane even if the controller drifts in depth (D-008).</summary>
        private void LockDepth()
        {
            Vector3 position = transform.position;
            if (Mathf.Abs(position.z) > 1e-6f)
            {
                position.z = 0f;
                transform.position = position;
            }
        }

        /// <summary>Feet position on the gameplay plane.</summary>
        public Vector2 FeetPosition()
        {
            Vector3 position = transform.position;
            return new Vector2(position.x, position.y);
        }

        /// <summary>Feet position of the current target (zero when there is none).</summary>
        public Vector2 TargetPosition()
        {
            return _target != null ? new Vector2(_target.position.x, _target.position.y) : Vector2.zero;
        }

        /// <summary>Unit direction from this actor's feet to the target's feet.</summary>
        public Vector2 DirectionToTarget()
        {
            Vector2 delta = TargetPosition() - FeetPosition();
            return delta.sqrMagnitude > 1e-8f ? delta.normalized : Vector2.down;
        }

        /// <summary>Feet-to-feet distance to the target, in metres (a huge value when there is no target).</summary>
        public float DistanceToTarget()
        {
            if (_target == null)
                return float.PositiveInfinity;

            return Vector2.Distance(FeetPosition(), TargetPosition());
        }

        /// <summary>True when the player is inside the aggro radius.</summary>
        public bool IsTargetInAggro()
        {
            return HasTarget() && DistanceToTarget() <= aggroRange;
        }

        /// <summary>True when a live player is cached.</summary>
        public bool HasTarget()
        {
            return _target != null;
        }

        /// <summary>Rebinds the brain to a specific actor; the plain path picks the player up automatically.</summary>
        public void SetTarget(PlayerHealth target)
        {
            _targetHealth = target;
            _target = target != null ? target.transform : null;
        }

        private void AcquireTarget()
        {
            PlayerHealth found = FindAnyObjectByType<PlayerHealth>();
            if (found != null)
                SetTarget(found);
        }

        /// <summary>
        /// Paints the wind-up tint on the visual. Public because the screenshot tool drives it from the Editor,
        /// where Awake never runs - it is the very same call the state machine makes before a swing.
        /// </summary>
        public void ApplyTelegraphTint(bool on)
        {
            if (_visual == null)
                _visual = GetComponentInChildren<Renderer>();

            if (_visual == null)
                return;

            _tinted = on;

            if (!on)
            {
                // Empty block = whatever the material asset says (the Thủy Binh teal).
                _visual.SetPropertyBlock(null);
                return;
            }

            if (_block == null)
                _block = new MaterialPropertyBlock();

            _visual.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, telegraphColor);
            _block.SetColor(ColorId, telegraphColor);
            _visual.SetPropertyBlock(_block);
        }
    }
}

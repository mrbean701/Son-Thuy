using UnityEngine;
using SonThuy.Combat;

namespace SonThuy.Actors
{
    /// <summary>
    /// Thủy Xạ - the first ranged enemy of the roster (GDD 3.1 stat row, 3.4 attack row). It walks at 1.8 m/s,
    /// notices the player inside 8 m, holds a 5-7 m band (backing off at 2.4 m/s once the player is closer than
    /// 4 m), winds up for 0.70 s under a thin cyan aim line that LOCKS 0.20 s before the shot, then throws a 7 m/s
    /// water bolt that deals 6 and pierces nothing. Two bolts in a row, then a 2.4 s rest.
    /// <para>
    /// The loop itself is <see cref="EnemyBrain"/>'s - this class only stamps the numbers and adds the ranged
    /// beats (band keeping, the aim line and its lock, the bolt, the two-shot volley). Everything else the roster
    /// shares, it still shares: poise 1, so a hit interrupts the wind-up; D-013 knockback; depth locked (D-008);
    /// a CharacterController foot disc (D-009/D-010).
    /// </para>
    /// <para>
    /// Deliberately NOT modelled yet, because the GDD has no row for it: what the bolt does against a wall the
    /// player is hugging (nothing in 3.4), and whether a bolt can be deflected (the parry system is not built).
    /// Both are open, not silently guessed.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyHealth))]
    public class ThuyXaRangedBrain : EnemyBrain
    {
        /// <summary>GDD 3.1: 26 hit points.</summary>
        public const float GddMaxHealth = 26f;

        /// <summary>GDD 3.4: one bolt deals 6.</summary>
        public const float GddDamage = 6f;

        /// <summary>GDD 3.1: 1.8 m/s.</summary>
        public const float GddMoveSpeed = 1.8f;

        /// <summary>GDD 3.1: notices the player inside 8 m.</summary>
        public const float GddAggroRange = 8f;

        /// <summary>GDD 3.4: 0.70 s of wind-up.</summary>
        public const float GddTelegraphSeconds = 0.7f;

        /// <summary>GDD 3.4: 0.5 s recovery after a shot.</summary>
        public const float GddRecoverSeconds = 0.5f;

        /// <summary>GDD 3.4: the bolt flies at 7 m/s.</summary>
        public const float GddProjectileSpeed = 7f;

        /// <summary>GDD 3.4: a bolt is spent after 8 m.</summary>
        public const float GddProjectileMaxDistance = 8f;

        /// <summary>GDD 3.4: two bolts in a row.</summary>
        public const int GddShotsPerVolley = 2;

        /// <summary>GDD 3.4: then a 2.4 s rest before the next pair.</summary>
        public const float GddVolleyRestSeconds = 2.4f;

        /// <summary>GDD 3.1: poise 1 - one hit fills the pool and interrupts the wind-up.</summary>
        public const int GddMaxPoise = 1;

        /// <summary>GDD 3.1/3.3: the stagger the poise break buys.</summary>
        public const float GddStaggerSeconds = 0.3f;

        /// <summary>GDD 3.4: it wants to stand this close at the nearest...</summary>
        public const float GddKeepNear = 5f;

        /// <summary>...and never further than this.</summary>
        public const float GddKeepFar = 7f;

        /// <summary>GDD 3.4: closer than this and it backs off.</summary>
        public const float GddRetreatBelow = 4f;

        /// <summary>GDD 3.4: the retreat runs at 2.4 m/s, faster than the walk.</summary>
        public const float GddRetreatSpeed = 2.4f;

        /// <summary>GDD 3.4: the aim line is 8 m long.</summary>
        public const float GddAimLineLength = 8f;

        /// <summary>GDD 3.4: and 0.15 m thick.</summary>
        public const float GddAimLineWidth = 0.15f;

        /// <summary>GDD 3.4: the line locks this long before the bolt leaves (0.20 s).</summary>
        public const float GddAimLockLeadSeconds = 0.2f;

        /// <summary>Seconds into the wind-up at which the aim line stops following the player (0.70 - 0.20 = 0.50).</summary>
        public const float AimLockSeconds = GddTelegraphSeconds - GddAimLockLeadSeconds;

        /// <summary>The aim line is drawn this far in front of the actors so nothing occludes it.</summary>
        private const float AimLineDepth = -1f;

        /// <summary>The bolt is born this far from the feet, outside the shooter's own capsule.</summary>
        private const float MuzzleOffset = 0.45f;

        private const float BandTolerance = 1e-3f;

        [Header("Ranged (GDD 3.4)")]
        [Tooltip("Bolt speed in metres per second. GDD 3.4: 7.")]
        [SerializeField, Min(0.1f)] private float projectileSpeed = GddProjectileSpeed;

        [Tooltip("How far a bolt travels before it is removed. GDD 3.4: 8 m.")]
        [SerializeField, Min(0.1f)] private float projectileMaxDistance = GddProjectileMaxDistance;

        [Tooltip("Aim line length in metres. GDD 3.4: 8 - it is clipped to the first wall it meets.")]
        [SerializeField, Min(0.1f)] private float aimLineLength = GddAimLineLength;

        [Tooltip("Aim line thickness in metres. GDD 3.4: 0.15.")]
        [SerializeField, Min(0.01f)] private float aimLineWidth = GddAimLineWidth;

        [Tooltip("Colour of the aim line and of the placeholder bolt.")]
        [SerializeField] private Color aimColor = new Color(0.18431373f, 0.827451f, 0.7529412f, 1f);

        private LineRenderer _aimLine;
        private Material _aimMaterial;
        private bool _aimLocked;
        private float _aimLockedAt = -1f;
        private float _aimLength;
        private int _shotsInVolley;

        /// <summary>True once the wind-up has passed the lock point and the line no longer tracks.</summary>
        public bool IsAimLocked => _aimLocked;

        /// <summary>Seconds into the wind-up at which the lock happened (-1 before it does).</summary>
        public float AimLockedAt => _aimLockedAt;

        /// <summary>Current drawn length of the aim line, after clipping.</summary>
        public float AimLineCurrentLength => _aimLength;

        /// <summary>Bolts fired in the current volley (0..2).</summary>
        public int ShotsInVolley => _shotsInVolley;

        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileMaxDistance => projectileMaxDistance;
        public float AimLineWidthValue => aimLineWidth;
        public float AimLineLengthValue => aimLineLength;

        /// <summary>Read-only view for the batchmode capture, so the shot never hard-codes a second cyan.</summary>
        public Color AimColorValue => aimColor;

        /// <summary>GDD 3.4: the line stops following the player at 0.50 s of the 0.70 s wind-up.</summary>
        public static bool IsAimLockedAt(float secondsInTelegraph)
        {
            return secondsInTelegraph + 1e-4f >= AimLockSeconds;
        }

        /// <summary>Clamps a requested aim length to the GDD length and to the first blocker it meets.</summary>
        public static float ClampAimLength(float requested, float blockerDistance)
        {
            float length = Mathf.Min(requested, GddAimLineLength);
            if (blockerDistance > 0f)
                length = Mathf.Min(length, blockerDistance);

            return Mathf.Max(0f, length);
        }

        /// <summary>True when the next pause is the long rest rather than the gap between two bolts.</summary>
        public static bool IsVolleyRest(int shotsFired)
        {
            return shotsFired >= GddShotsPerVolley;
        }

        protected override void ConfigureArchetype()
        {
            actorLabel = "ThuyXa";
            moveSpeed = GddMoveSpeed;
            aggroRange = GddAggroRange;

            // The band's midpoint: Approach walks in to here and the hold beat stands on it.
            keepDistance = (GddKeepNear + GddKeepFar) * 0.5f;

            telegraphSeconds = GddTelegraphSeconds;
            recoverSeconds = GddRecoverSeconds;

            // The strike is a bolt, not a cone: Active is only the beat marker between the shot and the recovery.
            activeSeconds = 0.05f;
            attackReach = 0f;
            attackArcDegrees = 0f;
            attackDamage = GddDamage;
            knockbackMetres = 0f;

            // The volley bookkeeping lives in EnterReposition, not in Random.Range.
            cooldownMin = 0f;
            cooldownMax = 0f;

            EnemyHealth health = GetComponent<EnemyHealth>();
            if (health != null)
                health.Configure(actorLabel, GddMaxHealth, GddMaxPoise, GddStaggerSeconds);
        }

        protected override void OnStateChanged(EnemyState previous, EnemyState next)
        {
            // Whatever ends the wind-up (shot, stagger, death) takes the aim line with it.
            if (next != EnemyState.Telegraph)
                HideAimLine();
        }

        /// <summary>
        /// The band: walk in until 6 m, hold anywhere inside 5-7 m, and back off at 2.4 m/s if the player closes
        /// inside 4 m (GDD 3.4). The base class closes to melee range instead.
        /// </summary>
        protected override void TickApproach(float dt)
        {
            if (!HasTarget())
                return;

            float distance = DistanceToTarget();

            if (distance > aggroRange)
            {
                SetState(EnemyState.Idle);
                return;
            }

            if (distance < GddRetreatBelow)
            {
                StepAwayFromTarget(dt, GddKeepNear, GddRetreatSpeed);
                return;
            }

            if (distance <= GddKeepFar + BandTolerance)
            {
                EnterTelegraph();
                return;
            }

            StepTowardsTarget(dt, keepDistance);
        }

        protected override void EnterTelegraph()
        {
            base.EnterTelegraph();

            _aimLocked = false;
            _aimLockedAt = -1f;
            ShowAimLine();
            UpdateAimLineGeometry();

            Debug.LogFormat("[{0}] AIM_START length={1:0.00} lockAt={2:0.00}s dir=({3:0.##},{4:0.##})",
                ActorLabel, _aimLength, AimLockSeconds, LockedDirection.x, LockedDirection.y);
        }

        /// <summary>
        /// Frames 0-0.49 of the wind-up track the player; at 0.50 s the line freezes and the player has the last
        /// 0.20 s to step out of it (GDD 3.4). That lock is the whole point of the telegraph.
        /// </summary>
        protected override void TickTelegraph(float dt)
        {
            float seconds = SecondsInState;

            if (!_aimLocked)
            {
                if (IsAimLockedAt(seconds))
                {
                    _aimLocked = true;
                    _aimLockedAt = seconds;
                    SetLockedDirection(DirectionToTarget());
                    UpdateAimLineGeometry();

                    Debug.LogFormat("[{0}] AIM_LINE length={1:0.00} dir=({2:0.##},{3:0.##}) lockedAt={4:0.00}s",
                        ActorLabel, _aimLength, LockedDirection.x, LockedDirection.y, AimLockSeconds);
                }
                else
                {
                    SetLockedDirection(DirectionToTarget());
                    UpdateAimLineGeometry();
                }

                return;
            }

            UpdateAimLineGeometry();
        }

        protected override void EnterAttack()
        {
            FireBolt();

            Debug.LogFormat("[{0}] FIRE dir=({1:0.##},{2:0.##}) speed={3:0.##}m/s dmg={4:0.##} range={5:0.##}m shots={6}/{7}",
                ActorLabel, LockedDirection.x, LockedDirection.y, projectileSpeed, BoltDamage, projectileMaxDistance,
                _shotsInVolley, GddShotsPerVolley);

            SetState(EnemyState.Attack);
        }

        protected override void EnterReposition()
        {
            if (IsVolleyRest(_shotsInVolley))
            {
                SetCooldown(GddVolleyRestSeconds);
                Debug.LogFormat("[{0}] VOLLEY_REST shots={1} rest={2:0.00}s", ActorLabel, _shotsInVolley, GddVolleyRestSeconds);
                _shotsInVolley = 0;
            }
            else
            {
                // Consecutive: the second bolt follows straight out of the recovery, with no extra pause.
                SetCooldown(0f);
            }

            SetState(EnemyState.Reposition);
        }

        /// <summary>Launches one bolt along the locked direction and counts it into the volley.</summary>
        public EnemyProjectile FireBolt(float alreadyTravelled = 0f)
        {
            _shotsInVolley++;

            Vector2 direction = LockedDirection;
            Vector2 origin = FeetPosition() + direction * MuzzleOffset;

            return EnemyProjectile.Spawn(origin, direction, transform, BoltDamage, projectileMaxDistance,
                projectileSpeed, aimColor, alreadyTravelled);
        }

        private float BoltDamage => attackDamage;

        /// <summary>
        /// Editor-only: paints the aim line without running the loop, because Awake never runs in an EditMode
        /// capture. Returns the drawn length so a capture can assert on it.
        /// </summary>
        public float PaintAimLine(Vector2 direction)
        {
            SetLockedDirection(direction);
            ShowAimLine();
            UpdateAimLineGeometry();
            return _aimLength;
        }

        /// <summary>Editor-only: removes the aim line again.</summary>
        public void ClearAimLine()
        {
            HideAimLine();
        }

        private void ShowAimLine()
        {
            if (_aimLine == null)
                _aimLine = BuildAimLine();

            if (_aimLine != null)
                _aimLine.enabled = true;

            UpdateAimLineGeometry();
        }

        private void HideAimLine()
        {
            if (_aimLine != null)
                _aimLine.enabled = false;
        }

        private LineRenderer BuildAimLine()
        {
            var host = new GameObject("AimLine");
            host.transform.SetParent(transform, false);

            LineRenderer line = host.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.numCapVertices = 2;
            line.numCornerVertices = 0;
            line.startWidth = 1f;
            line.endWidth = 1f;
            line.widthMultiplier = aimLineWidth;
            line.startColor = aimColor;
            line.endColor = aimColor;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;

            _aimMaterial = CreateRuntimeUnlit(aimColor);
            if (_aimMaterial != null)
                line.sharedMaterial = _aimMaterial;

            return line;
        }

        private void UpdateAimLineGeometry()
        {
            if (_aimLine == null)
                return;

            Vector2 origin = FeetPosition();
            Vector2 direction = LockedDirection;

            _aimLength = ClampAimLength(aimLineLength, BlockerDistance(origin, direction, aimLineLength));

            var start = new Vector3(origin.x, origin.y, AimLineDepth);
            var end = new Vector3(origin.x + direction.x * _aimLength, origin.y + direction.y * _aimLength, AimLineDepth);

            _aimLine.SetPosition(0, start);
            _aimLine.SetPosition(1, end);
        }

        /// <summary>Distance to the first wall the line would cross, or -1 when the whole line is clear.</summary>
        private float BlockerDistance(Vector2 origin, Vector2 direction, float maxDistance)
        {
            var from = new Vector3(origin.x, origin.y, 0f);
            var ray = new Vector3(direction.x, direction.y, 0f);
            RaycastHit[] hits = Physics.RaycastAll(from, ray, maxDistance, targetMask, QueryTriggerInteraction.Ignore);

            float nearest = -1f;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null)
                    continue;

                // Actors are what the line points AT, not what shortens it.
                if (collider.GetComponentInParent<PlayerHealth>() != null)
                    continue;
                if (collider.GetComponentInParent<EnemyBrain>() != null)
                    continue;

                if (nearest < 0f || hits[i].distance < nearest)
                    nearest = hits[i].distance;
            }

            return nearest;
        }

        private static Material CreateRuntimeUnlit(Color colour)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");
            if (shader == null)
                return null;

            var material = new Material(shader);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", colour);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", colour);

            return material;
        }

        private void OnDestroy()
        {
            if (_aimMaterial != null)
            {
                if (Application.isPlaying)
                    Destroy(_aimMaterial);
                else
                    DestroyImmediate(_aimMaterial);

                _aimMaterial = null;
            }
        }
    }
}

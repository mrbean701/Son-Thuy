using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// A straight-flying enemy shot: the Thủy Xạ water bolt of GDD 3.4, and the shape any later ranged attack
    /// (boss included) reuses. It travels 7 m/s, lives at most 2 s or 8 m, damages the first thing it meets on the
    /// gameplay plane and pierces nothing.
    /// <para>
    /// Collision is a swept sphere cast, never a trigger volume: at 7 m/s a frame at 30 fps moves the bolt 23 cm,
    /// so an overlap test would tunnel through a player who walked into it. The cast also skips the shooter, which
    /// is the same rule <see cref="ArcHitbox"/> follows for a melee swing (D-011): an attack never hits the body
    /// that threw it.
    /// </para>
    /// <para>
    /// The bolt carries no art yet, so <see cref="Spawn"/> builds a placeholder cyan capsule. That body is
    /// presentation only - the damage does not depend on its renderer, which keeps the class usable on a headless
    /// test player and safe to delete the day a real spear/water prefab exists.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public class EnemyProjectile : MonoBehaviour
    {
        /// <summary>GDD 3.4: the bolt travels 7 metres per second.</summary>
        public const float GddSpeed = 7f;

        /// <summary>GDD 3.4: a bolt that has flown 8 m is spent, hit or miss.</summary>
        public const float GddMaxDistance = 8f;

        /// <summary>Hard ceiling so a bolt that somehow never hits anything cannot live forever.</summary>
        public const float MaxLifetimeSeconds = 2f;

        /// <summary>Radius of the swept sphere that decides a hit.</summary>
        public const float BodyRadius = 0.12f;

        /// <summary>Placeholder body: the capsule is this long and this thick (metres).</summary>
        public const float BodyLength = 0.5f;
        public const float BodyThickness = 0.16f;

        private const float MaxSliceMetres = 1f;

        [Tooltip("Metres per second. GDD 3.4: 7.")]
        [SerializeField, Min(0.1f)] private float speed = GddSpeed;

        [Tooltip("Range in metres. GDD 3.4: 8.")]
        [SerializeField, Min(0.1f)] private float maxDistance = GddMaxDistance;

        [Tooltip("Safety lifetime in seconds; the range limit normally fires first.")]
        [SerializeField, Min(0.05f)] private float lifetimeSeconds = MaxLifetimeSeconds;

        [Tooltip("Damage dealt to the first IDamageable the bolt reaches.")]
        [SerializeField, Min(0f)] private float damage = 6f;

        [Tooltip("What the bolt can hit. The shooter itself is always skipped.")]
        [SerializeField] private LayerMask hitMask = ~0;

        [Tooltip("Colour of the placeholder body.")]
        [SerializeField] private Color bodyColor = new Color(0.18431373f, 0.827451f, 0.7529412f, 1f);

        private Transform _shooter;
        private Vector2 _origin;
        private Vector2 _direction = Vector2.right;
        private float _travelled;
        private float _lifetime;
        private bool _spent;
        private bool _visualBuilt;
        private Material _material;

        /// <summary>Unit direction of travel.</summary>
        public Vector2 Direction => _direction;

        /// <summary>Metres flown so far.</summary>
        public float Travelled => _travelled;

        public float Speed => speed;
        public float MaxDistance => maxDistance;
        public float Damage => damage;

        /// <summary>True once the bolt has hit, been blocked or run out of range.</summary>
        public bool IsSpent => _spent;

        /// <summary>The body that fired it; never a valid target for its own bolt.</summary>
        public Transform Shooter => _shooter;

        /// <summary>Position on the gameplay plane.</summary>
        public Vector2 Position
        {
            get
            {
                Vector3 position = transform.position;
                return new Vector2(position.x, position.y);
            }
        }

        /// <summary>
        /// Fires a bolt from <paramref name="origin"/> along <paramref name="direction"/>.
        /// <paramref name="alreadyTravelled"/> exists so a capture can place a bolt mid-flight without waiting.
        /// </summary>
        public static EnemyProjectile Spawn(Vector2 origin, Vector2 direction, Transform shooter, float damage,
            float maxDistance = GddMaxDistance, float speed = GddSpeed, Color? colour = null, float alreadyTravelled = 0f,
            LayerMask? mask = null)
        {
            if (direction.sqrMagnitude <= 1e-8f)
                direction = Vector2.right;

            direction = direction.normalized;

            var host = new GameObject("EnemyProjectile");
            EnemyProjectile bolt = host.AddComponent<EnemyProjectile>();
            bolt.speed = Mathf.Max(0.1f, speed);
            bolt.maxDistance = Mathf.Max(0.1f, maxDistance);
            bolt.damage = Mathf.Max(0f, damage);
            bolt._shooter = shooter;
            bolt._origin = origin;
            bolt._direction = direction;
            bolt._travelled = Mathf.Max(0f, alreadyTravelled);
            if (colour.HasValue)
                bolt.bodyColor = colour.Value;
            if (mask.HasValue)
                bolt.hitMask = mask.Value;

            bolt.PlaceOnPlane(origin + direction * bolt._travelled);
            bolt.BuildBody();
            return bolt;
        }

        private void Awake()
        {
            BuildBody();
        }

        private void Update()
        {
            // EditMode capture: nothing steps, the bolt stays exactly where Spawn put it.
            if (!Application.isPlaying)
                return;

            Advance(Time.deltaTime);
        }

        /// <summary>
        /// Steps the bolt for <paramref name="dt"/> seconds and returns true while it is still flying. Public and
        /// driven by <see cref="Update"/> so a test can advance a bolt by hand, frame-free.
        /// </summary>
        public bool Advance(float dt)
        {
            if (_spent)
                return false;

            if (dt <= 0f)
                return true;

            _lifetime += dt;

            float remaining = speed * dt;
            while (remaining > 1e-5f)
            {
                float slice = Mathf.Min(remaining, MaxSliceMetres);
                if (!Sweep(slice))
                    return false;

                remaining -= slice;
            }

            if (_travelled >= maxDistance)
            {
                Expire("range");
                return false;
            }

            if (_lifetime >= lifetimeSeconds)
            {
                Expire("lifetime");
                return false;
            }

            return true;
        }

        /// <summary>One swept step: move up to <paramref name="distance"/> metres or resolve the first hit.</summary>
        private bool Sweep(float distance)
        {
            Vector2 from = Position;
            RaycastHit[] hits = Physics.SphereCastAll(from, BodyRadius, _direction, distance, hitMask,
                QueryTriggerInteraction.Ignore);

            float nearest = float.PositiveInfinity;
            RaycastHit nearestHit = default;
            bool found = false;

            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null)
                    continue;

                if (IsShooter(collider))
                    continue;

                if (hits[i].distance < nearest)
                {
                    nearest = hits[i].distance;
                    nearestHit = hits[i];
                    found = true;
                }
            }

            if (!found)
            {
                _travelled += distance;
                PlaceOnPlane(from + _direction * distance);
                return true;
            }

            float reached = Mathf.Max(0f, nearest);
            _travelled += reached;
            PlaceOnPlane(from + _direction * reached);
            Resolve(nearestHit);
            return false;
        }

        private void Resolve(RaycastHit hit)
        {
            Collider collider = hit.collider;
            string name = collider != null ? collider.name : "?";

            PlayerHealth player = collider != null ? collider.GetComponentInParent<PlayerHealth>() : null;
            if (player != null)
            {
                // GDD 3.4 gives the bolt damage but no knockback, so the push vector stays zero.
                var info = new DamageInfo(damage, _origin, Vector2.zero);
                player.ApplyDamage(in info);

                Debug.LogFormat("[EnemyProjectile] HIT target={0} dmg={1:0.##} hpAfter={2:0.##} travelled={3:0.###}m",
                    player.name, damage, player.Health, _travelled);

                Expire("hit");
                return;
            }

            Debug.LogFormat("[EnemyProjectile] BLOCKED by={0} travelled={1:0.###}m", name, _travelled);
            Expire("blocked");
        }

        /// <summary>The body that fired the bolt is never a target for it (D-011).</summary>
        private bool IsShooter(Collider collider)
        {
            if (_shooter == null)
                return false;

            Transform owner = collider.transform;
            return owner == _shooter || owner.IsChildOf(_shooter);
        }

        private void Expire(string reason)
        {
            if (_spent)
                return;

            _spent = true;

            if (reason == "range" || reason == "lifetime")
            {
                Debug.LogFormat("[EnemyProjectile] MISS reason={0} travelled={1:0.###}m lifetime={2:0.###}s",
                    reason, _travelled, _lifetime);
            }

            DestroyNow(gameObject);

            if (_material != null)
            {
                DestroyNow(_material);
                _material = null;
            }
        }

        private void PlaceOnPlane(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
        }

        private void BuildBody()
        {
            if (_visualBuilt)
                return;

            _visualBuilt = true;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            if (shader != null)
            {
                _material = new Material(shader);
                if (_material.HasProperty("_BaseColor"))
                    _material.SetColor("_BaseColor", bodyColor);
                if (_material.HasProperty("_Color"))
                    _material.SetColor("_Color", bodyColor);
            }

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "BoltBody";
            body.transform.SetParent(transform, false);
            body.transform.localScale = new Vector3(BodyThickness, BodyLength * 0.5f, BodyThickness);

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            body.transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f);

            Collider bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null)
                DestroyNow(bodyCollider);

            Renderer renderer = body.GetComponent<Renderer>();
            if (renderer != null && _material != null)
                renderer.sharedMaterial = _material;
        }

        /// <summary>Destroy that also works in an EditMode capture, where Destroy is refused.</summary>
        private static void DestroyNow(Object target)
        {
            if (target == null)
                return;

            if (Application.isPlaying)
                Destroy(target);
            else
                DestroyImmediate(target);
        }
    }
}

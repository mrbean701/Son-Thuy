using System.Collections.Generic;
using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// The teal spirit spear thrown by <see cref="PlayerSkill"/> (GDD 2.6, docs/GDD-v0.1.md:176-194).
    /// <para>
    /// It flies in a straight line at 14 m/s for 6.0 m (0.4286 s), hits up to three distinct targets, and each target
    /// after the first takes 25% less: 35 -> 26.25 -> 19.6875. Hit detection reuses <see cref="ArcHitbox"/> (D-011: the
    /// attacker transform is always passed, so the spear can never damage the player who threw it), and every hit is
    /// deduplicated by <see cref="IDamageable"/>, so one spear hits one dummy exactly once.
    /// </para>
    /// <para>
    /// Movement is driven by <see cref="Step"/> in fixed sub-steps of 0.2 m <b>with a distance budget</b>, not by
    /// wall-clock time: the spear always reaches exactly 6.0 m no matter what the frame time was, and a test can walk
    /// it deterministically without waiting for frames. <see cref="Step"/> is what <c>Update</c> calls with
    /// <c>Time.deltaTime</c>.
    /// </para>
    /// <para>
    /// PLACEHOLDER ART: there is no spear prefab or mesh yet, so the projectile builds itself out of Unity's built-in
    /// capsule - 2.4 m long, 0.12 m radius, URP/Unlit #2FD3C0 (the dragon spirit teal of the concept art). This is a
    /// stand-in for the real Giáo Đồng model and is labelled as such in the capture.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public class SpearProjectile : MonoBehaviour
    {
        /// <summary>Length of the placeholder capsule (metres).</summary>
        public const float VisualLength = 2.4f;

        /// <summary>Radius of the placeholder capsule (metres).</summary>
        public const float VisualRadius = 0.12f;

        /// <summary>Dragon-spirit teal, GDD 2.6: the spear carries "linh khí rồng teal".</summary>
        public static readonly Color SpiritTeal = new Color(0x2F / 255f, 0xD3 / 255f, 0xC0 / 255f, 1f);

        /// <summary>Step granularity: hits are tested every 0.2 m so a 14 m/s spear cannot skip a 0.35 m body.</summary>
        public const float SubStepMeters = 0.2f;

        /// <summary>How far past the current sub-step the hit query reaches, so a body touching the head registers.</summary>
        public const float HitPadMeters = 0.2f;

        /// <summary>Cone used for the sweep along the path: a spear hits what is in front of it, not what it has passed.</summary>
        public const float HitArcDegrees = 120f;

        private Vector2 _direction = Vector2.down;
        private float _range = PlayerSkill.RangeMeters;
        private float _speed = PlayerSkill.ProjectileSpeed;
        private int _maxTargets = PlayerSkill.MaxTargets;
        private float _travelled;
        private Transform _attacker;
        private PlayerSkill _owner;
        private LayerMask _mask = ~0;
        private bool _active;
        private Material _material;

        private readonly List<IDamageable> _hitTargets = new List<IDamageable>(8);
        private readonly List<IDamageable> _buffer = new List<IDamageable>(8);

        /// <summary>True until the spear has covered its full range.</summary>
        public bool IsActive
        {
            get { return _active; }
        }

        /// <summary>Metres covered so far, capped at <see cref="Range"/>.</summary>
        public float Travelled
        {
            get { return _travelled; }
        }

        /// <summary>How many distinct targets the spear has hit (never more than <see cref="PlayerSkill.MaxTargets"/>).</summary>
        public int HitCount
        {
            get { return _hitTargets.Count; }
        }

        /// <summary>Normalised travel direction.</summary>
        public Vector2 Direction
        {
            get { return _direction; }
        }

        /// <summary>Total flight distance of this spear.</summary>
        public float Range
        {
            get { return _range; }
        }

        /// <summary>Flight speed of this spear in m/s.</summary>
        public float Speed
        {
            get { return _speed; }
        }

        /// <summary>
        /// Builds and launches a spear. <paramref name="attacker"/> is the thrower's transform and is always excluded
        /// from hits; <paramref name="owner"/> only receives nothing today - it is kept for the return timer.
        /// </summary>
        public static SpearProjectile Spawn(Vector3 origin, Vector2 direction, Transform attacker, LayerMask mask,
            float range = PlayerSkill.RangeMeters, float speed = PlayerSkill.ProjectileSpeed,
            int maxTargets = PlayerSkill.MaxTargets, PlayerSkill owner = null)
        {
            GameObject holder = new GameObject("SpearProjectile");
            holder.transform.position = new Vector3(origin.x, origin.y, 0f);

            SpearProjectile spear = holder.AddComponent<SpearProjectile>();
            spear._direction = direction.sqrMagnitude > 1e-6f ? direction.normalized : Vector2.down;
            spear._range = Mathf.Max(0f, range);
            spear._speed = Mathf.Max(0f, speed);
            spear._maxTargets = Mathf.Max(0, maxTargets);
            spear._attacker = attacker;
            spear._owner = owner;
            spear._mask = mask;
            spear._active = spear._range > 0f && spear._speed > 0f && spear._maxTargets > 0;

            spear.AlignToDirection();
            spear.BuildPlaceholderVisual();
            return spear;
        }

        /// <summary>
        /// Advances the spear by <paramref name="deltaSeconds"/> of flight, in distance-budgeted sub-steps. Safe to call
        /// from a test with any delta; the spear stops exactly at <see cref="Range"/>.
        /// </summary>
        public void Step(float deltaSeconds)
        {
            if (!_active)
                return;

            float budget = _speed * Mathf.Max(0f, deltaSeconds);

            while (budget > 1e-6f && _active)
            {
                float remaining = _range - _travelled;
                if (remaining <= 1e-5f)
                {
                    Finish();
                    return;
                }

                float step = Mathf.Min(Mathf.Min(SubStepMeters, budget), remaining);
                Vector3 position = transform.position;
                Vector2 from = new Vector2(position.x, position.y);

                QueryHits(from, step);

                transform.position = new Vector3(from.x + _direction.x * step, from.y + _direction.y * step, 0f);
                _travelled += step;
                budget -= step;

                if (_travelled >= _range - 1e-4f)
                {
                    Finish();
                    return;
                }
            }
        }

        private void Update()
        {
            Step(Time.deltaTime);
        }

        private void QueryHits(Vector2 from, float step)
        {
            int count = ArcHitbox.QueryNonAlloc(from, _direction, step + HitPadMeters, HitArcDegrees, _mask, _buffer, _attacker);
            if (count <= 0)
                return;

            // Physics returns colliders in no useful order; sort along the path so the damage order is the order the
            // spear actually meets the bodies (35 first, then 26.25, then 19.6875).
            _buffer.Sort((left, right) => DistanceAlong(left, from).CompareTo(DistanceAlong(right, from)));

            for (int i = 0; i < _buffer.Count; i++)
            {
                IDamageable target = _buffer[i];
                if (target == null || _hitTargets.Contains(target))
                    continue;
                if (_hitTargets.Count >= _maxTargets)
                    return;

                int index = _hitTargets.Count + 1;
                _hitTargets.Add(target);
                ApplyHit(target, index);
            }
        }

        private void ApplyHit(IDamageable target, int index)
        {
            float damage = PlayerSkill.DamageFor(index);
            Vector2 origin = new Vector2(transform.position.x, transform.position.y);

            // The spear pierces instead of shoving: GDD 2.6 gives a stagger, not a knockback, so the impulse stays zero.
            DamageInfo info = new DamageInfo(damage, origin, Vector2.zero);
            target.ApplyDamage(in info);

            Debug.LogFormat("[SpearProjectile] HIT index={0} target={1} dmg={2:0.####} hpAfter={3:0.####} travelled={4:0.###} stagger={5:0.##}s",
                index, NameOf(target), damage, HealthOf(target), _travelled, PlayerSkill.StaggerSeconds);
        }

        private void Finish()
        {
            if (!_active)
                return;

            _active = false;
            Debug.LogFormat("[SpearProjectile] END travelled={0:0.###}m hits={1} range={2:0.##}m speed={3:0.##}m/s",
                _travelled, _hitTargets.Count, _range, _speed);
        }

        private float DistanceAlong(IDamageable target, Vector2 from)
        {
            Component component = target as Component;
            if (component == null)
                return 0f;

            Vector3 position = component.transform.position;
            return Vector2.Dot(new Vector2(position.x, position.y) - from, _direction);
        }

        private static string NameOf(IDamageable target)
        {
            Component component = target as Component;
            return component != null ? component.gameObject.name : target.GetType().Name;
        }

        private static float HealthOf(IDamageable target)
        {
            TrainingDummy dummy = target as TrainingDummy;
            return dummy != null ? dummy.Health : float.NaN;
        }

        private void AlignToDirection()
        {
            // The capsule's long axis is local Y, so point local up along the flight path.
            transform.rotation = Quaternion.FromToRotation(Vector3.up, new Vector3(_direction.x, _direction.y, 0f));
        }

        private void BuildPlaceholderVisual()
        {
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "SpearVisualPlaceholder";
            visual.transform.SetParent(transform, false);
            // The root is the spear tip, so the body trails one half-length behind it.
            visual.transform.localPosition = new Vector3(0f, -VisualLength * 0.5f, 0f);
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = new Vector3(VisualRadius * 2f, VisualLength * 0.5f, VisualRadius * 2f);

            Collider collider = visual.GetComponent<Collider>();
            if (collider != null)
            {
                if (Application.isPlaying)
                    Destroy(collider);
                else
                    DestroyImmediate(collider);
            }

            Renderer renderer = visual.GetComponent<Renderer>();
            if (renderer == null)
                return;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                return;

            _material = new Material(shader);
            _material.name = "ST_SpearProjectilePlaceholder (runtime)";
            _material.SetColor("_BaseColor", SpiritTeal);
            _material.SetColor("_Color", SpiritTeal);
            renderer.sharedMaterial = _material;
        }

        private void OnDestroy()
        {
            if (_material != null)
            {
                if (Application.isPlaying)
                    Destroy(_material);
                else
                    DestroyImmediate(_material);
                _material = null;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// Cone sweep in front of the attacker (GDD 2.4: "mỗi đòn là một hitbox quét cung trước mặt").
    /// <para>
    /// The geometry lives in <see cref="IsInArc"/> and is pure maths, so the arc and reach rules are
    /// unit-testable without a scene. <see cref="Query"/> only adds the physics broad phase on top and
    /// deduplicates by <see cref="IDamageable"/>, so a target with several colliders is still hit once
    /// per swing (GDD 2.4: HashSet chống trúng hai lần).
    /// </para>
    /// <para>
    /// Every actor's pivot is its feet on the XY gameplay plane (D-010), so the aim point is
    /// <c>collider.transform.position</c> - not the collider's bounds centre, which for a 2 m dummy
    /// sits a metre above the ground and would shrink the usable reach.
    /// </para>
    /// </summary>
    public static class ArcHitbox
    {
        /// <summary>Broad-phase buffer size. 64 colliders is far more than one swing can cover.</summary>
        public const int MaxColliders = 64;

        /// <summary>Slack for floating point comparisons, so a target sitting exactly on the edge counts.</summary>
        private const float Tolerance = 1e-3f;

        /// <summary>Target standing closer than this is treated as "on top of the attacker" and always hit.</summary>
        private const float ZeroDistance = 1e-4f;

        private static readonly Collider[] BroadPhase = new Collider[MaxColliders];

        /// <summary>
        /// Returns every distinct damageable whose aim point lies inside a cone of
        /// <paramref name="arcDegrees"/> centred on <paramref name="direction"/>, within
        /// <paramref name="reach"/> metres of <paramref name="origin"/>. Colliders belonging to
        /// <paramref name="attacker"/> are skipped, so a swing can never damage its own source.
        /// </summary>
        public static List<IDamageable> Query(Vector2 origin, Vector2 direction, float reach, float arcDegrees, LayerMask mask, Transform attacker = null)
        {
            List<IDamageable> results = new List<IDamageable>(4);
            QueryNonAlloc(origin, direction, reach, arcDegrees, mask, results, attacker);
            return results;
        }

        /// <summary>
        /// Allocation-free form of <see cref="Query"/>. <paramref name="results"/> is cleared first; the
        /// returned value is how many entries were added.
        /// </summary>
        public static int QueryNonAlloc(Vector2 origin, Vector2 direction, float reach, float arcDegrees, LayerMask mask, List<IDamageable> results, Transform attacker = null)
        {
            if (results == null)
                return 0;

            results.Clear();
            if (reach <= 0f)
                return 0;

            Vector3 centre = new Vector3(origin.x, origin.y, 0f);
            int count = Physics.OverlapSphereNonAlloc(centre, reach, BroadPhase, mask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                Collider collider = BroadPhase[i];
                if (collider == null)
                    continue;

                // The attacker is never its own target. Since t32 the player carries PlayerHealth, so it is
                // itself IDamageable and its own controller sits at distance 0 - inside every cone it swings.
                if (attacker != null && (collider.transform == attacker || collider.transform.IsChildOf(attacker)))
                    continue;

                IDamageable target = collider.GetComponentInParent<IDamageable>();
                if (target == null)
                    continue;

                Vector3 pivot = collider.transform.position;
                if (!IsInArc(origin, direction, new Vector2(pivot.x, pivot.y), reach, arcDegrees))
                    continue;

                if (results.Contains(target))
                    continue;

                results.Add(target);
            }

            return results.Count;
        }

        /// <summary>
        /// Pure cone test: is <paramref name="point"/> within <paramref name="reach"/> of
        /// <paramref name="origin"/> and inside the half-angle <c>arcDegrees / 2</c> around
        /// <paramref name="direction"/>? No scene, no physics - this is what the EditMode tests drive.
        /// </summary>
        public static bool IsInArc(Vector2 origin, Vector2 direction, Vector2 point, float reach, float arcDegrees)
        {
            if (reach <= 0f || arcDegrees <= 0f)
                return false;

            Vector2 toTarget = point - origin;
            float distance = toTarget.magnitude;
            if (distance > reach)
                return false;

            // A target standing on the attacker has no meaningful angle; count it as hit rather than
            // letting Atan2 noise from a near-zero vector decide the outcome.
            if (distance <= ZeroDistance)
                return true;

            Vector2 forward = direction.sqrMagnitude > 1e-8f ? direction.normalized : Vector2.down;
            float angle = Vector2.Angle(forward, toTarget);
            return angle <= arcDegrees * 0.5f + Tolerance;
        }
    }
}

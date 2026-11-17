using UnityEngine;

namespace SonThuy.Actors
{
    /// <summary>
    /// Thủy Binh - the first Sơn Thủy enemy (GDD 3.1/3.2/3.3): a water soldier with 40 hit points that walks in at
    /// 2.2 m/s, notices the player inside 8 m, settles at 1.4 m, winds up for 0.50 s, lands a 8 damage cone
    /// (1.6 m, 60 deg, 2 m knockback), recovers for 0.35 s and then waits 1.2-2.4 s before the next swing.
    /// <para>
    /// Nothing here is invented: the numbers are the four GDD rows this archetype owns. Everything else - the
    /// shape of the loop, the stationary telegraph, the poise interrupt - lives in <see cref="EnemyBrain"/> and
    /// <see cref="EnemyHealth"/> so the rest of the roster can reuse it.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyHealth))]
    public class ThuyBinhBrain : EnemyBrain
    {
        /// <summary>Stamps the Thủy Binh numbers on the shared state machine and on its health component.</summary>
        protected override void ConfigureArchetype()
        {
            actorLabel = "ThuyBinh";

            // GDD 3.1 stats row.
            moveSpeed = 2.2f;
            aggroRange = 8f;
            keepDistance = 1.4f;

            // GDD 3.3 attack row: telegraph 0.50 / active 0.12 / recover 0.35, reach 1.6, arc 60, damage 8,
            // knockback 2 m, cooldown 1.2-2.4 s.
            telegraphSeconds = 0.5f;
            activeSeconds = 0.12f;
            recoverSeconds = 0.35f;
            attackReach = 1.6f;
            attackArcDegrees = 60f;
            attackDamage = 8f;
            knockbackMetres = 2f;
            cooldownMin = 1.2f;
            cooldownMax = 2.4f;

            var health = GetComponent<EnemyHealth>();
            if (health != null)
                health.Configure(actorLabel, EnemyHealth.ThuyBinhMaxHealth, EnemyHealth.ThuyBinhMaxPoise, EnemyHealth.ThuyBinhStaggerSeconds);
        }
    }
}

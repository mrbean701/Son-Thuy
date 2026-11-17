using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// One hit, as delivered by a hitbox query (GDD 2.4). Passed by readonly reference so a
    /// damage handler never copies the struct by accident.
    /// </summary>
    public struct DamageInfo
    {
        /// <summary>Raw damage in hit points.</summary>
        public float Amount;

        /// <summary>World XY position the hit came from (the attacker's feet).</summary>
        public Vector2 Origin;

        /// <summary>
        /// Push as an impulse VELOCITY in metres per second, pointing away from the attacker (D-014). The GDD states
        /// a swing's push in metres, so whoever builds the hit converts it with <see cref="KnockbackSpeed.FromMetres"/>;
        /// receivers hand the vector straight to their motor, which bleeds it off (D-009: never AddForce).
        /// </summary>
        public Vector2 Knockback;

        public DamageInfo(float amount, Vector2 origin, Vector2 knockback)
        {
            Amount = amount;
            Origin = origin;
            Knockback = knockback;
        }
    }

    /// <summary>Anything a swing can hurt. Enemies and training dummies both implement it.</summary>
    public interface IDamageable
    {
        void ApplyDamage(in DamageInfo info);
    }
}

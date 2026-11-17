using UnityEngine;

namespace SonThuy.Combat
{
    /// <summary>
    /// D-014, in one place: a GDD swing is described in METRES of push, while <see cref="DamageInfo"/> carries an
    /// impulse VELOCITY in metres per second (D-009 forbids AddForce, so a push has to ride on the receiver's
    /// motor velocity and is bled off linearly). The motor bleeds at <c>damping</c> (m/s^2), so a speed v carries
    /// a body <c>v^2 / (2a)</c> metres; inverting that:
    /// <code>metres = v^2 / (2a)  =&gt;  v = sqrt(2 * a * metres)</code>
    /// Both producers of a DamageInfo go through this helper - the player's spear strip and the melee archetypes -
    /// so the two directions can never drift apart again (t40 shipped the bare metre count as a velocity and every
    /// receiver moved 0.002 m instead of 0.4 m).
    /// </summary>
    public static class KnockbackSpeed
    {
        /// <summary>Bleed rate assumed when a receiver cannot report its own (m/s^2). Mirrors PlayerMotor8Way.</summary>
        public const float FallbackDamping = 40f;

        /// <summary>Floor for the bleed rate, so a zero can never turn the conversion into a division by zero.</summary>
        public const float MinimumDamping = 0.01f;

        /// <summary>
        /// Impulse speed (m/s) that carries a body <paramref name="metres"/> of travel through a motor bleeding at
        /// <paramref name="damping"/> m/s^2. A non-positive damping falls back to <see cref="FallbackDamping"/>;
        /// a negative distance is treated as no push at all.
        /// </summary>
        public static float FromMetres(float metres, float damping)
        {
            float rate = damping > 0f ? damping : FallbackDamping;
            return Mathf.Sqrt(2f * Mathf.Max(MinimumDamping, rate) * Mathf.Max(0f, metres));
        }

        /// <summary>
        /// Same conversion, but the bleed rate is read from the motor that will actually carry the impulse, so no
        /// caller keeps a copy of a number the motor owns. The fallback only matters when there is no motor at all
        /// (a destructible prop, a code-built dummy).
        /// </summary>
        public static float FromMetres(float metres, PlayerMotor8Way motor, float fallbackDamping = FallbackDamping)
        {
            float damping = motor != null ? motor.ImpulseDamping : fallbackDamping;
            return FromMetres(metres, damping);
        }

        /// <summary>Metres a body travels when it is handed <paramref name="speed"/> m/s at <paramref name="damping"/>.</summary>
        public static float TravelMetres(float speed, float damping)
        {
            float rate = damping > 0f ? damping : FallbackDamping;
            return speed * speed / (2f * Mathf.Max(MinimumDamping, rate));
        }
    }
}

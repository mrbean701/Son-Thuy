using System.Globalization;
using NUnit.Framework;
using SonThuy.Actors;
using SonThuy.Combat;
using UnityEngine;

namespace SonThuy.Tests
{
    /// <summary>
    /// D-014: the GDD states a swing's push in metres, a DamageInfo carries metres per second, and exactly one
    /// conversion sits between them. These cases pin that conversion so a second copy cannot grow back.
    /// </summary>
    public class KnockbackSpeedTests
    {
        [Test]
        public void FromMetres_TwoMetresAtForty_IsTheSquareRootOfOneSixty()
        {
            float speed = KnockbackSpeed.FromMetres(2f, 40f);
            float travel = KnockbackSpeed.TravelMetres(speed, 40f);

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[KnockbackSpeed] FROM_METRES metres=2 damping=40 speed={0:0.0000} travel={1:0.0000}",
                speed, travel));

            Assert.AreEqual(12.6491f, speed, 1e-3f, "v = sqrt(2 * 40 * 2) = 12.6491 m/s");
            Assert.AreEqual(2f, travel, 1e-4f, "and that speed bleeds off over the 2 m the table asked for");
        }

        [Test]
        public void FromMetres_ZeroMetres_IsNoPushAtAll()
        {
            Assert.AreEqual(0f, KnockbackSpeed.FromMetres(0f, 40f), 1e-6f, "a zero-metre push is a zero velocity");
            Assert.AreEqual(0f, KnockbackSpeed.FromMetres(-1f, 40f), 1e-6f, "a negative distance is clamped, never sqrt of a negative");
        }

        [Test]
        public void FromMetres_NonPositiveDamping_UsesTheFortyFallback()
        {
            float fallback = KnockbackSpeed.FromMetres(2f, KnockbackSpeed.FallbackDamping);
            Assert.AreEqual(40f, KnockbackSpeed.FallbackDamping, 1e-4f, "the fallback mirrors the motor's bleed rate");
            Assert.AreEqual(fallback, KnockbackSpeed.FromMetres(2f, 0f), 1e-6f, "damping 0 must not divide by zero");
            Assert.AreEqual(fallback, KnockbackSpeed.FromMetres(2f, -3f), 1e-6f, "a negative damping is nonsense, so it falls back too");
        }

        [Test]
        public void FromMetres_ReadsTheMotorDamping_WhenAMotorIsGiven()
        {
            var go = new GameObject("KnockbackSpeedProbe");
            try
            {
                var motor = go.AddComponent<PlayerMotor8Way>();
                Assert.AreEqual(motor.ImpulseDamping, 40f, 1e-4f, "the motor ships with the 40 m/s^2 bleed rate");
                Assert.AreEqual(KnockbackSpeed.FromMetres(2f, motor.ImpulseDamping),
                    KnockbackSpeed.FromMetres(2f, motor), 1e-5f,
                    "the motor overload converts with the motor's own number");

                Assert.AreEqual(KnockbackSpeed.FromMetres(2f, 12f),
                    KnockbackSpeed.FromMetres(2f, null, 12f), 1e-5f,
                    "with no motor the caller's fallback is used");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void EnemyBrainConversion_IsTheSameHelper()
        {
            float shared = KnockbackSpeed.FromMetres(2f, 40f);
            float brain = EnemyBrain.ImpulseSpeedFor(2f, 40f);

            Assert.AreEqual(shared, brain, 1e-6f, "the melee archetypes must not keep a second formula");
            Assert.AreEqual(shared, EnemyBrain.ImpulseSpeedFor(2f, null, 40f), 1e-6f,
                "the motor-less overload delegates too");
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[KnockbackSpeed] BRAIN_DELEGATES shared={0:0.0000} brain={1:0.0000}", shared, brain));
        }

        [Test]
        public void PlayerAttackSteps_StateThePushInMetres_AndConvertToSpeed()
        {
            // GDD 2.4: 0.4 / 0.6 / 3.0 metres. The field is named for the unit so it cannot be read as a velocity.
            Assert.AreEqual(0.4f, PlayerAttack.Step(0).KnockbackMetres, 1e-4f);
            Assert.AreEqual(0.6f, PlayerAttack.Step(1).KnockbackMetres, 1e-4f);
            Assert.AreEqual(3.0f, PlayerAttack.Step(2).KnockbackMetres, 1e-4f);

            float speed = KnockbackSpeed.FromMetres(PlayerAttack.Step(0).KnockbackMetres, 40f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[KnockbackSpeed] SWING1 metres={0:0.00} speed={1:0.0000} travel={2:0.0000}",
                PlayerAttack.Step(0).KnockbackMetres, speed, KnockbackSpeed.TravelMetres(speed, 40f)));

            Assert.AreEqual(0.4f, KnockbackSpeed.TravelMetres(speed, 40f), 1e-4f,
                "hit 1 hands the receiver a speed that actually moves it 0.4 m (t40 moved it 0.002 m)");
        }
    }
}

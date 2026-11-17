using System.Reflection;
using NUnit.Framework;
using SonThuy.Actors;
using SonThuy.Combat;
using UnityEngine;

namespace SonThuy.Tests
{
    /// <summary>
    /// Pure-maths checks for the Thủy Binh numbers (GDD 3.1/3.2/3.3) and for the two static helpers the state
    /// machine leans on. No scene and no clock: everything here is arithmetic over the GDD table.
    /// </summary>
    public class ThuyBinhMathTests
    {
        private GameObject _go;
        private EnemyHealth _health;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("ThuyBinhMathTestActor");
            _health = _go.AddComponent<EnemyHealth>();
            _health.Configure(EnemyHealthLabel, EnemyHealth.ThuyBinhMaxHealth, EnemyHealth.ThuyBinhMaxPoise, EnemyHealth.ThuyBinhStaggerSeconds);
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
                Object.DestroyImmediate(_go);
        }

        private const string EnemyHealthLabel = "ThuyBinh";

        private static void Hurt(EnemyHealth health, float amount)
        {
            var info = new DamageInfo(amount, Vector2.zero, Vector2.zero);
            health.ApplyDamage(in info);
        }

        [Test]
        public void Reach_IsOnePointSixMetres_AndStopsAtTheBoundary()
        {
            Vector2 origin = Vector2.zero;
            Vector2 forward = Vector2.right;

            Assert.IsTrue(ArcHitbox.IsInArc(origin, forward, new Vector2(1.59f, 0f), 1.6f, 60f), "1.59 m must be in reach 1.6");
            Assert.IsFalse(ArcHitbox.IsInArc(origin, forward, new Vector2(1.61f, 0f), 1.6f, 60f), "1.61 m must be out of reach 1.6");
        }

        [Test]
        public void Arc_IsSixtyDegrees_SoTwentyNineInAndThirtyOneOut()
        {
            Vector2 origin = Vector2.zero;
            Vector2 forward = Vector2.right;

            Vector2 inside = Direction(29f) * 1.2f;
            Vector2 outside = Direction(31f) * 1.2f;

            Assert.IsTrue(ArcHitbox.IsInArc(origin, forward, inside, 1.6f, 60f), "29 deg must sit inside a 60 deg cone");
            Assert.IsFalse(ArcHitbox.IsInArc(origin, forward, outside, 1.6f, 60f), "31 deg must sit outside a 60 deg cone");
        }

        [Test]
        public void AttackCycle_IsTelegraphPlusActivePlusRecover()
        {
            Assert.AreEqual(0.97f, EnemyBrain.AttackCycle(0.5f, 0.12f, 0.35f), 1e-4f, "GDD 3.3 timeline is 0.50 + 0.12 + 0.35");
            Assert.AreEqual(0.5f, EnemyBrain.AttackCycle(0.5f, 0f, 0f), 1e-4f);
        }

        [Test]
        public void ThuyBinhConstants_MatchTheGdd()
        {
            Assert.AreEqual(40f, EnemyHealth.ThuyBinhMaxHealth, 1e-4f, "GDD 3.1: 40 hit points");
            Assert.AreEqual(1, EnemyHealth.ThuyBinhMaxPoise, "GDD 3.2: one hit fills the poise pool");
            Assert.AreEqual(0.3f, EnemyHealth.ThuyBinhStaggerSeconds, 1e-4f, "GDD 3.2: 0.3 s stagger");
        }

        [Test]
        public void Knockback_ConvertsMetresToImpulseSpeed()
        {
            // The motor bleeds an impulse linearly at 40 m/s^2, so v = sqrt(2 * a * metres).
            float speed = EnemyBrain.ImpulseSpeedFor(2f, 40f);
            Assert.AreEqual(12.649f, speed, 0.01f, "2 m of knockback is 12.649 m/s of impulse");

            float travel = speed * speed / (2f * 40f);
            Assert.AreEqual(2f, travel, 0.01f, "and that impulse travels 2 m back through the bleed");
        }

        [Test]
        public void Knockback_ReadsTheMotorsDamping_InsteadOfACopyOfForty()
        {
            var go = new GameObject("MotorDampingProbe");
            try
            {
                var motor = go.AddComponent<PlayerMotor8Way>();
                Assert.Greater(motor.ImpulseDamping, 0f, "the motor must expose its bleed rate");

                // Retune the motor: the brain has to follow that number instead of keeping its own copy of 40.
                typeof(PlayerMotor8Way)
                    .GetField("impulseDamping", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(motor, 25f);

                Assert.AreEqual(25f, motor.ImpulseDamping, 1e-4f, "the getter reads the live field");

                float fromMotor = EnemyBrain.ImpulseSpeedFor(2f, motor, 999f);
                Assert.AreEqual(EnemyBrain.ImpulseSpeedFor(2f, 25f), fromMotor, 1e-3f,
                    "the brain converts with the motor's damping, never with the fallback");

                float noMotor = EnemyBrain.ImpulseSpeedFor(2f, null, 40f);
                Assert.AreEqual(EnemyBrain.ImpulseSpeedFor(2f, 40f), noMotor, 1e-4f,
                    "the fallback only applies when there is no motor to ask");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void KnockbackCap_IsTwoMetres_SoTheThirdSwingCannotSlingTheBody()
        {
            Assert.AreEqual(2f, EnemyBrain.MaxKnockbackMetres, 1e-4f, "D-013: the 3.0 m swing is clipped to 2.0 m");
            float raw = EnemyBrain.ImpulseSpeedFor(3f, 40f);
            float capped = EnemyBrain.ImpulseSpeedFor(EnemyBrain.MaxKnockbackMetres, 40f);
            Assert.Greater(raw - capped, 1e-3f,
                "the raw 3.0 m impulse is genuinely heavier than the cap, so clipping is observable");
        }

        [Test]
        public void Health_FortyHitPoints_DieAfterFourTwelveDamageHits()
        {
            Assert.AreEqual(40f, _health.Health, 1e-4f);
            Assert.IsFalse(_health.IsDead);

            for (int i = 0; i < 3; i++)
                Hurt(_health, 12f);

            Assert.AreEqual(4f, _health.Health, 1e-4f, "40 - 3 * 12 = 4");
            Assert.IsFalse(_health.IsDead, "the actor is still alive at 4 hp");

            Hurt(_health, 12f);

            Assert.AreEqual(0f, _health.Health, 1e-4f);
            Assert.IsTrue(_health.IsDead, "40 hit points fall to four 12 damage hits");
            Assert.AreEqual(4, _health.HitCount);
        }

        [Test]
        public void Health_DiesOnTheComboRoute_TwelveTwelveTwenty()
        {
            Hurt(_health, 12f);
            Hurt(_health, 12f);
            Assert.IsFalse(_health.IsDead, "12 + 12 = 24 leaves 16 hp");

            Hurt(_health, 20f);

            Assert.AreEqual(0f, _health.Health, 1e-4f);
            Assert.IsTrue(_health.IsDead, "12 + 12 + 20 = 44 falls 40 hit points");
        }

        [Test]
        public void Health_ClampsAtZero_AndDeathIsSticky()
        {
            Hurt(_health, 100f);

            Assert.AreEqual(0f, _health.Health, 1e-4f);
            Assert.IsTrue(_health.IsDead);

            Hurt(_health, 12f);

            Assert.AreEqual(0f, _health.Health, 1e-4f, "a corpse cannot go below zero");
            Assert.AreEqual(1, _health.HitCount, "and it ignores further hits");
        }

        [Test]
        public void Stagger_LastsThreeHundredMilliseconds()
        {
            // EnemyHealth is [DisallowMultipleComponent], so the clocked variant needs its own object.
            var clockedGo = new GameObject("ThuyBinhClockedActor");

            try
            {
                var clocked = clockedGo.AddComponent<ClockedEnemyHealth>();
                clocked.Configure(EnemyHealthLabel, EnemyHealth.ThuyBinhMaxHealth, EnemyHealth.ThuyBinhMaxPoise, EnemyHealth.ThuyBinhStaggerSeconds);
                clocked.Clock = 0f;

                Hurt(clocked, 12f);
                Assert.IsTrue(clocked.IsStaggered, "one hit fills the poise pool");

                clocked.Clock = 0.299f;
                Assert.IsTrue(clocked.IsStaggered, "still staggered at 299 ms");

                clocked.Clock = 0.301f;
                Assert.IsFalse(clocked.IsStaggered, "the stagger is over at 301 ms");
            }
            finally
            {
                Object.DestroyImmediate(clockedGo);
            }
        }

        [Test]
        public void Poise_ResetsAfterAStagger()
        {
            var clockedGo = new GameObject("ThuyBinhClockedPoiseActor");

            try
            {
                var clocked = clockedGo.AddComponent<ClockedEnemyHealth>();
                clocked.Configure(EnemyHealthLabel, EnemyHealth.ThuyBinhMaxHealth, EnemyHealth.ThuyBinhMaxPoise, EnemyHealth.ThuyBinhStaggerSeconds);
                clocked.Clock = 0f;

                Hurt(clocked, 12f);
                Assert.AreEqual(0, clocked.Poise, "the pool empties when the stagger fires");

                clocked.Clock = 1f;
                Hurt(clocked, 12f);
                Assert.IsTrue(clocked.IsStaggered, "the next hit fills it again");
            }
            finally
            {
                Object.DestroyImmediate(clockedGo);
            }
        }

        private static Vector2 Direction(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        /// <summary>Enemy health with a hand-driven clock, so the stagger window can be asserted without waiting.</summary>
        private sealed class ClockedEnemyHealth : EnemyHealth
        {
            public float Clock;

            protected override float Now => Clock;
        }
    }
}

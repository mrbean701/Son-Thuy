using System;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using SonThuy.Combat;

namespace SonThuy.Tests
{
    /// <summary>
    /// Pure-maths coverage for the GDD 2.4 combo: the cone test behind ArcHitbox and the frame data
    /// behind PlayerAttack. No scene is loaded here on purpose - if the arc rules can only be checked
    /// with a live arena, they are not testable enough to survive a refactor.
    ///
    /// Angle convention: every direction here is a world XY vector (north = +Y, east = +X), the same
    /// plane the actors live on (D-008/D-010).
    /// </summary>
    public class CombatMathTests
    {
        private const float ArcToleranceDegrees = 1e-3f;

        // --- arc boundary (hit 1: 120 degree cone) -------------------------------------------------

        [TestCase(59f, 120f, true, TestName = "IsInArc_59DegreesInside120_IsHit")]
        [TestCase(61f, 120f, false, TestName = "IsInArc_61DegreesOutside120_IsMiss")]
        [TestCase(0f, 120f, true, TestName = "IsInArc_StraightAhead_IsHit")]
        [TestCase(-59f, 120f, true, TestName = "IsInArc_59DegreesOtherSide_IsHit")]
        [TestCase(-61f, 120f, false, TestName = "IsInArc_61DegreesOtherSide_IsMiss")]
        [TestCase(70f, 140f, true, TestName = "IsInArc_70DegreesInside140_IsHit")]
        [TestCase(71f, 140f, false, TestName = "IsInArc_71DegreesOutside140_IsMiss")]
        [TestCase(45f, 90f, true, TestName = "IsInArc_45DegreesOn90Boundary_IsHit")]
        [TestCase(46f, 90f, false, TestName = "IsInArc_46DegreesOutside90_IsMiss")]
        [TestCase(180f, 120f, false, TestName = "IsInArc_BehindTheAttacker_IsMiss")]
        public void IsInArc_AngleGate(float angleDegrees, float arcDegrees, bool expected)
        {
            Vector2 origin = Vector2.zero;
            Vector2 forward = Vector2.up;
            Vector2 target = Rotate(forward, angleDegrees) * 1f; // 1 m away: well inside every reach

            bool actual = ArcHitbox.IsInArc(origin, forward, target, 1.8f, arcDegrees);

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatMath] ARC angle={0:0.##} arc={1:0.##} expected={2} actual={3} point=({4:0.###},{5:0.###})",
                angleDegrees, arcDegrees, expected, actual, target.x, target.y));

            Assert.AreEqual(expected, actual, "angle " + angleDegrees + " deg against a " + arcDegrees + " deg arc");
        }

        // --- reach boundary (hit 1: 1.8 m reach) --------------------------------------------------

        [TestCase(1.79f, 1.8f, true, TestName = "IsInArc_179cm_InsideReach_IsHit")]
        [TestCase(1.81f, 1.8f, false, TestName = "IsInArc_181cm_OutsideReach_IsMiss")]
        [TestCase(1.8f, 1.8f, true, TestName = "IsInArc_ExactlyOnReach_IsHit")]
        [TestCase(2.39f, 2.4f, true, TestName = "IsInArc_239cm_InsideComboFinisherReach_IsHit")]
        [TestCase(2.41f, 2.4f, false, TestName = "IsInArc_241cm_OutsideComboFinisherReach_IsMiss")]
        public void IsInArc_ReachGate(float distance, float reach, bool expected)
        {
            Vector2 origin = Vector2.zero;
            Vector2 forward = Vector2.up;
            Vector2 target = forward * distance;

            bool actual = ArcHitbox.IsInArc(origin, forward, target, reach, 120f);

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatMath] REACH distance={0:0.###} reach={1:0.###} expected={2} actual={3}",
                distance, reach, expected, actual));

            Assert.AreEqual(expected, actual, "distance " + distance + " m against reach " + reach + " m");
            Assert.Less(Mathf.Abs(distance - reach), 0.05f, "the boundary cases must sit next to the reach, not far from it");
        }

        // --- frame data (GDD 2.4 table) -----------------------------------------------------------
        // Per-hit totals are windup+active+recovery: 80+60+160 = 300 ms for hits 1-2 and
        // 140+100+300 = 540 ms for hit 3, i.e. the 1140 ms a full chain takes (GDD 2.4).

        [TestCase(0, 12f, 300f)]
        [TestCase(1, 12f, 300f)]
        [TestCase(2, 20f, 540f)]
        public void Step_FrameDataMatchesGdd(int index, float expectedDamage, float expectedTotalMilliseconds)
        {
            PlayerAttack.AttackStep step = PlayerAttack.Step(index);
            float totalMilliseconds = step.TotalSeconds * 1000f;

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatMath] STEP index={0} dmg={1:0.##} windup={2:0.##}ms active={3:0.##}ms recovery={4:0.##}ms total={5:0.##}ms reach={6:0.##} arc={7:0.##} kb={8:0.##}",
                index, step.Damage, step.WindupSeconds * 1000f, step.ActiveSeconds * 1000f,
                step.RecoverySeconds * 1000f, totalMilliseconds, step.Reach, step.ArcDegrees, step.KnockbackMetres));

            Assert.AreEqual(expectedDamage, step.Damage, "damage of hit " + (index + 1));
            Assert.AreEqual(expectedTotalMilliseconds, totalMilliseconds, 0.01f, "windup+active+recovery of hit " + (index + 1));
        }

        [Test]
        public void Combo_MatchesGddTable()
        {
            Assert.AreEqual(3, PlayerAttack.ComboLength, "GDD 2.4: the spear combo is three hits");
            Assert.AreEqual(44f, PlayerAttack.Step(0).Damage + PlayerAttack.Step(1).Damage + PlayerAttack.Step(2).Damage,
                0.001f, "GDD 2.4: a full chain deals 44 damage");
            Assert.AreEqual(1140f, (PlayerAttack.Step(0).TotalSeconds + PlayerAttack.Step(1).TotalSeconds + PlayerAttack.Step(2).TotalSeconds) * 1000f,
                0.01f, "GDD 2.4: a full chain lasts 1140 ms");

            Assert.AreEqual(1.8f, PlayerAttack.Step(0).Reach, 1e-4f);
            Assert.AreEqual(2.0f, PlayerAttack.Step(1).Reach, 1e-4f);
            Assert.AreEqual(2.4f, PlayerAttack.Step(2).Reach, 1e-4f);
            Assert.AreEqual(120f, PlayerAttack.Step(0).ArcDegrees, 1e-4f);
            Assert.AreEqual(140f, PlayerAttack.Step(1).ArcDegrees, 1e-4f);
            Assert.AreEqual(90f, PlayerAttack.Step(2).ArcDegrees, 1e-4f);
            Assert.AreEqual(0.4f, PlayerAttack.Step(0).KnockbackMetres, 1e-4f);
            Assert.AreEqual(0.6f, PlayerAttack.Step(1).KnockbackMetres, 1e-4f);
            Assert.AreEqual(3.0f, PlayerAttack.Step(2).KnockbackMetres, 1e-4f);

            Debug.Log("[CombatMath] COMBO hits=3 totalDamage=44 totalMs=1140");
        }

        [Test]
        public void Constants_MatchGdd()
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatMath] CONST speedMultiplier={0} inputBuffer={1}s chainReset={2}s",
                PlayerAttack.AttackSpeedMultiplier, PlayerAttack.InputBufferSeconds, PlayerAttack.ChainResetSeconds));

            Assert.AreEqual(0.4f, PlayerAttack.AttackSpeedMultiplier, 1e-4f, "GDD 2.2: movement while attacking is x0.40");
            Assert.AreEqual(0.15f, PlayerAttack.InputBufferSeconds, 1e-4f, "GDD 2.3: 0.15 s input buffer");
            Assert.AreEqual(0.45f, PlayerAttack.ChainResetSeconds, 1e-4f, "GDD 2.4: combo resets after 0.45 s idle");
        }

        // --- training dummy state (t31) -----------------------------------------------------------

        [Test]
        public void TrainingDummy_HealthReadsFullPool_BeforeAwake()
        {
            GameObject probe = new GameObject("Dummy_HealthProbe");
            try
            {
                TrainingDummy dummy = probe.AddComponent<TrainingDummy>();

                // Awake does not run outside play mode, and that is exactly the state the screenshot tool
                // reads the post in. Before t31 the auto-property returned the untouched backing field (0),
                // so every capture logged hp=0.0 before the first hit.
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[CombatMath] DUMMY_HEALTH beforeAwake={0:0.##} maxHealth={1:0.##} hits={2}",
                    dummy.Health, dummy.MaxHealth, dummy.HitCount));

                Assert.AreEqual(100f, dummy.Health, 1e-4f, "Health must read the full pool before Awake ran");
                Assert.AreEqual(100f, dummy.MaxHealth, 1e-4f, "MaxHealth is the pool size");

                DamageInfo info = new DamageInfo(12f, Vector2.zero, Vector2.down * 0.4f);
                dummy.ApplyDamage(in info);

                Assert.AreEqual(88f, dummy.Health, 1e-4f, "the lazy init must not swallow the first hit");
                Assert.AreEqual(1, dummy.HitCount, "one hit counts once");
                Assert.AreEqual(100f, dummy.MaxHealth, 1e-4f, "MaxHealth never follows the damage down");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(probe);
            }
        }

        // --- degenerate inputs --------------------------------------------------------------------

        [Test]
        public void IsInArc_DegenerateInputs_DoNotThrow()
        {
            Assert.IsFalse(ArcHitbox.IsInArc(Vector2.zero, Vector2.up, new Vector2(0f, 1f), 0f, 120f), "zero reach hits nothing");
            Assert.IsFalse(ArcHitbox.IsInArc(Vector2.zero, Vector2.up, new Vector2(0f, 1f), 1.8f, 0f), "zero arc hits nothing");
            Assert.IsTrue(ArcHitbox.IsInArc(Vector2.zero, Vector2.zero, new Vector2(0f, 0f), 1.8f, 120f), "a target on the pivot counts");

            // A non-normalised direction must behave exactly like the normalised one.
            bool diagonalRaw = ArcHitbox.IsInArc(Vector2.zero, new Vector2(3f, 3f), new Vector2(2f, 2f), 5f, 90f);
            bool diagonalUnit = ArcHitbox.IsInArc(Vector2.zero, new Vector2(1f, 1f), new Vector2(2f, 2f), 5f, 90f);
            Assert.AreEqual(diagonalUnit, diagonalRaw, "direction length must not change the cone");
            Assert.IsTrue(diagonalUnit);

            Debug.Log("[CombatMath] DEGENERATE zeroReach=false zeroArc=false onPivot=true rawDirectionMatchesUnit=" + (diagonalRaw == diagonalUnit));
        }

        private static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
    }
}

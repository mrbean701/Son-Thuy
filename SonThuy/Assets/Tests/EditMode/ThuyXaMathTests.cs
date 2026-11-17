using System.Text.RegularExpressions;
using NUnit.Framework;
using SonThuy.Actors;
using SonThuy.Combat;
using UnityEngine;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// The arithmetic behind Thủy Xạ, kept out of the scene: when the aim line locks, how far it reaches, how the
    /// two-shot volley counts, and the GDD 3.1/3.4 numbers the archetype stamps. The bolt's range cap is exercised
    /// on a real <see cref="EnemyProjectile"/> spawned into empty space, so it needs no scene and no frame loop.
    /// </summary>
    public class ThuyXaMathTests
    {
        // ---- Aim line -----------------------------------------------------------------------------------

        [Test]
        public void AimLine_TracksUntilHalfASecond_ThenLocks()
        {
            // GDD 3.4: 0.70 s wind-up, locked 0.20 s before the shot => the lock lands at 0.50 s.
            Assert.AreEqual(0.5f, ThuyXaRangedBrain.AimLockSeconds, 1e-5f, "0.70 - 0.20 = 0.50 s");

            Assert.IsFalse(ThuyXaRangedBrain.IsAimLockedAt(0f), "the line still tracks on the first frame");
            Assert.IsFalse(ThuyXaRangedBrain.IsAimLockedAt(0.25f), "and halfway through the tracked window");
            Assert.IsFalse(ThuyXaRangedBrain.IsAimLockedAt(0.49f), "0.49 s is still before the lock");
            Assert.IsTrue(ThuyXaRangedBrain.IsAimLockedAt(0.50f), "0.50 s is the lock itself");
            Assert.IsTrue(ThuyXaRangedBrain.IsAimLockedAt(0.60f), "and it stays locked");
            Assert.IsTrue(ThuyXaRangedBrain.IsAimLockedAt(0.70f), "right up to the shot");
        }

        [TestCase(0f, -1f, 0f, TestName = "AimLine_Length_ZeroRequestIsZero")]
        [TestCase(4f, -1f, 4f, TestName = "AimLine_Length_ShortRequestIsKept")]
        [TestCase(8f, -1f, 8f, TestName = "AimLine_Length_FullEightMetres")]
        [TestCase(20f, -1f, 8f, TestName = "AimLine_Length_ClampedToGddLength")]
        [TestCase(8f, 3f, 3f, TestName = "AimLine_Length_ClippedByWall")]
        [TestCase(8f, 12f, 8f, TestName = "AimLine_Length_FarWallDoesNotShorten")]
        public void AimLine_Length_IsClampedToTheRuleAndTheWall(float requested, float blocker, float expected)
        {
            float length = ThuyXaRangedBrain.ClampAimLength(requested, blocker);

            Assert.AreEqual(expected, length, 1e-4f,
                "the drawn line is min(requested, 8 m, first blocker) - it never reaches further than GDD 3.4 allows");
            Assert.LessOrEqual(length, ThuyXaRangedBrain.GddAimLineLength, "and never past the 8 m rule");
        }

        // ---- Volley counting ----------------------------------------------------------------------------

        [Test]
        public void Volley_TwoShots_ThenTheLongRest()
        {
            Assert.AreEqual(2, ThuyXaRangedBrain.GddShotsPerVolley, "GDD 3.4: two shots in a row");
            Assert.IsFalse(ThuyXaRangedBrain.IsVolleyRest(0), "nothing fired yet: no rest");
            Assert.IsFalse(ThuyXaRangedBrain.IsVolleyRest(1), "after the first bolt the second is still consecutive");
            Assert.IsTrue(ThuyXaRangedBrain.IsVolleyRest(2), "after the second bolt the volley is spent");
            Assert.IsTrue(ThuyXaRangedBrain.IsVolleyRest(3), "and the counter only ever asks for the rest again");
        }

        // ---- GDD numbers --------------------------------------------------------------------------------

        [Test]
        public void Archetype_MatchesTheGddTables()
        {
            Assert.AreEqual(26f, ThuyXaRangedBrain.GddMaxHealth, 1e-4f, "GDD 3.1: 26 hp");
            Assert.AreEqual(6f, ThuyXaRangedBrain.GddDamage, 1e-4f, "GDD 3.4: 6 damage per bolt");
            Assert.AreEqual(1.8f, ThuyXaRangedBrain.GddMoveSpeed, 1e-4f, "GDD 3.1: 1.8 m/s");
            Assert.AreEqual(8f, ThuyXaRangedBrain.GddAggroRange, 1e-4f, "GDD 3.1: aggro 8 m");
            Assert.AreEqual(0.7f, ThuyXaRangedBrain.GddTelegraphSeconds, 1e-4f, "GDD 3.4: 0.70 s telegraph");
            Assert.AreEqual(0.5f, ThuyXaRangedBrain.GddRecoverSeconds, 1e-4f, "GDD 3.4: 0.5 s recover");
            Assert.AreEqual(2.4f, ThuyXaRangedBrain.GddVolleyRestSeconds, 1e-4f, "GDD 3.4: 2.4 s rest");
            Assert.AreEqual(1, ThuyXaRangedBrain.GddMaxPoise, "GDD 3.1: poise 1");
            Assert.AreEqual(5f, ThuyXaRangedBrain.GddKeepNear, 1e-4f, "GDD 3.4: band starts at 5 m");
            Assert.AreEqual(7f, ThuyXaRangedBrain.GddKeepFar, 1e-4f, "GDD 3.4: band ends at 7 m");
            Assert.AreEqual(4f, ThuyXaRangedBrain.GddRetreatBelow, 1e-4f, "GDD 3.4: retreats below 4 m");
            Assert.AreEqual(2.4f, ThuyXaRangedBrain.GddRetreatSpeed, 1e-4f, "GDD 3.4: retreat at 2.4 m/s");
            Assert.AreEqual(8f, ThuyXaRangedBrain.GddAimLineLength, 1e-4f, "GDD 3.4: 8 m aim line");
            Assert.AreEqual(0.15f, ThuyXaRangedBrain.GddAimLineWidth, 1e-4f, "GDD 3.4: 0.15 m thick");
        }

        [Test]
        public void Bolt_MatchesTheGdd_AndSpendsItselfAtEightMetres()
        {
            Assert.AreEqual(7f, EnemyProjectile.GddSpeed, 1e-4f, "GDD 3.4: 7 m/s");
            Assert.AreEqual(8f, EnemyProjectile.GddMaxDistance, 1e-4f, "GDD 3.4: 8 m of travel");
            Assert.AreEqual(EnemyProjectile.GddMaxDistance / EnemyProjectile.GddSpeed, 8f / 7f, 1e-4f,
                "an unobstructed bolt lives 8/7 = 1.143 s, well inside the 2 s safety lifetime");

            // Spawned far outside the arena so no collider can end it early.
            LogAssert.Expect(LogType.Log, new Regex("MISS reason=range travelled=8"));

            EnemyProjectile bolt = EnemyProjectile.Spawn(new Vector2(1000f, 1000f), Vector2.right, null, 6f);
            Assert.IsNotNull(bolt, "the bolt object exists");

            bool alive = true;
            int guard = 0;
            while (alive && guard++ < 600)
                alive = bolt.Advance(1f / 60f);

            Assert.IsFalse(alive, "the bolt must stop itself at the range cap instead of flying forever");
            Assert.IsTrue(guard < 600, "and it must do that well before the lifetime guard trips");
            Assert.IsTrue(bolt == null, "a spent bolt destroys its own object");
        }

        /// <summary>
        /// The volley clock is what the PlayMode case measures against, so the expected gap between the first and
        /// the second bolt (recovery + next wind-up) and the gap before the third (rest added) are pinned here.
        /// </summary>
        [Test]
        public void VolleyClock_SecondBoltFollowsRecovery_ThirdWaitsTheRest()
        {
            float gapBetweenBolts = ThuyXaRangedBrain.GddRecoverSeconds + ThuyXaRangedBrain.GddTelegraphSeconds;
            float gapAfterVolley = gapBetweenBolts + ThuyXaRangedBrain.GddVolleyRestSeconds;

            Assert.AreEqual(1.2f, gapBetweenBolts, 1e-4f, "0.5 s recover + 0.7 s telegraph = 1.2 s between bolts");
            Assert.AreEqual(3.6f, gapAfterVolley, 1e-4f, "and the third bolt is a full 2.4 s rest behind that");
            Assert.Greater(gapAfterVolley, ThuyXaRangedBrain.GddVolleyRestSeconds,
                "the rest must be visible on its own, above the normal cadence");
        }
    }
}

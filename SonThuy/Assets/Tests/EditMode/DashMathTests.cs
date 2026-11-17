using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SonThuy.Combat;
using UnityEngine;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// EditMode coverage for the dash contract (GDD 2.5, docs/GDD-v0.1.md:158-174): 3.5 m in 0.18 s, two
    /// charges that come back one at a time every 1.20 s, and an invulnerability window that only covers
    /// 20..140 ms after the press. The charge and window maths are pure statics, so no scene is needed.
    ///
    /// Time is stepped through <see cref="PlayerHealth.Now"/> (virtual) rather than the play loop, so the
    /// boundary hits can sit exactly on 10 ms, 100 ms and 150 ms.
    /// </summary>
    public class DashMathTests
    {
        private const float Tolerance = 1e-4f;

        private sealed class ClockedHealth : PlayerHealth
        {
            public float Clock;

            protected override float Now => Clock;
        }

        private readonly List<GameObject> _spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _spawned)
            {
                if (go != null)
                    Object.DestroyImmediate(go);
            }

            _spawned.Clear();
        }

        private ClockedHealth NewPlayer(float clock)
        {
            var go = new GameObject("DashMathTestPlayer");
            go.AddComponent<PlayerMotor8Way>();
            var health = go.AddComponent<ClockedHealth>();
            health.Clock = clock;
            _spawned.Add(go);
            return health;
        }

        [Test]
        public void Constants_MatchTheGdd()
        {
            Assert.AreEqual(3.5f, PlayerDash.DashDistance, Tolerance, "GDD 2.5 :163 distance");
            Assert.AreEqual(0.18f, PlayerDash.DashDuration, Tolerance, "GDD 2.5 :164 duration");
            Assert.AreEqual(2, PlayerDash.MaxCharges, "GDD 2.5 :165 charges");
            Assert.AreEqual(1.2f, PlayerDash.ChargeRechargeSeconds, Tolerance, "GDD 2.5 :166 recharge");
            Assert.AreEqual(0.02f, PlayerDash.InvulnerableDelay, Tolerance, "GDD 2.5 :166 i-frame starts at 20 ms");
            Assert.AreEqual(0.12f, PlayerDash.InvulnerableSeconds, Tolerance, "GDD 2.5 :166 120 ms of invulnerability");
            Assert.AreEqual(0.14f, PlayerDash.InvulnerableDelay + PlayerDash.InvulnerableSeconds, Tolerance,
                "the i-frame ends at 140 ms");
        }

        [Test]
        public void DistanceFor_MatchesTheDashContract()
        {
            Assert.AreEqual(19.444f, PlayerDash.DashSpeed, 0.01f, "3.5 m / 0.18 s is the GDD's 19.4 m/s");
            Assert.AreEqual(3.5f, PlayerDash.DistanceFor(PlayerDash.DashDuration), 1e-3f,
                "the full window covers the full 3.5 m");
            Assert.AreEqual(1.75f, PlayerDash.DistanceFor(PlayerDash.DashDuration * 0.5f), 1e-3f,
                "half the window covers half the distance");
            Assert.AreEqual(0f, PlayerDash.DistanceFor(0f), Tolerance);
        }

        [Test]
        public void ChargesAfter_RefillsOneEveryOnePointTwoSeconds()
        {
            Assert.AreEqual(0, PlayerDash.ChargesAfter(0, 0f, 1.2f, 2), "an empty pool stays empty at 0 s");
            Assert.AreEqual(0, PlayerDash.ChargesAfter(0, 1.19f, 1.2f, 2), "1.19 s is not enough for a charge");
            Assert.AreEqual(1, PlayerDash.ChargesAfter(0, 1.2f, 1.2f, 2), "1.20 s returns exactly one charge");
            Assert.AreEqual(1, PlayerDash.ChargesAfter(0, 2.39f, 1.2f, 2), "still one charge just before 2.40 s");
            Assert.AreEqual(2, PlayerDash.ChargesAfter(0, 2.4f, 1.2f, 2), "2.40 s returns both charges");
            Assert.AreEqual(2, PlayerDash.ChargesAfter(1, 1.2f, 1.2f, 2), "a single missing charge returns at 1.20 s");
            Assert.AreEqual(2, PlayerDash.ChargesAfter(2, 0f, 1.2f, 2), "a full pool is already full");
        }

        [Test]
        public void IsInvulnerableAt_WindowRunsFrom20To140Ms()
        {
            Assert.IsFalse(PlayerDash.IsInvulnerableAt(0f), "the i-frame has not started at the press");
            Assert.IsFalse(PlayerDash.IsInvulnerableAt(0.01f), "GDD: a hit at 10 ms still lands");
            Assert.IsFalse(PlayerDash.IsInvulnerableAt(0.019f));
            Assert.IsTrue(PlayerDash.IsInvulnerableAt(0.02f), "the window opens at 20 ms");
            Assert.IsTrue(PlayerDash.IsInvulnerableAt(0.1f), "GDD: a hit at 100 ms is blocked");
            Assert.IsTrue(PlayerDash.IsInvulnerableAt(0.139f));
            Assert.IsFalse(PlayerDash.IsInvulnerableAt(0.14f), "140 ms is the end of the window");
            Assert.IsFalse(PlayerDash.IsInvulnerableAt(0.15f), "GDD: a hit at 150 ms lands again");
        }

        [Test]
        public void StartInvulnerability_OpensAnExplicitDelayedWindow()
        {
            ClockedHealth health = NewPlayer(0f);

            health.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");

            Assert.AreEqual(0.02f, health.InvulnerableFrom, Tolerance, "GDD 2.5 :166 the window starts at 20 ms");
            Assert.AreEqual(0.14f, health.InvulnerableUntil, Tolerance, "...and ends at 140 ms");
            Assert.IsFalse(health.IsInvulnerable, "at 0 ms the window has not opened yet");

            health.Clock = 0.019f;
            Assert.IsFalse(health.IsInvulnerable);

            health.Clock = 0.02f;
            Assert.IsTrue(health.IsInvulnerable);

            health.Clock = 0.139f;
            Assert.IsTrue(health.IsInvulnerable);

            health.Clock = 0.14f;
            Assert.IsFalse(health.IsInvulnerable);

            health.Clock = 0.15f;
            Assert.IsFalse(health.IsInvulnerable);
        }

        [Test]
        public void DashIframe_LetsTheHitThroughAt10ms_BlocksItAt100ms_AndOpensAgainAt150ms()
        {
            // 10 ms after the press the window has not opened yet, so the hit lands.
            ClockedHealth early = NewPlayer(0f);
            early.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");
            early.Clock = 0.01f;
            LogAssert.Expect(LogType.Log, new Regex(@"\[PlayerHealth\] HIT dmg=12"));
            Apply(early, 12f);
            Assert.AreEqual(88, early.Health, "GDD 2.5 :166 a hit at 10 ms is not covered by the i-frame");
            Assert.AreEqual(1, early.HitCount);
            Assert.AreEqual(0, early.BlockedHitCount);

            // 100 ms after the press the i-frame covers the hit.
            ClockedHealth middle = NewPlayer(0f);
            middle.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");
            middle.Clock = 0.1f;
            LogAssert.Expect(LogType.Log, new Regex(@"\[PlayerHealth\] IFRAME_BLOCK dmg=99"));
            Apply(middle, 99f);
            Assert.AreEqual(100, middle.Health, "GDD 2.5 :166 a hit at 100 ms is blocked");
            Assert.AreEqual(0, middle.HitCount);
            Assert.AreEqual(1, middle.BlockedHitCount);

            // 150 ms after the press the window is over and the next hit lands.
            ClockedHealth late = NewPlayer(0f);
            late.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");
            late.Clock = 0.15f;
            LogAssert.Expect(LogType.Log, new Regex(@"\[PlayerHealth\] HIT dmg=12"));
            Apply(late, 12f);
            Assert.AreEqual(88, late.Health, "GDD 2.5 :166 a hit at 150 ms lands again");
            Assert.AreEqual(1, late.HitCount);
        }

        [Test]
        public void DashWindow_NeverShortensThePostHitIframe()
        {
            ClockedHealth health = NewPlayer(0f);
            Apply(health, 12f);

            Assert.AreEqual(0f, health.InvulnerableFrom, Tolerance);
            Assert.AreEqual(0.6f, health.InvulnerableUntil, Tolerance, "a hit opens the 600 ms window (GDD 2.2)");

            health.Clock = 0.3f;
            health.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");

            Assert.AreEqual(0.6f, health.InvulnerableUntil, Tolerance,
                "a dash window inside the post-hit window must not shorten it");
            Assert.AreEqual(0f, health.InvulnerableFrom, Tolerance);

            health.Clock = 0.35f;
            LogAssert.Expect(LogType.Log, new Regex(@"\[PlayerHealth\] IFRAME_BLOCK dmg=99"));
            Apply(health, 99f);
            Assert.AreEqual(88, health.Health);

            // Once the post-hit window is over, the same dash call opens a fresh window.
            health.Clock = 0.7f;
            health.StartInvulnerability(PlayerDash.InvulnerableSeconds, PlayerDash.InvulnerableDelay, "dash");
            Assert.AreEqual(0.72f, health.InvulnerableFrom, Tolerance, "the press is at 0.70 s, the window opens at 0.72 s");
            Assert.AreEqual(0.84f, health.InvulnerableUntil, Tolerance);
            Assert.IsFalse(health.IsInvulnerable, "still inside the 20 ms delay");

            health.Clock = 0.73f;
            Assert.IsTrue(health.IsInvulnerable, "the fresh dash window is open 30 ms after the press");

            health.Clock = 0.85f;
            Assert.IsFalse(health.IsInvulnerable, "and closed again after 140 ms");
        }

        private static void Apply(PlayerHealth health, float amount)
        {
            var info = new DamageInfo(amount, Vector2.zero, Vector2.zero);
            health.ApplyDamage(in info);
        }
    }
}

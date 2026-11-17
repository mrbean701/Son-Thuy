using System.Collections;
using NUnit.Framework;
using SonThuy.Combat;
using SonThuy.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// The input bridge (GDD 2.3, docs/GDD-v0.1.md:121-129). Batchmode never delivers a real key press - the
    /// Editor focus guard swallows it - so each case drives a <see cref="ScriptedBridge"/> that overrides the four
    /// protected reads. That proves the WIRING (key -> request method -> gameplay state); the real build is proven
    /// separately by the Player.log lines in the play-test report.
    /// (a) attack starts a swing, (b) dash covers 3.5 m and spends a charge, (c) skill casts and the spear appears,
    /// (d) a hurtstun refuses dash AND skill with INPUT_REJECT reason=stun, (e) Esc freezes the clock and the
    /// bridge ignores every action while paused, then the second Esc restores timeScale 1.
    /// </summary>
    public class PlayerInputBridgePlayModeTests
    {
        /// <summary>Stands in for the keyboard: queue a press, the bridge reads it on the next Update.</summary>
        private sealed class ScriptedBridge : PlayerInputBridge
        {
            public bool AttackQueued;
            public bool DashQueued;
            public bool SkillQueued;
            public bool PauseQueued;

            protected override bool AttackPressed() { return Take(ref AttackQueued); }
            protected override bool DashPressed() { return Take(ref DashQueued); }
            protected override bool SkillPressed() { return Take(ref SkillQueued); }
            protected override bool PausePressed() { return Take(ref PauseQueued); }

            private static bool Take(ref bool queued)
            {
                if (!queued)
                    return false;
                queued = false;
                return true;
            }
        }

        private GameObject _player;
        private ScriptedBridge _bridge;
        private PlayerAttack _attack;
        private PlayerDash _dash;
        private PlayerSkill _skill;
        private PlayerHealth _health;
        private PlayerMotor8Way _motor;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;

            _player = new GameObject("InputBridgeTestPlayer");
            _player.transform.position = Vector3.zero;
            _motor = _player.AddComponent<PlayerMotor8Way>();
            _attack = _player.AddComponent<PlayerAttack>();
            _health = _player.AddComponent<PlayerHealth>();
            _dash = _player.AddComponent<PlayerDash>();
            _skill = _player.AddComponent<PlayerSkill>();
            _bridge = _player.AddComponent<ScriptedBridge>();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (_player != null)
                Object.Destroy(_player);
            _player = null;
            _bridge = null;
        }

        [UnityTest]
        public IEnumerator Attack_StartsASwing()
        {
            Assert.IsTrue(_bridge.IsWired, "the bridge must find all four gameplay components");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State);

            _bridge.AttackQueued = true;
            yield return null;

            Debug.LogFormat("[InputBridgeTest] (a) ATTACK state={0} attacking={1} count={2} combo={3}",
                _attack.State, _attack.IsAttacking, _bridge.AttackCount, _attack.ComboIndex);

            Assert.AreEqual(PlayerAttack.AttackState.Windup, _attack.State, "J/mouse-left must open a swing at once");
            Assert.AreEqual(1, _bridge.AttackCount);
            Assert.IsFalse(_bridge.AttackQueued, "the press must be consumed exactly once");
        }

        [UnityTest]
        public IEnumerator Dash_CoversTheGddDistance_AndSpendsACharge()
        {
            Assert.AreEqual(PlayerDash.MaxCharges, _dash.Charges, "a fresh player starts with two charges");
            Vector3 start = _player.transform.position;

            _bridge.DashQueued = true;
            yield return null;
            for (float waited = 0f; waited < 0.5f; waited += Time.deltaTime)
                yield return null;

            Vector3 end = _player.transform.position;
            float distance = Vector2.Distance(start, end);

            Debug.LogFormat("[InputBridgeTest] (b) DASH start=({0:0.00},{1:0.00}) end=({2:0.00},{3:0.00}) dist={4:0.00}m charges={5}/{6} count={7}",
                start.x, start.y, end.x, end.y, distance, _dash.Charges, PlayerDash.MaxCharges, _bridge.DashCount);

            Assert.AreEqual(1, _bridge.DashCount);
            Assert.AreEqual(PlayerDash.MaxCharges - 1, _dash.Charges);
            Assert.AreEqual(0f, end.z, 1e-4f, "a dash never leaves the gameplay plane");
            Assert.AreEqual(PlayerDash.DashDistance, distance, 0.10f, "space/shift must move exactly 3.5 m");
        }

        [UnityTest]
        public IEnumerator Skill_CastsAndThrowsTheSpear()
        {
            _bridge.SkillQueued = true;
            yield return null;

            Debug.LogFormat("[InputBridgeTest] (c) SKILL casting={0} casts={1} cooldownUntil={2:0.###} cast={3:0.##}s",
                _skill.IsCasting, _skill.CastCount, _skill.CooldownUntil, PlayerSkill.CastSeconds);

            Assert.IsTrue(_skill.IsCasting, "K/mouse-right must start the 250 ms cast");
            Assert.AreEqual(1, _bridge.SkillCount);

            // The spear leaves the hand when the cast ends.
            for (float waited = 0f; waited < 0.6f; waited += Time.deltaTime)
                yield return null;

            Debug.LogFormat("[InputBridgeTest] (c) SKILL_RESOLVED spear={0} out={1} casting={2}",
                _skill.LastProjectile != null, _skill.IsSpearOut, _skill.IsCasting);

            Assert.IsTrue(_skill.LastProjectile != null, "the cast must produce a spear");
            Assert.IsFalse(_skill.IsCasting);
        }

        [UnityTest]
        public IEnumerator HurtStun_RefusesDashAndSkill_WithARejectLine()
        {
            var info = new DamageInfo(12f, new Vector2(0f, 1f), Vector2.zero);
            _health.ApplyDamage(in info);
            Assert.IsTrue(_health.IsHurtStunned, "12 damage must stun for 0.25 s");
            Assert.AreEqual(88f, _health.Health);

            Vector3 before = _player.transform.position;
            int rejectsBefore = _bridge.RejectCount;

            _bridge.DashQueued = true;
            _bridge.SkillQueued = true;
            yield return null;

            Debug.LogFormat("[InputBridgeTest] (d) STUN stunned={0} dashQueued={1} skillQueued={2} dashing={3} casting={4} moved={5:0.000}m charges={6} rejects={7}->{8} hp={9}",
                _health.IsHurtStunned, _bridge.DashQueued, _bridge.SkillQueued, _dash.IsDashing, _skill.IsCasting,
                Vector2.Distance(before, _player.transform.position), _dash.Charges, rejectsBefore, _bridge.RejectCount,
                _health.Health);

            Assert.IsFalse(_dash.IsDashing, "GDD 2.7 :206 - hurt -> dash never opens");
            Assert.IsFalse(_skill.IsCasting, "a stunned player cannot start a cast");
            Assert.AreEqual(PlayerDash.MaxCharges, _dash.Charges, "a refused dash must not spend a charge");
            Assert.AreEqual(0, _bridge.DashCount);
            Assert.AreEqual(0, _bridge.SkillCount);
            Assert.Greater(_bridge.RejectCount, rejectsBefore, "a refusal must be visible in the log");
            Assert.AreEqual(0f, Vector2.Distance(before, _player.transform.position), 1e-4f);
        }

        [UnityTest]
        public IEnumerator Pause_FreezesTheClock_AndSwallowsActions()
        {
            Assert.AreEqual(1f, Time.timeScale);

            _bridge.PauseQueued = true;
            yield return null;

            Debug.LogFormat("[InputBridgeTest] (e) PAUSE paused={0} timeScale={1} count={2}",
                _bridge.IsPaused, Time.timeScale, _bridge.PauseCount);

            Assert.IsTrue(_bridge.IsPaused);
            Assert.AreEqual(0f, Time.timeScale, "GDD L-5 - Esc pauses the game");
            Assert.AreEqual(1, _bridge.PauseCount);

            int attacksBefore = _bridge.AttackCount;
            _bridge.AttackQueued = true;
            yield return null;

            Assert.AreEqual(attacksBefore, _bridge.AttackCount, "no action may run while paused");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State);

            _bridge.PauseQueued = true;
            yield return null;

            Debug.LogFormat("[InputBridgeTest] (e) RESUME paused={0} timeScale={1} attacksWhilePaused={2} count={3}",
                _bridge.IsPaused, Time.timeScale, _bridge.AttackCount - attacksBefore, _bridge.PauseCount);

            Assert.IsFalse(_bridge.IsPaused);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(0, _bridge.AttackCount - attacksBefore);
            Assert.AreEqual(2, _bridge.PauseCount);
        }
    }
}

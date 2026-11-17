using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using SonThuy.Combat;
using UnityEngine;

namespace SonThuy.Tests
{
    /// <summary>
    /// EditMode coverage for PlayerHealth (GDD 2.2 :114 and :215, :529-530): the exact subtraction, the
    /// floor at zero, the 600 ms invulnerability window, the 0.25 s hurtstun, the death lock and the fact
    /// that knockback arrives as a motor impulse instead of a Rigidbody force (D-009).
    ///
    /// Time is stepped by a subclass instead of the play loop: <see cref="PlayerHealth.Now"/> is virtual, so
    /// the suite can sit exactly on 0.599 s and 0.601 s without sleeping.
    /// </summary>
    public class PlayerHealthTests
    {
        private const int MaxHealth = 100;
        private const float InvulnerableSeconds = 0.6f;
        private const float HurtStunSeconds = 0.25f;

        private static readonly MethodInfo UpdateMethod =
            typeof(PlayerHealth).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);

        private GameObject _gameObject;
        private PlayerMotor8Way _motor;
        private ClockedHealth _health;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("PlayerHealthTestPlayer");
            _motor = _gameObject.AddComponent<PlayerMotor8Way>();
            _health = _gameObject.AddComponent<ClockedHealth>();
            _health.Clock = 0f;
        }

        [TearDown]
        public void TearDown()
        {
            if (_gameObject != null)
                Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void ApplyDamage_SubtractsTheExactAmount()
        {
            var info = new DamageInfo(12f, Vector2.zero, Vector2.zero);
            _health.ApplyDamage(in info);

            Assert.AreEqual(MaxHealth, _health.MaxHealth, "GDD 2.2 :114 pool");
            Assert.AreEqual(88, _health.Health, "one 12 damage hit leaves 88");
            Assert.AreEqual(1, _health.HitCount);
            Assert.AreEqual(0, _health.BlockedHitCount);
            Assert.IsFalse(_health.IsDead);
        }

        [Test]
        public void Health_ClampsAtZeroAndDeathIsSticky()
        {
            Apply(60f);
            Assert.AreEqual(40, _health.Health);

            Tick(InvulnerableSeconds + 0.1f);
            Apply(60f);
            Assert.AreEqual(0, _health.Health, "the pool must never go negative");
            Assert.IsTrue(_health.IsDead);

            Tick(InvulnerableSeconds + 0.1f);
            Apply(99f);
            Assert.AreEqual(0, _health.Health, "a dead player takes no more damage");
            Assert.AreEqual(0f, _motor.SpeedMultiplier, "death locks movement");
            Assert.IsTrue(_motor.ActionLocked);
        }

        [Test]
        public void InvulnerabilityWindow_LastsExactly600ms()
        {
            Apply(12f);
            Assert.AreEqual(88, _health.Health);
            Assert.IsTrue(_health.IsInvulnerable, "the window opens on the hit frame");
            Assert.AreEqual(InvulnerableSeconds, _health.InvulnerableUntil, 1e-4f);

            Tick(0.3f);
            Apply(99f);
            Assert.AreEqual(88, _health.Health, "a hit inside the window is ignored");
            Assert.AreEqual(1, _health.BlockedHitCount);

            _health.Clock = InvulnerableSeconds - 0.001f;
            Apply(99f);
            Assert.AreEqual(88, _health.Health, "0.599 s is still inside the 600 ms window");
            Assert.AreEqual(2, _health.BlockedHitCount);

            _health.Clock = InvulnerableSeconds + 0.001f;
            Assert.IsFalse(_health.IsInvulnerable, "0.601 s is past the window");
            Apply(12f);
            Assert.AreEqual(76, _health.Health, "the next hit lands for full damage");
            Assert.AreEqual(2, _health.HitCount);
        }

        [Test]
        public void Knockback_GoesToTheMotorImpulse_AndNeverTouchesDepth()
        {
            _gameObject.transform.position = new Vector3(1f, 2f, 0f);
            var info = new DamageInfo(12f, Vector2.zero, new Vector2(0f, 4f));
            _health.ApplyDamage(in info);

            Assert.AreEqual(new Vector2(0f, 4f), _motor.ImpulseVelocity, "D-009: knockback is an impulse on the motor velocity");
            Assert.AreEqual(0f, _gameObject.transform.position.z, 1e-4f, "damage must not push the actor off the Z = 0 plane");
        }

        [Test]
        public void HurtStun_PinsMovementFor250ms_ThenReleasesIt()
        {
            Apply(12f);

            Assert.IsTrue(_health.IsHurtStunned);
            Assert.AreEqual(HurtStunSeconds, _health.HurtStunUntil, 1e-4f);
            Assert.AreEqual(0f, _motor.SpeedMultiplier, "GDD :215 hurtstun runs at speed 0");
            Assert.IsTrue(_motor.ActionLocked, "the hit also holds the facing");

            Tick(0.2f);
            Assert.IsTrue(_health.IsHurtStunned, "0.20 s is still inside the stun");
            Assert.AreEqual(0f, _motor.SpeedMultiplier);

            Tick(0.06f);
            Assert.IsFalse(_health.IsHurtStunned, "0.26 s is past the 0.25 s stun");
            Assert.AreEqual(1f, _motor.SpeedMultiplier, 1e-4f, "the multiplier comes back after the stun");
            Assert.IsFalse(_motor.ActionLocked, "and so does the facing lock");
        }

        [Test]
        public void Death_LocksInputFor1500ms_WithA1000msFadePhase()
        {
            Apply(100f);

            Assert.IsTrue(_health.IsDead);
            Assert.AreEqual(0, _health.Health);
            Assert.AreEqual(1.5f, _health.DeathLockUntil, 1e-4f, "GDD :217 input lock");
            Assert.AreEqual(1f, _health.DeathFadeUntil, 1e-4f, "GDD :217 fade phase");
            Assert.AreEqual(1.5f, _health.DeathLockSeconds, 1e-4f);
            Assert.AreEqual(1f, _health.DeathFadeSeconds, 1e-4f);
            Assert.AreEqual(0f, _motor.SpeedMultiplier);
            Assert.IsTrue(_motor.ActionLocked);
        }

        [Test]
        public void DeathConstants_MatchTheGdd()
        {
            Assert.AreEqual(100, PlayerHealth.DefaultMaxHealth);
            Assert.AreEqual(0.6f, PlayerHealth.DefaultInvulnerableSeconds, 1e-4f);
            Assert.AreEqual(0.25f, PlayerHealth.DefaultHurtStunSeconds, 1e-4f);
            Assert.AreEqual(1.5f, PlayerHealth.DefaultDeathLockSeconds, 1e-4f);
            Assert.AreEqual(1f, PlayerHealth.DefaultDeathFadeSeconds, 1e-4f);
        }

        [Test]
        public void Hit_CancelsTheSwingInProgress()
        {
            var attack = _gameObject.AddComponent<PlayerAttack>();

            if (!attack.isActiveAndEnabled)
                Assert.Ignore("Component is inactive in EditMode; the cancel path is covered by the PlayMode suite.");

            attack.RequestAttack();
            Assert.IsTrue(attack.IsAttacking, "RequestAttack starts a swing");

            Apply(12f);

            Assert.IsFalse(attack.IsAttacking, "a hit must cancel the swing");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, attack.State);
            Assert.AreEqual(0f, _motor.SpeedMultiplier, "the hurtstun owns the multiplier once the swing is gone");
        }

        [Test]
        public void HurtAndBlockedHits_AreLoggedWithTheHealthPrefix()
        {
            var logs = new List<string>();
            Application.LogCallback collect = (condition, stackTrace, type) =>
            {
                if (type == LogType.Log && condition.StartsWith("[PlayerHealth]"))
                    logs.Add(condition);
            };

            Application.logMessageReceived += collect;
            try
            {
                Apply(12f);
                Apply(12f);
            }
            finally
            {
                Application.logMessageReceived -= collect;
            }

            Assert.AreEqual(2, logs.Count, "a hit and a blocked hit both log");
            StringAssert.StartsWith("[PlayerHealth] HIT dmg=12 hp=88", logs[0]);
            StringAssert.StartsWith("[PlayerHealth] IFRAME_BLOCK dmg=12 hp=88", logs[1]);

            foreach (string line in logs)
                Debug.Log("[PlayerHealthTest] captured " + line);
        }

        private void Apply(float amount)
        {
            var info = new DamageInfo(amount, Vector2.zero, Vector2.zero);
            _health.ApplyDamage(in info);
        }

        private void Tick(float deltaSeconds)
        {
            _health.Clock += deltaSeconds;
            Assert.IsNotNull(UpdateMethod, "PlayerHealth.Update should exist");
            UpdateMethod.Invoke(_health, null);
        }

        /// <summary>PlayerHealth with a hand-driven clock, so the windows can be probed to the millisecond.</summary>
        private sealed class ClockedHealth : PlayerHealth
        {
            public float Clock;

            protected override float Now => Clock;
        }
    }
}

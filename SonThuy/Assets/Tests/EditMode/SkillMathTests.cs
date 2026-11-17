using System.Collections.Generic;
using NUnit.Framework;
using SonThuy.Combat;
using UnityEngine;

namespace SonThuy.Tests
{
    /// <summary>
    /// GDD 2.6 (docs/GDD-v0.1.md:176-194) in pure maths, plus the cast state of a real PlayerSkill instance.
    /// No scene, no frames: the numbers of the table are checked directly against the constants the code uses.
    /// </summary>
    public class SkillMathTests
    {
        private const float Tolerance = 1e-4f;

        private readonly List<GameObject> _spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null)
                    Object.DestroyImmediate(_spawned[i]);
            }

            _spawned.Clear();
        }

        [TestCase(1, 35f)]
        [TestCase(2, 26.25f)]
        [TestCase(3, 19.6875f)]
        public void DamageFor_TakesTwentyFivePercentLessPerTarget(int hitIndex, float expected)
        {
            Assert.AreEqual(expected, PlayerSkill.DamageFor(hitIndex), Tolerance,
                "GDD :186 - 35 damage, then 25% less for every further target");
        }

        [Test]
        public void DamageFor_NeverGrowsBeforeTheFirstTarget()
        {
            Assert.AreEqual(PlayerSkill.Damage, PlayerSkill.DamageFor(0), Tolerance);
            Assert.AreEqual(PlayerSkill.Damage, PlayerSkill.DamageFor(-2), Tolerance);
        }

        [Test]
        public void Flight_SixMetresAtFourteenMetresPerSecond_LastsFourHundredTwentyNineMilliseconds()
        {
            Assert.AreEqual(6f, PlayerSkill.RangeMeters, Tolerance, "GDD :184");
            Assert.AreEqual(14f, PlayerSkill.ProjectileSpeed, Tolerance, "GDD :185");
            Assert.AreEqual(6f / 14f, PlayerSkill.FlightSeconds, Tolerance);
            Assert.AreEqual(0.428571f, PlayerSkill.FlightSeconds, 1e-5f, "6 m / 14 m/s = 0.4286 s");
            Assert.AreEqual(6f, PlayerSkill.DistanceFor(PlayerSkill.FlightSeconds), 1e-3f);
        }

        [Test]
        public void Cooldown_IsEightSecondsFromTheStartOfTheCast()
        {
            const float castAt = 12.5f;
            float until = castAt + PlayerSkill.CooldownSeconds;

            Assert.AreEqual(20.5f, until, Tolerance, "GDD :183 - 8.0 s counted from the start of the cast");
            Assert.IsFalse(PlayerSkill.CooldownReady(20.49f, until), "a second cast 7.99 s later is refused");
            Assert.IsTrue(PlayerSkill.CooldownReady(20.5f, until), "and accepted at exactly 8.0 s");
        }

        [Test]
        public void Cast_LocksMovementToTwentyPercentForTwoHundredFiftyMilliseconds()
        {
            Assert.AreEqual(0.25f, PlayerSkill.CastSeconds, Tolerance, "GDD :188");
            Assert.AreEqual(0.2f, PlayerSkill.CastSpeedMultiplier, Tolerance, "GDD :188 - movement x0.20");
            Assert.AreEqual(3, PlayerSkill.MaxTargets, "GDD :186 - pierces 3 targets");
            Assert.AreEqual(0.5f, PlayerSkill.StaggerSeconds, Tolerance, "GDD :187");
            Assert.AreEqual(1.2f, PlayerSkill.ReturnSeconds, Tolerance, "GDD :191 - the spear is back after 1.2 s");
        }

        [Test]
        public void AttackToSkillWindow_OpensAtEightyMilliseconds()
        {
            Assert.AreEqual(0.08f, PlayerSkill.SkillCancelsAttackAtSeconds, Tolerance, "GDD :202");
            Assert.IsFalse(PlayerSkill.CanCancelAttackAt(0f), "the swing cannot be cancelled on its first frame");
            Assert.IsFalse(PlayerSkill.CanCancelAttackAt(0.079f));
            Assert.IsTrue(PlayerSkill.CanCancelAttackAt(0.08f));
            Assert.IsTrue(PlayerSkill.CanCancelAttackAt(0.5f));
        }

        [Test]
        public void TryCast_StartsTheCast_WithoutAnyIframe()
        {
            PlayerSkill skill = NewPlayer(out PlayerMotor8Way motor, out PlayerHealth health);

            Assert.IsTrue(skill.TryCast(), "the first cast must be accepted");

            Assert.IsTrue(skill.IsCasting, "the cast is running");
            Assert.AreEqual(PlayerSkill.CastSeconds, skill.CastEndsAt - skill.CastStartedAt, Tolerance,
                "the cast lasts 250 ms");
            Assert.AreEqual(PlayerSkill.CooldownSeconds, skill.CooldownUntil - skill.CastStartedAt, Tolerance,
                "the cooldown starts counting at the start of the cast");
            Assert.AreEqual(0.2f, motor.SpeedMultiplier, Tolerance, "movement is cut to x0.20 during the cast");
            Assert.IsTrue(motor.ActionLocked, "the cast locks the facing");
            Assert.IsFalse(health.IsInvulnerable, "GDD :189 - the cast grants no i-frame");
            Assert.AreEqual(0, skill.CastCount, "nothing is thrown until the cast ends");
            Assert.IsTrue(skill.LastProjectile == null, "no projectile exists yet");

            Assert.IsFalse(skill.TryCast(), "a second cast inside the same 8 s is refused");
        }

        [Test]
        public void SpearProjectile_FliesAtFourteenMetresPerSecond_AndStopsExactlyAtSixMetres()
        {
            SpearProjectile spear = NewSpear();

            spear.Step(0.1f);
            Assert.AreEqual(1.4f, spear.Travelled, Tolerance, "14 m/s for 0.1 s is 1.4 m");

            float guard = 0f;
            while (spear.IsActive && guard < 100f)
            {
                spear.Step(0.05f);
                guard += 0.05f;
            }

            Assert.IsFalse(spear.IsActive, "the spear must stop on its own");
            Assert.AreEqual(6f, spear.Travelled, 1e-3f, "the flight is exactly the 6.0 m of GDD :184");
            Assert.AreEqual(0, spear.HitCount, "a spear with nothing on its path hits nothing");
        }

        [Test]
        public void SpearProjectile_NeverOvershootsItsRange_OnOneHugeStep()
        {
            SpearProjectile spear = NewSpear();

            spear.Step(10f);

            Assert.IsFalse(spear.IsActive);
            Assert.AreEqual(6f, spear.Travelled, 1e-3f, "a distance budget cannot be overspent by a long frame");
        }

        private SpearProjectile NewSpear()
        {
            SpearProjectile spear = SpearProjectile.Spawn(Vector3.zero, Vector2.down, null, ~0);
            _spawned.Add(spear.gameObject);
            return spear;
        }

        private PlayerSkill NewPlayer(out PlayerMotor8Way motor, out PlayerHealth health)
        {
            GameObject player = new GameObject("SkillMathTestPlayer");
            _spawned.Add(player);

            motor = player.AddComponent<PlayerMotor8Way>();
            health = player.AddComponent<PlayerHealth>();
            PlayerSkill skill = player.AddComponent<PlayerSkill>();

            return skill;
        }
    }
}

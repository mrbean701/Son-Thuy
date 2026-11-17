using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SonThuy.Combat;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// GDD 2.6 in the real arena: one cast has to pierce exactly three bodies with 35 / 26.25 / 19.6875 damage,
    /// leave a fourth body past the 6 m mark untouched, pay the 8 s cooldown, and lose to a dash at 0 ms.
    /// </summary>
    public class SkillPlayModeTests
    {
        private const float CastWaitSeconds = 0.45f;
        private const float FlightWaitSeconds = 0.7f;
        private const float ProbeRadius = 0.4f;
        private const float ProbeHeight = 2f;

        private readonly List<GameObject> _probes = new List<GameObject>();

        private PlayerMotor8Way _motor;
        private PlayerAttack _attack;
        private PlayerHealth _health;
        private PlayerSkill _skill;
        private PlayerDash _dash;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Batchmode has no focused Game View, so the Input System guards would swallow every key.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            if (Keyboard.current == null)
                InputSystem.AddDevice<Keyboard>();

            yield return SceneManager.LoadSceneAsync("Arena_03", LoadSceneMode.Single);

            GameObject player = GameObject.Find("Player");
            Assert.IsNotNull(player, "Arena_03 must contain the Player");

            _motor = player.GetComponent<PlayerMotor8Way>();
            _attack = player.GetComponent<PlayerAttack>();
            _health = player.GetComponent<PlayerHealth>();
            _skill = player.GetComponent<PlayerSkill>();
            _dash = player.GetComponent<PlayerDash>();

            Assert.IsNotNull(_motor, "the Player must carry PlayerMotor8Way");
            Assert.IsNotNull(_attack, "the Player must carry PlayerAttack");
            Assert.IsNotNull(_health, "the Player must carry PlayerHealth");
            Assert.IsNotNull(_skill, "the Player must carry PlayerSkill (GDD 2.6)");
            Assert.IsNotNull(_dash, "the Player must carry PlayerDash");

            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            for (int i = 0; i < _probes.Count; i++)
            {
                if (_probes[i] != null)
                    Object.Destroy(_probes[i]);
            }

            _probes.Clear();
            yield return null;
        }

        [UnityTest]
        public IEnumerator ThreeTargetsInALine_TakeTheGddFalloff_AndTheFourthIsNeverTouched()
        {
            Vector3 feet = _motor.transform.position;
            TrainingDummy first = SpawnProbe("Probe_1m5", feet + new Vector3(0f, -1.5f, 0f));
            TrainingDummy second = SpawnProbe("Probe_3m0", feet + new Vector3(0f, -3.0f, 0f));
            TrainingDummy third = SpawnProbe("Probe_4m5", feet + new Vector3(0f, -4.5f, 0f));
            TrainingDummy fourth = SpawnProbe("Probe_6m5", feet + new Vector3(0f, -6.5f, 0f));
            yield return null;

            Debug.LogFormat("[PlayerSkillTest] (a) SETUP feet=({0:0.##},{1:0.##}) facing={2} targets=1.5/3.0/4.5/6.5m",
                feet.x, feet.y, _motor.Facing);

            Assert.IsTrue(_skill.TryCast(), "the first cast must be accepted");
            yield return new WaitForSeconds(CastWaitSeconds);

            Assert.IsTrue(_skill.LastProjectile != null, "the spear must exist once the 250 ms cast has ended");
            yield return new WaitForSeconds(FlightWaitSeconds);

            SpearProjectile spear = _skill.LastProjectile;
            Debug.LogFormat("[PlayerSkillTest] (a) HPS first={0:0.####} second={1:0.####} third={2:0.####} fourth={3:0.####} travelled={4:0.###} hits={5}",
                first.Health, second.Health, third.Health, fourth.Health, spear.Travelled, spear.HitCount);

            Assert.AreEqual(3, spear.HitCount, "the spear pierces exactly the three bodies inside 6 m");
            Assert.AreEqual(65f, first.Health, 0.01f, "35 damage (GDD :182)");
            Assert.AreEqual(73.75f, second.Health, 0.01f, "26.25 damage, 25% less (GDD :186)");
            Assert.AreEqual(80.3125f, third.Health, 0.01f, "19.6875 damage, another 25% less");
            Assert.AreEqual(100f, fourth.Health, 0.01f, "a body at 6.5 m is past the 6.0 m flight");
            Assert.AreEqual(0f, _motor.transform.position.z, 1e-3f, "the whole skill stays on the XY plane");
        }

        [UnityTest]
        public IEnumerator Cooldown_RefusesASecondCast_WhileTheNormalAttackStillWorks()
        {
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(CastWaitSeconds + FlightWaitSeconds + PlayerSkill.ReturnSeconds + 0.1f);

            bool spearBack = !_skill.IsSpearOut;
            bool secondCast = _skill.TryCast();
            Debug.LogFormat("[PlayerSkillTest] (b) COOLDOWN secondCast={0} spearBack={1} cooldownUntil={2:0.###} now={3:0.###}",
                secondCast, spearBack, _skill.CooldownUntil, Time.time);

            Assert.IsTrue(spearBack, "the spear is back in hand 1.2 s after the throw (GDD :191)");
            Assert.IsFalse(secondCast, "a second cast inside the 8 s cooldown is refused (GDD :183)");

            _attack.RequestAttack();
            yield return null;
            yield return null;
            Debug.LogFormat("[PlayerSkillTest] (b) ATTACK_WHILE_WAITING attacking={0} state={1}",
                _attack.IsAttacking, _attack.State);
            Assert.IsTrue(_attack.IsAttacking, "GDD :191 - the normal attack stays available while the spear is away");
        }

        [UnityTest]
        public IEnumerator DashCancelsTheCastAtZeroMilliseconds()
        {
            Vector3 before = _motor.transform.position;

            Assert.IsTrue(_skill.TryCast(), "the cast must start");
            Assert.IsTrue(_skill.IsCasting);

            Assert.IsTrue(_dash.RequestDash(), "the dash must be accepted");
            Assert.IsFalse(_skill.IsCasting, "GDD :205 - Skill cast -> Dash opens at 0 ms");

            yield return new WaitForSeconds(PlayerSkill.CastSeconds + 0.15f);
            yield return new WaitForSeconds(PlayerDash.DashDuration * 0.5f);

            float moved = (_motor.transform.position - before).magnitude;
            Debug.LogFormat("[PlayerSkillTest] (c) CANCEL_BY_DASH casting={0} casts={1} spear={2} moved={3:0.###}m multiplier={4:0.##}",
                _skill.IsCasting, _skill.CastCount, _skill.LastProjectile != null, moved, _motor.SpeedMultiplier);

            Assert.IsFalse(_skill.IsCasting, "the cast never comes back");
            Assert.AreEqual(0, _skill.CastCount, "a cancelled cast throws nothing");
            Assert.IsTrue(_skill.LastProjectile == null, "no spear may exist after a cancelled cast");
            Assert.Greater(moved, 2.5f, "the dash still travels its 3.5 m");
            Assert.AreEqual(1f, _motor.SpeedMultiplier, 1e-3f, "the cast's x0.20 is released by the dash");
        }

        [UnityTest]
        public IEnumerator SkillRefusesASwingYoungerThanEightyMilliseconds_ThenCancelsIt()
        {
            _attack.RequestAttack();
            Assert.AreEqual(PlayerAttack.AttackState.Windup, _attack.State, "the swing starts in windup");

            bool early = _skill.TryCast();
            Debug.LogFormat("[PlayerSkillTest] (d) WINDOW_EARLY accepted={0} swing={1:0.###}s window={2:0.###}s",
                early, _attack.SwingSeconds, PlayerSkill.SkillCancelsAttackAtSeconds);
            Assert.IsFalse(early, "GDD :202 - the Attack -> Skill window is not open at 0 ms");

            yield return new WaitForSeconds(0.12f);

            bool late = _skill.TryCast();
            Debug.LogFormat("[PlayerSkillTest] (d) WINDOW_LATE accepted={0} swing={1:0.###}s stateAfter={2}",
                late, _attack.SwingSeconds, _attack.State);
            Assert.IsTrue(late, "the window is open past 80 ms of the swing");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State, "the skill cancels the swing");
            Assert.IsTrue(_skill.IsCasting, "and the cast is now running");
        }

        private TrainingDummy SpawnProbe(string name, Vector3 feet)
        {
            GameObject probe = new GameObject(name);
            probe.transform.position = new Vector3(feet.x, feet.y, 0f);

            CapsuleCollider collider = probe.AddComponent<CapsuleCollider>();
            collider.radius = ProbeRadius;
            collider.height = ProbeHeight;
            collider.center = new Vector3(0f, ProbeHeight * 0.5f, 0f);

            TrainingDummy dummy = probe.AddComponent<TrainingDummy>();
            _probes.Add(probe);
            return dummy;
        }
    }
}

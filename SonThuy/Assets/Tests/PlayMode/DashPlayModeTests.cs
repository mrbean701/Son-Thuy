using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SonThuy.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// PlayMode coverage for the dash (GDD 2.5, docs/GDD-v0.1.md:158-174) against the real Arena_03 scene:
    /// the 3.5 m travel with no input, the two-charge pool and its 1.20 s recharge, the cancel of a swing in
    /// windup, and the refusal while the player is hurtstunned.
    /// </summary>
    public class DashPlayModeTests
    {
        private const string SceneName = "Arena_03";
        private const float DashDistance = 3.5f;
        private const float DistanceTolerance = 0.05f;
        private const float DashTimeoutSeconds = 2f;

        private PlayerMotor8Way _motor;
        private PlayerDash _dash;
        private PlayerHealth _health;
        private PlayerAttack _attack;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;

            GameObject player = GameObject.Find("Player");
            Assert.IsNotNull(player, "Arena_03 must contain the Player");

            _motor = player.GetComponent<PlayerMotor8Way>();
            _dash = player.GetComponent<PlayerDash>();
            _health = player.GetComponent<PlayerHealth>();
            _attack = player.GetComponent<PlayerAttack>();

            Assert.IsNotNull(_motor, "the Player must carry PlayerMotor8Way");
            Assert.IsNotNull(_dash, "the Player must carry PlayerDash (t34)");
            Assert.IsNotNull(_health, "the Player must carry PlayerHealth");
            Assert.IsNotNull(_attack, "the Player must carry PlayerAttack");

            // Let the scene settle one frame so Awake/OnEnable have run on every component.
            yield return null;
        }

        [UnityTest]
        public IEnumerator Dash_WithNoInput_TravelsThreePointFiveMetresAlongTheFacing()
        {
            Vector3 start = _motor.transform.position;
            Facing8 facingAtPress = _motor.Facing;

            Assert.IsTrue(_dash.RequestDash(), "a dash with 2 charges must start");
            yield return WaitForDashEnd();

            Vector3 end = _motor.transform.position;
            float distance = new Vector2(end.x - start.x, end.y - start.y).magnitude;

            Debug.LogFormat(
                "[PlayerDashTest] (a) DASH_IDLE start=({0:0.###},{1:0.###}) end=({2:0.###},{3:0.###}) dist={4:0.###} facing={5} z={6:0.###}",
                start.x, start.y, end.x, end.y, distance, facingAtPress, end.z);

            Assert.AreEqual(0f, _dash.DashDirection.x, 1e-4f, "no input means the dash follows the facing (South)");
            Assert.Less(_dash.DashDirection.y, -0.99f);
            Assert.AreEqual(DashDistance, distance, DistanceTolerance, "GDD 2.5 :163 the dash covers 3.5 m");
            Assert.AreEqual(0f, end.z, 1e-4f, "the dash never leaves the gameplay plane (D-008)");
            Assert.AreEqual(1, _dash.Charges, "one of the two charges was spent");
            Assert.IsFalse(_motor.ActionLocked, "the dash releases the facing when it ends");
            Assert.IsFalse(_dash.IsDashing);
        }

        [UnityTest]
        public IEnumerator Charges_TwoDashes_ThenNoCharge_ThenOneBackAfterOnePointTwoFiveSeconds()
        {
            var dashLogs = new List<string>();
            Application.LogCallback handler = (condition, stackTrace, type) =>
            {
                if (condition.StartsWith("[PlayerDash]"))
                    dashLogs.Add(condition);
            };

            Application.logMessageReceived += handler;
            try
            {
                Assert.IsTrue(_dash.RequestDash(), "first dash");
                yield return WaitForDashEnd();
                Assert.AreEqual(1, _dash.Charges, "the first dash spends one of the two charges");

                Assert.IsTrue(_dash.RequestDash(), "second dash");
                yield return WaitForDashEnd();
                Assert.AreEqual(0, _dash.Charges, "the second dash empties the pool");

                Assert.IsFalse(_dash.RequestDash(), "GDD 2.5 :165 a third dash is refused");
                int refuseLogs = dashLogs.FindAll(line => line.Contains("NO_CHARGE")).Count;

                Debug.LogFormat("[PlayerDashTest] (b) CHARGES afterTwo={0} thirdAccepted={1} noChargeLogs={2}",
                    _dash.Charges, false, refuseLogs);

                Assert.AreEqual(1, refuseLogs, "a refused dash logs exactly one NO_CHARGE line");

                float waitUntil = Time.time + 1.25f;
                while (Time.time < waitUntil)
                    yield return null;

                Debug.LogFormat("[PlayerDashTest] (b) RECHARGE chargesBack={0}", _dash.Charges);
                Assert.GreaterOrEqual(_dash.Charges, 1, "one charge is back 1.25 s after the pool emptied (1.20 s recharge)");
                Assert.IsTrue(_dash.RequestDash(), "the recharged charge must be usable");
                yield return WaitForDashEnd();
            }
            finally
            {
                Application.logMessageReceived -= handler;
            }
        }

        [UnityTest]
        public IEnumerator DashDuringWindup_CancelsTheSwing_AndStillTravels()
        {
            Vector3 start = _motor.transform.position;

            // Same frame on purpose: a yield would let the 80 ms windup finish before the dash is pressed.
            _attack.RequestAttack();
            Assert.AreEqual(PlayerAttack.AttackState.Windup, _attack.State, "the swing must be in windup");
            Assert.AreEqual(0.4f, _motor.SpeedMultiplier, 1e-4f, "a swing throttles movement to 0.4 (GDD 2.2)");

            Assert.IsTrue(_dash.RequestDash(), "a dash is allowed during windup");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State,
                "GDD 2.5 :167 the dash cancels the swing in windup");

            yield return WaitForDashEnd();

            Vector3 end = _motor.transform.position;
            float distance = new Vector2(end.x - start.x, end.y - start.y).magnitude;
            string stateAfter = _attack.State.ToString();

            Debug.LogFormat(
                "[PlayerDashTest] (c) CANCEL_WINDUP stateAfterDash={0} dist={1:0.###} speedMultiplier={2:0.##} z={3:0.###}",
                stateAfter, distance, _motor.SpeedMultiplier, end.z);

            Assert.GreaterOrEqual(distance, 3f, "the dash still travels its distance after cancelling the swing");
            Assert.AreEqual(1f, _motor.SpeedMultiplier, 1e-4f, "a cancelled swing must not leave the attack speed on");
            Assert.AreEqual(0f, end.z, 1e-4f);
        }

        [UnityTest]
        public IEnumerator DashDuringHurtStun_IsRefused_AndDoesNotMoveThePlayer()
        {
            var info = new DamageInfo(12f, Vector2.zero, Vector2.zero);
            _health.ApplyDamage(in info);
            Assert.IsTrue(_health.IsHurtStunned, "a 12 damage hit pins the player for 0.25 s");

            Vector3 start = _motor.transform.position;
            bool accepted = _dash.RequestDash();

            yield return null;
            yield return null;

            Vector3 after = _motor.transform.position;
            float moved = new Vector2(after.x - start.x, after.y - start.y).magnitude;

            Debug.LogFormat("[PlayerDashTest] (d) BLOCKED_STUN accepted={0} stunned={1} moved={2:0.###} charges={3} hp={4}",
                accepted, _health.IsHurtStunned, moved, _dash.Charges, _health.Health);

            Assert.IsFalse(accepted, "GDD 2.5 :168 a dash cannot cancel a hurtstun");
            Assert.AreEqual(0f, moved, 1e-3f, "a refused dash moves nothing");
            Assert.AreEqual(2, _dash.Charges, "a refused dash spends no charge");
        }

        private IEnumerator WaitForDashEnd()
        {
            yield return null;

            float deadline = Time.time + DashTimeoutSeconds;
            while (_dash.IsDashing && Time.time < deadline)
                yield return null;

            yield return null;
        }
    }
}

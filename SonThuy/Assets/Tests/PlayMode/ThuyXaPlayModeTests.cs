using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using SonThuy.Actors;
using SonThuy.Combat;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// The first ranged enemy in the arena. Every case spawns its own Thủy Xạ probe and mutes both scene enemies
    /// (Thủy Binh and Thủy Xạ), so the numbers come from the probe alone:
    /// (a) approach settles inside the 5-7 m band, (b) a player closer than 4 m is retreat-ed from at 2.4 m/s,
    /// (c) the wind-up publishes an 8 m aim line that locks at 0.50 s, (d) a standing player takes 6 damage and the
    /// bolt is gone afterwards, (e) stepping out after the lock leaves the player untouched, (f) two bolts then the
    /// 2.4 s rest.
    /// </summary>
    public class ThuyXaPlayModeTests
    {
        private const string SceneName = "Arena_03";
        private const string MeleeEnemyName = "ThuyBinh_01";
        private const string RangedEnemyName = "ThuyXa_01";
        private const float Timeout = 8f;

        private GameObject _player;
        private PlayerMotor8Way _motor;
        private PlayerHealth _playerHealth;
        private PlayerAttack _attack;

        private readonly List<GameObject> _spawned = new List<GameObject>();
        private readonly List<string> _logs = new List<string>();
        private readonly List<float> _shotTimes = new List<float>();

        private InputSettings.BackgroundBehavior _savedBackground;
        private InputSettings.EditorInputBehaviorInPlayMode _savedEditorBehavior;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _logs.Clear();
            _shotTimes.Clear();

            if (InputSystem.settings != null)
            {
                _savedBackground = InputSystem.settings.backgroundBehavior;
                _savedEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;

                // Batchmode never focuses the Game view, so both focus guards have to be relaxed or key events
                // never reach the input system (the fix from t24).
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            }

            Application.logMessageReceived += OnLog;

            AsyncOperation load = SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            while (!load.isDone)
                yield return null;

            yield return null;

            _player = GameObject.Find("Player");
            Assert.IsNotNull(_player, "the arena must contain a Player");

            _motor = _player.GetComponent<PlayerMotor8Way>();
            _playerHealth = _player.GetComponent<PlayerHealth>();
            _attack = _player.GetComponent<PlayerAttack>();

            Assert.IsNotNull(_motor, "the Player must carry PlayerMotor8Way");
            Assert.IsNotNull(_playerHealth, "the Player must carry PlayerHealth");
            Assert.IsNotNull(_attack, "the Player must carry PlayerAttack");

            MuteSceneEnemy(MeleeEnemyName);
            MuteSceneEnemy(RangedEnemyName);

            yield return null;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= OnLog;

            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null)
                    Object.Destroy(_spawned[i]);
            }

            _spawned.Clear();

            if (InputSystem.settings != null)
            {
                InputSystem.settings.backgroundBehavior = _savedBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = _savedEditorBehavior;
            }
        }

        // ---- (a) approach -------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator Approach_SettlesInsideTheFiveToSevenMetreBand()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -6f));
            ThuyXaRangedBrain brain = SpawnEnemy(new Vector2(-3.5f, 1.5f));

            Assert.AreEqual(7.5f, brain.DistanceToTarget(), 0.05f, "the probe starts inside aggro but outside the band");

            float waited = 0f;
            while (waited < Timeout && brain.State != EnemyState.Telegraph)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            float distance = brain.DistanceToTarget();
            Debug.LogFormat("[ThuyXaTest] (a) APPROACH distance={0:0.00} state={1} walked={2:0.00}m waited={3:0.00}s band=5.0-7.0",
                distance, brain.State, 7.5f - distance, waited);

            Assert.AreEqual(EnemyState.Telegraph, brain.State, "the probe must wind up once it is in range");
            Assert.GreaterOrEqual(distance, 5f - 0.05f, "it must never stand closer than the band");
            Assert.LessOrEqual(distance, 7f + 0.05f, "and it must not fire from beyond the band");
        }

        // ---- (b) retreat --------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator Retreat_RunsAwayAtTwoPointFourMetresPerSecond()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -3.5f));
            ThuyXaRangedBrain brain = SpawnEnemy(new Vector2(-3.5f, 0f));

            Assert.AreEqual(3.5f, brain.DistanceToTarget(), 0.05f, "the player is inside the 4 m panic line");

            float peak = 0f;
            float startDistance = brain.DistanceToTarget();
            float waited = 0f;

            while (waited < 3f)
            {
                float before = brain.DistanceToTarget();
                bool approaching = brain.State == EnemyState.Approach;
                yield return null;

                float after = brain.DistanceToTarget();
                float dt = Time.deltaTime;

                // Only sample the frames where it is actually backing off inside the panic zone.
                if (approaching && dt > 1e-4f && before < 4.2f && after > before)
                    peak = Mathf.Max(peak, (after - before) / dt);

                waited += dt;
            }

            float moved = brain.DistanceToTarget() - startDistance;
            Debug.LogFormat("[ThuyXaTest] (b) RETREAT speed={0:0.00} peak={1:0.00} from={2:0.00}m to={3:0.00}m moved={4:0.00}m expected=2.40",
                peak, peak, startDistance, brain.DistanceToTarget(), moved);

            Assert.Greater(peak, 1.5f, "the probe must actually back off");
            Assert.AreEqual(ThuyXaRangedBrain.GddRetreatSpeed, peak, 0.45f, "the retreat speed is 2.4 m/s, not the 1.8 walk");
            Assert.Greater(brain.DistanceToTarget(), 4f, "and it must end outside the panic line");
        }

        // ---- (c) telegraph and aim line -----------------------------------------------------------------

        [UnityTest]
        public IEnumerator Telegraph_PublishesAnEightMetreAimLine_ThatLocksAtHalfASecond()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -3.5f));
            ThuyXaRangedBrain brain = SpawnEnemy(new Vector2(-3.5f, 3f));

            float waited = 0f;
            while (waited < Timeout && brain.State != EnemyState.Telegraph)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(EnemyState.Telegraph, brain.State, "the probe must wind up");
            Assert.IsFalse(brain.IsAimLocked, "the line still tracks on the first frame of the wind-up");

            waited = 0f;
            while (waited < 2f && !brain.IsAimLocked)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            string line = FindLog("AIM_LINE");
            Debug.LogFormat("[ThuyXaTest] (c) AIM_LINE locked={0} lockedAt={1:0.00} drawnLength={2:0.00} log=[{3}]",
                brain.IsAimLocked, brain.AimLockedAt, brain.AimLineCurrentLength, line);

            Assert.IsTrue(brain.IsAimLocked, "the line must lock before the shot");
            Assert.AreEqual(ThuyXaRangedBrain.AimLockSeconds, brain.AimLockedAt, 0.12f,
                "the lock lands at 0.50 s of the 0.70 s wind-up");
            Assert.IsNotNull(line, "the wind-up must publish an AIM_LINE log line");
            StringAssert.Contains("lockedAt=0.50", line, "the log names the lock instant");
            StringAssert.Contains("length=", line, "and the drawn length");
            Assert.LessOrEqual(brain.AimLineCurrentLength, ThuyXaRangedBrain.GddAimLineLength, "never past 8 m");
            Assert.Greater(brain.AimLineCurrentLength, 0.5f, "a visible line, not a stub");
        }

        // ---- (d) fire and hit ---------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator Bolt_HitsAStandingPlayerForSix_AndThenDisappears()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -3.5f));
            ThuyXaRangedBrain brain = SpawnEnemy(new Vector2(-3.5f, 3f));

            float hpBefore = _playerHealth.Health;
            Assert.AreEqual(100f, hpBefore, 0.01f, "the player starts the case at full health");

            float waited = 0f;
            while (waited < Timeout && _playerHealth.Health >= hpBefore)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            float hpAfter = _playerHealth.Health;
            int live = LiveBolts();
            Debug.LogFormat("[ThuyXaTest] (d) FIRE hpBefore={0:0.##} hpAfter={1:0.##} damage={2:0.##} liveBolts={3} waited={4:0.00}s",
                hpBefore, hpAfter, hpBefore - hpAfter, live, waited);

            Assert.AreEqual(94f, hpAfter, 0.01f, "GDD 3.4: one bolt deals 6");

            // The bolt must remove itself on the hit, not linger as a live object.
            yield return new WaitForSeconds(0.3f);
            live = LiveBolts();
            Assert.AreEqual(0, live, "a bolt that has hit is destroyed");
            Assert.IsTrue(brain.ShotsInVolley >= 1, "and the volley counter saw the shot");
        }

        // ---- (e) dodge ----------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator DodgingAfterTheLock_LeavesThePlayerUnharmed()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -3.5f));
            ThuyXaRangedBrain brain = SpawnEnemy(new Vector2(-3.5f, 3f));

            float waited = 0f;
            while (waited < Timeout && !brain.IsAimLocked)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(brain.IsAimLocked, "the case needs the locked line");

            Vector2 lockedDirection = brain.LockedDirection;
            Vector2 sideways = new Vector2(-lockedDirection.y, lockedDirection.x);
            Vector2 from = Feet(_player.transform);
            Teleport(_player.transform, from + sideways * 0.55f);

            float hpBefore = _playerHealth.Health;

            // Long enough for the bolt to cross the whole line and expire.
            yield return new WaitForSeconds(1.6f);

            float hpAfter = _playerHealth.Health;
            Debug.LogFormat("[ThuyXaTest] (e) DODGE hp={0:0.##} before={1:0.##} step=0.55m direction=({2:0.##},{3:0.##}) liveBolts={4}",
                hpAfter, hpBefore, lockedDirection.x, lockedDirection.y, LiveBolts());

            Assert.AreEqual(100f, hpAfter, 0.01f, "stepping 0.55 m sideways beats a bolt locked 0.20 s earlier");
        }

        // ---- (f) volley cadence -------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator Volley_FiresTwice_ThenRestsTwoPointFourSeconds()
        {
            Teleport(_player.transform, new Vector2(-3.5f, -3.5f));
            SpawnEnemy(new Vector2(-3.5f, 3f));

            float waited = 0f;
            while (waited < 12f && _shotTimes.Count < 3)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.GreaterOrEqual(_shotTimes.Count, 3, "three bolts must be observable inside 12 s");

            float first = _shotTimes[0];
            float second = _shotTimes[1];
            float third = _shotTimes[2];
            float gapOneTwo = second - first;
            float gapTwoThree = third - second;

            Debug.LogFormat("[ThuyXaTest] (f) SHOT n={0} cooldown={1:0.00} gap12={2:0.00}s gap23={3:0.00}s cadence={4:0.00}s",
                _shotTimes.Count, ThuyXaRangedBrain.GddVolleyRestSeconds, gapOneTwo, gapTwoThree,
                ThuyXaRangedBrain.GddRecoverSeconds + ThuyXaRangedBrain.GddTelegraphSeconds);

            Assert.AreEqual(1.2f, gapOneTwo, 0.45f, "the second bolt is consecutive: recover + wind-up only");
            Assert.GreaterOrEqual(gapTwoThree, ThuyXaRangedBrain.GddVolleyRestSeconds,
                "the third bolt waits out the whole 2.4 s rest on top of the cadence");
            Assert.Greater(gapTwoThree - gapOneTwo, ThuyXaRangedBrain.GddVolleyRestSeconds - 0.45f,
                "so the rest is visible as a real gap, not a rounding error");
        }

        // ---- helpers ------------------------------------------------------------------------------------

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (string.IsNullOrEmpty(condition))
                return;

            _logs.Add(condition);

            if (condition.StartsWith("[ThuyXa]") && condition.Contains("] FIRE "))
                _shotTimes.Add(Time.time);
        }

        private string FindLog(string needle)
        {
            for (int i = 0; i < _logs.Count; i++)
            {
                if (_logs[i].Contains(needle))
                    return _logs[i];
            }

            return null;
        }

        private static int LiveBolts()
        {
            return Object.FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude).Length;
        }

        private void MuteSceneEnemy(string name)
        {
            GameObject enemy = GameObject.Find(name);
            if (enemy != null)
                enemy.SetActive(false);
        }

        private ThuyXaRangedBrain SpawnEnemy(Vector2 feet)
        {
            var go = new GameObject("Probe_ThuyXa");
            go.transform.position = new Vector3(feet.x, feet.y, 0f);

            var controller = go.AddComponent<CharacterController>();
            controller.height = 0.7f;
            controller.radius = 0.35f;
            controller.center = Vector3.zero;
            controller.slopeLimit = 0f;
            controller.stepOffset = 0f;
            controller.minMoveDistance = 0f;

            go.AddComponent<EnemyHealth>();
            ThuyXaRangedBrain brain = go.AddComponent<ThuyXaRangedBrain>();

            _spawned.Add(go);
            Physics.SyncTransforms();
            return brain;
        }

        private void Teleport(Transform target, Vector2 position)
        {
            var controller = target.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            target.position = new Vector3(position.x, position.y, 0f);

            if (controller != null)
                controller.enabled = true;

            Physics.SyncTransforms();
        }

        private static Vector2 Feet(Transform transform)
        {
            Vector3 position = transform.position;
            return new Vector2(position.x, position.y);
        }
    }
}

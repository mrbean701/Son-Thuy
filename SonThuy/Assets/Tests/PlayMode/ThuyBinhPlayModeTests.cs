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
    /// The first full enemy loop in the arena: a Thủy Binh notices the player, closes to 1.4 m, telegraphs for
    /// 0.50 s with a frozen direction, lands 8 damage plus 2 m of knockback, and dies to the player's combo.
    /// Every case spawns its own probe and mutes the arena's own ThuyBinh_01, so the numbers are not polluted by
    /// whatever the scene enemy happens to be doing.
    /// </summary>
    public class ThuyBinhPlayModeTests
    {
        private const string SceneName = "Arena_03";
        private const string SceneEnemyName = "ThuyBinh_01";
        private const float Timeout = 6f;

        private GameObject _player;
        private PlayerMotor8Way _motor;
        private PlayerHealth _playerHealth;
        private PlayerAttack _attack;
        private readonly List<GameObject> _spawned = new List<GameObject>();

        private InputSettings.BackgroundBehavior _savedBackground;
        private InputSettings.EditorInputBehaviorInPlayMode _savedEditorBehavior;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            if (InputSystem.settings != null)
            {
                _savedBackground = InputSystem.settings.backgroundBehavior;
                _savedEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;

                // Batchmode never focuses the Game view, so both focus guards have to be relaxed or key events
                // never reach the input system (the fix from t24).
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            }

            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);

            _player = GameObject.Find("Player");
            Assert.IsNotNull(_player, "Arena_03 must contain the Player object");

            _motor = _player.GetComponent<PlayerMotor8Way>();
            _playerHealth = _player.GetComponent<PlayerHealth>();
            _attack = _player.GetComponent<PlayerAttack>();
            Assert.IsNotNull(_motor, "Player must carry PlayerMotor8Way");
            Assert.IsNotNull(_playerHealth, "Player must carry PlayerHealth");

            GameObject sceneEnemy = GameObject.Find(SceneEnemyName);
            if (sceneEnemy != null)
                sceneEnemy.SetActive(false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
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

            yield return null;
        }

        [UnityTest]
        public IEnumerator Approach_ClosesToKeepDistance_ThenTelegraphs()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -5f));

            Assert.AreEqual(3f, brain.DistanceToTarget(), 0.05f, "the probe starts 3 m from the player");

            float waited = 0f;
            bool telegraphed = false;
            while (waited < Timeout)
            {
                if (brain.State == EnemyState.Telegraph)
                {
                    telegraphed = true;
                    break;
                }

                waited += Time.deltaTime;
                yield return null;
            }

            float distance = brain.DistanceToTarget();
            Debug.LogFormat("[ThuyBinhTest] (a) APPROACH state={0} distance={1:0.###}m keepDistance={2:0.##}m waited={3:0.##}s aggro={4:0.##}m",
                brain.State, distance, brain.KeepDistance, waited, brain.AggroRange);

            Assert.IsTrue(telegraphed, "a player 3 m away is inside the 8 m aggro radius, so the enemy must close in and telegraph");
            Assert.AreEqual(brain.KeepDistance, distance, 0.15f, "the enemy settles at the 1.4 m keep distance before swinging");
        }

        [UnityTest]
        public IEnumerator Swing_LandsEightDamage_AndKnocksThePlayerBack()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -5f));

            float hpBefore = _playerHealth.Health;
            Assert.AreEqual(100f, hpBefore, 1e-4f, "the player starts on a full pool");

            Vector2 before = Feet(_player.transform);
            int hitsBefore = _playerHealth.HitCount;

            float waited = 0f;
            while (waited < Timeout && _playerHealth.HitCount == hitsBefore)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.Greater(_playerHealth.HitCount, hitsBefore, "the enemy must land its swing once the telegraph resolves");

            // Let the knockback spend itself before measuring where the hit pushed the player.
            yield return new WaitForSeconds(0.6f);

            Vector2 after = Feet(_player.transform);
            float travelled = Vector2.Distance(before, after);
            float hpAfter = _playerHealth.Health;

            Debug.LogFormat("[ThuyBinhTest] (b) ATTACK hpBefore={0:0.##} hpAfter={1:0.##} damage={2:0.##} knockback={3:0.###}m waited={4:0.##}s z={5:0.###}",
                hpBefore, hpAfter, hpBefore - hpAfter, travelled, waited, _player.transform.position.z);

            Assert.AreEqual(92f, hpAfter, 1e-4f, "one Thủy Binh swing deals 8 damage");
            Assert.Greater(travelled, 0.5f, "the knockback must move the player");
            Assert.AreEqual(0f, _player.transform.position.z, 1e-4f, "knockback never leaves the gameplay plane");
        }

        [UnityTest]
        public IEnumerator PlayerCombo_KillsTheEnemy_ThenTheBodyLeaves()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -3f));

            // This case is about the player's damage path into the enemy, so the enemy does not fight back.
            brain.enabled = false;
            EnemyHealth health = brain.Health;
            Assert.AreEqual(40f, health.Health, 1e-4f, "Thủy Binh starts on 40 hit points");

            int swings = 0;
            while (swings < 4 && !health.IsDead)
            {
                swings++;
                Assert.IsTrue(_attack != null, "the player must be able to swing");
                _attack.RequestAttack();
                yield return WaitForIdle();

                Debug.LogFormat("[ThuyBinhTest] (c) SWING {0} enemyHp={1:0.##} enemyHits={2} dead={3}",
                    swings, health.Health, health.HitCount, health.IsDead);
            }

            Assert.IsTrue(health.IsDead, "the player combo must kill a 40 hp Thủy Binh");
            Assert.LessOrEqual(swings, 4, "and it must not take more than four swings");

            // The corpse is taken out of the world at once and the object is destroyed a moment later.
            yield return new WaitForSeconds(0.9f);

            bool gone = brain == null;
            Debug.LogFormat("[ThuyBinhTest] (c) DEATH swings={0} bodyGone={1} enemyHits={2}", swings, gone, health.HitCount);

            Assert.IsTrue(gone, "the corpse object is destroyed shortly after the death");
        }

        [UnityTest]
        public IEnumerator Telegraph_DoesNotTrackThePlayer()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -5f));

            float waited = 0f;
            while (waited < Timeout && brain.State != EnemyState.Telegraph)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(EnemyState.Telegraph, brain.State, "the enemy must telegraph before it swings");

            Vector2 lockedBefore = brain.LockedDirection;

            // Walk the player around the wind-up: a 2 m sideways hop the enemy must ignore.
            Teleport(_player.transform, new Vector2(2f, -4.4f));
            yield return null;
            yield return null;

            Vector2 lockedAfter = brain.LockedDirection;
            float angle = Vector2.Angle(lockedBefore, lockedAfter);

            Debug.LogFormat("[ThuyBinhTest] (d) FACING_LOCK locked=({0:0.##},{1:0.##}) after=({2:0.##},{3:0.##}) angle={4:0.##}deg state={5} playerMoved=2.000m",
                lockedBefore.x, lockedBefore.y, lockedAfter.x, lockedAfter.y, angle, brain.State);

            Assert.AreEqual(lockedBefore, lockedAfter, "the swing keeps the direction it was called in (GDD 3.3)");
        }

[UnityTest]
        public IEnumerator Knockback_FirstSwing_PushesTheEnemyAboutFortyCentimetres()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -3.4f));

            // A probe with a bigger pool: the brief measures what one swing pushes, so the body has to survive it.
            brain.Health.Configure("ThuyBinh", 400f, 1, 0.3f);

            Vector2 start = Feet(brain.transform);
            Assert.IsTrue(_attack != null, "the player must be able to swing");

            _attack.RequestAttack();
            yield return WaitForIdle();

            float peak = 0f;
            Vector2 peakAt = start;
            float sampled = 0f;
            while (sampled < 0.4f)
            {
                yield return null;
                sampled += Time.deltaTime;
                float distance = Vector2.Distance(start, Feet(brain.transform));
                if (distance > peak)
                {
                    peak = distance;
                    peakAt = Feet(brain.transform);
                }
            }

            Vector2 pushed = peakAt - start;
            Debug.LogFormat("[ThuyBinhTest] (e) KNOCKBACK_HIT1 start=({0:0.###},{1:0.###}) end=({2:0.###},{3:0.###}) push={4:0.###}m expected=0.400m dir=({5:0.##},{6:0.##}) z={7:0.###}",
                start.x, start.y, peakAt.x, peakAt.y, peak, pushed.x / Mathf.Max(1e-4f, peak), pushed.y / Mathf.Max(1e-4f, peak), brain.transform.position.z);

            Assert.AreEqual(0.4f, peak, 0.12f, "GDD 2.4: the first swing of the combo pushes 0.4 m");
            Assert.Less(pushed.y, 0f, "and it pushes the body away from the player (the swing goes south)");
            Assert.AreEqual(0f, brain.transform.position.z, 1e-4f, "knockback never leaves the gameplay plane");
        }

        [UnityTest]
        public IEnumerator Knockback_ThirdSwing_IsCappedAtTwoMetres_AndStaysOnTheFloor()
        {
            Teleport(_player.transform, new Vector2(0f, -2f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -3.1f));
            EnemyHealth health = brain.Health;
            health.Configure("ThuyBinh", 400f, 1, 0.3f);

            var cappedLogs = new List<string>();
            Application.LogCallback listener = (condition, stackTrace, type) =>
            {
                if (condition.Contains("KNOB_CAPPED"))
                    cappedLogs.Add(condition);
            };

            var peaks = new float[3];
            Application.logMessageReceived += listener;

            for (int swing = 0; swing < peaks.Length; swing++)
            {
                // Put the body back inside reach before every swing; the combo chain stays alive because this all
                // happens well inside PlayerAttack's chain window.
                Teleport(brain.transform, new Vector2(0f, -3.1f));
                yield return null;

                Vector2 start = Feet(brain.transform);
                _attack.RequestAttack();

                float waited = 0f;
                while (waited < Timeout && health.HitCount == swing)
                {
                    waited += Time.deltaTime;
                    yield return null;
                }

                float peak = 0f;
                float sampled = 0f;
                while (sampled < 0.38f)
                {
                    yield return null;
                    sampled += Time.deltaTime;
                    peak = Mathf.Max(peak, Vector2.Distance(start, Feet(brain.transform)));
                }

                peaks[swing] = peak;
                Debug.LogFormat("[ThuyBinhTest] (f) SWING {0} enemyHp={1:0.##} enemyHits={2} push={3:0.###}m state={4}",
                    swing + 1, health.Health, health.HitCount, peak, brain.State);
            }

            Application.logMessageReceived -= listener;

            Vector3 body = brain.transform.position;
            Debug.LogFormat("[ThuyBinhTest] (f) KNOB_CAPPED logs={0} caps=[{1}] body=({2:0.###},{3:0.###},{4:0.###}) floorOk={5}",
                cappedLogs.Count,
                string.Join(" | ", cappedLogs),
                body.x, body.y, body.z,
                Mathf.Abs(body.x) <= 9.6f && Mathf.Abs(body.y) <= 6.7f);

            Assert.AreEqual(3, health.HitCount, "all three swings of the combo must land on the probe");
            Assert.AreEqual(0.4f, peaks[0], 0.12f, "swing 1 pushes 0.4 m (GDD 2.4)");
            Assert.AreEqual(2.0f, peaks[2], 0.18f, "swing 3 asks for 3.0 m but D-013 clips it to 2.0 m");
            Assert.Greater(cappedLogs.Count, 0, "the clip has to be logged, not silent");
            Assert.LessOrEqual(Mathf.Abs(body.x), 9.6f, "the body stays inside the arena (x)");
            Assert.LessOrEqual(Mathf.Abs(body.y), 6.7f, "the body stays inside the arena (y)");
            Assert.AreEqual(0f, body.z, 1e-4f, "and on the gameplay plane");
        }

        [UnityTest]
        public IEnumerator Approach_WalksAroundABlock_InsteadOfWedgingOnIt()
        {
            Teleport(_player.transform, new Vector2(0f, 0f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -5f));

            GameObject block = SpawnBlock(new Vector2(0f, -2.5f), new Vector2(2f, 0.8f));

            Vector2 start = Feet(brain.transform);
            bool reached = false;
            float waited = 0f;
            while (waited < 6f)
            {
                if (brain.DistanceToTarget() <= 1.5f)
                {
                    reached = true;
                    break;
                }

                waited += Time.deltaTime;
                yield return null;
            }

            Vector2 pos = Feet(brain.transform);
            Vector2 target = brain.TargetPosition();
            Debug.LogFormat("[ThuyBinhTest] (g) HEAD_ON result={0} pos=({1:0.###},{2:0.###}) target=({3:0.###},{4:0.###}) distance={5:0.###}m walked={6:0.###}m waited={7:0.###}s block=(0.000,-2.500) size=(2.000,0.800)",
                reached ? "REACHED" : "STUCK", pos.x, pos.y, target.x, target.y, brain.DistanceToTarget(),
                Vector2.Distance(start, pos), waited);
            Debug.LogFormat("[ThuyBinhTest] (g) PATH_AROUND side={0} flips={1} detoured={2} start=({3:0.###},{4:0.###}) end=({5:0.###},{6:0.###})",
                brain.DetourSideName, brain.DetourFlips, brain.DetourCount > 0,
                start.x, start.y, pos.x, pos.y);

            Assert.IsTrue(reached,
                "a 2 m block is not a wall: the enemy has to walk around it and reach the player");

            // Second read: the same block, nudged sideways, so the contact is oblique. This is the case where a
            // seek-only body slides 8 mm and stops (t40), so it is the sharper test of the detour. The player is
            // put back on its mark: the swing that just landed in the first read pushed it two metres north.
            Teleport(_player.transform, new Vector2(0f, 0f));
            Teleport(brain.transform, new Vector2(0f, -5f));
            Teleport(block.transform, new Vector2(1.2f, -2.5f));
            yield return null;

            Vector2 obliqueStart = Feet(brain.transform);
            reached = false;
            waited = 0f;
            while (waited < 6f)
            {
                if (brain.DistanceToTarget() <= 1.5f)
                {
                    reached = true;
                    break;
                }

                waited += Time.deltaTime;
                yield return null;
            }

            pos = Feet(brain.transform);
            Debug.LogFormat("[ThuyBinhTest] (g) OBLIQUE result={0} pos=({1:0.###},{2:0.###}) target=({3:0.###},{4:0.###}) distance={5:0.###}m waited={6:0.###}s block=(1.200,-2.500)",
                reached ? "REACHED" : "STUCK", pos.x, pos.y, brain.TargetPosition().x, brain.TargetPosition().y,
                brain.DistanceToTarget(), waited);
            Debug.LogFormat("[ThuyBinhTest] (g) PATH_AROUND_OBLIQUE side={0} flips={1} start=({2:0.###},{3:0.###}) end=({4:0.###},{5:0.###})",
                brain.DetourSideName, brain.DetourFlips, obliqueStart.x, obliqueStart.y, pos.x, pos.y);

            Assert.IsTrue(reached, "the oblique contact has to end next to the player, not 8 mm into the corner");
        }

        [UnityTest]
        public IEnumerator Approach_OnClearFloor_KeepsTheOldCadence()
        {
            Teleport(_player.transform, new Vector2(0f, 0f));
            ThuyBinhBrain brain = SpawnEnemy(new Vector2(0f, -5f));

            float startedAt = Time.time;
            float walked = 0f;
            Vector2 last = Feet(brain.transform);
            bool reached = false;

            while (Time.time - startedAt < 6f)
            {
                Vector2 now = Feet(brain.transform);
                walked += Vector2.Distance(last, now);
                last = now;

                // The Approach beat hands over to the wind-up at keepDistance + tolerance, so the ring is the
                // stop line, not a place the body ever sits exactly on.
                if (brain.DistanceToTarget() <= brain.KeepDistance + 0.05f)
                {
                    reached = true;
                    break;
                }

                yield return null;
            }

            float seconds = Time.time - startedAt;

            // t40's walk had no counter, so the reference is the same arithmetic t40 ran: 5.0 m spawn to 1.4 m
            // keep distance = 3.6 m at 2.2 m/s, plus the 0.15 s Alert beat before the first step.
            float expected = 3.6f / brain.MoveSpeed + 0.15f;
            float tolerance = expected * 0.05f + Time.deltaTime;

            Debug.LogFormat("[ThuyBinhTest] (g) APPROACH_CLEAR seconds={0:0.000} expected={1:0.000} delta={2:0.000} walked={3:0.000}m speed={4:0.00} flips={5}",
                seconds, expected, seconds - expected, walked, brain.MoveSpeed, brain.DetourFlips);

            Assert.IsTrue(reached, "open floor must still be a straight walk in");
            Assert.AreEqual(expected, seconds, tolerance, "open floor keeps the pre-t44 cadence (within 5%)");
            Assert.AreEqual(0, brain.DetourFlips, "nothing blocked the line, so no side was ever chosen");
        }

        [UnityTest]
        public IEnumerator Corridor_TwoBlocksWithAGap_LeavesAWayThrough()
        {
            Teleport(_player.transform, new Vector2(0f, 0f));

            // Two 1 m blocks 2.2 m apart on the x axis: the gap between their inner faces is 1.2 m, the body is
            // 0.70 m wide. The walk starts off-centre so the straight line is genuinely blocked by one corner.
            SpawnBlock(new Vector2(-1.1f, -2.5f), new Vector2(1f, 0.8f));
            SpawnBlock(new Vector2(1.1f, -2.5f), new Vector2(1f, 0.8f));

            ThuyBinhBrain brain = SpawnEnemy(new Vector2(-0.35f, -5f));

            float waited = 0f;
            bool reached = false;
            while (waited < 6f)
            {
                if (brain.DistanceToTarget() <= 1.5f)
                {
                    reached = true;
                    break;
                }

                waited += Time.deltaTime;
                yield return null;
            }

            Vector2 pos = Feet(brain.transform);
            Debug.LogFormat("[ThuyBinhTest] (g) CORRIDOR result={0} pos=({1:0.###},{2:0.###}) distance={3:0.###}m waited={4:0.###}s gap=1.200m blocks=2 side={5} flips={6}",
                reached ? "REACHED" : "STUCK", pos.x, pos.y, brain.DistanceToTarget(), waited,
                brain.DetourSideName, brain.DetourFlips);

            Assert.IsTrue(reached,
                "1.2 m of clearance is wider than the 0.70 m body: the enemy has to get through the gap or around it");
        }

        private IEnumerator WaitForIdle()
        {
            yield return null;

            float waited = 0f;
            while (waited < Timeout && _attack.State != PlayerAttack.AttackState.Idle)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State, "the swing must resolve");
        }

        private ThuyBinhBrain SpawnEnemy(Vector2 feet)
        {
            var go = new GameObject("Probe_ThuyBinh");
            go.transform.position = new Vector3(feet.x, feet.y, 0f);

            go.AddComponent<CharacterController>();
            go.AddComponent<EnemyHealth>();
            var brain = go.AddComponent<ThuyBinhBrain>();

            _spawned.Add(go);
            Physics.SyncTransforms();
            return brain;
        }

        private GameObject SpawnBlock(Vector2 position, Vector2 size)
        {
            var go = new GameObject("Probe_Block");
            go.transform.position = new Vector3(position.x, position.y, 0f);

            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(size.x, size.y, 1f);

            _spawned.Add(go);
            Physics.SyncTransforms();
            return go;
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

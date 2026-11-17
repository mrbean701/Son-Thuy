using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using SonThuy.Combat;

namespace SonThuy.Tests
{
    /// <summary>
    /// PlayMode coverage for the GDD 2.4 combat slice: three presses must walk the combo 0 -> 1 -> 2 and
    /// land 12 + 12 + 20 damage, a target behind the player must never be touched by the cone, the depth
    /// lock must survive a swing, and the facing must stay put for the whole swing (GDD 2.4) while the
    /// motor runs at the attack speed multiplier (GDD 2.2).
    ///
    /// The probes are built at runtime instead of being placed in the arena so the test controls the
    /// distances exactly: front = 1.5 m south (inside hit 1's 1.8 m / 120 deg cone) and back = 1.0 m
    /// north (180 deg away, so outside every cone in the table).
    /// </summary>
    public class CombatPlayModeTests
    {
        private const string ArenaSceneName = "Arena_03";
        private const string PlayerObjectName = "Player";
        private const string FrontProbeName = "Dummy_Probe_Front";
        private const string BackProbeName = "Dummy_Probe_Back";
        private const float FrontDistance = 1.5f;
        private const float BackDistance = 1.0f;
        private const float AttackTimeoutSeconds = 2f;
        private const float ProbeRadius = 0.4f;
        private const float ProbeHeight = 2f;
        private const float Tolerance = 0.01f;
        private const float LockedSpeedMultiplier = 0.4f;
        private const string PlayModeHitPng = "C:/Users/thang/AppData/Local/Temp/team-unity-dev-t31-playmode-hit.png";

        private PlayerMotor8Way _motor;
        private PlayerAttack _attack;
        private TrainingDummy _front;
        private TrainingDummy _back;
        private Keyboard _keyboard;
        private bool _createdKeyboard;
        private InputSettings _settings;
        private InputSettings.BackgroundBehavior _originalBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode _originalEditorBehavior;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Same focus-guard relaxation as MotorPlayModeTests: in batchmode nothing holds the Game
            // view, so the Input System would drop queued key events and the facing-lock case would be
            // measuring the harness rather than the motor.
            _settings = InputSystem.settings;
            if (_settings != null)
            {
                _originalBackgroundBehavior = _settings.backgroundBehavior;
                _originalEditorBehavior = _settings.editorInputBehaviorInPlayMode;
                try
                {
                    _settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    _settings.editorInputBehaviorInPlayMode =
                        InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[CombatPlayMode] could not relax the input focus guards: " + exception.Message);
                }
            }

            if (Keyboard.current != null)
            {
                _keyboard = Keyboard.current;
                _createdKeyboard = false;
            }
            else
            {
                _keyboard = InputSystem.AddDevice<Keyboard>();
                _createdKeyboard = true;
            }

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            InputSystem.Update();

            SceneManager.LoadScene(ArenaSceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;

            GameObject player = GameObject.Find(PlayerObjectName);
            Assert.IsNotNull(player, "the arena must contain a GameObject named " + PlayerObjectName);

            _motor = player.GetComponent<PlayerMotor8Way>();
            _attack = player.GetComponent<PlayerAttack>();
            Assert.IsNotNull(_motor, "Player must carry PlayerMotor8Way");
            Assert.IsNotNull(_attack, "Player must carry PlayerAttack (combat slice wiring)");

            Vector3 feet = player.transform.position;
            _front = SpawnProbe(FrontProbeName, feet + new Vector3(0f, -FrontDistance, 0f));
            _back = SpawnProbe(BackProbeName, feet + new Vector3(0f, BackDistance, 0f));
            Physics.SyncTransforms();
            yield return null;

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] SETUP player={0} facing={1} front={2} back={3} frontDistance={4:0.##} backDistance={5:0.##}",
                Format(feet), _motor.Facing, Format(_front.transform.position), Format(_back.transform.position), FrontDistance, BackDistance));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_front != null)
                UnityEngine.Object.Destroy(_front.gameObject);
            if (_back != null)
                UnityEngine.Object.Destroy(_back.gameObject);

            if (_keyboard != null)
            {
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
                InputSystem.Update();
                if (_createdKeyboard)
                    InputSystem.RemoveDevice(_keyboard);
                _keyboard = null;
            }

            if (_settings != null)
            {
                _settings.backgroundBehavior = _originalBackgroundBehavior;
                _settings.editorInputBehaviorInPlayMode = _originalEditorBehavior;
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Combo_ThreePresses_DealGddDamageInOrder()
        {
            float[] expectedAfter = { 88f, 76f, 56f };

            Assert.AreEqual(100f, _front.Health, Tolerance, "the probe starts at full health");
            Assert.AreEqual(100f, _back.Health, Tolerance, "the back probe starts at full health");

            for (int hit = 0; hit < 3; hit++)
            {
                _attack.RequestAttack();
                yield return null;

                Assert.IsTrue(_attack.IsAttacking, "swing " + (hit + 1) + " must start on the press");
                Assert.AreEqual(hit, _attack.ComboIndex, "combo index must walk 0, 1, 2");
                Assert.AreEqual(LockedSpeedMultiplier, _motor.SpeedMultiplier, 1e-4f,
                    "GDD 2.2: movement is throttled while attacking");

                yield return WaitForIdle();

                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[CombatPlayMode] SWING index={0} frontHp={1:0.##} frontHits={2} backHp={3:0.##} lastSwingTargets={4} speedMultiplier={5:0.##}",
                    hit, _front.Health, _front.HitCount, _back.Health, _attack.LastSwingHitCount, _motor.SpeedMultiplier));

                Assert.AreEqual(expectedAfter[hit], _front.Health, Tolerance, "HP after hit " + (hit + 1));
                Assert.AreEqual(hit + 1, _front.HitCount, "each swing must apply damage to a target exactly once");
                Assert.AreEqual(100f, _back.Health, Tolerance, "a target behind the player must never be hit");
            }

            Assert.AreEqual(1f, _motor.SpeedMultiplier, 1e-4f, "the speed multiplier returns to 1 when the swing ends");
            Assert.AreEqual(0f, _motor.transform.position.z, 1e-4f, "the depth lock must survive the whole combo");

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] COMBO_CHAIN frontHp={0:0.##} frontHits={1} backHp={2:0.##} backHits={3} z={4:0.###}",
                _front.Health, _front.HitCount, _back.Health, _back.HitCount, _motor.transform.position.z));
        }

        [UnityTest]
        public IEnumerator BackTarget_StaysAtFullHealth_AfterOneSwing()
        {
            _attack.RequestAttack();
            yield return null;
            yield return WaitForIdle();

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] BACK_TARGET backHp={0:0.##} backHits={1} frontHp={2:0.##} targets={3} lockedDirection=({4:0.###},{5:0.###})",
                _back.Health, _back.HitCount, _front.Health, _attack.LastSwingHitCount,
                _attack.LockedDirection.x, _attack.LockedDirection.y));

            Assert.AreEqual(100f, _back.Health, Tolerance, "a target behind the player must keep full HP");
            Assert.AreEqual(0, _back.HitCount, "a target behind the player must not be hit at all");
            Assert.AreEqual(88f, _front.Health, Tolerance, "the target in front still takes the hit");
            Assert.AreEqual(1, _attack.LastSwingHitCount, "the cone must contain exactly one target");
        }

        [UnityTest]
        public IEnumerator FacingLocked_ForTheWholeSwing_ThenFollowsInputAgain()
        {
            // The resting facing has to be read before the east press, not after: once the motor has run
            // a frame with D held it has already turned east, and then the lock would have nothing to
            // prove. East is pressed without yielding a frame, so the swing starts with the old facing.
            Facing8 facingBeforeSwing = _motor.Facing;
            Assert.AreEqual(Facing8.South, facingBeforeSwing, "the arena spawns facing south");

            // Push east for the entire swing: without the action lock the motor would turn east
            // immediately, which is exactly what GDD 2.4 forbids mid-swing.
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D));
            InputSystem.Update();
            _attack.RequestAttack();
            yield return null;

            Assert.AreEqual(LockedSpeedMultiplier, _motor.SpeedMultiplier, 1e-4f, "GDD 2.2 speed multiplier while attacking");
            Assert.AreEqual(facingBeforeSwing, _motor.Facing, "east input must not turn the player on the first frame of the swing");

            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(_attack.IsAttacking, "the swing is still running after 100 ms");
            Assert.AreEqual(facingBeforeSwing, _motor.Facing, "facing is locked in the middle of the swing");

            yield return WaitForIdle();
            yield return null;
            yield return new WaitForSeconds(0.1f);

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] FACING_LOCK before={0} afterSwing={1} speedMultiplier={2:0.##}",
                facingBeforeSwing, _motor.Facing, _motor.SpeedMultiplier));

            Assert.AreEqual(1f, _motor.SpeedMultiplier, 1e-4f, "the lock is released when the swing ends");
            Assert.AreNotEqual(facingBeforeSwing, _motor.Facing, "input drives the facing again once the swing is over");

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            InputSystem.Update();
        }

        [UnityTest]
        public IEnumerator SpeedMultiplierAlone_DoesNotLockFacing_ActionFlagDoes()
        {
            // t31: the facing lock used to be inferred from SpeedMultiplier < 1, so any future slow effect
            // would silently freeze the facing. The lock is now the explicit ActionLocked flag, and the
            // multiplier is a pure speed knob. This case pins both halves of that contract.
            Assert.AreEqual(Facing8.South, _motor.Facing, "the arena spawns facing south");

            _motor.SpeedMultiplier = 0.5f;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D));
            InputSystem.Update();
            yield return null;
            yield return null;

            Facing8 afterSlowEast = _motor.Facing;

            _motor.ActionLocked = true;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.S));
            InputSystem.Update();
            yield return null;
            yield return null;

            Facing8 whileLocked = _motor.Facing;

            _motor.ActionLocked = false;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.A));
            InputSystem.Update();
            yield return null;
            yield return null;

            Facing8 afterUnlock = _motor.Facing;
            float multiplierAfterFlags = _motor.SpeedMultiplier;

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] ACTION_LOCK_EXPLICIT multiplierSpeed=0.50 afterSlowEast={0} whileLocked={1} afterUnlock={2} multiplier={3:0.##} actionLocked={4}",
                afterSlowEast, whileLocked, afterUnlock, multiplierAfterFlags, _motor.ActionLocked));

            Assert.AreEqual(Facing8.East, afterSlowEast, "SpeedMultiplier 0.5 on its own must NOT freeze the facing");
            Assert.AreEqual(Facing8.East, whileLocked, "ActionLocked = true must hold the facing against a south press");
            Assert.AreEqual(Facing8.West, afterUnlock, "clearing ActionLocked hands the facing back to input");
            Assert.AreEqual(0.5f, multiplierAfterFlags, 1e-4f, "ActionLocked must never touch the speed multiplier");

            _motor.SpeedMultiplier = 1f;
            _motor.ActionLocked = false;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            InputSystem.Update();
            yield return null;
        }

        [UnityTest]
        public IEnumerator FirstSwingHit_CapturesFlashingDummyScreenshot()
        {
            _attack.RequestAttack();

            float elapsed = 0f;
            while (_front.HitCount == 0 && elapsed < AttackTimeoutSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(1, _front.HitCount, "the first swing must land on the front probe");
            Assert.AreEqual(88f, _front.Health, Tolerance, "hit 1 deals 12 damage");
            Assert.IsTrue(_front.IsFlashing, "the dummy is red on the frame right after the hit");

            yield return null;

            // Batchmode evokes no end-of-frame and owns no Game View render texture, so ScreenCapture logs
            // an error and hands back null there. That is a harness limit, not a game defect: this case
            // records the outcome and the SceneCapture.T31 tool writes the EditMode fallback frame.
            string reason;
            bool captured;
            bool previousIgnore = LogAssert.ignoreFailingMessages;
            LogAssert.ignoreFailingMessages = true;
            try
            {
                captured = TryCaptureScreenshot(PlayModeHitPng, out reason);
            }
            finally
            {
                LogAssert.ignoreFailingMessages = previousIgnore;
            }

            if (captured)
                Debug.Log("[CombatPlayMode] captureMode=PlayMode-ScreenCapture png=" + PlayModeHitPng + " detail=" + reason);
            else
                Debug.Log("[CombatPlayMode] CAPTURE_FAILED reason=" + reason);

            yield return WaitForIdle();

            // A batchmode Game View may hand back a 1x1 or a black texture; that is a harness limit, not a
            // game defect, so the case records it and the EditMode capture tool provides the fallback frame.
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[CombatPlayMode] HIT_CAPTURE captured={0} frontHp={1:0.##} flashing={2} playerToDummy={3:0.##}m z={4:0.###}",
                captured, _front.Health, _front.IsFlashing, Vector3.Distance(_motor.transform.position, _front.transform.position), _motor.transform.position.z));

            Assert.AreEqual(0f, _motor.transform.position.z, 1e-4f, "the depth lock must survive the swing that was captured");
        }

        /// <summary>
        /// GDD :215 / :529-530: one hit takes 12 off the pool, a second hit inside 600 ms is swallowed and
        /// logged as IFRAME_BLOCK, the 0.25 s hurtstun pins movement even with a move key held, movement comes
        /// back when the stun ends, and the next hit after the window lands for full damage.
        /// </summary>
        [UnityTest]
        public IEnumerator PlayerHealth_HitIframeHurtStun_FollowTheGddTimeline()
        {
            PlayerHealth health = _motor.GetComponent<PlayerHealth>();
            Assert.IsNotNull(health, "the arena player must carry PlayerHealth");

            var logs = new List<string>();
            Application.LogCallback collect = (condition, stackTrace, type) =>
            {
                if (type == LogType.Log && condition.StartsWith("[PlayerHealth]"))
                    logs.Add(condition);
            };

            int hpAfterFirst = -1;
            int hpAfterBlocked = -1;
            int hpAfterThird = -1;
            float stunMultiplier = -1f;
            bool stunLocked = false;
            bool stunned = false;
            Vector3 stunStart = Vector3.zero;
            Vector3 stunEnd = Vector3.zero;
            Vector3 afterRelease = Vector3.zero;

            Application.logMessageReceived += collect;
            try
            {
                // (a) the first hit lands for 12.
                stunStart = _motor.transform.position;
                var first = new DamageInfo(12f, stunStart, Vector2.zero);
                health.ApplyDamage(in first);
                hpAfterFirst = health.Health;
                stunMultiplier = _motor.SpeedMultiplier;
                stunLocked = _motor.ActionLocked;
                stunned = health.IsHurtStunned;
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[PlayerHealthTest] (a) HIT hp={0} maxHp={1} iframeUntil={2:0.###} stunned={3} multiplier={4:0.##} actionLocked={5} knockbackFree=True",
                    hpAfterFirst, health.MaxHealth, health.InvulnerableUntil, stunned, stunMultiplier, stunLocked));

                // (d) inside the hurtstun a held move key must not move the player.
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D));
                InputSystem.Update();
                yield return new WaitForSeconds(0.15f);
                stunEnd = _motor.transform.position;

                // (b) a second hit ~150 ms later falls inside the 600 ms window.
                var blocked = new DamageInfo(12f, stunStart, Vector2.zero);
                health.ApplyDamage(in blocked);
                hpAfterBlocked = health.Health;
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[PlayerHealthTest] (b) BLOCKED hp={0} invulnerable={1} blockedHits={2} stillStunned={3}",
                    hpAfterBlocked, health.IsInvulnerable, health.BlockedHitCount, health.IsHurtStunned));

                // The stun ends at 0.25 s, so the same held key moves the player again after it.
                yield return new WaitForSeconds(0.25f);
                afterRelease = _motor.transform.position;
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[PlayerHealthTest] (d) STUN stunStart=({0:0.###},{1:0.###}) stunEnd=({2:0.###},{3:0.###}) afterStun=({4:0.###},{5:0.###}) stunnedNow={6} multiplier={7:0.##}",
                    stunStart.x, stunStart.y, stunEnd.x, stunEnd.y, afterRelease.x, afterRelease.y,
                    health.IsHurtStunned, _motor.SpeedMultiplier));

                InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
                InputSystem.Update();

                // (c) past 600 ms the window is open again, so the next hit lands.
                while (health.IsInvulnerable)
                    yield return null;

                var third = new DamageInfo(12f, stunStart, Vector2.zero);
                health.ApplyDamage(in third);
                hpAfterThird = health.Health;
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[PlayerHealthTest] (c) HIT_AFTER_IFRAME hp={0} invulnerable={1} hits={2} z={3:0.###}",
                    hpAfterThird, health.IsInvulnerable, health.HitCount, _motor.transform.position.z));
            }
            finally
            {
                Application.logMessageReceived -= collect;
            }

            bool sawBlock = false;
            foreach (string line in logs)
            {
                Debug.Log("[PlayerHealthTest] captured " + line);
                if (line.Contains("IFRAME_BLOCK"))
                    sawBlock = true;
            }

            Assert.AreEqual(88, hpAfterFirst, "(a) a 12 damage hit takes the pool from 100 to 88");
            Assert.AreEqual(0f, stunMultiplier, 1e-4f, "GDD :215: hurtstun runs at speed 0");
            Assert.IsTrue(stunLocked, "the hurtstun also holds the facing");
            Assert.IsTrue(stunned, "the hit opens the hurtstun");
            Assert.AreEqual(88, hpAfterBlocked, "(b) the i-frame window swallows the second hit");
            Assert.IsTrue(sawBlock, "(b) the blocked hit must log IFRAME_BLOCK");
            Assert.AreEqual(stunStart.x, stunEnd.x, 0.02f, "(d) the hurtstun pins X even with a move key held");
            Assert.AreEqual(stunStart.y, stunEnd.y, 0.02f, "(d) the hurtstun pins Y even with a move key held");
            Assert.Greater(Mathf.Abs(afterRelease.x - stunStart.x), 0.05f, "(d) movement returns once the stun ends");
            Assert.AreEqual(76, hpAfterThird, "(c) the first hit after the window lands for full damage");
            Assert.AreEqual(0f, _motor.transform.position.z, 1e-4f, "damage must never move the actor off Z = 0");
        }

        /// <summary>
        /// D-009: the knockback rides on the motor velocity as an impulse, so it moves the player without a
        /// Rigidbody and without leaving the Z = 0 plane.
        /// </summary>
        [UnityTest]
        public IEnumerator PlayerHealth_KnockbackImpulse_MovesThroughTheMotorAndKeepsDepth()
        {
            PlayerHealth health = _motor.GetComponent<PlayerHealth>();
            Assert.IsNotNull(health, "the arena player must carry PlayerHealth");

            Vector3 start = _motor.transform.position;
            var hit = new DamageInfo(12f, start, new Vector2(6f, 0f));
            health.ApplyDamage(in hit);

            Assert.AreEqual(88, health.Health);
            Assert.AreEqual(6f, _motor.ImpulseVelocity.x, 1e-3f, "D-009: the hit feeds an impulse to the motor, not a Rigidbody");

            yield return new WaitForSeconds(0.2f);

            Vector3 end = _motor.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[PlayerHealthTest] (e) KNOCKBACK start=({0:0.###},{1:0.###}) end=({2:0.###},{3:0.###}) dx={4:0.###}m impulseLeft={5:0.###} z={6:0.###}",
                start.x, start.y, end.x, end.y, end.x - start.x, _motor.ImpulseVelocity.magnitude, end.z));

            Assert.Greater(end.x - start.x, 0.05f, "the knockback impulse pushes the player east");
            Assert.AreEqual(0f, end.z, 1e-4f, "knockback must not leave the Z = 0 plane");
        }

        /// <summary>
        /// Regression: once the player carries PlayerHealth it is itself IDamageable, and its own
        /// CharacterController sits at distance 0 - inside every cone it swings. The swing must skip the
        /// attacker, otherwise every attack hits the player for its own damage and cancels itself.
        /// </summary>
        [UnityTest]
        public IEnumerator Swing_NeverDamagesItsOwnSource()
        {
            PlayerHealth health = _motor.GetComponent<PlayerHealth>();
            Assert.IsNotNull(health, "the arena player must carry PlayerHealth");

            _attack.RequestAttack();
            yield return WaitForIdle();

            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[PlayerHealthTest] (f) SELF_SAFE hp={0} hits={1} blocked={2} lastSwingTargets={3} state={4}",
                health.Health, health.HitCount, health.BlockedHitCount, _attack.LastSwingHitCount, _attack.State));

            Assert.AreEqual(100, health.Health, "a swing must never damage its own source");
            Assert.AreEqual(0, health.HitCount, "the player's own collider must be filtered out of its cone");
            Assert.AreEqual(PlayerAttack.AttackState.Idle, _attack.State, "the swing must run to completion instead of cancelling itself");
        }

        private static bool TryCaptureScreenshot(string path, out string reason)
        {
            reason = null;
            Texture2D shot = null;

            try
            {
                shot = ScreenCapture.CaptureScreenshotAsTexture();
            }
            catch (Exception exception)
            {
                reason = "exception:" + exception.GetType().Name + ":" + exception.Message;
                return false;
            }

            try
            {
                if (shot == null)
                {
                    reason = "null-texture";
                    return false;
                }

                if (shot.width < 64 || shot.height < 64)
                {
                    reason = "too-small size=" + shot.width + "x" + shot.height;
                    return false;
                }

                Color32[] pixels = shot.GetPixels32();
                int lit = 0;
                int red = 0;
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color32 pixel = pixels[i];
                    if (pixel.r > 25 || pixel.g > 25 || pixel.b > 25)
                        lit++;
                    if (pixel.r > 120 && pixel.g < 90 && pixel.b < 90)
                        red++;
                }

                if (lit < 500)
                {
                    reason = "black-frame lit=" + lit + " size=" + shot.width + "x" + shot.height;
                    return false;
                }

                byte[] png = shot.EncodeToPNG();
                if (png == null || png.Length < 1000)
                {
                    reason = "encode-failed bytes=" + (png == null ? 0 : png.Length);
                    return false;
                }

                File.WriteAllBytes(path, png);
                reason = "size=" + shot.width + "x" + shot.height + " bytes=" + png.Length +
                         " lit=" + lit + " redPixels=" + red;
                return true;
            }
            finally
            {
                if (shot != null)
                    UnityEngine.Object.Destroy(shot);
            }
        }

        private IEnumerator WaitForIdle()
        {
            float elapsed = 0f;
            while (_attack.IsAttacking && elapsed < AttackTimeoutSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsFalse(_attack.IsAttacking, "the swing did not finish within " + AttackTimeoutSeconds + " s");
        }

        private static TrainingDummy SpawnProbe(string name, Vector3 feet)
        {
            GameObject probe = new GameObject(name);
            probe.transform.position = feet;

            CapsuleCollider capsule = probe.AddComponent<CapsuleCollider>();
            capsule.radius = ProbeRadius;
            capsule.height = ProbeHeight;
            capsule.center = new Vector3(0f, ProbeHeight * 0.5f, 0f);

            TrainingDummy dummy = probe.AddComponent<TrainingDummy>();
            return dummy;
        }

        private static string Format(Vector3 value)
        {
            return string.Format(CultureInfo.InvariantCulture, "({0:0.###},{1:0.###},{2:0.###})", value.x, value.y, value.z);
        }
    }
}

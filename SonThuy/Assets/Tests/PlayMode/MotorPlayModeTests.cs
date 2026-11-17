using System.Collections;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonThuy.Tests
{
    /// <summary>
    /// PlayMode coverage for PlayerMotor8Way (P1: at least one PlayMode test) plus the greybox
    /// collision checks: D-009 makes the motor drive a CharacterController and D-010 makes that body a
    /// 0.35 m foot disc on the pivot, so a block has to stop the footprint and the four arena walls have
    /// to keep the player on the 20 x 14 m floor. D-010 also moves the greybox mesh onto the Visual child
    /// 1 m above the pivot; VisualStandsOnFeet is the regression gate for that. Every case logs its
    /// numbers, so a failing assertion can be read from the log alone.
    /// </summary>
    public class MotorPlayModeTests
    {
        private const string ArenaSceneName = "Arena_03";
        private const string PlayerObjectName = "Player";
        private const string MeasuredBlockName = "Obstacle_01";
        private const float WalkNorthSeconds = 0.5f;
        private const float BlockWalkSeconds = 2f;
        private const float FacingTimeoutSeconds = 0.2f;
        private const float CameraSizeTolerance = 1e-4f;
        private const float WallWalkSeconds = 3f;
        // t54: the slab grew from 20 m to 26 m on world X, so the east wall face moved from x = 10 to x = 13.
        private const float ArenaEdgeX = 13f;
        // The old 4.9 lane now runs through Obstacle_04 (y 3.5..5.3 at x 3.1..5.7); y = -2 is clear of every
        // block after the t54 re-spread (nearest face is Obstacle_05 at y = -2.9, 0.55 m past the footprint edge).
        private const float ClearLaneY = -2f;
        private const float FootprintRadius = 0.35f;
        private const float SkinWidth = 0.08f;
        private const float WallStopTolerance = 0.1f;
        private const float VisualOffset = 1f;
        private const float VisualOffsetTolerance = 0.05f;
        private const string VisualChildName = "Visual";

        private Keyboard _keyboard;
        private bool _createdKeyboard;
        private InputSettings _settings;
        private InputSettings.BackgroundBehavior _originalBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode _originalEditorBehavior;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // In batchmode the Editor is never focused and no Game view holds focus, so the Input
            // System's two focus guards would drop every queued key event before the motor's
            // Update() could read it. Relax both for the duration of the test and restore them in
            // TearDown - this only touches the running test session, never ProjectSettings.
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
                catch (System.Exception exception)
                {
                    Debug.LogWarning("[MotorPlayMode] could not relax the input focus guards: " + exception.Message);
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

            Debug.Log("[MotorPlayMode] INPUT_SETUP isBatchMode=" + Application.isBatchMode +
                      " focused=" + Application.isFocused +
                      " backgroundBehavior=" + (_settings == null ? "<no settings>" : _settings.backgroundBehavior.ToString()) +
                      " editorInputBehavior=" + (_settings == null ? "<no settings>" : _settings.editorInputBehaviorInPlayMode.ToString()) +
                      " keyboard=" + _keyboard.name +
                      " createdByTest=" + _createdKeyboard);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_keyboard != null)
            {
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
                InputSystem.Update();

                if (_createdKeyboard)
                    InputSystem.RemoveDevice(_keyboard);

                _keyboard = null;
                _createdKeyboard = false;
            }

            if (_settings != null)
            {
                try
                {
                    _settings.backgroundBehavior = _originalBackgroundBehavior;
                    _settings.editorInputBehaviorInPlayMode = _originalEditorBehavior;
                }
                catch (System.Exception exception)
                {
                    Debug.LogWarning("[MotorPlayMode] could not restore the input focus guards: " + exception.Message);
                }

                _settings = null;
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator SceneLoads()
        {
            yield return LoadArena();

            PlayerMotor8Way motor = FindSingleMotor();
            Assert.AreEqual(PlayerObjectName, motor.gameObject.name, "the motor must live on the Player object");

            Camera mainCamera = Camera.main;
            Assert.IsNotNull(mainCamera, "Arena_03 has no MainCamera-tagged camera");
            Assert.IsTrue(mainCamera.orthographic, "the gameplay camera must be orthographic (D-008)");
            Assert.AreEqual(7f, mainCamera.orthographicSize, CameraSizeTolerance, "the gameplay camera must show 7 m of half height");

            Debug.Log("[MotorPlayMode] SCENE_LOADS motorCount=1 playerPos=(" + F(motor.transform.position.x) + "," +
                      F(motor.transform.position.y) + "," + F(motor.transform.position.z) + ")" +
                      " cameraOrthographic=" + mainCamera.orthographic +
                      " cameraSize=" + F(mainCamera.orthographicSize) +
                      " cameraPos=(" + F(mainCamera.transform.position.x) + "," + F(mainCamera.transform.position.y) + "," +
                      F(mainCamera.transform.position.z) + ")");
        }

        [UnityTest]
        public IEnumerator WalksNorth()
        {
            yield return LoadArena();
            PlayerMotor8Way motor = FindSingleMotor();

            Vector3 start = motor.transform.position;
            Press(Key.W);
            yield return ProbeMotor(motor, "after-press-W");
            yield return HoldKey(Key.W, WalkNorthSeconds);
            Vector3 end = motor.transform.position;
            Release();

            Debug.Log("[MotorPlayMode] WALKS_NORTH start=(" + F(start.x) + "," + F(start.y) + "," + F(start.z) + ")" +
                      " end=(" + F(end.x) + "," + F(end.y) + "," + F(end.z) + ")" +
                      " dy=" + F(end.y - start.y) + " dx=" + F(end.x - start.x) + " z=" + F(end.z));

            Assert.GreaterOrEqual(end.y - start.y, 1f, "holding W for " + WalkNorthSeconds + "s must move the player at least 1 m north");
            Assert.Less(Mathf.Abs(end.x - start.x), 0.05f, "north-only input must not drift the player sideways");
            Assert.AreEqual(0f, end.z, "the player depth must stay exactly 0");
        }

        [UnityTest]
        public IEnumerator FacingFollowsInput()
        {
            yield return LoadArena();
            PlayerMotor8Way motor = FindSingleMotor();

            KeyboardState heldState = new KeyboardState(Key.D);
            float deadline = Time.time + FacingTimeoutSeconds;
            while (motor.Facing != Facing8.East && Time.time < deadline)
            {
                InputSystem.QueueStateEvent(_keyboard, heldState);
                InputSystem.Update();
                yield return null;
            }

            Facing8 reached = motor.Facing;
            Release();

            Debug.Log("[MotorPlayMode] FACING_FOLLOWS_INPUT key=D facing=" + reached + " expected=East");
            Assert.AreEqual(Facing8.East, reached, "holding D must snap the facing to East within " + FacingTimeoutSeconds + "s");
        }

        [UnityTest]
        public IEnumerator ZStaysLockedWhenWalkingIntoBlock()
        {
            yield return LoadArena();

            PlayerMotor8Way motor = FindSingleMotor();
            GameObject block = GameObject.Find(MeasuredBlockName);
            Assert.IsNotNull(block, MeasuredBlockName + " is missing from " + ArenaSceneName);

            Renderer blockRenderer = block.GetComponent<Renderer>();
            Assert.IsNotNull(blockRenderer, MeasuredBlockName + " has no Renderer");
            Bounds blockBounds = blockRenderer.bounds;

            // Start clear of the block's east face at the block's centre, then walk west into it. The
            // CharacterController resolves the sweep; every frame's COLLIDER footprint (D-010: a 0.35 m disc on
            // the pivot, not the 2 m greybox mesh) is still sampled so a regression reports how deep it got.
            Vector3 start = new Vector3(blockBounds.max.x + 1f, blockBounds.center.y, 0f);
            Teleport(motor, start);
            yield return null;

            KeyboardState heldState = new KeyboardState(Key.A);
            float maxPenetration = 0f;
            Vector3 worstCenter = start;
            float endTime = Time.time + BlockWalkSeconds;
            while (Time.time < endTime)
            {
                // Keep the key state alive every frame: a focus-driven device reset would otherwise
                // clear it between frames and the walk would never start.
                InputSystem.QueueStateEvent(_keyboard, heldState);
                InputSystem.Update();
                yield return null;

                Bounds playerBounds = FootprintBounds(motor);
                float penetration = PenetrationDepth(playerBounds, blockBounds);
                if (penetration > maxPenetration)
                {
                    maxPenetration = penetration;
                    worstCenter = playerBounds.center;
                }
            }

            Release();
            yield return null;

            Vector3 final = motor.transform.position;
            bool endedInsideBlock = blockBounds.Contains(new Vector3(final.x, final.y, blockBounds.center.z));
            bool passedThrough = final.x < blockBounds.min.x;
            // D-010: the footprint is a 0.35 m disc, and a CharacterController stops one skinWidth clear of a face.
            float expectedBlockStop = blockBounds.max.x + FootprintRadius + SkinWidth;

            Debug.Log("[MotorPlayMode] BLOCK_MEASURE block=" + MeasuredBlockName +
                      " blockAabbMin=(" + F(blockBounds.min.x) + "," + F(blockBounds.min.y) + ")" +
                      " blockAabbMax=(" + F(blockBounds.max.x) + "," + F(blockBounds.max.y) + ")" +
                      " playerStart=(" + F(start.x) + "," + F(start.y) + ")" +
                      " playerFinal=(" + F(final.x) + "," + F(final.y) + ")" +
                      " maxPenetration=" + F(maxPenetration) + "m atPlayerX=" + F(worstCenter.x) +
                      " expectedStopX=" + F(expectedBlockStop) +
                      " footprintRadius=" + F(FootprintRadius) +
                      " endedInsideBlock=" + endedInsideBlock +
                      " passedThrough=" + passedThrough +
                      " zFinal=" + F(final.z));
            Debug.Log("[MotorPlayMode] COLLISION_STACK player collider=" + DescribeCollider(motor) +
                      " rigidbody=" + (motor.GetComponent<Rigidbody>() != null) +
                      " -> D-009/D-010: the motor drives a CharacterController shaped as a 0.35 m foot disc, so the block stops it one footprint radius plus skinWidth clear of the face");

            Assert.IsFalse(passedThrough, "the player must not pass through " + MeasuredBlockName + " (final x " +
                                          F(final.x) + " vs block min x " + F(blockBounds.min.x) + ")");
            Assert.IsFalse(endedInsideBlock, "the player must not end inside " + MeasuredBlockName + "'s AABB");
            Assert.AreEqual(expectedBlockStop, final.x, WallStopTolerance,
                "the footprint must stop one radius plus skinWidth east of the block face (expected " + F(expectedBlockStop) + ")");
            Assert.AreEqual(0f, final.z, "the player depth must stay exactly 0 while walking into a block");
            Assert.AreEqual(0f, motor.transform.position.z, "the player depth must stay exactly 0 on the frame after release");
        }

        [UnityTest]
        public IEnumerator WallBlocksAtArenaEdge()
        {
            yield return LoadArena();

            PlayerMotor8Way motor = FindSingleMotor();

            // Leg 1 - the brief's run: straight +X from the spawn (-3.5, -0.5) for WallWalkSeconds = 3 s. After
            // t54 the spawn lane is completely clear and 13.5 m of travel stops at x ~ 10, short of the wall, so
            // this leg only proves the capsule stays on the slab while crossing it.
            Vector3 spawnStart = motor.transform.position;
            yield return HoldKey(Key.D, WallWalkSeconds);
            Release();
            yield return null;
            Vector3 spawnEnd = motor.transform.position;

            // Leg 2 - the same run on a lane that is clear of every block. D-010 makes the footprint a 0.35 m
            // disc around the pivot, so y = -2 clears Obstacle_05 (y -3.9..-2.9) and Obstacle_02/Obstacle_06
            // (both below y = -3.6) while staying clear of the south wall at y = -7: here the east wall is what
            // ends the walk, which is the part leg 1 cannot prove.
            Vector3 laneStart = new Vector3(0f, ClearLaneY, 0f);
            Teleport(motor, laneStart);
            yield return null;
            yield return HoldKey(Key.D, WallWalkSeconds);
            Release();
            yield return null;
            Vector3 laneEnd = motor.transform.position;
            float expectedWallStop = ArenaEdgeX - FootprintRadius - SkinWidth;

            Debug.Log("[MotorPlayMode] WALL_MEASURE spawnStart=(" + F(spawnStart.x) + "," + F(spawnStart.y) + ")" +
                      " spawnEnd=(" + F(spawnEnd.x) + "," + F(spawnEnd.y) + ")" +
                      " laneStart=(" + F(laneStart.x) + "," + F(laneStart.y) + ")" +
                      " laneEnd=(" + F(laneEnd.x) + "," + F(laneEnd.y) + ")" +
                      " laneDx=" + F(laneEnd.x - laneStart.x) +
                      " floorEdgeX=" + F(ArenaEdgeX) +
                      " expectedWallStopX=" + F(expectedWallStop) +
                      " footprintRadius=" + F(FootprintRadius) +
                      " collider=" + DescribeCollider(motor) +
                      " zFinal=" + F(laneEnd.z));

            Assert.LessOrEqual(spawnEnd.x, ArenaEdgeX, "walking east from the spawn must never leave the 26 x 14 m floor");
            Assert.LessOrEqual(laneEnd.x, ArenaEdgeX, "the east wall must stop the player on the floor edge");
            Assert.Greater(laneEnd.x, ArenaEdgeX - 1.5f, "the clear-lane walk must reach the east wall instead of stopping short");
            Assert.AreEqual(expectedWallStop, laneEnd.x, WallStopTolerance,
                "the footprint must stop one radius plus skinWidth short of the wall face (expected " + F(expectedWallStop) + ")");
            Assert.AreEqual(0f, laneEnd.z, "the player depth must stay exactly 0 against the wall");
        }

        [UnityTest]
        public IEnumerator VisualStandsOnFeet()
        {
            yield return LoadArena();

            PlayerMotor8Way motor = FindSingleMotor();

            CharacterController controller = motor.GetComponent<CharacterController>();
            Assert.IsNotNull(controller, PlayerObjectName + " must carry a CharacterController (D-009)");

            Transform visual = motor.transform.Find(VisualChildName);
            Assert.IsNotNull(visual, PlayerObjectName + " must have a '" + VisualChildName + "' child holding the greybox mesh (D-010)");

            Renderer visualRenderer = visual.GetComponent<Renderer>();
            Assert.IsNotNull(visualRenderer, VisualChildName + " has no Renderer");
            Assert.IsNull(motor.GetComponent<Renderer>(),
                "the greybox mesh must not sit on the Player pivot itself - it belongs on the " + VisualChildName + " child (D-010)");

            Vector3 feet = motor.transform.position;
            Bounds bounds = visualRenderer.bounds;
            float offset = bounds.center.y - feet.y;

            Debug.Log("[MotorPlayMode] CONTROLLER radius=" + F(controller.radius) +
                      " height=" + F(controller.height) +
                      " center=(" + F(controller.center.x) + "," + F(controller.center.y) + "," + F(controller.center.z) + ")" +
                      " feetY=" + F(feet.y));
            Debug.Log("[MotorPlayMode] VISUAL bounds y=[" + F(bounds.min.y) + "," + F(bounds.max.y) + "]" +
                      " collider scaleY=" + F(motor.transform.localScale.y) +
                      " visualLocalY=" + F(visual.localPosition.y) +
                      " offset=" + F(offset) +
                      " rendererOnPivot=" + (motor.GetComponent<Renderer>() != null));

            Assert.AreEqual(FootprintRadius, controller.radius, 1e-4f, "D-010: the footprint radius must be 0.35 m");
            Assert.AreEqual(2f * FootprintRadius, controller.height, 1e-3f, "D-010: height 0.70 m makes the XY cross-section a circle");
            Assert.AreEqual(0f, controller.center.y, 1e-4f, "D-010: the footprint is centred on the foot pivot");
            Assert.AreEqual(VisualOffset, offset, VisualOffsetTolerance,
                "the greybox mesh must stand 1 m above the foot pivot, i.e. on the feet (D-010)");
            Assert.AreEqual(0f, bounds.min.y - feet.y, VisualOffsetTolerance,
                "the soles of the mesh must sit on the pivot instead of hanging around it");
            yield return null;
        }

        private static IEnumerator LoadArena()
        {
            SceneManager.LoadScene(ArenaSceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;

            Assert.IsTrue(SceneManager.GetActiveScene().IsValid(), ArenaSceneName + " did not load");
            Assert.AreEqual(ArenaSceneName, SceneManager.GetActiveScene().name, "expected " + ArenaSceneName + " to be the active scene");
        }

        /// <summary>
        /// Moves an actor that is driven by a CharacterController. Assigning transform.position while the
        /// controller is enabled is undone by the next Move(), because the controller keeps its own physics
        /// position, so the controller is toggled off for the assignment.
        /// </summary>
        private static void Teleport(PlayerMotor8Way motor, Vector3 position)
        {
            CharacterController controller = motor.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            motor.transform.position = position;

            if (controller != null)
                controller.enabled = true;

            Physics.SyncTransforms();
        }

        private static PlayerMotor8Way FindSingleMotor()
        {
            PlayerMotor8Way[] motors = UnityEngine.Object.FindObjectsByType<PlayerMotor8Way>(FindObjectsInactive.Exclude);
            Assert.AreEqual(1, motors.Length, "expected exactly one PlayerMotor8Way in " + ArenaSceneName);
            return motors[0];
        }

        private static string DescribeCollider(PlayerMotor8Way motor)
        {
            CharacterController controller = motor.GetComponent<CharacterController>();
            if (controller != null)
            {
                return "CharacterController(radius=" + F(controller.radius) + ", height=" + F(controller.height) +
                       ", center=(" + F(controller.center.x) + "," + F(controller.center.y) + "," + F(controller.center.z) + "))";
            }

            CapsuleCollider capsule = motor.GetComponent<CapsuleCollider>();
            if (capsule == null)
            {
                Collider any = motor.GetComponent<Collider>();
                return any == null ? "<none>" : any.GetType().Name;
            }

            return "CapsuleCollider(radius=" + F(capsule.radius) + ", height=" + F(capsule.height) + ")";
        }

        /// <summary>
        /// The actor's collision footprint as an AABB on the gameplay plane. D-010 makes the body a disc of
        /// radius 0.35 centred on the pivot, so the footprint is a 2r x 2r square there - deliberately NOT the
        /// 2 m greybox mesh, whose upper body is allowed to overlap a block's footprint.
        /// </summary>
        private static Bounds FootprintBounds(PlayerMotor8Way motor)
        {
            CharacterController controller = motor.GetComponent<CharacterController>();
            Vector3 centre = motor.transform.position;
            float radius = FootprintRadius;

            if (controller != null)
            {
                centre += motor.transform.rotation * controller.center;
                radius = controller.radius;
            }

            return new Bounds(new Vector3(centre.x, centre.y, 0f), new Vector3(radius * 2f, radius * 2f, 0.01f));
        }

        private static float PenetrationDepth(Bounds player, Bounds block)
        {
            float overlapX = Mathf.Min(player.max.x, block.max.x) - Mathf.Max(player.min.x, block.min.x);
            float overlapY = Mathf.Min(player.max.y, block.max.y) - Mathf.Max(player.min.y, block.min.y);
            if (overlapX <= 0f || overlapY <= 0f)
                return 0f;

            return Mathf.Min(overlapX, overlapY);
        }

        private static string F(float value)
        {
            return value.ToString("F3", CultureInfo.InvariantCulture);
        }

        private IEnumerator HoldKey(Key key, float seconds)
        {
            KeyboardState heldState = new KeyboardState(key);
            float endTime = Time.time + seconds;
            while (Time.time < endTime)
            {
                InputSystem.QueueStateEvent(_keyboard, heldState);
                InputSystem.Update();
                yield return null;
            }
        }

        private static IEnumerator ProbeMotor(PlayerMotor8Way motor, string label)
        {
            for (int frame = 0; frame < 3; frame++)
            {
                Keyboard keyboard = Keyboard.current;
                Debug.Log("[MotorPlayMode] PROBE " + label + " frame=" + Time.frameCount +
                          " dt=" + F(Time.deltaTime) +
                          " keyboard=" + (keyboard == null ? "<null>" : keyboard.name) +
                          " wPressed=" + (keyboard != null && keyboard.wKey.isPressed) +
                          " hasInput=" + motor.HasInput +
                          " inputDir=(" + F(motor.InputDirection.x) + "," + F(motor.InputDirection.y) + ")" +
                          " speed=" + F(motor.CurrentSpeed) +
                          " pos=(" + F(motor.transform.position.x) + "," + F(motor.transform.position.y) + ")");
                yield return null;
            }
        }

        private void Press(Key key)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(key));
            InputSystem.Update();
        }

        private void Release()
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            InputSystem.Update();
        }
    }
}
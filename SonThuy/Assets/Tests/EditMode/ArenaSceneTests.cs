using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonThuy.Tests
{
    /// <summary>
    /// Greybox arena checks for the Phase 1 arena (Arena_03).
    ///
    /// Axis note: the arena is authored on the world XY plane because PlayerMotor8Way pins every
    /// actor to z = lockedZ (0) and CameraRig3Quarter looks straight down -Z; the "3/4" read comes
    /// from the eight-way sprite art (D-004), not from a tilted camera (D-001). The 26 x 14 m
    /// footprint therefore spans world X (26) and world Y (14). The floor slab is authored with its
    /// 14 m extent on local Z and rotated 90 degrees about X, so both the authored local Z and the
    /// world Y extent are 14.
    ///
    /// CameraRig3Quarter and PlayerMotor8Way live in Assembly-CSharp (no asmdef), and an asmdef
    /// cannot reference the predefined assemblies, so those components are matched by type name.
    /// </summary>
    public class ArenaSceneTests
    {
        private const string ArenaScenePath = "Assets/Scenes/Arena_03.unity";
        private const string EncounterScenePath = "Assets/Scenes/Encounter01.unity";
        private const string CameraRigTypeName = "CameraRig3Quarter";
        private const string PlayerMotorTypeName = "PlayerMotor8Way";
        private const string FloorObjectName = "ArenaFloor";
        private const string PlayerObjectName = "Player";
        private const string ObstacleNamePrefix = "Obstacle_";

        private const float FootprintTolerance = 0.2f;
        private const float ValueTolerance = 0.01f;
        // t54: the floor grew to 26 m on world X so the 16:9 orthographic frame
        // (2 * 7 * 16/9 = 24.889 m wide) fits inside it with 0.556 m of slack per side. The camera clamp
        // may only spend that slack, otherwise the black void outside the slab shows at the window edge.
        private const float ArenaWidth = 26f;
        private const float ArenaDepth = 14f;
        private const float ArenaHalfWidth = ArenaWidth * 0.5f;
        private const float ArenaHalfDepth = ArenaDepth * 0.5f;
        private const float WallFullWidth = 26.5f;
        private const float WallThickness = 0.5f;
        private const float ReferenceAspect = 16f / 9f;
        private const float MinClearance = 0.55f;
        private const float CentreLaneHalfHeight = 2f;
        private const string WallWestName = "Wall_West";
        private const string WallEastName = "Wall_East";
        private const string WallNorthName = "Wall_North";
        private const string WallSouthName = "Wall_South";
        private const string DummyObjectName = "Dummy_01";
        private const string ThuyBinhObjectName = "ThuyBinh_01";
        private const string ThuyXaObjectName = "ThuyXa_01";
        private const float ExpectedOrthographicSize = 7f;
        private const int ExpectedMinimumObstacles = 4;
        private const float MinObstacleHeight = 1f;
        private const float MaxObstacleHeight = 3f;

        private Scene _arena;
        private bool _openFailed;
        private string _openError;

        [OneTimeSetUp]
        public void OpenArenaScene()
        {
            try
            {
                _arena = EditorSceneManager.OpenScene(ArenaScenePath, OpenSceneMode.Single);
            }
            catch (Exception exception)
            {
                _openFailed = true;
                _openError = exception.Message;
            }
        }

        [Test]
        public void ArenaScene_Opens()
        {
            Assert.IsFalse(_openFailed, "EditorSceneManager.OpenScene threw: " + _openError);
            Assert.IsTrue(_arena.IsValid(), "Scene " + ArenaScenePath + " did not open");
            Assert.AreEqual(ArenaScenePath, _arena.path, "opened scene path");
            Assert.Greater(_arena.rootCount, 0, "opened scene has no root objects");
        }

        [Test]
        public void CameraRig_IsSingularOrthographicAtSizeSeven()
        {
            EnsureArenaSceneOpen();

            List<Component> rigs = FindComponentsByTypeName(CameraRigTypeName);
            Assert.AreEqual(1, rigs.Count, "expected exactly one " + CameraRigTypeName + " in " + ArenaScenePath);

            Component rig = rigs[0];
            Camera camera = rig.GetComponent<Camera>();
            Assert.IsNotNull(camera, "the rig GameObject has no Camera component");
            Assert.IsTrue(camera.orthographic, "the arena camera must be orthographic");
            Assert.AreEqual(ExpectedOrthographicSize, camera.orthographicSize, ValueTolerance, "camera orthographic size");
            Assert.AreEqual("MainCamera", rig.gameObject.tag, "the rig must own the MainCamera tag");

            SerializedObject serializedRig = new SerializedObject(rig);
            SerializedProperty sizeField = serializedRig.FindProperty("orthographicSize");
            Assert.IsNotNull(sizeField, CameraRigTypeName + " has no serialized orthographicSize field");
            Assert.AreEqual(ExpectedOrthographicSize, sizeField.floatValue, ValueTolerance, "rig orthographicSize field");
        }

        [Test]
        public void Floor_HasArenaFootprintTwentySixByFourteen()
        {
            EnsureArenaSceneOpen();

            GameObject floor = FindSingleGameObject(FloorObjectName);
            MeshFilter meshFilter = floor.GetComponent<MeshFilter>();
            Assert.IsNotNull(meshFilter, FloorObjectName + " has no MeshFilter");
            Assert.IsNotNull(meshFilter.sharedMesh, FloorObjectName + " has no mesh assigned");

            Renderer renderer = floor.GetComponent<Renderer>();
            Assert.IsNotNull(renderer, FloorObjectName + " has no Renderer");

            Bounds worldBounds = renderer.bounds;
            Assert.AreEqual(ArenaWidth, worldBounds.size.x, FootprintTolerance, "arena width on world X (26 m after t54; GDD 7.1 had 20 m)");
            Assert.AreEqual(ArenaDepth, worldBounds.size.y, FootprintTolerance, "arena depth on world Y (GDD 7.1: 14 m)");
            Assert.AreEqual(0f, worldBounds.center.x, FootprintTolerance, "the floor must stay centred on the world origin in X");
            Assert.AreEqual(ArenaDepth, floor.transform.localScale.z, FootprintTolerance, "authored 14 m extent on local Z");
        }

        [Test]
        public void Obstacles_AtLeastFourBlocksBetweenOneAndThreeMeters()
        {
            EnsureArenaSceneOpen();

            List<GameObject> obstacles = FindGameObjectsByPrefix(ObstacleNamePrefix);
            Assert.GreaterOrEqual(obstacles.Count, ExpectedMinimumObstacles,
                "greybox arena needs at least " + ExpectedMinimumObstacles + " obstacle blocks");

            foreach (GameObject obstacle in obstacles)
            {
                Collider collider = obstacle.GetComponent<Collider>();
                Assert.IsNotNull(collider, obstacle.name + " has no Collider");
                Assert.IsNotNull(obstacle.GetComponent<Renderer>(), obstacle.name + " has no Renderer");

                float height = obstacle.transform.lossyScale.y;
                Assert.GreaterOrEqual(height, MinObstacleHeight - ValueTolerance, obstacle.name + " is shorter than 1 m");
                Assert.LessOrEqual(height, MaxObstacleHeight + ValueTolerance, obstacle.name + " is taller than 3 m");
            }
        }

        [Test]
        public void Walls_SitOnTheTwentySixMetreEdge()
        {
            EnsureArenaSceneOpen();

            Bounds west = ColliderBoundsOf(WallWestName);
            Bounds east = ColliderBoundsOf(WallEastName);
            Bounds north = ColliderBoundsOf(WallNorthName);
            Bounds south = ColliderBoundsOf(WallSouthName);

            Assert.AreEqual(-ArenaHalfWidth, west.max.x, ValueTolerance,
                WallWestName + " inner face must sit on the floor edge x = -" + ArenaHalfWidth);
            Assert.AreEqual(ArenaHalfWidth, east.min.x, ValueTolerance,
                WallEastName + " inner face must sit on the floor edge x = " + ArenaHalfWidth);
            Assert.AreEqual(-ArenaHalfDepth, south.max.y, ValueTolerance,
                WallSouthName + " inner face must sit on the floor edge y = -" + ArenaHalfDepth);
            Assert.AreEqual(ArenaHalfDepth, north.min.y, ValueTolerance,
                WallNorthName + " inner face must sit on the floor edge y = " + ArenaHalfDepth);

            // The two long walls are 0.5 m wider than the floor so neither corner can show a gap.
            Assert.GreaterOrEqual(south.size.x, WallFullWidth - FootprintTolerance,
                WallSouthName + " is too short to cover both floor corners");
            Assert.GreaterOrEqual(north.size.x, WallFullWidth - FootprintTolerance,
                WallNorthName + " is too short to cover both floor corners");
            Assert.AreEqual(WallThickness, west.size.x, FootprintTolerance, WallWestName + " thickness on world X");
            Assert.AreEqual(WallThickness, south.size.y, FootprintTolerance, WallSouthName + " thickness on world Y");
        }

        [Test]
        public void CameraClamp_KeepsTheOrthographicFrameInsideTheFloor()
        {
            EnsureArenaSceneOpen();

            List<Component> rigs = FindComponentsByTypeName(CameraRigTypeName);
            Assert.AreEqual(1, rigs.Count, "expected exactly one " + CameraRigTypeName + " in " + ArenaScenePath);

            Component rig = rigs[0];
            Camera camera = rig.GetComponent<Camera>();
            Assert.IsNotNull(camera, "the rig GameObject has no Camera component");

            SerializedObject serializedRig = new SerializedObject(rig);
            SerializedProperty clamp = serializedRig.FindProperty("clampToBounds");
            SerializedProperty minimum = serializedRig.FindProperty("boundsMin");
            SerializedProperty maximum = serializedRig.FindProperty("boundsMax");
            Assert.IsNotNull(clamp, CameraRigTypeName + " has no serialized clampToBounds field");
            Assert.IsNotNull(minimum, CameraRigTypeName + " has no serialized boundsMin field");
            Assert.IsNotNull(maximum, CameraRigTypeName + " has no serialized boundsMax field");

            float frameHalfWidth = camera.orthographicSize * ReferenceAspect;
            float frameHalfHeight = camera.orthographicSize;
            float slackX = ArenaHalfWidth - frameHalfWidth;
            float slackY = ArenaHalfDepth - frameHalfHeight;

            Vector2 min = minimum.vector2Value;
            Vector2 max = maximum.vector2Value;
            float reachX = Mathf.Max(Mathf.Abs(min.x), Mathf.Abs(max.x));
            float reachY = Mathf.Max(Mathf.Abs(min.y), Mathf.Abs(max.y));

            Debug.Log("[ArenaSceneTests] CAMERA_CLAMP clamp=" + clamp.boolValue +
                      " boundsMin=(" + F(min.x) + "," + F(min.y) + ")" +
                      " boundsMax=(" + F(max.x) + "," + F(max.y) + ")" +
                      " frameHalf=" + F(frameHalfWidth) + "x" + F(frameHalfHeight) +
                      " slack=" + F(slackX) + "x" + F(slackY) +
                      " reach=" + F(reachX) + "x" + F(reachY));

            // t54: with the frame wider than tall the clamp is what keeps the void off screen, so it must be on
            // and it may only drift as far as the slack between the frame and the slab allows.
            Assert.IsTrue(clamp.boolValue, "t54: clampToBounds must be on, otherwise the camera follows the player off the slab");
            Assert.LessOrEqual(reachX, slackX + ValueTolerance,
                "the clamp must stay inside the frame slack on X: reach=" + F(reachX) + " slack=" + F(slackX));
            Assert.LessOrEqual(reachY, slackY + ValueTolerance,
                "the frame is exactly as tall as the floor, so the clamp must pin Y: reach=" + F(reachY) + " slack=" + F(slackY));
            Assert.LessOrEqual(min.x, max.x, "boundsMin.x must not exceed boundsMax.x");
            Assert.LessOrEqual(min.y, max.y, "boundsMin.y must not exceed boundsMax.y");
        }

        [Test]
        public void Obstacles_AreSpreadAcrossTheFloor_WithoutSealingTheCentreLane()
        {
            EnsureArenaSceneOpen();

            Bounds floor = RendererBoundsOf(FloorObjectName);
            List<GameObject> obstacles = FindGameObjectsByPrefix(ObstacleNamePrefix);
            Assert.GreaterOrEqual(obstacles.Count, ExpectedMinimumObstacles,
                "greybox arena needs at least " + ExpectedMinimumObstacles + " obstacle blocks");

            List<Bounds> boxes = new List<Bounds>();
            foreach (GameObject obstacle in obstacles)
            {
                Bounds box = ColliderBoundsOf(obstacle.name);
                boxes.Add(box);

                Assert.GreaterOrEqual(box.min.x, floor.min.x + MinClearance - ValueTolerance,
                    obstacle.name + " is closer than " + MinClearance + " m to " + WallWestName);
                Assert.LessOrEqual(box.max.x, floor.max.x - MinClearance + ValueTolerance,
                    obstacle.name + " is closer than " + MinClearance + " m to " + WallEastName);
                Assert.GreaterOrEqual(box.min.y, floor.min.y + MinClearance - ValueTolerance,
                    obstacle.name + " is closer than " + MinClearance + " m to " + WallSouthName);
                Assert.LessOrEqual(box.max.y, floor.max.y - MinClearance + ValueTolerance,
                    obstacle.name + " is closer than " + MinClearance + " m to " + WallNorthName);

                Assert.IsTrue(box.max.y <= -CentreLaneHalfHeight + ValueTolerance || box.min.y >= CentreLaneHalfHeight - ValueTolerance,
                    obstacle.name + " pokes into the straight central lane |y| <= " + CentreLaneHalfHeight + " m");
            }

            for (int i = 0; i < boxes.Count; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                {
                    float gap = GapBetween(boxes[i], boxes[j]);
                    Assert.GreaterOrEqual(gap, MinClearance - ValueTolerance,
                        obstacles[i].name + " and " + obstacles[j].name + " are only " + gap.ToString("F2") +
                        " m apart (needs " + MinClearance + " m)");
                }
            }

            // No actor may spawn inside a block (the player must be able to step out of every spawn).
            List<string> actorNames = new List<string> { PlayerObjectName, DummyObjectName, ThuyBinhObjectName, ThuyXaObjectName };
            foreach (string actorName in actorNames)
            {
                Bounds actor = ColliderBoundsOf(actorName);
                for (int i = 0; i < boxes.Count; i++)
                {
                    float gap = GapBetween(actor, boxes[i]);
                    Assert.GreaterOrEqual(gap, 0.4f - ValueTolerance,
                        actorName + " spawns only " + gap.ToString("F2") + " m from " + obstacles[i].name);
                }
            }

            Debug.Log("[ArenaSceneTests] OBSTACLE_SPREAD count=" + boxes.Count +
                      " floor=" + F(floor.size.x) + "x" + F(floor.size.y) +
                      " centreLaneFree=" + true +
                      " minBlockGap=" + F(MinPairGap(boxes)));
        }

        [Test]
        public void Player_HasPlayerMotorAndCollider()
        {
            EnsureArenaSceneOpen();

            List<Component> motors = FindComponentsByTypeName(PlayerMotorTypeName);
            Assert.AreEqual(1, motors.Count, "expected exactly one " + PlayerMotorTypeName + " so the camera target is unambiguous");

            GameObject player = FindSingleGameObject(PlayerObjectName);
            Assert.AreSame(player, motors[0].gameObject, "the motor must live on the Player object");
            Assert.IsNotNull(player.GetComponent<Collider>(), PlayerObjectName + " has no Collider");
            // D-010: the pivot is the feet and the collision shape is a foot disc, so the greybox mesh lives on
            // the Visual child (1 m up) instead of on the Player object itself.
            Renderer visual = player.GetComponentInChildren<Renderer>();
            Assert.IsNotNull(visual, PlayerObjectName + " has no Renderer (greybox proxy) on itself or its Visual child");
            Assert.AreEqual(1f, visual.bounds.center.y - player.transform.position.y, 0.05f,
                "the greybox mesh must stand on the foot pivot, i.e. 1 m above the collider origin (D-010)");
            Assert.AreEqual(0f, player.transform.position.z, ValueTolerance, "the player must start on the locked gameplay plane");
        }

        [Test]
        public void ArenaScene_IsRegisteredInBuildSettings()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            int index = Array.FindIndex(scenes, scene => scene.path == ArenaScenePath);
            Assert.GreaterOrEqual(index, 0, ArenaScenePath + " is missing from EditorBuildSettings.scenes");
            Assert.IsTrue(scenes[index].enabled, ArenaScenePath + " is disabled in the build scene list");
        }

        [Test]
        public void EncounterScene_StaysTheFirstBuildScene()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            Assert.Greater(scenes.Length, 0, "EditorBuildSettings.scenes is empty");
            Assert.AreEqual(EncounterScenePath, scenes[0].path, "Encounter01 must stay at build index 0");
            Assert.IsTrue(scenes[0].enabled, "the build index 0 scene is disabled");
        }

        private Bounds ColliderBoundsOf(string objectName)
        {
            GameObject target = FindSingleGameObject(objectName);
            Collider collider = target.GetComponent<Collider>();
            Assert.IsNotNull(collider, objectName + " has no Collider");
            return collider.bounds;
        }

        private Bounds RendererBoundsOf(string objectName)
        {
            GameObject target = FindSingleGameObject(objectName);
            Renderer renderer = target.GetComponent<Renderer>();
            Assert.IsNotNull(renderer, objectName + " has no Renderer");
            return renderer.bounds;
        }

        private static float GapBetween(Bounds left, Bounds right)
        {
            float gapX = Mathf.Max(0f, Mathf.Max(left.min.x - right.max.x, right.min.x - left.max.x));
            float gapY = Mathf.Max(0f, Mathf.Max(left.min.y - right.max.y, right.min.y - left.max.y));
            return Mathf.Max(gapX, gapY);
        }

        private static float MinPairGap(List<Bounds> boxes)
        {
            float smallest = float.PositiveInfinity;
            for (int i = 0; i < boxes.Count; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                    smallest = Mathf.Min(smallest, GapBetween(boxes[i], boxes[j]));
            }

            return boxes.Count < 2 ? 0f : smallest;
        }

        private static string F(float value)
        {
            return value.ToString("F3");
        }

        private void EnsureArenaSceneOpen()
        {
            Assert.IsFalse(_openFailed, "EditorSceneManager.OpenScene threw: " + _openError);
            Assert.IsTrue(_arena.IsValid(), "Scene " + ArenaScenePath + " is not open");
        }

        private List<Component> FindComponentsByTypeName(string typeName)
        {
            List<Component> found = new List<Component>();
            foreach (GameObject root in _arena.GetRootGameObjects())
            {
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component != null && component.GetType().Name == typeName)
                        found.Add(component);
                }
            }

            return found;
        }

        private GameObject FindSingleGameObject(string objectName)
        {
            GameObject match = null;
            foreach (GameObject root in _arena.GetRootGameObjects())
            {
                foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
                {
                    if (candidate.name != objectName)
                        continue;

                    Assert.IsNull(match, "more than one GameObject named " + objectName + " in " + ArenaScenePath);
                    match = candidate.gameObject;
                }
            }

            Assert.IsNotNull(match, "no GameObject named " + objectName + " in " + ArenaScenePath);
            return match;
        }

        private List<GameObject> FindGameObjectsByPrefix(string namePrefix)
        {
            List<GameObject> found = new List<GameObject>();
            foreach (GameObject root in _arena.GetRootGameObjects())
            {
                foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
                {
                    if (candidate.name.StartsWith(namePrefix, StringComparison.Ordinal))
                        found.Add(candidate.gameObject);
                }
            }

            return found;
        }
    }
}

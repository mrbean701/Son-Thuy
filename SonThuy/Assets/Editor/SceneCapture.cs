using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Batchmode screenshot proof for the Phase 1 greybox arena.
///
/// The project ships URP with the 2D renderer (Assets/Settings/Renderer2D.asset is the only renderer
/// in Assets/Settings/UniversalRP.asset), so this tool captures the same frame across a 2x2 matrix and
/// measures every image instead of eyeballing it:
///   A. shipped pipeline (Renderer2D) + the scene's own URP/Lit materials
///   B. shipped pipeline (Renderer2D) + temporary URP/Unlit colours
///   C. Universal 3D renderer (Assets/Settings/Preview3D_URP.asset) + the scene's own materials
///   D. Universal 3D renderer + temporary URP/Unlit colours
/// A warm-up frame is rendered and discarded first so a first-frame artefact cannot be mistaken for
/// the pipeline's normal output. Nothing here is written to the scene or any asset: the pipeline is
/// swapped on QualitySettings/GraphicsSettings in memory and the temporary materials are destroyed.
/// </summary>
public static class SceneCapture
{
    private const string ScenePath = "Assets/Scenes/Arena_03.unity";
    private const string OutDir = "C:/Users/thang/AppData/Local/Temp";
    private const string CanonicalPng = OutDir + "/team-unity-dev-t18-arena.png";
    private const string T23Png = OutDir + "/team-unity-dev-t23-arena.png";
    private const string T26Png = OutDir + "/team-unity-dev-t26-arena.png";
    private const string T28Png = OutDir + "/team-unity-dev-t28-arena.png";
    private const string T30BeforePng = OutDir + "/team-unity-dev-t30-before.png";
    private const string T30AfterPng = OutDir + "/team-unity-dev-t30-after.png";
    private const string T31ArenaPng = OutDir + "/team-unity-dev-t31-arena.png";
    private const string T31EditModeFlashPng = OutDir + "/team-unity-dev-t31-editmode-flash.png";
    private const string T31PlayModePng = OutDir + "/team-unity-dev-t31-playmode-hit.png";
    private const string T32HurtPng = OutDir + "/team-unity-dev-t32-hurt.png";
    private const string T34DashPng = OutDir + "/team-unity-dev-t34-dash.png";
    private const string T34DashBeforePng = OutDir + "/team-unity-dev-t34-dash-before.png";
    private const string T36SkillPng = OutDir + "/team-unity-dev-t36-skill.png";
    private const string T38ArenaPng = OutDir + "/team-unity-dev-t38-arena.png";
    private const string T38TelegraphPng = OutDir + "/team-unity-dev-t38-telegraph.png";
    private const string T43TelegraphPng = OutDir + "/team-unity-dev-t43-telegraph.png";
    private const string T43BoltPng = OutDir + "/team-unity-dev-t43-bolt.png";
    private const string T54WestPng = OutDir + "/team-unity-dev-t54-west.png";
    private const string T54MidPng = OutDir + "/team-unity-dev-t54-mid.png";
    private const string T54EastPng = OutDir + "/team-unity-dev-t54-east.png";

    // t54: an 8 px band along each frame edge, and the "void" predicate. The slab is a mid grey-blue, so a pixel
    // whose three channels sum to <= 30 can only be the camera's solid clear colour showing past the slab edge.
    private const int VoidEdgePixels = 8;
    private const int VoidDarkThreshold = 30;
    private const int Width = 1280;
    private const int Height = 720;

    private const float CameraDistance = 20f;
    private const float OrthographicSize = 7f;

    [MenuItem("Tools/Son Thuy/Capture Arena Screenshot")]
    public static void CaptureArena()
    {
        List<Attempt> attempts = new List<Attempt>();
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceName +
                      "' colorSpace=" + QualitySettings.activeColorSpace + " unity=" + Application.unityVersion +
                      " shippedPipeline=" + DescribePipeline(QualitySettings.renderPipeline));

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);
            List<Renderer> renderers = CollectRenderers(scene);
            Debug.Log("[SceneCapture] scene='" + ScenePath + "' rootObjects=" + scene.rootCount +
                      " camera='" + camera.name + "' pos=" + camera.transform.position +
                      " ortho=" + camera.orthographic + " size=" + camera.orthographicSize +
                      " bg=" + camera.backgroundColor + " renderers=" + renderers.Count);

            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.Create();
            Color background = camera.backgroundColor;

            RenderPipelineAsset shippedPipeline = QualitySettings.renderPipeline;
            RenderPipelineAsset shippedDefault = GraphicsSettings.defaultRenderPipeline;

            // Discard one frame so a cold GPU/RP first frame cannot be reported as the normal output.
            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] warm-up (discarded) " + warmUp.ToReport());

            // A
            attempts.Add(Record("A shipped-pipeline + scene-materials", DescribePipeline(shippedPipeline),
                Shoot(camera, rt, background, OutDir + "/team-unity-dev-t18-arena-A-shipped-lit.png")));

            // B: the fix the brief prescribes - URP/Unlit colours, still on the shipped pipeline
            List<Material> originals = SwapToUnlit(renderers);
            try
            {
                attempts.Add(Record("B shipped-pipeline + URP/Unlit", DescribePipeline(shippedPipeline),
                    Shoot(camera, rt, background, OutDir + "/team-unity-dev-t18-arena-B-shipped-unlit.png")));
            }
            finally
            {
                RestoreMaterials(renderers, originals);
            }

            // C + D: swap only the render pipeline, in memory, to the bundled Universal 3D asset
            RenderPipelineAsset preview3D = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Preview3D_URP.asset");
            if (preview3D == null)
                throw new InvalidOperationException("Assets/Settings/Preview3D_URP.asset not found");

            QualitySettings.renderPipeline = preview3D;
            GraphicsSettings.defaultRenderPipeline = preview3D;
            try
            {
                Shoot(camera, rt, background, null); // warm frame for the newly selected pipeline

                attempts.Add(Record("C universal-3d + scene-materials", DescribePipeline(preview3D),
                    Shoot(camera, rt, background, OutDir + "/team-unity-dev-t18-arena-C-universal-lit.png")));

                List<Material> unlitOriginals = SwapToUnlit(renderers);
                try
                {
                    attempts.Add(Record("D universal-3d + URP/Unlit", DescribePipeline(preview3D),
                        Shoot(camera, rt, background, CanonicalPng)));
                }
                finally
                {
                    RestoreMaterials(renderers, unlitOriginals);
                }
            }
            finally
            {
                QualitySettings.renderPipeline = shippedPipeline;
                GraphicsSettings.defaultRenderPipeline = shippedDefault;
                camera.targetTexture = null;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }

            StringBuilder table = new StringBuilder();
            foreach (Attempt attempt in attempts)
                table.AppendLine(attempt.Shot.ToReport());

            Attempt chosen = attempts[attempts.Count - 1];
            Debug.Log("[SceneCapture] CAPTURE_RESULT exit=0 canonical=" + CanonicalPng + " bytes=" + chosen.Shot.Bytes +
                      "\n" + table);
            exitCode = 0;
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// Applies the greybox material fix the brief prescribes and captures the shipped state in one run:
    /// the scene's URP/Lit materials are what makes the blocks invisible under the project's Renderer2D
    /// pipeline, so this creates two URP/Unlit greybox materials, points the floor and the blocks at them,
    /// saves the scene, then shoots the frame with no in-memory overrides at all.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Fix Greybox Materials And Capture")]
    public static void FixAndCapture()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] FIX device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceName +
                      "' colorSpace=" + QualitySettings.activeColorSpace +
                      " shippedPipeline=" + DescribePipeline(QualitySettings.renderPipeline));

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);
            List<Renderer> renderers = CollectRenderers(scene);

            if (!AssetDatabase.IsValidFolder("Assets/Materials/Greybox"))
                AssetDatabase.CreateFolder("Assets/Materials", "Greybox");

            Material floorMaterial = CreateOrLoadUnlit("Assets/Materials/Greybox/ST_GreyboxFloor.mat", new Color(0.30f, 0.33f, 0.38f));
            Material blockMaterial = CreateOrLoadUnlit("Assets/Materials/Greybox/ST_GreyboxBlock.mat", new Color(0.85f, 0.40f, 0.18f));

            int floors = 0, blocks = 0, untouched = 0;
            foreach (Renderer renderer in renderers)
            {
                string objectName = renderer.gameObject.name;
                if (objectName.StartsWith("ArenaFloor", StringComparison.Ordinal))
                {
                    renderer.sharedMaterial = floorMaterial;
                    floors++;
                }
                else if (objectName.StartsWith("Obstacle_", StringComparison.Ordinal) ||
                         objectName.StartsWith("Player", StringComparison.Ordinal))
                {
                    renderer.sharedMaterial = blockMaterial;
                    blocks++;
                }
                else
                {
                    untouched++;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[SceneCapture] FIX materials floor='" + AssetDatabase.GetAssetPath(floorMaterial) + "' block='" +
                      AssetDatabase.GetAssetPath(blockMaterial) + "' rewritten floors=" + floors + " blocks=" + blocks +
                      " untouched=" + untouched + " sceneSaved=" + saved);

            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] FIX warm-up (discarded) " + warmUp.ToReport());

            Shots shipped = Shoot(camera, rt, background, CanonicalPng);
            Shots again = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] FIX SHIPPED " + shipped.ToReport());
            Debug.Log("[SceneCapture] FIX stable=" + (Math.Abs(again.NonBackground - shipped.NonBackground) <= 1) +
                      " frame2 " + again.ToReport());

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            exitCode = File.Exists(CanonicalPng) ? 0 : 1;
            Debug.Log("[SceneCapture] FIX_RESULT exit=" + exitCode + " png=" + CanonicalPng + " bytes=" + shipped.Bytes +
                      " nonBackground=" + shipped.NonBackground + "/" + shipped.Total +
                      " distinctColours=" + shipped.DistinctColours + " sceneSaved=" + saved);
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] FIX FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// Shoots the scene exactly as authored - no pipeline swap, no material override - and logs the
    /// world coordinates, material names and AABB gaps so a spawn clearance can be checked from the
    /// log instead of by eye alone. Used for the t23 arena pass (player colour + spawn clearance).
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture Arena As Authored")]
    public static void CaptureAsAuthored()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T23 device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceName +
                      "' colorSpace=" + QualitySettings.activeColorSpace +
                      " pipeline=" + DescribePipeline(QualitySettings.renderPipeline));

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = null;
            List<GameObject> obstacles = new List<GameObject>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
                {
                    if (candidate.name == "Player")
                        player = candidate.gameObject;
                    else if (candidate.name.StartsWith("Obstacle_", StringComparison.Ordinal))
                        obstacles.Add(candidate.gameObject);
                }
            }

            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            obstacles.Sort((left, right) => string.CompareOrdinal(left.name, right.name));

            Bounds playerBounds = RendererBounds(player);
            Debug.Log("[SceneCapture] T23 PLAYER pos=" + Format(player.transform.position) +
                      " material=" + MaterialName(player) + " boundsCenter=" + Format(playerBounds.center) +
                      " boundsSize=" + Format(playerBounds.size));

            float minGap = float.MaxValue;
            foreach (GameObject obstacle in obstacles)
            {
                Bounds bounds = RendererBounds(obstacle);
                float gap = GapBetween(playerBounds, bounds);
                minGap = Mathf.Min(minGap, gap);
                Debug.Log("[SceneCapture] T23 OBSTACLE name=" + obstacle.name +
                          " pos=" + Format(obstacle.transform.position) +
                          " scale=" + Format(obstacle.transform.lossyScale) +
                          " material=" + MaterialName(obstacle) +
                          " gapToPlayer=" + gap.ToString("F2") + "m");
            }

            Debug.Log("[SceneCapture] T23 obstacleCount=" + obstacles.Count + " minGap=" + minGap.ToString("F2") +
                      "m clearanceOk=" + (minGap >= 1f));

            // 4x MSAA keeps the capsule/block silhouettes readable at 1280x720; it only affects the
            // capture, never the scene, the materials or the pipeline used for gameplay.
            camera.allowMSAA = true;
            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T23 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);
            Shots shot = Shoot(camera, rt, background, T23Png);
            Shots repeat = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T23 SHIPPED " + shot.ToReport());
            Debug.Log("[SceneCapture] T23 stable=" + (Math.Abs(repeat.NonBackground - shot.NonBackground) <= 1));

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            exitCode = File.Exists(T23Png) ? 0 : 1;
            Debug.Log("[SceneCapture] T23_RESULT exit=" + exitCode + " png=" + T23Png + " bytes=" + shot.Bytes +
                      " meanRGB=" + shot.MeanRed.ToString("F1") + "," + shot.MeanGreen.ToString("F1") + "," + shot.MeanBlue.ToString("F1") +
                      " nonBackground=" + shot.NonBackground + "/" + shot.Total +
                      " distinctColours=" + shot.DistinctColours +
                      " minGap=" + minGap.ToString("F2"));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T23 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// t26 pass: shoots Arena_03 exactly as authored after the D-009 collision change and logs the four
    /// walls, the player's CharacterController and each wall AABB, so the picture is backed by numbers.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture Arena t26")]
    public static void CaptureT26Arena()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T26 device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceName +
                      "' colorSpace=" + QualitySettings.activeColorSpace +
                      " pipeline=" + DescribePipeline(QualitySettings.renderPipeline));

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = null;
            List<GameObject> walls = new List<GameObject>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
                {
                    if (candidate.name == "Player")
                        player = candidate.gameObject;
                    else if (candidate.name.StartsWith("Wall_", StringComparison.Ordinal))
                        walls.Add(candidate.gameObject);
                }
            }

            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            walls.Sort((left, right) => string.CompareOrdinal(left.name, right.name));

            CharacterController controller = player.GetComponent<CharacterController>();
            Debug.Log("[SceneCapture] T26 PLAYER pos=" + Format(player.transform.position) +
                      " collider=" + (controller == null
                          ? "<no CharacterController>"
                          : "CharacterController(radius=" + controller.radius.ToString("F2") +
                            ", height=" + controller.height.ToString("F2") +
                            ", center=" + Format(controller.center) +
                            ", slopeLimit=" + controller.slopeLimit.ToString("F0") +
                            ", stepOffset=" + controller.stepOffset.ToString("F2") + ")") +
                      " legacyCapsuleCollider=" + (player.GetComponent<CapsuleCollider>() != null) +
                      " wallCount=" + walls.Count);

            foreach (GameObject wall in walls)
            {
                BoxCollider box = wall.GetComponent<BoxCollider>();
                Renderer renderer = wall.GetComponent<Renderer>();
                Debug.Log("[SceneCapture] T26 WALL name=" + wall.name +
                          " pos=" + Format(wall.transform.position) +
                          " scale=" + Format(wall.transform.lossyScale) +
                          " material=" + (renderer == null || renderer.sharedMaterial == null ? "<none>" : renderer.sharedMaterial.name) +
                          " aabbMin=" + (box == null ? "<none>" : Format(box.bounds.min)) +
                          " aabbMax=" + (box == null ? "<none>" : Format(box.bounds.max)));
            }

            // 4x MSAA as in t23; it only affects the capture, never the scene or the pipeline.
            camera.allowMSAA = true;
            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T26 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);
            Shots shot = Shoot(camera, rt, background, T26Png);
            Shots repeat = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T26 SHIPPED " + shot.ToReport());
            Debug.Log("[SceneCapture] T26 stable=" + (Math.Abs(repeat.NonBackground - shot.NonBackground) <= 1));

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            exitCode = File.Exists(T26Png) && walls.Count == 4 && controller != null ? 0 : 1;
            Debug.Log("[SceneCapture] T26_RESULT exit=" + exitCode + " png=" + T26Png + " bytes=" + shot.Bytes +
                      " meanRGB=" + shot.MeanRed.ToString("F1") + "," + shot.MeanGreen.ToString("F1") + "," + shot.MeanBlue.ToString("F1") +
                      " nonBackground=" + shot.NonBackground + "/" + shot.Total +
                      " distinctColours=" + shot.DistinctColours + " walls=" + walls.Count);
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T26 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// t28 pass: shoots Arena_03 exactly as authored after D-010 - the collision body is a 0.35 m foot disc on
    /// the pivot and the greybox mesh hangs on the Visual child 1 m above it - and logs the controller numbers
    /// next to the mesh bounds, so the 1 m offset is verifiable from the log and not only from the picture.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture Arena t28")]
    public static void CaptureT28Arena()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T28 device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceName +
                      "' colorSpace=" + QualitySettings.activeColorSpace +
                      " pipeline=" + DescribePipeline(QualitySettings.renderPipeline));

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller == null)
                throw new InvalidOperationException("Player has no CharacterController");

            Transform visual = player.transform.Find("Visual");
            if (visual == null)
                throw new InvalidOperationException("Player has no 'Visual' child holding the greybox mesh (D-010)");

            Renderer visualRenderer = visual.GetComponent<Renderer>();
            if (visualRenderer == null)
                throw new InvalidOperationException("Visual has no Renderer");

            Bounds bounds = visualRenderer.bounds;
            Vector3 feet = player.transform.position;
            float offset = bounds.center.y - feet.y;

            Debug.Log("[SceneCapture] T28 CONTROLLER radius=" + controller.radius.ToString("F3") +
                      " height=" + controller.height.ToString("F3") +
                      " center=" + Format(controller.center) +
                      " feetY=" + feet.y.ToString("F3") +
                      " minMoveDistance=" + controller.minMoveDistance.ToString("F3"));
            Debug.Log("[SceneCapture] T28 VISUAL childLocalY=" + visual.localPosition.y.ToString("F3") +
                      " rendererOnPivot=" + (player.GetComponent<Renderer>() != null) +
                      " bounds y=[" + bounds.min.y.ToString("F3") + "," + bounds.max.y.ToString("F3") + "]" +
                      " offset=" + offset.ToString("F3"));

            // 4x MSAA as in t23/t26; it only affects the capture, never the scene or the pipeline.
            camera.allowMSAA = true;
            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T28 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);
            Shots shot = Shoot(camera, rt, background, T28Png);
            Shots repeat = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T28 SHIPPED " + shot.ToReport());
            Debug.Log("[SceneCapture] T28 stable=" + (Math.Abs(repeat.NonBackground - shot.NonBackground) <= 1));

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            bool footprintOk = Math.Abs(controller.radius - 0.35f) < 1e-3f && Math.Abs(controller.height - 0.7f) < 1e-3f;
            bool visualOk = Math.Abs(offset - 1f) <= 0.05f;
            exitCode = File.Exists(T28Png) && footprintOk && visualOk ? 0 : 1;
            Debug.Log("[SceneCapture] T28_RESULT exit=" + exitCode + " png=" + T28Png + " bytes=" + shot.Bytes +
                      " meanRGB=" + shot.MeanRed.ToString("F1") + "," + shot.MeanGreen.ToString("F1") + "," + shot.MeanBlue.ToString("F1") +
                      " nonBackground=" + shot.NonBackground + "/" + shot.Total +
                      " distinctColours=" + shot.DistinctColours +
                      " footprintOk=" + footprintOk + " visualOk=" + visualOk + " offset=" + offset.ToString("F3"));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T28 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// t30 proof: the arena dummy before and after one landed swing. The damage goes through the real
    /// TrainingDummy.ApplyDamage path - PlayerAttack is the only production caller, and driving that
    /// state machine from batchmode would mean faking 80 ms of windup on a paused editor clock, so the
    /// capture calls the same method the hitbox calls. The red flash stays up because the 500 ms timer
    /// only ticks in Play mode, which is exactly the frame this screenshot wants.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture T30 Combat Dummy")]
    public static void CaptureT30Combat()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T30 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            SonThuy.Combat.TrainingDummy dummy =
                UnityEngine.Object.FindAnyObjectByType<SonThuy.Combat.TrainingDummy>(FindObjectsInactive.Include);
            if (dummy == null)
                throw new InvalidOperationException("no TrainingDummy in " + ScenePath);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            Renderer dummyRenderer = dummy.GetComponentInChildren<Renderer>();
            if (dummyRenderer == null)
                throw new InvalidOperationException("Dummy_01 has no Renderer");

            Bounds dummyBounds = dummyRenderer.bounds;
            Vector3 dummyFeet = dummy.transform.position;
            Vector3 playerFeet = player.transform.position;
            Vector2 towardDummy = new Vector2(dummyFeet.x - playerFeet.x, dummyFeet.y - playerFeet.y);
            float playerToDummy = towardDummy.magnitude;
            Vector2 swingDirection = playerToDummy > 1e-4f ? towardDummy / playerToDummy : Vector2.down;

            Debug.Log("[SceneCapture] T30 DUMMY name='" + dummy.name + "' pos=" + Format(dummyFeet) +
                      " hp=" + dummy.Health.ToString("F1") + "/" + dummy.MaxHealth.ToString("F1") +
                      " hits=" + dummy.HitCount +
                      " material='" + (dummyRenderer.sharedMaterial == null ? "<none>" : dummyRenderer.sharedMaterial.name) + "'" +
                      " boundsSize=" + Format(dummyBounds.size) +
                      " playerPos=" + Format(playerFeet) +
                      " playerToDummy=" + playerToDummy.ToString("F2") + "m" +
                      " swingDirection=" + swingDirection.x.ToString("F2") + "," + swingDirection.y.ToString("F2"));

            float minGap = float.MaxValue;
            string minGapName = "<none>";
            string[] obstacleNames = { "Obstacle_01", "Obstacle_02", "Obstacle_03", "Obstacle_04", "Obstacle_05", "Obstacle_06" };
            foreach (string obstacleName in obstacleNames)
            {
                GameObject obstacle = GameObject.Find(obstacleName);
                if (obstacle == null)
                    continue;

                Renderer obstacleRenderer = obstacle.GetComponent<Renderer>();
                if (obstacleRenderer == null)
                    continue;

                float gap = GapBetween(dummyBounds, obstacleRenderer.bounds);
                if (gap < minGap)
                {
                    minGap = gap;
                    minGapName = obstacleName;
                }

                Debug.Log("[SceneCapture] T30 OBSTACLE " + obstacleName + " gapToDummy=" + gap.ToString("F2") + "m");
            }

            camera.allowMSAA = true;
            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T30 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Shots before = Shoot(camera, rt, background, T30BeforePng);
            Debug.Log("[SceneCapture] T30 BEFORE " + before.ToReport() +
                      " flashing=" + dummy.IsFlashing + " hp=" + dummy.Health.ToString("F1"));

            SonThuy.Combat.DamageInfo info = new SonThuy.Combat.DamageInfo(
                12f,
                new Vector2(playerFeet.x, playerFeet.y),
                swingDirection * 0.4f);
            dummy.ApplyDamage(in info);

            Shots after = Shoot(camera, rt, background, T30AfterPng);
            Shots repeat = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T30 AFTER " + after.ToReport() +
                      " flashing=" + dummy.IsFlashing + " hp=" + dummy.Health.ToString("F1") +
                      " hits=" + dummy.HitCount +
                      " knockback=" + dummy.LastKnockback.x.ToString("F2") + "," + dummy.LastKnockback.y.ToString("F2"));
            Debug.Log("[SceneCapture] T30 stable=" + (Math.Abs(repeat.NonBackground - after.NonBackground) <= 1));

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            bool hitOnce = dummy.HitCount == 1;
            bool damageOk = Math.Abs(dummy.Health - 88f) <= 1e-3f;
            bool flashOk = dummy.IsFlashing;
            bool colourChanged = Math.Abs(after.MeanRed - before.MeanRed) > 0.05 ||
                                 after.DistinctColours != before.DistinctColours;
            bool clearanceOk = minGap > 0f;
            bool filesOk = File.Exists(T30BeforePng) && File.Exists(T30AfterPng);

            exitCode = hitOnce && damageOk && flashOk && colourChanged && clearanceOk && filesOk ? 0 : 1;
            Debug.Log("[SceneCapture] T30_RESULT exit=" + exitCode +
                      " before=" + T30BeforePng + " (" + before.Bytes + " bytes)" +
                      " after=" + T30AfterPng + " (" + after.Bytes + " bytes)" +
                      " hp=" + dummy.Health.ToString("F1") +
                      " hits=" + dummy.HitCount +
                      " flashing=" + dummy.IsFlashing +
                      " hitOnce=" + hitOnce + " damageOk=" + damageOk + " flashOk=" + flashOk +
                      " colourChanged=" + colourChanged +
                      " meanRedBefore=" + before.MeanRed.ToString("F3") + " meanRedAfter=" + after.MeanRed.ToString("F3") +
                      " distinctBefore=" + before.DistinctColours + " distinctAfter=" + after.DistinctColours +
                      " minObstacleGap=" + minGap.ToString("F2") + "m at " + minGapName +
                      " clearanceOk=" + clearanceOk + " playerToDummy=" + playerToDummy.ToString("F2") + "m");
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T30 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// t31 proof: the arena dummy after it was moved off the blocks and restored to a normal-sized post.
    /// Two things are measured rather than eyeballed: the shape (a 0.35 m foot disc per D-010 plus a
    /// 0.7 x 1.6 m capsule visual standing on the feet) and the clearance around it (at least 0.5 m to all
    /// six blocks and all four walls - t30 measured 0.05 m). The wide shot is always written; the extra
    /// flash frame is only written when PlayMode's ScreenCapture left no usable PNG behind, so a batchmode
    /// Game View that hands back a black texture cannot leave the team without a picture of the red flash.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture T31 Arena")]
    public static void CaptureT31Arena()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T31 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            SonThuy.Combat.TrainingDummy dummy =
                UnityEngine.Object.FindAnyObjectByType<SonThuy.Combat.TrainingDummy>(FindObjectsInactive.Include);
            if (dummy == null)
                throw new InvalidOperationException("no TrainingDummy in " + ScenePath);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            Renderer dummyRenderer = dummy.GetComponentInChildren<Renderer>();
            if (dummyRenderer == null)
                throw new InvalidOperationException(dummy.name + " has no Renderer");

            SphereCollider footprint = dummy.GetComponent<SphereCollider>();
            Vector3 feet = dummy.transform.position;
            Vector3 playerFeet = player.transform.position;
            Bounds visual = dummyRenderer.bounds;

            bool colliderOk = footprint != null &&
                              Mathf.Abs(footprint.radius - 0.35f) <= 1e-3f &&
                              Mathf.Abs(footprint.center.x) <= 1e-3f &&
                              Mathf.Abs(footprint.center.y) <= 1e-3f &&
                              Mathf.Abs(footprint.center.z) <= 1e-3f;

            bool visualSizeOk = Mathf.Abs(visual.size.x - 0.7f) <= 0.02f &&
                                Mathf.Abs(visual.size.y - 1.6f) <= 0.02f &&
                                Mathf.Abs(visual.size.z - 0.7f) <= 0.02f;

            bool feetOk = Mathf.Abs(visual.min.y - feet.y) <= 0.02f;

            Debug.Log("[SceneCapture] T31 DUMMY name='" + dummy.name + "' pos=" + Format(feet) +
                      " hp=" + dummy.Health.ToString("F1") + "/" + dummy.MaxHealth.ToString("F1") +
                      " hits=" + dummy.HitCount +
                      " material='" + (dummyRenderer.sharedMaterial == null ? "<none>" : dummyRenderer.sharedMaterial.name) + "'" +
                      " collider=" + DescribeSphere(footprint) +
                      " visualSize=" + Format(visual.size) +
                      " visualBottomY=" + visual.min.y.ToString("F2") +
                      " playerPos=" + Format(playerFeet) +
                      " playerToDummy=" + Vector2.Distance(new Vector2(feet.x, feet.y), new Vector2(playerFeet.x, playerFeet.y)).ToString("F2") + "m" +
                      " colliderOk=" + colliderOk + " visualSizeOk=" + visualSizeOk + " feetOk=" + feetOk);

            // The foot disc seen from the orthographic camera is a 0.7 x 0.7 box, so the same AABB gap
            // function the earlier tasks used reports both what the eye sees and what the collider needs.
            Bounds footprintBounds = new Bounds(new Vector3(feet.x, feet.y, 0f), new Vector3(0.7f, 0.7f, 0f));

            List<string> neighbours = new List<string>
            {
                "Obstacle_01", "Obstacle_02", "Obstacle_03", "Obstacle_04", "Obstacle_05", "Obstacle_06",
                "Wall_West", "Wall_East", "Wall_South", "Wall_North"
            };

            float minVisualGap = float.MaxValue;
            float minFootprintGap = float.MaxValue;
            string minVisualName = "<none>";
            string minFootprintName = "<none>";
            int measured = 0;

            foreach (string neighbourName in neighbours)
            {
                GameObject neighbour = GameObject.Find(neighbourName);
                if (neighbour == null)
                {
                    Debug.LogWarning("[SceneCapture] T31 DUMMY_CLEARANCE " + neighbourName + " MISSING from " + ScenePath);
                    continue;
                }

                Renderer neighbourRenderer = neighbour.GetComponent<Renderer>();
                if (neighbourRenderer == null)
                {
                    Debug.LogWarning("[SceneCapture] T31 DUMMY_CLEARANCE " + neighbourName + " has no Renderer");
                    continue;
                }

                Bounds neighbourBounds = neighbourRenderer.bounds;
                float visualGap = GapBetween(visual, neighbourBounds);
                float footprintGap = GapBetween(footprintBounds, neighbourBounds);
                measured++;

                if (visualGap < minVisualGap)
                {
                    minVisualGap = visualGap;
                    minVisualName = neighbourName;
                }

                if (footprintGap < minFootprintGap)
                {
                    minFootprintGap = footprintGap;
                    minFootprintName = neighbourName;
                }

                Debug.Log("[SceneCapture] T31 DUMMY_CLEARANCE " + neighbourName +
                          " gapVisual=" + visualGap.ToString("F2") + "m" +
                          " gapFootprint=" + footprintGap.ToString("F2") + "m");
            }

            const float requiredGap = 0.5f;
            bool clearanceOk = measured == neighbours.Count && minVisualGap >= requiredGap && minFootprintGap >= requiredGap;

            Debug.Log("[SceneCapture] T31 DUMMY_CLEARANCE_MIN minVisual=" + minVisualGap.ToString("F2") + "m at " +
                      minVisualName + " minFootprint=" + minFootprintGap.ToString("F2") + "m at " + minFootprintName +
                      " required=" + requiredGap.ToString("F2") + "m measured=" + measured + "/" + neighbours.Count +
                      " clearanceOk=" + clearanceOk);

            camera.allowMSAA = true;
            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T31 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Shots arena = Shoot(camera, rt, background, T31ArenaPng);
            Debug.Log("[SceneCapture] T31 ARENA " + arena.ToReport() + " dummyFlashing=" + dummy.IsFlashing);

            bool playModePngOk = IsUsablePng(T31PlayModePng);
            string captureMode;
            string flashPath = "<none>";
            long flashBytes = 0;

            if (playModePngOk)
            {
                captureMode = "PlayMode-ScreenCapture";
            }
            else
            {
                SonThuy.Combat.DamageInfo info = new SonThuy.Combat.DamageInfo(
                    12f,
                    new Vector2(playerFeet.x, playerFeet.y),
                    Vector2.down * 0.4f);
                dummy.ApplyDamage(in info);

                Shots flash = Shoot(camera, rt, background, T31EditModeFlashPng);
                captureMode = "EditMode-ApplyDamage";
                flashPath = T31EditModeFlashPng;
                flashBytes = flash.Bytes;

                Debug.Log("[SceneCapture] T31 FLASH " + flash.ToReport() + " hp=" + dummy.Health.ToString("F1") +
                          " hits=" + dummy.HitCount + " flashing=" + dummy.IsFlashing);
            }

            Debug.Log("[SceneCapture] T31 captureMode=" + captureMode +
                      " playModePng=" + T31PlayModePng + " playModePngUsable=" + playModePngOk +
                      " flashPng=" + flashPath + " flashBytes=" + flashBytes);

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            bool pictureOk = File.Exists(T31ArenaPng) && (playModePngOk || File.Exists(T31EditModeFlashPng));

            exitCode = colliderOk && visualSizeOk && feetOk && clearanceOk && pictureOk ? 0 : 1;

            Debug.Log("[SceneCapture] T31_RESULT exit=" + exitCode +
                      " arena=" + T31ArenaPng + " (" + arena.Bytes + " bytes)" +
                      " captureMode=" + captureMode +
                      " minVisualGap=" + minVisualGap.ToString("F2") + "m at " + minVisualName +
                      " minFootprintGap=" + minFootprintGap.ToString("F2") + "m at " + minFootprintName +
                      " required=" + requiredGap.ToString("F2") + "m" +
                      " colliderOk=" + colliderOk + " visualSizeOk=" + visualSizeOk + " feetOk=" + feetOk +
                      " clearanceOk=" + clearanceOk + " pictureOk=" + pictureOk +
                      " dummyPos=" + Format(feet) + " playerPos=" + Format(playerFeet));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T31 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// t32 proof: the player takes a hit and shows the hurt frame. The damage goes through the real
    /// <see cref="SonThuy.Combat.PlayerHealth.ApplyDamage(in SonThuy.Combat.DamageInfo)"/> path (batchmode
    /// has no Game View, so a PlayMode ScreenCapture is impossible - t31 proved that), and the flash is
    /// measured instead of assumed: pixels of the hurt tint are counted inside the player's own
    /// screen-space bounds before and after the hit.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture T32 Hurt")]
    public static void CaptureT32Hurt()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T32 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            SonThuy.Combat.PlayerHealth health = player.GetComponent<SonThuy.Combat.PlayerHealth>();
            if (health == null)
                throw new InvalidOperationException("the Player in " + ScenePath + " carries no PlayerHealth");

            Renderer visual = player.GetComponentInChildren<Renderer>();
            if (visual == null)
                throw new InvalidOperationException("the Player has no Renderer to tint");

            var motor = health.Motor; // resolves the lazy motor without touching the pool
            int hpBefore = health.Health;
            Vector3 feet = player.transform.position;
            string materialName = visual.sharedMaterial == null ? "<none>" : visual.sharedMaterial.name;

            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T32 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Shots before = Shoot(camera, rt, background, null);
            int tintedBefore = CountHurtTintPixels(rt, camera, visual);

            SonThuy.Combat.DamageInfo info = new SonThuy.Combat.DamageInfo(
                12f,
                new Vector2(feet.x, feet.y),
                new Vector2(3f, 0f));
            health.ApplyDamage(in info);

            Shots hurt = Shoot(camera, rt, background, T32HurtPng);
            int tintedAfter = CountHurtTintPixels(rt, camera, visual);

            int hpAfter = health.Health;
            bool flashVisible = health.IsHurtFlashVisible;
            bool stunned = health.IsHurtStunned;
            bool invulnerable = health.IsInvulnerable;
            float multiplier = motor == null ? -1f : motor.SpeedMultiplier;
            bool actionLocked = motor != null && motor.ActionLocked;

            Debug.Log("[SceneCapture] T32 HURT hpBefore=" + hpBefore + " hpAfter=" + hpAfter +
                      " flashVisible=" + flashVisible + " stunned=" + stunned + " invulnerable=" + invulnerable +
                      " multiplier=" + multiplier.ToString("F2") + " actionLocked=" + actionLocked +
                      " material='" + materialName + "' visualSize=" + Format(visual.bounds.size) +
                      " tintedBefore=" + tintedBefore + " tintedAfter=" + tintedAfter);

            Debug.Log("[SceneCapture] T32 PIXELS before=" + before.ToReport() + " after=" + hurt.ToReport());

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            bool damageOk = hpBefore == 100 && hpAfter == 88;
            bool flashOk = flashVisible && tintedBefore == 0 && tintedAfter > 100;
            bool stunOk = Mathf.Approximately(multiplier, 0f) && actionLocked;
            bool depthOk = Mathf.Abs(player.transform.position.z) <= 1e-4f;
            bool pictureOk = File.Exists(T32HurtPng) && hurt.Bytes > 1000;

            exitCode = damageOk && flashOk && stunOk && depthOk && pictureOk ? 0 : 1;

            Debug.Log("[SceneCapture] T32_RESULT exit=" + exitCode +
                      " captureMode=EditMode-ApplyDamage png=" + T32HurtPng + " bytes=" + hurt.Bytes +
                      " damageOk=" + damageOk + " flashOk=" + flashOk + " stunOk=" + stunOk +
                      " depthOk=" + depthOk + " pictureOk=" + pictureOk +
                      " tintedBefore=" + tintedBefore + " tintedAfter=" + tintedAfter +
                      " meanRedBefore=" + before.MeanRed.ToString("F3") + " meanRedAfter=" + hurt.MeanRed.ToString("F3") +
                      " meanGreenBefore=" + before.MeanGreen.ToString("F3") + " meanGreenAfter=" + hurt.MeanGreen.ToString("F3") +
                      " hp=" + hpAfter + "@" + feet.x.ToString("F2") + "," + feet.y.ToString("F2"));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T32 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    [MenuItem("Tools/Son Thuy/Capture T34 Dash")]
    public static void CaptureT34Dash()
    {
        int exitCode = 1;

        try
        {
            Debug.Log("[SceneCapture] T34 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            var dash = player.GetComponent<SonThuy.Combat.PlayerDash>();
            if (dash == null)
                throw new InvalidOperationException("the Player in " + ScenePath + " carries no PlayerDash");

            var motor = player.GetComponent<PlayerMotor8Way>();
            if (motor == null)
                throw new InvalidOperationException("the Player in " + ScenePath + " carries no PlayerMotor8Way");

            Renderer visual = player.GetComponentInChildren<Renderer>();
            if (visual == null)
                throw new InvalidOperationException("the Player has no Renderer");

            Vector3 start = player.transform.position;
            int chargesAtStart = dash.Charges;
            Facing8 facing = motor.Facing;
            Vector2 direction = Facing8Util.ToDirection(facing);

            // The dash itself needs the play loop: PlayerMotor8Way.Update is what spends the distance budget, and
            // EditMode never ticks Update. Like t31/t32 the screenshot therefore shows the state the dash produces
            // - the player standing where the 3.5 m dash along the facing lands - and says captureMode=EditMode.
            // Nothing is dressed up as live gameplay; the live 3.5 m travel is asserted by DashPlayModeTests.
            float dashDistance = SonThuy.Combat.PlayerDash.DashDistance;
            Vector3 predicted = new Vector3(start.x + direction.x * dashDistance, start.y + direction.y * dashDistance, start.z);

            RenderTexture rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T34 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Shots before = Shoot(camera, rt, background, T34DashBeforePng);

            var controller = player.GetComponent<CharacterController>();
            bool controllerWasEnabled = controller != null && controller.enabled;
            if (controllerWasEnabled)
                controller.enabled = false;
            player.transform.position = predicted;
            if (controllerWasEnabled)
                controller.enabled = true;
            Physics.SyncTransforms();

            Shots after = Shoot(camera, rt, background, T34DashPng);

            Vector3 placed = player.transform.position;
            Vector2 travelled = new Vector2(placed.x - start.x, placed.y - start.y);
            float distance = travelled.magnitude;

            Debug.Log("[SceneCapture] T34 DASH_PREDICTED start=" + Format(start) + " dir=" + Format(new Vector3(direction.x, direction.y, 0f)) +
                      " end=" + Format(placed) + " distance=" + distance.ToString("F3") +
                      " facing=" + facing +
                      " speed=" + SonThuy.Combat.PlayerDash.DashSpeed.ToString("F3") +
                      " duration=" + SonThuy.Combat.PlayerDash.DashDuration.ToString("F3") +
                      " chargesAtStart=" + chargesAtStart + "/" + SonThuy.Combat.PlayerDash.MaxCharges +
                      " visualSize=" + Format(visual.bounds.size));

            Debug.Log("[SceneCapture] T34 IFRAME at10ms=" + SonThuy.Combat.PlayerDash.IsInvulnerableAt(0.01f) +
                      " at100ms=" + SonThuy.Combat.PlayerDash.IsInvulnerableAt(0.1f) +
                      " at150ms=" + SonThuy.Combat.PlayerDash.IsInvulnerableAt(0.15f) +
                      " window=" + SonThuy.Combat.PlayerDash.InvulnerableDelay.ToString("F3") + ".." +
                      (SonThuy.Combat.PlayerDash.InvulnerableDelay + SonThuy.Combat.PlayerDash.InvulnerableSeconds).ToString("F3") + "s" +
                      " chargesAfterOneSecond=" + SonThuy.Combat.PlayerDash.ChargesAfter(0, 1.2f, SonThuy.Combat.PlayerDash.ChargeRechargeSeconds, SonThuy.Combat.PlayerDash.MaxCharges));

            Debug.Log("[SceneCapture] T34 PIXELS before=" + before.ToReport() + " after=" + after.ToReport());

            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            bool distanceOk = Mathf.Abs(distance - dashDistance) <= 0.05f;
            bool directionOk = travelled.sqrMagnitude > 1e-6f &&
                               Vector2.Dot(travelled.normalized, direction.normalized) > 0.999f;
            bool depthOk = Mathf.Abs(placed.z) <= 1e-4f;
            bool chargesOk = chargesAtStart == SonThuy.Combat.PlayerDash.MaxCharges;
            bool pictureOk = File.Exists(T34DashPng) && after.Bytes > 1000;

            exitCode = distanceOk && directionOk && depthOk && chargesOk && pictureOk ? 0 : 1;

            Debug.Log("[SceneCapture] T34_RESULT exit=" + exitCode +
                      " captureMode=EditMode png=" + T34DashPng + " bytes=" + after.Bytes +
                      " beforePng=" + T34DashBeforePng + " beforeBytes=" + before.Bytes +
                      " distanceOk=" + distanceOk + " directionOk=" + directionOk + " depthOk=" + depthOk +
                      " chargesOk=" + chargesOk + " pictureOk=" + pictureOk +
                      " distance=" + distance.ToString("F3") + "m dir=(" + direction.x.ToString("F2") + "," + direction.y.ToString("F2") + ")" +
                      " start=" + start.x.ToString("F2") + "," + start.y.ToString("F2") +
                      " end=" + placed.x.ToString("F2") + "," + placed.y.ToString("F2") +
                      " meanRedBefore=" + before.MeanRed.ToString("F3") + " meanRedAfter=" + after.MeanRed.ToString("F3") +
                      " distinctBefore=" + before.DistinctColours + " distinctAfter=" + after.DistinctColours);
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T34 FAILED: " + exception);
        }

        EditorApplication.Exit(exitCode);
    }

    [MenuItem("Tools/Son Thuy/Capture T36 Skill")]
    public static void CaptureT36Skill()
    {
        int exitCode = 1;
        SonThuy.Combat.SpearProjectile spear = null;
        RenderTexture rt = null;

        try
        {
            Debug.Log("[SceneCapture] T36 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            var skill = player.GetComponent<SonThuy.Combat.PlayerSkill>();
            if (skill == null)
                throw new InvalidOperationException("the Player in " + ScenePath + " carries no PlayerSkill");

            var motor = player.GetComponent<PlayerMotor8Way>();
            if (motor == null)
                throw new InvalidOperationException("the Player in " + ScenePath + " carries no PlayerMotor8Way");

            Renderer visual = player.GetComponentInChildren<Renderer>();
            if (visual == null)
                throw new InvalidOperationException("the Player has no Renderer");

            Vector3 feet = player.transform.position;
            Facing8 facing = motor.Facing;
            Vector2 direction = Facing8Util.ToDirection(facing);
            const float showcaseMeters = 3f;

            // The spear itself needs the play loop: SpearProjectile.Update is what spends the flight budget, and
            // EditMode never ticks Update. Like t31/t32/t34 the screenshot therefore shows the state the skill
            // produces - the spear hanging 3.0 m in front of the player, 0.214 s into a 0.429 s flight - and says
            // captureMode=EditMode. Nothing is dressed up as live gameplay: the live 6 m flight, the
            // 35/26.25/19.6875 falloff and the 8 s cooldown are asserted by SkillMathTests + SkillPlayModeTests.
            Vector3 origin = new Vector3(feet.x + direction.x * showcaseMeters, feet.y + direction.y * showcaseMeters, 0f);
            spear = SonThuy.Combat.SpearProjectile.Spawn(origin, direction, player.transform, ~0);

            rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T36 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Shots shot = Shoot(camera, rt, background, T36SkillPng);

            Vector3 spearAt = spear.transform.position;
            float distance = Vector2.Distance(new Vector2(spearAt.x, spearAt.y), new Vector2(feet.x, feet.y));
            Renderer spearVisual = spear.GetComponentInChildren<Renderer>();
            Vector3 spearSize = spearVisual != null ? spearVisual.bounds.size : Vector3.zero;
            Vector2 spearDirection = spear.Direction;

            Debug.Log("[SceneCapture] T36 SKILL start=" + Format(feet) + " dir=" + Format(new Vector3(direction.x, direction.y, 0f)) +
                      " facing=" + facing + " spear=" + Format(spearAt) + " distance=" + distance.ToString("F3") +
                      " travelled=" + spear.Travelled.ToString("F3") + " hits=" + spear.HitCount +
                      " speed=" + spear.Speed.ToString("F2") + " range=" + spear.Range.ToString("F2") +
                      " visualSize=" + Format(spearSize) + " playerVisualSize=" + Format(visual.bounds.size) +
                      " castCount=" + skill.CastCount + " canCast=" + skill.CanCast);

            Debug.Log("[SceneCapture] T36 MATH dmg=" + SonThuy.Combat.PlayerSkill.DamageFor(1).ToString("F2") + "/" +
                      SonThuy.Combat.PlayerSkill.DamageFor(2).ToString("F4") + "/" +
                      SonThuy.Combat.PlayerSkill.DamageFor(3).ToString("F4") +
                      " flight=" + SonThuy.Combat.PlayerSkill.DistanceFor(6f / 14f).ToString("F3") + "m@" +
                      SonThuy.Combat.PlayerSkill.DistanceFor(1f).ToString("F2") + "m/s" +
                      " cooldown=8s cast=0.25s maxTargets=3");

            Debug.Log("[SceneCapture] T36 PIXELS shot=" + shot.ToReport());

            bool distanceOk = Mathf.Abs(distance - showcaseMeters) <= 0.05f;
            bool directionOk = spearDirection.sqrMagnitude > 1e-6f &&
                               Vector2.Dot(spearDirection.normalized, direction.normalized) > 0.999f;
            bool depthOk = Mathf.Abs(spearAt.z) <= 1e-4f && Mathf.Abs(player.transform.position.z) <= 1e-4f;
            bool sizeOk = Mathf.Abs(spearSize.y - SonThuy.Combat.SpearProjectile.VisualLength) <= 0.05f;
            bool pictureOk = File.Exists(T36SkillPng) && shot.Bytes > 1000;

            exitCode = distanceOk && directionOk && depthOk && sizeOk && pictureOk ? 0 : 1;

            Debug.Log("[SceneCapture] T36_RESULT exit=" + exitCode +
                      " captureMode=EditMode png=" + T36SkillPng + " bytes=" + shot.Bytes +
                      " distanceOk=" + distanceOk + " directionOk=" + directionOk + " depthOk=" + depthOk +
                      " sizeOk=" + sizeOk + " pictureOk=" + pictureOk +
                      " distance=" + distance.ToString("F3") + "m dir=(" + direction.x.ToString("F2") + "," +
                      direction.y.ToString("F2") + ") start=" + feet.x.ToString("F2") + "," + feet.y.ToString("F2") +
                      " spear=" + spearAt.x.ToString("F2") + "," + spearAt.y.ToString("F2") +
                      " distinct=" + shot.DistinctColours + " placeholder=capsule2.4m#2FD3C0");
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T36 FAILED: " + exception);
        }
        finally
        {
            if (spear != null)
                UnityEngine.Object.DestroyImmediate(spear.gameObject);

            if (rt != null)
            {
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// Counts pixels that carry the hurt tint inside the player's own screen bounds. The tint (255, 77, 56)
    /// is distinct from the player's yellow (255, 210, 77) and from the orange blocks (217, 102, 46), so the
    /// count has to stay 0 before the hit and become the capsule area after it (measured: 4574 px).
    /// </summary>
    private static int CountHurtTintPixels(RenderTexture target, Camera camera, Renderer visual)
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;

        Texture2D texture = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
        int tinted = 0;

        try
        {
            texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            texture.Apply(false);

            // WorldToScreenPoint follows Camera.pixelWidth, which without a target texture is Screen.width -
            // meaningless in batchmode (there is no Game View). Point the camera at the target for the maths.
            RenderTexture previousTarget = camera.targetTexture;
            camera.targetTexture = target;

            Bounds bounds = visual.bounds;
            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 point = new Vector3(
                    (corner & 1) == 0 ? bounds.min.x : bounds.max.x,
                    (corner & 2) == 0 ? bounds.min.y : bounds.max.y,
                    (corner & 4) == 0 ? bounds.min.z : bounds.max.z);
                Vector3 screen = camera.WorldToScreenPoint(point);

                minX = Mathf.Min(minX, Mathf.FloorToInt(screen.x));
                minY = Mathf.Min(minY, Mathf.FloorToInt(screen.y));
                maxX = Mathf.Max(maxX, Mathf.CeilToInt(screen.x));
                maxY = Mathf.Max(maxY, Mathf.CeilToInt(screen.y));
            }

            camera.targetTexture = previousTarget;

            minX = Mathf.Clamp(minX, 0, target.width - 1);
            maxX = Mathf.Clamp(maxX, 0, target.width - 1);
            minY = Mathf.Clamp(minY, 0, target.height - 1);
            maxY = Mathf.Clamp(maxY, 0, target.height - 1);

            Color32[] pixels = texture.GetPixels32();
            for (int y = minY; y <= maxY; y++)
            {
                int row = y * target.width;
                for (int x = minX; x <= maxX; x++)
                {
                    Color32 pixel = pixels[row + x];
                    // The hurt tint is (255, 77, 56). Tight enough to exclude the orange blocks (217, 102, 46)
                    // and the player's own yellow (255, 210, 77).
                    if (pixel.r >= 235 && pixel.g <= 110 && pixel.b <= 90)
                        tinted++;
                }
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(texture);
            RenderTexture.active = previous;
        }

        return tinted;
    }

    private static string DescribeSphere(SphereCollider collider)
    {
        if (collider == null)
            return "<none>";

        return "SphereCollider(radius=" + collider.radius.ToString("F2") + " center=" + Format(collider.center) + ")";
    }

    /// <summary>
    /// True when the file is a PNG whose header declares at least 64 x 64 pixels. Used to decide whether the
    /// PlayMode ScreenCapture produced a usable frame or whether the EditMode fallback has to stand in.
    /// </summary>
    private static bool IsUsablePng(string path)
    {
        if (!File.Exists(path))
            return false;

        try
        {
            byte[] header = new byte[24];
            using (FileStream stream = File.OpenRead(path))
            {
                if (stream.Read(header, 0, header.Length) < header.Length)
                    return false;
            }

            bool signature = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            if (!signature)
                return false;

            int width = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
            int height = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
            return width >= 64 && height >= 64;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static Bounds RendererBounds(GameObject target)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null)
            throw new InvalidOperationException(target.name + " has no Renderer");

        return renderer.bounds;
    }

    private static string MaterialName(GameObject target)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        return renderer == null || renderer.sharedMaterial == null ? "<none>" : renderer.sharedMaterial.name;
    }

    private static string Format(Vector3 value)
    {
        return "(" + value.x.ToString("F2") + "," + value.y.ToString("F2") + "," + value.z.ToString("F2") + ")";
    }

    private static float GapBetween(Bounds left, Bounds right)
    {
        float dx = Mathf.Max(0f, Mathf.Abs(left.center.x - right.center.x) - (left.extents.x + right.extents.x));
        float dy = Mathf.Max(0f, Mathf.Abs(left.center.y - right.center.y) - (left.extents.y + right.extents.y));
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    // ---- t47: HUD ---------------------------------------------------------------------------------------

    /// <summary>
    /// t47 HUD evidence: two shots of the SAME camera, viewport and scene. "Before" is a full bar, two bright dash
    /// dots and a ready skill; "after" is 8 damage, one dash spent and a cast just started. The bar ratios are read
    /// back out of the rects that were rendered, and the hit point pixels are counted in the top-left corner, so the
    /// picture and the numbers have to agree. Time.time does not advance in EditMode, so the states are driven through
    /// the public API instead of waiting for gameplay.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture T47 Hud")]
    public static void CaptureT47Hud()
    {
        string beforePng = OutDir + "/team-unity-dev-t47-hud-before.png";
        string afterPng = OutDir + "/team-unity-dev-t47-hud-after.png";
        int exitCode = 1;
        RenderTexture target = null;

        try
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = FindRigCamera();
            PrepareCamera(camera);

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new Exception("Arena_03 has no Player");

            SonThuy.Combat.PlayerHealth health = player.GetComponent<SonThuy.Combat.PlayerHealth>();
            SonThuy.Combat.PlayerDash dash = player.GetComponent<SonThuy.Combat.PlayerDash>();
            SonThuy.Combat.PlayerSkill skill = player.GetComponent<SonThuy.Combat.PlayerSkill>();
            GameObject hudObject = GameObject.Find("HUD");
            if (hudObject == null)
                throw new Exception("Arena_03 has no HUD object");

            SonThuy.UI.PlayerHud hud = hudObject.GetComponent<SonThuy.UI.PlayerHud>();
            if (hud == null)
                throw new Exception("the HUD object carries no PlayerHud");

            Color background = camera.backgroundColor;

            hud.EnsureBuilt();
            hud.Refresh();

            target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = "T47HudTarget"
            };
            target.Create();

            camera.targetTexture = target;
            camera.Render();
            Canvas.ForceUpdateCanvases();
            Shoot(camera, target, background, null);

            float beforeHp = hud.HpFillRatio;
            float beforeSkill = hud.SkillFillRatio;
            int beforeLit = hud.LitCharges;
            Canvas.ForceUpdateCanvases();
            Shots before = Shoot(camera, target, background, beforePng);

            RectInt corner = new RectInt(0, Height - 140, 420, 140);
            int greenBefore = CountPixels(target, corner, IsHudGreen);

            // The dash comes first on purpose: a hit hurt-stuns the player for 0.25 s and GDD 2.5 forbids a dash from
            // cancelling that, while Time.time does not move in EditMode, so the stun would never wear off here.
            bool dashAccepted = dash.RequestDash();

            Vector2 feet = player.transform.position;
            health.ApplyDamage(new SonThuy.Combat.DamageInfo(8f, feet + Vector2.up, Vector2.zero));
            bool castAccepted = skill.TryCast();

            hud.Refresh();
            camera.targetTexture = target;
            camera.Render();
            Canvas.ForceUpdateCanvases();
            Shoot(camera, target, background, null);

            float afterHp = hud.HpFillRatio;
            float afterSkill = hud.SkillFillRatio;
            int afterLit = hud.LitCharges;
            int afterSegment = hud.HpSegment;

            Canvas.ForceUpdateCanvases();
            Shots after = Shoot(camera, target, background, afterPng);
            int greenAfter = CountPixels(target, corner, IsHudGreen);

            float ratio = greenBefore > 0 ? greenAfter / (float)greenBefore : 0f;

            Debug.LogFormat("[SceneCapture] T47 BEFORE hpFill={0:0.000} dashLit={1} skillFill={2:0.000} green={3} px",
                beforeHp, beforeLit, beforeSkill, greenBefore);
            Debug.LogFormat("[SceneCapture] T47 AFTER hpFill={0:0.000} dashLit={1} skillFill={2:0.000} segment={3} green={4} px ratio={5:0.000} dashAccepted={6} castAccepted={7}",
                afterHp, afterLit, afterSkill, afterSegment, greenAfter, ratio, dashAccepted, castAccepted);
            Debug.LogFormat("[SceneCapture] T47 HUD dots={0} raycastTargets={1} graphicRaycaster={2} raycast=<none-check> graphics={3} canvas={4}",
                hud.DashDotCount, hud.RaycastTargetCount, hud.HasGraphicRaycaster, hud.GraphicCount,
                hud.Canvas != null ? hud.Canvas.renderMode.ToString() : "none");

            bool statsOk = Mathf.Abs(beforeHp - 1f) <= 0.01f && Mathf.Abs(afterHp - 0.92f) <= 0.02f;
            bool dashOk = beforeLit == 2 && afterLit == 1;
            bool skillOk = beforeSkill >= 0.99f && afterSkill <= 0.02f;
            bool pixelsOk = greenBefore > 0 && Mathf.Abs(ratio - 0.92f) <= 0.06f;
            bool pictureOk = IsUsablePng(beforePng) && IsUsablePng(afterPng);
            bool inputOk = hud.RaycastTargetCount == 0 && !hud.HasGraphicRaycaster;

            bool ok = statsOk && dashOk && skillOk && pixelsOk && pictureOk && inputOk;
            exitCode = ok ? 0 : 1;

            Debug.LogFormat("[SceneCapture] T47_RESULT exit={0} captureMode=EditMode-ApplyDamage-Dash-Cast statsOk={1} dashOk={2} skillOk={3} pixelsOk={4} pictureOk={5} inputOk={6} before={7} after={8} greenRatio={9:0.000}",
                exitCode, statsOk, dashOk, skillOk, pixelsOk, pictureOk, inputOk, before.ToReport(), after.ToReport(), ratio);
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T47 FAILED " + exception);
        }
        finally
        {
            if (target != null)
            {
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }

            EditorApplication.Exit(exitCode);
        }
    }

    /// <summary>The bright green of a healthy hit point bar, tolerant of the project's Linear colour space.</summary>
    private static bool IsHudGreen(Color32 pixel)
    {
        return pixel.g > 100 && pixel.g > pixel.r + 30 && pixel.g > pixel.b + 20;
    }

    /// <summary>Counts pixels matching <paramref name="predicate"/> inside a screen rect of the rendered target (y up).</summary>
    private static int CountPixels(RenderTexture target, RectInt rect, Func<Color32, bool> predicate)
    {
        if (target == null)
            return 0;

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;

        int width = Mathf.Clamp(rect.width, 0, target.width);
        int height = Mathf.Clamp(rect.height, 0, target.height);
        int x = Mathf.Clamp(rect.x, 0, target.width - width);
        int y = Mathf.Clamp(rect.y, 0, target.height - height);

        Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(x, y, width, height), 0, 0);
        texture.Apply();

        Color32[] pixels = texture.GetPixels32();
        int count = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (predicate(pixels[i]))
                count++;
        }

        UnityEngine.Object.DestroyImmediate(texture);
        RenderTexture.active = previous;
        return count;
    }

    private static Material CreateOrLoadUnlit(string assetPath, Color colour)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (material == null)
        {
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null)
                throw new InvalidOperationException("shader 'Universal Render Pipeline/Unlit' not found");

            material = new Material(unlit) { name = Path.GetFileNameWithoutExtension(assetPath) };
            AssetDatabase.CreateAsset(material, assetPath);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", colour);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", colour);
        if (material.HasProperty("_Surface"))
            material.SetFloat("_Surface", 0f);

        material.color = colour;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Attempt Record(string label, string pipeline, Shots shots)
    {
        return new Attempt { Label = label, Pipeline = pipeline, Shot = shots };
    }

    private static string DescribePipeline(RenderPipelineAsset asset)
    {
        if (asset == null)
            return "built-in(BiRP)";

        return asset.name + "[" + AssetDatabase.GetAssetPath(asset) + "]";
    }

    /// <summary>
    /// t54 void check. The slab grew to 26 x 14 m so the 16:9 orthographic frame (24.889 x 14 m) fits inside it,
    /// and the rig now clamps its look-at point to +/-0.55 m on X and 0 on Y. LateUpdate never runs in EditMode,
    /// so this reproduces the rig's own maths (look-at, clamp, place the camera back along -Z) and then measures
    /// every frame: the player is walked to the west wall stop, to the middle of the slab and to the east wall
    /// stop, and each frame is scanned for the black clear colour in an 8 px band along all four edges.
    /// </summary>
    [MenuItem("Tools/Son Thuy/Capture T54 Void Check")]
    public static void CaptureT54Void()
    {
        int exitCode = 1;
        RenderTexture rt = null;

        try
        {
            Debug.Log("[SceneCapture] T54 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            MonoBehaviour rig = FindRigBehaviour();
            if (rig == null)
                throw new InvalidOperationException("no CameraRig3Quarter in " + ScenePath);

            SerializedObject serializedRig = new SerializedObject(rig);
            bool clampToBounds = RequireField(serializedRig, "clampToBounds").boolValue;
            Vector2 boundsMin = RequireField(serializedRig, "boundsMin").vector2Value;
            Vector2 boundsMax = RequireField(serializedRig, "boundsMax").vector2Value;
            Vector2 focusOffset = RequireField(serializedRig, "focusOffset").vector2Value;
            float pitch = RequireField(serializedRig, "pitch").floatValue;
            float yaw = RequireField(serializedRig, "yaw").floatValue;
            float distance = RequireField(serializedRig, "distance").floatValue;
            float orthographicSize = RequireField(serializedRig, "orthographicSize").floatValue;

            PrepareCamera(camera);
            camera.orthographicSize = orthographicSize;

            GameObject floorObject = GameObject.Find("ArenaFloor");
            if (floorObject == null)
                throw new InvalidOperationException("no GameObject named 'ArenaFloor' in " + ScenePath);

            Renderer floorRenderer = floorObject.GetComponent<Renderer>();
            if (floorRenderer == null)
                throw new InvalidOperationException("ArenaFloor has no Renderer");

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            CharacterController controller = player.GetComponent<CharacterController>();

            Bounds floor = floorRenderer.bounds;
            float radius = controller != null ? controller.radius : 0.35f;
            float skinWidth = controller != null ? controller.skinWidth : 0.08f;
            float halfWidth = floor.size.x * 0.5f;
            float halfDepth = floor.size.y * 0.5f;
            float wallStop = halfWidth - radius - skinWidth;
            float frameHalfWidth = orthographicSize * ((float)Width / Height);

            Debug.Log("[SceneCapture] T54 RIG clamp=" + clampToBounds +
                      " boundsMin=(" + F(boundsMin.x) + "," + F(boundsMin.y) + ")" +
                      " boundsMax=(" + F(boundsMax.x) + "," + F(boundsMax.y) + ")" +
                      " pitch=" + F(pitch) + " yaw=" + F(yaw) + " distance=" + F(distance) +
                      " ortho=" + F(orthographicSize) +
                      " floor=" + F(floor.size.x) + "x" + F(floor.size.y) +
                      " floorCentre=(" + F(floor.center.x) + "," + F(floor.center.y) + ")" +
                      " frame=" + F(frameHalfWidth * 2f) + "x" + F(orthographicSize * 2f) +
                      " slackPerSide=" + F(halfWidth - frameHalfWidth) +
                      " wallStop=" + F(wallStop) +
                      " footprint=" + F(radius) + "+" + F(skinWidth));

            rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T54 warm-up (discarded) " + warmUp.ToReport());

            Vector3[] spots = new Vector3[]
            {
                new Vector3(-wallStop, 0f, 0f),
                new Vector3(0f, 0f, 0f),
                new Vector3(wallStop, 0f, 0f)
            };
            string[] labels = new string[] { "west", "mid", "east" };
            string[] paths = new string[] { T54WestPng, T54MidPng, T54EastPng };
            int[] tops = new int[spots.Length];
            int[] bottoms = new int[spots.Length];
            int[] lefts = new int[spots.Length];
            int[] rights = new int[spots.Length];
            int[] wholes = new int[spots.Length];
            long[] bytes = new long[spots.Length];

            for (int i = 0; i < spots.Length; i++)
            {
                TeleportPlayer(player, spots[i]);

                Vector3 lookAt = ApplyRigPose(camera, player.transform.position, focusOffset, clampToBounds,
                    boundsMin, boundsMax, pitch, yaw, distance);

                camera.targetTexture = rt;
                camera.Render();
                Vector3 playerScreen = camera.WorldToScreenPoint(player.transform.position);
                camera.targetTexture = null;

                Shots shot = Shoot(camera, rt, background, paths[i]);
                bytes[i] = shot.Bytes;

                int top, bottom, left, right, whole;
                CountEdgeDarkPixels(camera, rt, out top, out bottom, out left, out right, out whole);
                tops[i] = top;
                bottoms[i] = bottom;
                lefts[i] = left;
                rights[i] = right;
                wholes[i] = whole;

                Debug.Log("[SceneCapture] VOID_CHECK pos=(" + F(spots[i].x) + "," + F(spots[i].y) + ")" +
                          " top=" + top + " bottom=" + bottom + " left=" + left + " right=" + right +
                          " whole=" + whole +
                          " label=" + labels[i] +
                          " lookAt=(" + F(lookAt.x) + "," + F(lookAt.y) + ")" +
                          " cameraPos=" + Format(camera.transform.position) +
                          " playerPx=(" + F(playerScreen.x) + "," + F(playerScreen.y) + ")" +
                          " playerEdgePx=" + F(Mathf.Min(Mathf.Min(playerScreen.x, Width - playerScreen.x),
                                                       Mathf.Min(playerScreen.y, Height - playerScreen.y))) +
                          " pngBytes=" + shot.Bytes +
                          " viewX=" + F(lookAt.x - frameHalfWidth) + ".." + F(lookAt.x + frameHalfWidth) +
                          " viewY=" + F(lookAt.y - orthographicSize) + ".." + F(lookAt.y + orthographicSize));
            }

            int cleanFrames = 0;
            bool picturesOk = true;
            for (int i = 0; i < spots.Length; i++)
            {
                if (tops[i] == 0 && bottoms[i] == 0 && lefts[i] == 0 && rights[i] == 0)
                    cleanFrames++;

                if (bytes[i] <= 1000 || !File.Exists(paths[i]))
                    picturesOk = false;
            }

            bool geometryOk = Mathf.Abs(floor.size.x - 26f) <= 0.05f &&
                              Mathf.Abs(floor.size.y - 14f) <= 0.05f &&
                              Mathf.Abs(floor.center.x) <= 0.05f;
            bool clampOk = clampToBounds &&
                           Mathf.Max(Mathf.Abs(boundsMin.x), Mathf.Abs(boundsMax.x)) <= halfWidth - frameHalfWidth + 0.01f &&
                           Mathf.Max(Mathf.Abs(boundsMin.y), Mathf.Abs(boundsMax.y)) <= halfDepth - orthographicSize + 0.01f;
            bool voidOk = cleanFrames == spots.Length;

            exitCode = geometryOk && clampOk && voidOk && picturesOk ? 0 : 1;

            Debug.Log("[SceneCapture] T54_RESULT exit=" + exitCode +
                      " captureMode=EditMode spots=" + spots.Length + " cleanFrames=" + cleanFrames +
                      " floor=" + F(floor.size.x) + "x" + F(floor.size.y) +
                      " frameWidth=" + F(frameHalfWidth * 2f) +
                      " slackPerSide=" + F(halfWidth - frameHalfWidth) +
                      " wallStop=" + F(wallStop) +
                      " clampX=" + F(Mathf.Max(Mathf.Abs(boundsMin.x), Mathf.Abs(boundsMax.x))) +
                      " clampY=" + F(Mathf.Max(Mathf.Abs(boundsMin.y), Mathf.Abs(boundsMax.y))) +
                      " geometryOk=" + geometryOk + " clampOk=" + clampOk +
                      " voidOk=" + voidOk + " picturesOk=" + picturesOk);
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T54 FAILED: " + exception);
        }
        finally
        {
            if (rt != null)
            {
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        EditorApplication.Exit(exitCode);
    }

    private static MonoBehaviour FindRigBehaviour()
    {
        foreach (MonoBehaviour behaviour in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (behaviour != null && behaviour.GetType().Name == "CameraRig3Quarter")
                return behaviour;
        }

        return null;
    }

    private static SerializedProperty RequireField(SerializedObject target, string fieldName)
    {
        SerializedProperty property = target.FindProperty(fieldName);
        if (property == null)
            throw new InvalidOperationException(target.targetObject.GetType().Name + " has no serialized field '" + fieldName + "'");

        return property;
    }

    private static void TeleportPlayer(GameObject player, Vector3 position)
    {
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        player.transform.position = new Vector3(position.x, position.y, 0f);

        if (controller != null)
            controller.enabled = true;

        Physics.SyncTransforms();
    }

    /// <summary>
    /// Mirrors CameraRig3Quarter.LateUpdate for a still frame: follow the anchor with the focus offset, clamp the
    /// look-at point when the rig clamps, then put the camera back along -Z. Returns the look-at point it used.
    /// </summary>
    private static Vector3 ApplyRigPose(Camera camera, Vector3 anchor, Vector2 focusOffset, bool clampToBounds,
        Vector2 boundsMin, Vector2 boundsMax, float pitch, float yaw, float distance)
    {
        Vector3 point = new Vector3(anchor.x + focusOffset.x, anchor.y + focusOffset.y, 0f);

        if (clampToBounds)
        {
            float minX = Mathf.Min(boundsMin.x, boundsMax.x);
            float maxX = Mathf.Max(boundsMin.x, boundsMax.x);
            float minY = Mathf.Min(boundsMin.y, boundsMax.y);
            float maxY = Mathf.Max(boundsMin.y, boundsMax.y);

            point.x = Mathf.Clamp(point.x, minX, maxX);
            point.y = Mathf.Clamp(point.y, minY, maxY);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        camera.transform.rotation = rotation;
        camera.transform.position = point - rotation * Vector3.forward * distance;

        return point;
    }

    private static void CountEdgeDarkPixels(Camera camera, RenderTexture target, out int top, out int bottom,
        out int left, out int right, out int whole)
    {
        camera.targetTexture = target;
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;

        Color32[] pixels = texture.GetPixels32();
        top = 0;
        bottom = 0;
        left = 0;
        right = 0;
        whole = 0;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (!IsVoidPixel(pixels[y * Width + x]))
                    continue;

                whole++;

                if (y < VoidEdgePixels)
                    bottom++;

                if (y >= Height - VoidEdgePixels)
                    top++;

                if (x < VoidEdgePixels)
                    left++;

                if (x >= Width - VoidEdgePixels)
                    right++;
            }
        }

        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(texture);
    }

    private static bool IsVoidPixel(Color32 pixel)
    {
        return pixel.r + pixel.g + pixel.b <= VoidDarkThreshold;
    }

    private static string F(float value)
    {
        return value.ToString("F2");
    }

    private static Camera FindRigCamera()
    {
        foreach (MonoBehaviour behaviour in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                     FindObjectsInactive.Include))
        {
            if (behaviour == null || behaviour.GetType().Name != "CameraRig3Quarter")
                continue;

            Camera rigCamera = behaviour.GetComponent<Camera>();
            if (rigCamera != null)
                return rigCamera;
        }

        return Camera.main;
    }

    /// <summary>
    /// Mirrors CameraRig3Quarter.ApplyRig/ApplyLens for pitch 0, distance 20, orthographicSize 7. The
    /// rig's Awake never runs outside Play mode, so this reproduces what the game does at runtime.
    /// </summary>
    private static void PrepareCamera(Camera camera)
    {
        camera.enabled = true;
        camera.transform.position = new Vector3(0f, 0f, -CameraDistance);
        camera.transform.rotation = Quaternion.identity;
        camera.orthographic = true;
        camera.orthographicSize = OrthographicSize;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = CameraDistance * 2f + 10f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        camera.targetTexture = null;
    }

    private static List<Renderer> CollectRenderers(Scene scene)
    {
        List<Renderer> renderers = new List<Renderer>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer != null && renderer.enabled && renderer.gameObject.activeInHierarchy)
                    renderers.Add(renderer);
            }
        }

        return renderers;
    }

    private static List<Material> SwapToUnlit(List<Renderer> renderers)
    {
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlit == null)
            throw new InvalidOperationException("shader 'Universal Render Pipeline/Unlit' not found");

        List<Material> originals = new List<Material>(renderers.Count);
        for (int i = 0; i < renderers.Count; i++)
        {
            Renderer renderer = renderers[i];
            originals.Add(renderer.sharedMaterial);

            Material material = new Material(unlit) { name = "SceneCaptureTemp_" + renderer.gameObject.name };
            Color colour = ColourFor(renderer.gameObject.name);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", colour);
            else
                material.color = colour;

            renderer.sharedMaterial = material;
        }

        Debug.Log("[SceneCapture] swapped " + renderers.Count + " renderers to URP/Unlit (in memory only)");
        return originals;
    }

    private static void RestoreMaterials(List<Renderer> renderers, List<Material> originals)
    {
        for (int i = 0; i < renderers.Count && i < originals.Count; i++)
        {
            if (renderers[i] == null)
                continue;

            Material temporary = renderers[i].sharedMaterial;
            renderers[i].sharedMaterial = originals[i];
            if (temporary != null && temporary.name != null && temporary.name.StartsWith("SceneCaptureTemp_", StringComparison.Ordinal))
                UnityEngine.Object.DestroyImmediate(temporary);
        }
    }

    private static Color ColourFor(string objectName)
    {
        if (objectName.StartsWith("ArenaFloor", StringComparison.Ordinal))
            return new Color(0.32f, 0.34f, 0.38f);

        if (objectName.StartsWith("Obstacle_", StringComparison.Ordinal))
        {
            int index;
            int.TryParse(objectName.Substring("Obstacle_".Length), out index);
            float t = (index % 3) / 2f;
            return Color.Lerp(new Color(0.85f, 0.32f, 0.22f), new Color(0.95f, 0.72f, 0.20f), t);
        }

        if (objectName.StartsWith("Player", StringComparison.Ordinal))
            return new Color(0.20f, 0.75f, 0.45f);

        return new Color(0.70f, 0.70f, 0.70f);
    }

    private static Shots Shoot(Camera camera, RenderTexture target, Color background, string pngPath)
    {
        camera.targetTexture = target;
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;

        Color32[] pixels = texture.GetPixels32();
        double sumRed = 0, sumGreen = 0, sumBlue = 0;
        int nonBackground = 0;
        Color32 background32 = background;
        const int threshold = 6;
        HashSet<int> distinct = new HashSet<int>();

        foreach (Color32 pixel in pixels)
        {
            sumRed += pixel.r;
            sumGreen += pixel.g;
            sumBlue += pixel.b;

            if (Mathf.Abs(pixel.r - background32.r) > threshold ||
                Mathf.Abs(pixel.g - background32.g) > threshold ||
                Mathf.Abs(pixel.b - background32.b) > threshold)
                nonBackground++;

            distinct.Add(pixel.r >> 3 << 10 | pixel.g >> 3 << 5 | pixel.b >> 3);
        }

        long bytes = 0;
        if (pngPath != null)
        {
            File.WriteAllBytes(pngPath, texture.EncodeToPNG());
            bytes = new FileInfo(pngPath).Length;
        }

        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(texture);

        return new Shots
        {
            Path = pngPath,
            Bytes = bytes,
            MeanRed = sumRed / pixels.Length,
            MeanGreen = sumGreen / pixels.Length,
            MeanBlue = sumBlue / pixels.Length,
            NonBackground = nonBackground,
            Total = pixels.Length,
            DistinctColours = distinct.Count
        };
    }

    private class Attempt
    {
        public string Label;
        public string Pipeline;
        public Shots Shot;
    }

    private class Shots
    {
        public string Path;
        public long Bytes;
        public double MeanRed;
        public double MeanGreen;
        public double MeanBlue;
        public int NonBackground;
        public int Total;
        public int DistinctColours;

        public double MeanAll
        {
            get { return (MeanRed + MeanGreen + MeanBlue) / 3.0; }
        }

        public string ToReport()
        {
            return "png=" + (Path ?? "<not saved>") + " bytes=" + Bytes +
                   " size=" + Width + "x" + Height +
                   " meanRGB=" + MeanRed.ToString("F1") + "," + MeanGreen.ToString("F1") + "," + MeanBlue.ToString("F1") +
                   " meanAll=" + MeanAll.ToString("F2") +
                   " nonBackground=" + NonBackground + "/" + Total +
                   " (" + (100.0 * NonBackground / Total).ToString("F2") + "%)" +
                   " distinctColours=" + DistinctColours;
        }
    }

    [MenuItem("Tools/Son Thuy/Capture T38 ThuyBinh")]
    public static void CaptureT38ThuyBinh()
    {
        int exitCode = 1;
        RenderTexture rt = null;

        try
        {
            Debug.Log("[SceneCapture] T38 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject enemy = GameObject.Find("ThuyBinh_01");
            if (enemy == null)
                throw new InvalidOperationException("no GameObject named 'ThuyBinh_01' in " + ScenePath);

            var brain = enemy.GetComponent<SonThuy.Actors.ThuyBinhBrain>();
            if (brain == null)
                throw new InvalidOperationException("ThuyBinh_01 carries no ThuyBinhBrain in " + ScenePath);

            var health = enemy.GetComponent<SonThuy.Actors.EnemyHealth>();
            if (health == null)
                throw new InvalidOperationException("ThuyBinh_01 carries no EnemyHealth in " + ScenePath);

            Renderer visual = enemy.GetComponentInChildren<Renderer>();
            if (visual == null)
                throw new InvalidOperationException("ThuyBinh_01 has no Renderer");

            Vector3 feet = enemy.transform.position;
            float footprintRadius = 0.35f;

            // Clearance table, same shape as t31: the new actor must keep at least half a metre from every block
            // and wall, measured on the actor's own visual bounds.
            Bounds visualBounds = visual.bounds;
            float minGap = float.PositiveInfinity;
            string minGapName = "<none>";
            Renderer[] sceneRenderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);
            for (int i = 0; i < sceneRenderers.Length; i++)
            {
                Renderer other = sceneRenderers[i];
                if (other == visual || other.transform.IsChildOf(enemy.transform))
                    continue;

                string otherName = other.gameObject.name;
                if (!otherName.StartsWith("Obstacle_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("Wall_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("Dummy_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("ArenaFloor", StringComparison.Ordinal))
                    continue;

                float gap = GapBetween(visualBounds, other.bounds);
                Debug.Log("[SceneCapture] T38 CLEARANCE " + otherName + " gap=" + gap.ToString("F2") + "m");

                // The floor is ground: the actor always touches it, so it cannot count as a blocked direction.
                if (otherName.StartsWith("ArenaFloor", StringComparison.Ordinal))
                    continue;

                if (gap < minGap)
                {
                    minGap = gap;
                    minGapName = otherName;
                }
            }

            const float requiredClearance = 0.5f;
            bool clearanceOk = minGap >= requiredClearance;

            rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T38 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            Color telegraphColor = new Color(1f, 0.47843137f, 0.101960786f, 1f);
            int tintedBefore = CountTintPixels(camera, rt, visualBounds, telegraphColor);

            Shots arena = Shoot(camera, rt, background, T38ArenaPng);

            // EditMode never ticks the state machine, so the wind-up tint is applied through the very same call the
            // machine makes before a swing. Nothing here pretends to be live gameplay: the timeline itself is
            // asserted by ThuyBinhMathTests + ThuyBinhPlayModeTests, and the log says captureMode=EditMode.
            brain.ApplyTelegraphTint(true);
            bool tintOn = brain.HasTelegraphTint;

            int tintedAfter = CountTintPixels(camera, rt, visualBounds, telegraphColor);
            Shots telegraph = Shoot(camera, rt, background, T38TelegraphPng);

            brain.ApplyTelegraphTint(false);
            int tintedCleared = CountTintPixels(camera, rt, visualBounds, telegraphColor);

            Debug.Log("[SceneCapture] T38 ENEMY name=" + enemy.name + " feet=" + Format(feet) +
                      " health=" + health.Health.ToString("F2") + "/" + health.MaxHealth.ToString("F2") +
                      " poise=" + health.MaxPoise + " stagger=" + health.StaggerSeconds.ToString("F2") + "s" +
                      " speed=" + brain.MoveSpeed.ToString("F2") + "m/s aggro=" + brain.AggroRange.ToString("F2") + "m" +
                      " keep=" + brain.KeepDistance.ToString("F2") + "m" +
                      " telegraph=" + brain.TelegraphSeconds.ToString("F2") + "s active=" + brain.ActiveSeconds.ToString("F2") +
                      "s recover=" + brain.RecoverSeconds.ToString("F2") + "s cycle=" + brain.AttackCycleSeconds.ToString("F2") + "s" +
                      " reach=" + brain.AttackReach.ToString("F2") + "m arc=" + brain.AttackArcDegrees.ToString("F0") + "deg" +
                      " dmg=" + brain.AttackDamage.ToString("F2") +
                      " knockback=" + brain.KnockbackMetres.ToString("F2") + "m impulse=" +
                      SonThuy.Actors.EnemyBrain.ImpulseSpeedFor(brain.KnockbackMetres, 40f).ToString("F3") + "m/s" +
                      " cooldown=" + brain.CooldownMin.ToString("F2") + "-" + brain.CooldownMax.ToString("F2") + "s" +
                      " visualSize=" + Format(visualBounds.size) + " footprintRadius=" + footprintRadius.ToString("F2"));

            Debug.Log("[SceneCapture] T38_CLEARANCE_MIN min=" + minGap.ToString("F2") + "m at " + minGapName +
                      " required=" + requiredClearance.ToString("F2") + "m clearanceOk=" + clearanceOk);

            Debug.Log("[SceneCapture] T38 PIXELS arena=" + arena.ToReport() + " telegraph=" + telegraph.ToReport());
            Debug.Log("[SceneCapture] T38 TINT before=" + tintedBefore + " after=" + tintedAfter +
                      " cleared=" + tintedCleared + " tintOn=" + tintOn);

            bool statsOk = Mathf.Abs(health.MaxHealth - 40f) <= 1e-3f &&
                           Mathf.Abs(brain.AttackDamage - 8f) <= 1e-3f &&
                           Mathf.Abs(brain.AttackReach - 1.6f) <= 1e-3f &&
                           Mathf.Abs(brain.AttackArcDegrees - 60f) <= 1e-3f &&
                           Mathf.Abs(brain.AttackCycleSeconds - 0.97f) <= 1e-3f;
            bool depthOk = Mathf.Abs(feet.z) <= 1e-4f && Mathf.Abs(visualBounds.center.z) <= 1f;
            bool tintOk = tintedBefore == 0 && tintedAfter > 200 && tintedCleared == 0 && tintOn;
            bool pictureOk = File.Exists(T38ArenaPng) && File.Exists(T38TelegraphPng) &&
                             arena.Bytes > 1000 && telegraph.Bytes > 1000;

            exitCode = statsOk && depthOk && tintOk && pictureOk && clearanceOk ? 0 : 1;

            Debug.Log("[SceneCapture] T38_RESULT exit=" + exitCode +
                      " captureMode=EditMode arenaPng=" + T38ArenaPng + " arenaBytes=" + arena.Bytes +
                      " telegraphPng=" + T38TelegraphPng + " telegraphBytes=" + telegraph.Bytes +
                      " statsOk=" + statsOk + " depthOk=" + depthOk + " clearanceOk=" + clearanceOk +
                      " tintOk=" + tintOk + " pictureOk=" + pictureOk +
                      " minGap=" + minGap.ToString("F2") + "m footprintRadius=" + footprintRadius.ToString("F2") +
                      " position=" + feet.x.ToString("F2") + "," + feet.y.ToString("F2"));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T38 FAILED: " + exception);
        }
        finally
        {
            if (rt != null)
            {
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        EditorApplication.Exit(exitCode);
    }

    [MenuItem("Tools/Son Thuy/Capture T43 ThuyXa")]
    public static void CaptureT43Ranged()
    {
        int exitCode = 1;
        RenderTexture rt = null;
        GameObject bolt = null;

        try
        {
            Debug.Log("[SceneCapture] T43 device=" + SystemInfo.graphicsDeviceType + " '" +
                      SystemInfo.graphicsDeviceName + "' colorSpace=" + QualitySettings.activeColorSpace);

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = FindRigCamera();
            if (camera == null)
                throw new InvalidOperationException("no Camera on a CameraRig3Quarter object and no Camera.main");

            PrepareCamera(camera);

            GameObject enemy = GameObject.Find("ThuyXa_01");
            if (enemy == null)
                throw new InvalidOperationException("no GameObject named 'ThuyXa_01' in " + ScenePath);

            var brain = enemy.GetComponent<SonThuy.Actors.ThuyXaRangedBrain>();
            if (brain == null)
                throw new InvalidOperationException("ThuyXa_01 carries no ThuyXaRangedBrain in " + ScenePath);

            var health = enemy.GetComponent<SonThuy.Actors.EnemyHealth>();
            if (health == null)
                throw new InvalidOperationException("ThuyXa_01 carries no EnemyHealth in " + ScenePath);

            Renderer visual = enemy.GetComponentInChildren<Renderer>();
            if (visual == null)
                throw new InvalidOperationException("ThuyXa_01 has no Renderer");

            GameObject player = GameObject.Find("Player");
            if (player == null)
                throw new InvalidOperationException("no GameObject named 'Player' in " + ScenePath);

            Vector3 feet = enemy.transform.position;

            // The shot is taken along the clear lane at y = 5.5: nothing there shortens the line, so the picture
            // shows the 8 m rule itself. The clamp against a block is asserted by ThuyXaMathTests instead of being
            // staged here. EditMode never ticks the state machine, so the line is painted through the very same
            // call the wind-up makes, and the log says captureMode=EditMode.
            Vector3 playerSpot = new Vector3(2.5f, 4.6f, 0f);
            var playerController = player.GetComponent<CharacterController>();
            if (playerController != null)
                playerController.enabled = false;
            player.transform.position = playerSpot;
            if (playerController != null)
                playerController.enabled = true;
            Physics.SyncTransforms();

            // Clearance table, same shape as t31/t38: at least half a metre from every block and wall.
            Bounds visualBounds = visual.bounds;
            float minGap = float.PositiveInfinity;
            string minGapName = "<none>";
            Renderer[] sceneRenderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);
            for (int i = 0; i < sceneRenderers.Length; i++)
            {
                Renderer other = sceneRenderers[i];
                if (other == visual || other.transform.IsChildOf(enemy.transform))
                    continue;

                string otherName = other.gameObject.name;
                if (!otherName.StartsWith("Obstacle_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("Wall_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("Dummy_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("ThuyBinh_", StringComparison.Ordinal) &&
                    !otherName.StartsWith("ArenaFloor", StringComparison.Ordinal))
                    continue;

                float gap = GapBetween(visualBounds, other.bounds);
                Debug.Log("[SceneCapture] T43 CLEARANCE " + otherName + " gap=" + gap.ToString("F2") + "m");

                if (otherName.StartsWith("ArenaFloor", StringComparison.Ordinal))
                    continue;

                if (gap < minGap)
                {
                    minGap = gap;
                    minGapName = otherName;
                }
            }

            const float requiredClearance = 0.5f;
            bool clearanceOk = minGap >= requiredClearance;

            rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();
            Color background = camera.backgroundColor;

            Shots warmUp = Shoot(camera, rt, background, null);
            Debug.Log("[SceneCapture] T43 warm-up (discarded) " + warmUp.ToReport() + " msaa=" + rt.antiAliasing);

            int cyanBefore = CountCyanPixels(camera, rt);

            Vector2 direction = new Vector2(playerSpot.x - feet.x, playerSpot.y - feet.y).normalized;
            float paintedLength = brain.PaintAimLine(direction);
            int cyanLine = CountCyanPixels(camera, rt);
            Shots telegraph = Shoot(camera, rt, background, T43TelegraphPng);

            brain.ClearAimLine();
            int cyanCleared = CountCyanPixels(camera, rt);

            Vector2 muzzle = new Vector2(feet.x, feet.y) + direction * 0.45f;
            SonThuy.Combat.EnemyProjectile projectile = SonThuy.Combat.EnemyProjectile.Spawn(
                muzzle, direction, enemy.transform, 6f, 8f, 7f, brain.AimColorValue, 3.2f);
            if (projectile == null)
                throw new InvalidOperationException("EnemyProjectile.Spawn returned null");

            bolt = projectile.gameObject;
            Vector3 boltPosition = bolt.transform.position;
            int cyanBolt = CountCyanPixels(camera, rt);
            Shots boltShot = Shoot(camera, rt, background, T43BoltPng);

            float playerDistance = Vector2.Distance(new Vector2(feet.x, feet.y), new Vector2(playerSpot.x, playerSpot.y));

            Debug.Log("[SceneCapture] T43 ENEMY name=" + enemy.name + " feet=" + Format(feet) +
                      " health=" + health.Health.ToString("F2") + "/" + health.MaxHealth.ToString("F2") +
                      " poise=" + health.MaxPoise + " stagger=" + health.StaggerSeconds.ToString("F2") + "s" +
                      " speed=" + brain.MoveSpeed.ToString("F2") + "m/s aggro=" + brain.AggroRange.ToString("F2") + "m" +
                      " telegraph=" + brain.TelegraphSeconds.ToString("F2") + "s recover=" + brain.RecoverSeconds.ToString("F2") + "s" +
                      " dmg=" + brain.AttackDamage.ToString("F2") + " projectileSpeed=" + brain.ProjectileSpeed.ToString("F2") +
                      "m/s projectileRange=" + brain.ProjectileMaxDistance.ToString("F2") + "m" +
                      " volley=2 rest=" + SonThuy.Actors.ThuyXaRangedBrain.GddVolleyRestSeconds.ToString("F2") + "s" +
                      " band=" + SonThuy.Actors.ThuyXaRangedBrain.GddKeepNear.ToString("F2") + "-" +
                      SonThuy.Actors.ThuyXaRangedBrain.GddKeepFar.ToString("F2") + "m" +
                      " aimLength=" + brain.AimLineLengthValue.ToString("F2") +
                      " aimWidth=" + SonThuy.Actors.ThuyXaRangedBrain.GddAimLineWidth.ToString("F2") + "m" +
                      " lockAt=" + SonThuy.Actors.ThuyXaRangedBrain.AimLockSeconds.ToString("F2") + "s" +
                      " playerDistance=" + playerDistance.ToString("F2") + "m visualSize=" + Format(visualBounds.size));

            Debug.Log("[SceneCapture] T43_CLEARANCE_MIN min=" + minGap.ToString("F2") + "m at " + minGapName +
                      " required=" + requiredClearance.ToString("F2") + "m clearanceOk=" + clearanceOk);

            Debug.Log("[SceneCapture] T43 AIM paintedLength=" + paintedLength.ToString("F2") +
                      "m dir=" + direction.x.ToString("F2") + "," + direction.y.ToString("F2") +
                      " from=" + Format(new Vector3(feet.x, feet.y, 0f)) +
                      " playerAt=" + Format(playerSpot) +
                      " cyanBefore=" + cyanBefore + " cyanLine=" + cyanLine + " cyanCleared=" + cyanCleared);
            Debug.Log("[SceneCapture] T43 BOLT position=" + Format(boltPosition) + " travelled=3.20m" +
                      " cyanBolt=" + cyanBolt + " delta=" + (cyanBolt - cyanLine));
            Debug.Log("[SceneCapture] T43 PIXELS telegraph=" + telegraph.ToReport() + " boltShot=" + boltShot.ToReport());

            bool statsOk = Mathf.Abs(health.MaxHealth - 26f) <= 1e-3f &&
                           Mathf.Abs(brain.AttackDamage - 6f) <= 1e-3f &&
                           Mathf.Abs(brain.MoveSpeed - 1.8f) <= 1e-3f &&
                           Mathf.Abs(brain.TelegraphSeconds - 0.7f) <= 1e-3f &&
                           Mathf.Abs(brain.RecoverSeconds - 0.5f) <= 1e-3f &&
                           Mathf.Abs(brain.ProjectileSpeed - 7f) <= 1e-3f &&
                           Mathf.Abs(brain.AimLineWidthValue - 0.15f) <= 1e-3f;
            bool depthOk = Mathf.Abs(feet.z) <= 1e-4f && Mathf.Abs(boltPosition.z) <= 1e-4f;
            bool lineOk = cyanBefore == 0 && cyanLine > 500 && Mathf.Abs(paintedLength - 8f) <= 0.05f;
            // The line is cleared before the bolt is spawned, so the two are measured apart: the frame must be back
            // to zero cyan without the line and show the bolt's own pixels once it exists.
            bool boltOk = cyanCleared == 0 && cyanBolt > 60;
            bool pictureOk = File.Exists(T43TelegraphPng) && File.Exists(T43BoltPng) &&
                             telegraph.Bytes > 1000 && boltShot.Bytes > 1000;

            exitCode = statsOk && depthOk && clearanceOk && lineOk && boltOk && pictureOk ? 0 : 1;

            Debug.Log("[SceneCapture] T43_RESULT exit=" + exitCode +
                      " captureMode=EditMode telegraphPng=" + T43TelegraphPng + " telegraphBytes=" + telegraph.Bytes +
                      " boltPng=" + T43BoltPng + " boltBytes=" + boltShot.Bytes +
                      " statsOk=" + statsOk + " depthOk=" + depthOk + " clearanceOk=" + clearanceOk +
                      " lineOk=" + lineOk + " boltOk=" + boltOk + " pictureOk=" + pictureOk +
                      " paintedLength=" + paintedLength.ToString("F2") + "m minGap=" + minGap.ToString("F2") + "m" +
                      " position=" + feet.x.ToString("F2") + "," + feet.y.ToString("F2"));
        }
        catch (Exception exception)
        {
            Debug.LogError("[SceneCapture] T43 FAILED: " + exception);
        }
        finally
        {
            if (bolt != null)
                UnityEngine.Object.DestroyImmediate(bolt);

            if (rt != null)
            {
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// Counts cyan pixels over the whole frame. The aim line lives in world space at z = -1, outside the shooter's
    /// screen rect, so CountTintPixels cannot see it. The predicate separates the line from the two other cyan-ish
    /// things in the arena: the Mê Kông-blue Thủy Binh body has more blue than green, while the aim colour and the
    /// bolt always keep green above blue. That holds in both gamma and linear colour space, so the count does not
    /// depend on which one the project ships.
    /// </summary>
    private static int CountCyanPixels(Camera camera, RenderTexture target)
    {
        camera.targetTexture = target;
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;

        Color32[] pixels = texture.GetPixels32();
        int count = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 pixel = pixels[i];
            if (pixel.g > 180 && pixel.g - pixel.r > 60 && pixel.b < pixel.g && pixel.b > pixel.g - 70)
                count++;
        }

        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(texture);
        return count;
    }

    /// <summary>
    /// Counts pixels of the telegraph tint inside the actor's screen rect. The target has to be bound to the camera
    /// before projecting, because Camera.pixelWidth falls back to Screen.width when no target is set and batchmode
    /// has no screen (lesson from t32).
    /// </summary>
    private static int CountTintPixels(Camera camera, RenderTexture target, Bounds worldBounds, Color wanted)
    {
        camera.targetTexture = target;
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;

        Vector3 low = camera.WorldToScreenPoint(worldBounds.min);
        Vector3 high = camera.WorldToScreenPoint(worldBounds.max);
        int xMin = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(low.x, high.x)) - 4, 0, Width - 1);
        int xMax = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(low.x, high.x)) + 4, 0, Width - 1);
        int yMin = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(low.y, high.y)) - 4, 0, Height - 1);
        int yMax = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(low.y, high.y)) + 4, 0, Height - 1);

        Color32[] pixels = texture.GetPixels32();
        Color32 wanted32 = wanted;
        const int tolerance = 40;
        int count = 0;

        for (int y = yMin; y <= yMax; y++)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                Color32 pixel = pixels[y * Width + x];
                if (Mathf.Abs(pixel.r - wanted32.r) <= tolerance &&
                    Mathf.Abs(pixel.g - wanted32.g) <= tolerance &&
                    Mathf.Abs(pixel.b - wanted32.b) <= tolerance)
                    count++;
            }
        }

        camera.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(texture);
        return count;
    }
}
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Headless Windows player build, used as the Phase 0 acceptance gate (roadmap 16:
/// version control + clean compile + tests + build). The build output lives outside the
/// repository; set SONTHUY_BUILD_PATH to override the default temp location.
///
/// Run:
///   Unity.exe -batchmode -quit -projectPath SonThuy -executeMethod BuildScript.BuildWindows -logFile [log]
///
/// Exit code: 0 when BuildResult.Succeeded, 1 otherwise, so CI can gate on it.
/// </summary>
public static class BuildScript
{
    /// <summary>Environment variable that overrides the output executable path.</summary>
    public const string OutputPathVariable = "SONTHUY_BUILD_PATH";

    /// <summary>Default output, deliberately outside the Unity project.</summary>
    public const string DefaultOutputPath = "C:/Users/thang/AppData/Local/Temp/sonthuy-build/SonThuy.exe";

    /// <summary>
    /// The scene the play-test build boots into. A player starts in the FIRST scene of BuildPlayerOptions.scenes, and
    /// this project's Build Settings still list the Phase-0 greybox Encounter01 at index 0, so reusing that list shipped
    /// a build that opened the wrong scene (t50: the window showed the hand-drawn shrine of Encounter01, no arena floor,
    /// no player capsule, no hit point bar). The play-test player therefore contains exactly this one scene; Arena_03 is
    /// where the player, the two enemies, the HUD and the 3/4 camera rig live. Keep this order if you build again.
    /// </summary>
    public const string PlayableScenePath = "Assets/Scenes/Arena_03.unity";

    public static void BuildWindows()
    {
        int exitCode = 1;

        try
        {
            string outputPath = ResolveOutputPath();
            string[] scenes = CollectScenes();

            Debug.Log("[BuildScript] scenes (" + scenes.Length + "): " + string.Join(", ", scenes));
            Debug.Log("[BuildScript] output: " + outputPath);
            Debug.Log("[BuildScript] target: " + BuildTarget.StandaloneWindows64 + ", options: " + BuildOptions.Development);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.Development,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[BuildScript] Build succeeded -> " + summary.outputPath);
                Debug.Log("[BuildScript] BUILD_RESULT result=" + summary.result
                          + " totalErrors=" + summary.totalErrors
                          + " totalWarnings=" + summary.totalWarnings
                          + " totalSize=" + summary.totalSize
                          + " duration=" + summary.totalTime);
                exitCode = 0;
            }
            else
            {
                Debug.LogError("[BuildScript] Build failed: result=" + summary.result
                               + " totalErrors=" + summary.totalErrors
                               + " totalWarnings=" + summary.totalWarnings
                               + " output=" + summary.outputPath);
                exitCode = 1;
            }
        }
        catch (Exception exception)
        {
            Debug.LogError("[BuildScript] BuildWindows threw: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// The play-test scene alone; the enabled Build Settings scenes are only a fallback for a checkout that lost
    /// Arena_03, because their order (Encounter01 first) would boot the wrong scene.
    /// </summary>
    private static string[] CollectScenes()
    {
        if (File.Exists(PlayableScenePath))
        {
            Debug.Log("[BuildScript] play-test scene: " + PlayableScenePath
                      + " (single-scene player; the Build Settings order is ignored on purpose)");
            return new[] { PlayableScenePath };
        }

        Debug.LogWarning("[BuildScript] " + PlayableScenePath + " is missing, falling back to the Build Settings list");
        EditorBuildSettingsScene[] configured = EditorBuildSettings.scenes;
        int count = 0;
        for (int i = 0; i < configured.Length; i++)
        {
            if (configured[i].enabled)
                count++;
        }

        if (count > 0)
        {
            string[] enabledPaths = new string[count];
            int index = 0;
            for (int i = 0; i < configured.Length; i++)
            {
                if (configured[i].enabled)
                    enabledPaths[index++] = configured[i].path;
            }

            return enabledPaths;
        }

        Debug.LogWarning("[BuildScript] Build Settings has no enabled scene either, the player will be empty");
        return new string[0];
    }

    /// <summary>SONTHUY_BUILD_PATH when set, else the temp default; creates the parent folder.</summary>
    private static string ResolveOutputPath()
    {
        string fromEnvironment = Environment.GetEnvironmentVariable(OutputPathVariable);
        string outputPath = string.IsNullOrWhiteSpace(fromEnvironment) ? DefaultOutputPath : fromEnvironment;
        outputPath = outputPath.Replace('\\', '/');

        string directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            Debug.Log("[BuildScript] created output directory: " + directory);
        }

        return outputPath;
    }
}

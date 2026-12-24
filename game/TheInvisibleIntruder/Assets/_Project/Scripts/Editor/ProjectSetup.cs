using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TheInvisibleIntruder.Core;

namespace TheInvisibleIntruder.EditorTools
{
    /// <summary>
    /// One-shot project configuration, Boot scene creation, and Windows smoke build.
    /// Invoke from the menu or batchmode:
    ///   Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod TheInvisibleIntruder.EditorTools.ProjectSetup.SetupAndSmokeBuild
    /// </summary>
    public static class ProjectSetup
    {
        public const string BootScenePath = "Assets/_Project/Scenes/Boot.unity";
        private const string CompanyName = "Pine Grove Works";
        private const string ProductName = "The Invisible Intruder";
        private const string ApplicationId = "com.pinegroveworks.theinvisibleintruder";

        [MenuItem("The Invisible Intruder/Setup/Configure Project")]
        public static void ConfigureProject()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, ApplicationId);
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
                if (!switched)
                {
                    throw new InvalidOperationException("Could not switch the active build target to StandaloneWindows64.");
                }
            }

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Project configured for Windows x64 / IL2CPP.");
        }

        [MenuItem("The Invisible Intruder/Setup/Create Boot Scene")]
        public static void CreateBootScene()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BootScenePath) ?? "Assets/_Project/Scenes");
            AssetDatabase.Refresh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.105f, 0.12f, 1f);
            cameraObject.AddComponent<AudioListener>();

            GameObject app = new GameObject("SmokeBootstrap");
            app.AddComponent<SmokeBootstrap>();

            bool saved = EditorSceneManager.SaveScene(scene, BootScenePath);
            if (!saved)
            {
                throw new InvalidOperationException("Failed to save " + BootScenePath);
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Setup] Boot scene created at " + BootScenePath);
        }

        [MenuItem("The Invisible Intruder/Setup/Build Windows Smoke Player")]
        public static void BuildWindowsSmokePlayer()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string buildDirectory = Path.Combine(projectRoot, "Builds", "Smoke");
            Directory.CreateDirectory(buildDirectory);
            string executablePath = Path.Combine(buildDirectory, "TheInvisibleIntruder.exe");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { BootScenePath },
                locationPathName = executablePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log(string.Format(
                "[Setup] Build result: {0} | errors: {1} | warnings: {2} | size: {3:N1} MB | output: {4}",
                summary.result,
                summary.totalErrors,
                summary.totalWarnings,
                summary.totalSize / (1024.0 * 1024.0),
                executablePath));

            if (summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Windows smoke build failed: " + summary.result);
            }
        }

        /// <summary>Batchmode entry point.</summary>
        public static void SetupAndSmokeBuild()
        {
            try
            {
                ConfigureProject();
                CreateBootScene();
                BuildWindowsSmokePlayer();
                Debug.Log("[Setup] SETUP_AND_SMOKE_BUILD_OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Setup] SETUP_AND_SMOKE_BUILD_FAILED: " + exception);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }
    }
}

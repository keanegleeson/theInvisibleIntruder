using System;
using System.IO;
using TheInvisibleIntruder.Exploration;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheInvisibleIntruder.EditorTools
{
    /// <summary>Import rules for pre-rendered views and characters.</summary>
    public sealed class ExplorationImport : AssetPostprocessor
    {
        private const string Root = "Assets/_Project/Resources/";

        private void OnPreprocessTexture()
        {
            TextureImporter importer = (TextureImporter)assetImporter;
            if (assetPath.StartsWith(Root + "Rooms/", StringComparison.Ordinal))
            {
                importer.maxTextureSize = 8192;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.wrapModeU = TextureWrapMode.Repeat;
                importer.wrapModeV = TextureWrapMode.Clamp;
            }
            else if (assetPath.StartsWith(Root + "Cast/", StringComparison.Ordinal))
            {
                importer.textureType = assetPath.EndsWith("_normal.png", StringComparison.Ordinal) ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.alphaIsTransparency = true;
                importer.mipMapsPreserveCoverage = true;
                importer.anisoLevel = 8;
            }
        }

        private void OnPreprocessModel()
        {
            if (assetPath.StartsWith(Root + "Cast/", StringComparison.Ordinal))
            {
                ModelImporter importer = (ModelImporter)assetImporter;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.importBlendShapes = true;
                importer.importAnimation = false;
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.importCameras = false;
                importer.importLights = false;
            }
        }
    }

    /// <summary>Creates the exploration scene, switches URP to its 3D renderer and builds the Windows player.</summary>
    public static class ExplorationSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string RendererPath = "Assets/Settings/Renderer3D.asset";
        private const string PipelinePath = "Assets/Settings/UniversalRP.asset";

        public static void SetupAndBuild()
        {
            try
            {
                ProjectSetup.ConfigureProject();
                UseForwardRenderer();
                CreateScene();
                Build();
                Debug.Log("[Setup] EXPLORATION_BUILD_OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Setup] EXPLORATION_BUILD_FAILED: " + exception);
                EditorApplication.Exit(1);
            }
        }

        private static void UseForwardRenderer()
        {
            UnityEngine.Object renderer = AssetDatabase.LoadMainAssetAtPath(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance("UniversalRendererData");
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            SerializedObject pipeline = new SerializedObject(AssetDatabase.LoadMainAssetAtPath(PipelinePath));
            SerializedProperty list = pipeline.FindProperty("m_RendererDataList");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            pipeline.FindProperty("m_DefaultRendererIndex").intValue = 0;
            pipeline.FindProperty("m_MSAA").intValue = 4;
            pipeline.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            camera.GetComponent<Camera>().backgroundColor = Color.black;
            new GameObject("Exploration", typeof(ExplorationRoot));
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Office", "TheInvisibleIntruder.exe"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            Debug.Log("[Setup] Office build: " + report.summary.result + " errors " + report.summary.totalErrors);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Build failed");
            }
        }
    }
}

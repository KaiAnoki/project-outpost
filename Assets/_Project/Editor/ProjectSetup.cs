using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Outpost.Editor
{
    public static class ProjectSetup
    {
        private const string PipelinePath = "Assets/_Project/Config/OutpostPipeline.asset";
        private const string RendererPath = "Assets/_Project/Config/OutpostRenderer.asset";
        private const string PalettePath = "Assets/_Project/Art/Resources/PlaceholderPalette.mat";

        [InitializeOnLoadMethod]
        private static void ScheduleSetup()
        {
            EditorApplication.delayCall += PrepareIfMissing;
        }

        private static void PrepareIfMissing()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += PrepareIfMissing;
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath) == null ||
                AssetDatabase.LoadAssetAtPath<Material>(PalettePath) == null)
                PrepareFoundation();
        }

        [MenuItem("Outpost/Prepare Foundation")]
        public static void PrepareFoundation()
        {
            RequireEditorVersion();
            Directory.CreateDirectory("Assets/_Project/Art/Resources");
            AssetDatabase.Refresh();
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.name = "OutpostPipeline";
                pipeline.msaaSampleCount = 2;
                pipeline.supportsHDR = false;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline = pipeline;
            // Avoid a quality-level override silently switching the Web build back to the built-in renderer.
            var originalQuality = QualitySettings.GetQualityLevel();
            for (var i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(originalQuality, false);
            if (AssetDatabase.LoadAssetAtPath<Material>(PalettePath) == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new InvalidOperationException("URP Lit shader did not resolve.");
                // Resources retains the shader used by runtime-created primitive materials in Web builds.
                var palette = new Material(shader) { name = "PlaceholderPalette" };
                palette.EnableKeyword("_EMISSION");
                AssetDatabase.CreateAsset(palette, PalettePath);
            }
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Bootstrap.unity", true),
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Home.unity", true),
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Arena01.unity", true)
            };
            PlayerSettings.companyName = "Independent";
            PlayerSettings.productName = "Project Outpost";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.runInBackground = false;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            PlayerSettings.WebGL.template = "PROJECT:Outpost";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            CombatSetup.Ensure();
            PlayerSettings.bundleVersion = "0.1.0";
            AssetDatabase.SaveAssets();
            Debug.Log("Outpost foundation settings prepared. This does not validate gameplay or a Web export.");
        }

        public static void RequireEditorVersion()
        {
            if (Application.unityVersion != "6000.3.26f1")
                throw new InvalidOperationException("Expected Unity 6000.3.26f1, found " + Application.unityVersion);
        }
    }
}

using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Kutay.EditorTools
{
    /// <summary>Creates the scene, the renderer and the settings, and builds the game. Menu: Kutay.</summary>
    public static class Setup
    {
        const string Scene = "Assets/Kutay/Kutay.unity", Pipe = "Assets/Kutay/Settings/Kutay_URP.asset", Rend = "Assets/Kutay/Settings/Kutay_Renderer.asset";
        [MenuItem("Kutay/Prepare project")]
        public static void Prepare()
        {
            if (!File.Exists(Rend)) AssetDatabase.CopyAsset("Assets/SourceFiles/Settings/PC_Renderer.asset", Rend); if (!File.Exists(Pipe)) AssetDatabase.CopyAsset("Assets/SourceFiles/Settings/PC_RPAsset.asset", Pipe);
            var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Rend); foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Rend)) if (o is ScriptableRendererFeature) Object.DestroyImmediate(o, true); rd.rendererFeatures.Clear();
            Add(rd, "PostA", FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing, ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal | ScriptableRenderPassInput.Color); Add(rd, "PostB", FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing, ScriptableRenderPassInput.Color); EditorUtility.SetDirty(rd); AssetDatabase.SaveAssets(); var so = new SerializedObject(rd); var map = so.FindProperty("m_RendererFeatureMap"); map.arraySize = rd.rendererFeatures.Count; for (int i = 0; i < map.arraySize; i++) { AssetDatabase.TryGetGUIDAndLocalFileIdentifier(rd.rendererFeatures[i], out _, out long id); map.GetArrayElementAtIndex(i).longValue = id; } so.ApplyModifiedPropertiesWithoutUndo();
            var pa = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Pipe); var sp = new SerializedObject(pa); void Set(string n, int v) { var p = sp.FindProperty(n); if (p == null) { Debug.LogWarning("no " + n); return; } if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v != 0; else if (p.propertyType == SerializedPropertyType.Float) p.floatValue = v; else p.intValue = v; }
            sp.FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue = rd; Set("m_MSAA", 1); Set("m_RenderScale", 1); Set("m_RequireDepthTexture", 1); Set("m_RequireOpaqueTexture", 0); Set("m_SupportsHDR", 1); Set("m_MainLightShadowsSupported", 1); Set("m_MainLightRenderingMode", 1); Set("m_MainLightShadowmapResolution", 2048); Set("m_ShadowDistance", 90); Set("m_ShadowCascadeCount", 1); Set("m_SoftShadowsSupported", 0); Set("m_AdditionalLightsRenderingMode", 0); Set("m_AdditionalLightShadowsSupported", 0); sp.ApplyModifiedPropertiesWithoutUndo();
            GraphicsSettings.defaultRenderPipeline = pa; int q = QualitySettings.GetQualityLevel(); for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = pa; } QualitySettings.SetQualityLevel(q, false);
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("Kutay (press Play)").AddComponent<Game>(); RenderSettings.skybox = null; RenderSettings.ambientMode = AmbientMode.Flat; EditorSceneManager.SaveScene(s, Scene); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
            PlayerSettings.companyName = "emremct"; PlayerSettings.productName = "Kutay"; PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.emremct.kutay"); PlayerSettings.defaultIsNativeResolution = true; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = true; PlayerSettings.colorSpace = ColorSpace.Linear; AssetDatabase.SaveAssets(); Debug.Log("KUTAY prepared");
        }
        static void Add(UniversalRendererData rd, string name, FullScreenPassRendererFeature.InjectionPoint at, ScriptableRenderPassInput need)
        {
            string mp = "Assets/Kutay/Resources/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(mp); var sh = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Kutay/Resources/Shaders/" + name + ".shader"); if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, mp); } m.shader = sh; var f = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>(); f.name = name; f.passMaterial = m; f.passIndex = 0; f.injectionPoint = at; f.requirements = need; f.fetchColorBuffer = true; AssetDatabase.AddObjectToAsset(f, rd); rd.rendererFeatures.Add(f);
        }
        [MenuItem("Kutay/Build for Mac")] public static void Mac() => Build(BuildTarget.StandaloneOSX, "Builds/Mac/Kutay.app");
        [MenuItem("Kutay/Build for the web")]
        public static void Web() { PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip; PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.template = "PROJECT:Kutay"; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.nameFilesAsHashes = false; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly; PlayerSettings.WebGL.powerPreference = WebGLPowerPreference.HighPerformance; PlayerSettings.WebGL.initialMemorySize = 192; PlayerSettings.WebGL.maximumMemorySize = 1024; PlayerSettings.SplashScreen.show = false; Build(BuildTarget.WebGL, "Builds/Web"); }
        static void Build(BuildTarget t, string path) { AssetDatabase.Refresh(); Directory.CreateDirectory(Path.GetDirectoryName(path)); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = path, target = t, options = BuildOptions.None }); Debug.Log("KUTAY build " + r.summary.result + " " + r.summary.totalSize / 1000000 + " MB in " + r.summary.totalTime); }
    }
}

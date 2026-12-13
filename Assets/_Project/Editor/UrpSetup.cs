#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AmbivalentSolipsism.EditorTools
{
    // Итерация 002: автоматическое назначение URP 2D при первом открытии
    // проекта. Создаёт пайплайн-ассеты в Assets/_Project/Settings/URP2D,
    // назначает GraphicsSettings и добавляет Global Light 2D в сцену L01.
    [InitializeOnLoad]
    public static class UrpSetup
    {
        private const string SettingsDir = "Assets/_Project/Settings/URP2D";
        private const string PipelinePath = SettingsDir + "/UniversalRP_2D.asset";
        private const string RendererPath = SettingsDir + "/Renderer2D.asset";
        private const string EntryScene = "Assets/_Project/Scenes/L01_Strategy_Revolution.unity";

        static UrpSetup()
        {
            EditorApplication.delayCall += RunOnce;
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        [MenuItem("Амбивалентный Солипсизм/Настройки/Назначить URP 2D")]
        public static void RunOnce()
        {
            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                EnsureFolder(SettingsDir);
                Renderer2DData renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);

                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                SerializedObject so = new SerializedObject(pipeline);
                SerializedProperty list = so.FindProperty("m_RendererDataList");
                if (list != null)
                {
                    list.arraySize = 1;
                    list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                }
                SerializedProperty index = so.FindProperty("m_DefaultRendererIndex");
                if (index != null) index.intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
                AssetDatabase.SaveAssets();
            }

            if (GraphicsSettings.defaultRenderPipeline != pipeline)
            {
                GraphicsSettings.defaultRenderPipeline = pipeline;
                Debug.Log("Амбивалентный Солипсизм: URP 2D назначен пайплайном по умолчанию (" + PipelinePath + ").");
            }
            EnsureGlobalLight(EditorSceneManager.GetActiveScene());
        }

        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
        {
            EnsureGlobalLight(scene);
        }

        private static void EnsureGlobalLight(UnityEngine.SceneManagement.Scene scene)
        {
            if (!scene.IsValid() || scene.path != EntryScene) return;
            Light2D[] lights = Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].lightType == Light2D.LightType.Global) return;

            GameObject go = new GameObject("Global Light 2D");
            Light2D light2D = go.AddComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Global;
            light2D.intensity = 1f;
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Амбивалентный Солипсизм: в сцену L01 добавлен Global Light 2D для URP 2D.");
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif

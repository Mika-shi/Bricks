#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BrickChill.Editor
{
    [InitializeOnLoad]
    public static class BrickChillSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        static BrickChillSetup()
        {
            EditorApplication.delayCall += EnsureMainSceneExists;
        }

        private static void EnsureMainSceneExists()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (!File.Exists(ScenePath))
            {
                CreateAndOpenMainScene();
            }
        }

        [MenuItem("BrickChill/Создать и открыть сцену Main")]
        public static void CreateAndOpenMainScene()
        {
            if (!Directory.Exists("Assets/Scenes"))
                Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var bootstrapGo = new GameObject("GameBootstrap");
            bootstrapGo.AddComponent<GameBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.Refresh();
            Debug.Log("[BrickChill] Сцена Assets/Scenes/Main.unity создана и готова! Нажмите Play.");
        }
    }
}
#endif

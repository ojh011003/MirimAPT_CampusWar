#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MirimAPT.World.Editor
{
    public static class MainMenuBuilder
    {
        [MenuItem("Tools/MirimAPT/Create Main Menu")]
        public static void Create()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Main Menu");
            root.AddComponent<MainMenuController>();
            const string path = "Assets/Scenes/MainMenu.unity";
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[] {
                new EditorBuildSettingsScene(path, true),
                new EditorBuildSettingsScene("Assets/Scenes/MirimV4.unity", true)
            };
            Debug.Log("MainMenu created and configured as the first build scene.");
        }
    }
}
#endif

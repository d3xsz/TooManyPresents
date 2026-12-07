using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Noel.Editor
{
    /// <summary>Repeatable project setup steps. Existing scenes are never overwritten.</summary>
    public static class ProjectSetup
    {
        private static readonly string[] ScenePaths =
        {
            "Assets/_Project/Scenes/Boot.unity",
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Factory.unity"
        };

        [MenuItem("Noel/Setup/Create Scenes and Build List")]
        public static void CreateScenesAndBuildList()
        {
            var buildScenes = new EditorBuildSettingsScene[ScenePaths.Length];
            for (int i = 0; i < ScenePaths.Length; i++)
            {
                string path = ScenePaths[i];
                if (!File.Exists(path))
                {
                    Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                    EditorSceneManager.SaveScene(scene, path);
                    EditorSceneManager.CloseScene(scene, true);
                }

                buildScenes[i] = new EditorBuildSettingsScene(path, true);
            }

            EditorBuildSettings.scenes = buildScenes;
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Noel.Presentation
{
    /// <summary>Leaving the game, and starting it from the main menu whichever scene Play was pressed in.</summary>
    public static class GameExit
    {
        private const string MenuScene = "MainMenu";
        private const string GameScene = "Factory";

        /// <summary>Closes the game; in the editor it stops Play, where quitting does nothing.</summary>
        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Before anything in the game scene wakes up, so starting there does not begin or save a game on its own.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartFromTheMenu()
        {
            Scene first = SceneManager.GetActiveScene();
            if (first.name != GameScene)
                return;

            foreach (GameObject root in first.GetRootGameObjects())
                root.SetActive(false);
            SceneManager.LoadScene(MenuScene);
        }
    }
}

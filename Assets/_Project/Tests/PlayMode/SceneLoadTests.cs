using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    public sealed class SceneLoadTests
    {
        [UnityTest]
        public IEnumerator Scene_LoadsFromBuildList(
            [Values("MainMenu", "Factory")] string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name);
        }
    }
}

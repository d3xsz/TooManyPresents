using System.IO;
using Noel.Core;
using NUnit.Framework;
using UnityEngine;

namespace Noel.Tests.PlayMode
{
    /// <summary>Runs once around all PlayMode tests and keeps them away from the player's save and devices.</summary>
    [SetUpFixture]
    public sealed class TestSaveIsolation
    {
        public static string Path => System.IO.Path.Combine(Application.temporaryCachePath, "playmode_test_save.json");

        private Language _language;

        [OneTimeSetUp]
        public void UseTestSave()
        {
            SaveService.PathOverride = Path;
            File.Delete(Path);
            _language = Localization.Current;
            Localization.Current = Language.Turkish;
        }

        [OneTimeTearDown]
        public void StopUsingTestSave()
        {
            SaveService.PathOverride = null;
            Localization.Current = _language;
            TestInput.GiveBack();
        }
    }
}

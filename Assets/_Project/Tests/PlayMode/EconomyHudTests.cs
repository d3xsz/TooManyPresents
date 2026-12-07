using System.Collections;
using Noel.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Opens real boxes and reads the result from the HUD.</summary>
    public sealed class EconomyHudTests : FactorySceneTest
    {
        [UnityTest]
        public IEnumerator Player_StartsWithNothing()
        {
            Assert.AreEqual("0", HudText("Joy/Value"));
            Assert.AreEqual("Neşe", HudText("Joy/Label"));
            Assert.AreEqual("0 / 20", HudText("Bag/Value"));
            yield break;
        }

        [UnityTest]
        public IEnumerator OpeningBox_FillsTheBag_AndShowsTheToy()
        {
            yield return OpenBox("ribboned");

            Assert.AreEqual("0", HudText("Joy/Value"), "Only the grinder pays");
            Assert.AreEqual("1 / 20", HudText("Bag/Value"));
            var texts = Resources.FindObjectsOfTypeAll<TextTable>()[0];
            Assert.AreEqual(texts.Get(LastToy.NameKey), HudText("RewardPopups/Popup_0", false));
        }

        [UnityTest]
        public IEnumerator StarBox_StartsSnowstorm_WhichTriplesTheNextToy()
        {
            Assert.IsFalse(IsShown("Snowstorm/Panel"));

            yield return OpenBox("star");
            Assert.AreEqual(LastToy.Value, LastToyValue, "The star box itself does not profit");
            Assert.IsTrue(IsShown("Snowstorm/Panel"));

            yield return OpenBox("small");
            // The shelf adds a percent for the toy that it already has.
            Assert.That(LastToyValue / LastToy.Value, Is.InRange(3d, 3.1d));
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator Combo_AppearsWithSecondBox_AndFadesAway()
        {
            yield return OpenBox("small");
            Assert.IsFalse(IsShown("Combo/Panel"));

            yield return OpenBox("small");
            Assert.IsTrue(IsShown("Combo/Panel"));
            Assert.AreEqual("Kombo 2", HudText("Combo/Panel/Count"));
            Assert.AreEqual("x1", HudText("Combo/Panel/Multiplier"));

            yield return new WaitForSeconds(10.5f);
            Assert.IsFalse(IsShown("Combo/Panel"));
        }

        private static bool IsShown(string path) => HudElement(path).gameObject.activeInHierarchy;
    }
}

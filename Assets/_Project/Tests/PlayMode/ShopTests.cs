using System.Collections;
using System.Collections.Generic;
using Noel.Core;
using Noel.Gameplay;
using Noel.Presentation;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Buys upgrades through the real shop and opens boxes with them.</summary>
    public sealed class ShopTests : FactorySceneTest
    {
        // Enough for the mittens and the bag, but not for the letter opener.
        private const double Joy = 110d;

        private static string JoyAfterTool => NumberFormatter.Short(Joy - CostOf("tool"));

        protected override SaveData CreateInitialSave()
        {
            SaveData save = base.CreateInitialSave();
            save.joy = Joy;
            return save;
        }

        [UnityTest]
        public IEnumerator Shop_Opens_HoldsThePlayer_AndLetsGoAgain()
        {
            Assert.IsFalse(IsShopVisible());

            yield return Press(GamepadButton.West);
            Assert.IsTrue(IsShopVisible());
            Assert.IsNotNull(EventSystem.current.currentSelectedGameObject);

            Vector3 position = Player.position;
            Quaternion view = Camera.main.transform.rotation;
            yield return Hold(new GamepadState { leftStick = Vector2.up, rightStick = Vector2.right }, 0.4f);
            Assert.Less(WalkedFrom(position), 0.01f);
            Assert.Less(Quaternion.Angle(view, Camera.main.transform.rotation), 0.1f);
            Assert.AreEqual(1f, Time.timeScale, "The game goes on behind the shop");

            yield return Press(GamepadButton.West);
            Assert.IsFalse(IsShopVisible());
            Assert.IsNull(EventSystem.current.currentSelectedGameObject);

            yield return Hold(new GamepadState { leftStick = Vector2.up }, 0.4f);
            Assert.Greater(WalkedFrom(position), 0.5f);
        }

        [UnityTest]
        public IEnumerator Escape_ClosesTheShop_WithoutPausing()
        {
            var gate = Object.FindAnyObjectByType<PlayerInputGate>();
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                yield return PressKey(keyboard, Key.Tab);
                Assert.IsTrue(IsShopVisible());

                yield return PressKey(keyboard, Key.Escape);
                Assert.IsFalse(IsShopVisible());
                Assert.IsFalse(gate.IsPaused);

                yield return PressKey(keyboard, Key.Escape);
                Assert.IsTrue(gate.IsPaused);

                yield return PressKey(keyboard, Key.Tab);
                Assert.IsFalse(IsShopVisible(), "The shop stays shut while paused");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest]
        public IEnumerator Tool_IsBoughtWithTheGamepad_AndSavesStrokes()
        {
            yield return Press(GamepadButton.West);
            Assert.AreEqual("110 Neşe", Text(Panel, "Joy"));
            Assert.AreEqual(NumberFormatter.Short(CostOf("tool")) + " Neşe", NodeText("tool", "Cost"));
            Assert.AreEqual("0/5", NodeText("tool", "Level"));
            Assert.AreEqual("Daha İyi Alet", Text(Panel, "Detail/Name"));
            StringAssert.Contains("Çıplak el\nSonraki seviye: Sıcak eldiven", Text(Panel, "Detail/Change"));
            Assert.AreEqual(1, CountVisibleNodes(), "The tree starts with its root");

            yield return Press(GamepadButton.South);
            Assert.AreEqual(JoyAfterTool, HudText("Joy/Value"));
            Assert.AreEqual(NumberFormatter.Short(CostOf("tool", 1)) + " Neşe", NodeText("tool", "Cost"));
            Assert.AreEqual("1/5", NodeText("tool", "Level"));
            Assert.Greater(CountVisibleNodes(), 5, "The first level brings the branches");
            Assert.AreEqual(1f, NodeAlpha("bag"));
            Assert.AreEqual("Kilitli", NodeText("strength", "Cost"), "It needs the second level");
            Assert.Less(NodeAlpha("strength"), 1f);

            yield return Press(GamepadButton.South);
            Assert.AreEqual(JoyAfterTool, HudText("Joy/Value"), "Nothing happens without enough Joy");

            yield return Press(GamepadButton.East);
            yield return LookAt(FindCell("small"));
            yield return Press(GamepadButton.South);
            Assert.AreEqual(4, Hands.Box.TotalSteps);
            yield return TearOpen();
        }

        [UnityTest]
        public IEnumerator BiggerBag_IsReachedWithTheDpad_AndHoldsMoreAtOnce()
        {
            yield return Press(GamepadButton.West);
            yield return Press(GamepadButton.South);
            Transform content = Panel.Find("Tree/Content");
            Vector3 before = content.position;
            for (int i = 0; i < 3 && EventSystem.current.currentSelectedGameObject.name != "Node_bag"; i++)
                yield return Press(GamepadButton.DpadLeft);
            Assert.AreEqual("Node_bag", EventSystem.current.currentSelectedGameObject.name);
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(content.position.x, before.x + 10f, "The tree follows the selection");
            var fill = (RectTransform)TreeNode("tool").Find("BarTrack/Inside/Bar");
            Assert.AreEqual(0.2f, fill.anchorMax.x, 0.01f, "One of five levels");
            Assert.IsTrue(TreeNode("bag").Find("Selected").GetComponent<UnityEngine.UI.Image>().enabled);
            Assert.IsFalse(TreeNode("tool").Find("Selected").GetComponent<UnityEngine.UI.Image>().enabled);

            yield return Press(GamepadButton.South);
            Assert.AreEqual(NumberFormatter.Short(Joy - CostOf("tool") - CostOf("bag")), HudText("Joy/Value"));
            Assert.AreEqual("0 / 30", HudText("Bag/Value"));
        }

        /// <summary>Everything bought once, so that every node is there.</summary>
        [UnityTest]
        public IEnumerator FullTree_HasNoTextThatIsTooLong()
        {
            SaveData save = CreateInitialSave();
            UpgradeDefinition[] definitions = new List<UpgradeDefinition>(Object.FindAnyObjectByType<UpgradeSystem>().Service.Definitions).ToArray();
            save.upgrades = System.Array.ConvertAll(definitions, definition => new UpgradeSave { id = definition.Id, level = 1 });
            yield return Reload(save);
            yield return Press(GamepadButton.West);
            Assert.AreEqual(definitions.Length, CountVisibleNodes());

            foreach (Transform node in Nodes)
            {
                EventSystem.current.SetSelectedGameObject(node.gameObject);
                yield return null;
                AssertFits(node, "Name", "Cost", "Level");
                AssertFits(Panel.Find("Detail"), "Name", "Description", "Change", "Cost");
            }
        }

        [UnityTest]
        public IEnumerator Tree_CanBeDraggedWithTheMouse_AndZoomed()
        {
            yield return Press(GamepadButton.West);
            var tree = Panel.Find("Tree");
            var content = (RectTransform)tree.Find("Content");
            var pointer = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left, position = new Vector2(Screen.width * 0.3f, Screen.height * 0.3f)
            };
            Vector2 before = content.anchoredPosition;
            GameObject target = tree.gameObject;
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.initializePotentialDrag);
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.beginDragHandler);
            pointer.position += new Vector2(120f, 40f);
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.dragHandler);
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.endDragHandler);
            Assert.Greater(content.anchoredPosition.x, before.x + 10f);

            float scale = content.localScale.x;
            pointer.scrollDelta = new Vector2(0f, 1f);
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.scrollHandler);
            Assert.Greater(content.localScale.x, scale);
        }

        [UnityTest]
        public IEnumerator Reload_KeepsTheLevels()
        {
            yield return Buy("tool");

            yield return Reload();

            Assert.AreEqual(JoyAfterTool, HudText("Joy/Value"));
            yield return Press(GamepadButton.West);
            Assert.AreEqual("1/5", NodeText("tool", "Level"));
        }

        /// <summary>Along the floor; right after loading the player still settles by a few centimetres.</summary>
        private float WalkedFrom(Vector3 position) =>
            Vector3.ProjectOnPlane(Player.position - position, Vector3.up).magnitude;

        private static IEnumerator PressKey(Keyboard keyboard, Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        private static Transform Panel => Object.FindAnyObjectByType<UpgradeTreePanel>().transform.Find("Panel");

        private static Transform Nodes => Panel.Find("Tree/Content/Nodes");

        private static bool IsShopVisible() => Panel.gameObject.activeInHierarchy;

        private static int CountVisibleNodes()
        {
            int count = 0;
            foreach (Transform node in Nodes)
                count += node.gameObject.activeSelf ? 1 : 0;
            return count;
        }

        private static float NodeAlpha(string id) => TreeNode(id).GetComponent<CanvasGroup>().alpha;

        private static string NodeText(string id, string element) => Text(TreeNode(id), element);

        private static string Text(Transform parent, string element)
        {
            var text = parent.Find(element).GetComponent<TMP_Text>();
            text.ForceMeshUpdate();
            return text.GetParsedText();
        }

        private static void AssertFits(Transform parent, params string[] elements)
        {
            foreach (string element in elements)
            {
                var text = parent.Find(element).GetComponent<TMP_Text>();
                text.ForceMeshUpdate();
                Assert.IsFalse(text.isTextOverflowing, $"{parent.name}/{element}: {text.text}");
                Assert.LessOrEqual(text.textBounds.size.x, text.rectTransform.rect.width + 4f, $"{parent.name}/{element}: {text.text}");
            }
        }
    }
}

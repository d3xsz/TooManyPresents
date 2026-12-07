using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Noel.Tests.EditMode
{
    /// <summary>Every command must work on both keyboard/mouse and gamepad.</summary>
    public sealed class NoelInputTests
    {
        private const string AssetPath = "Assets/_Project/Input/NoelInput.inputactions";

        [TestCase("Player/Move")]
        [TestCase("Player/Look")]
        [TestCase("Player/Open")]
        [TestCase("Player/ToggleShop")]
        [TestCase("Player/Pause")]
        [TestCase("UI/Navigate")]
        [TestCase("UI/Submit")]
        [TestCase("UI/Cancel")]
        public void Action_HasKeyboardMouseAndGamepadBindings(string actionPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
            Assert.IsNotNull(asset, AssetPath);

            InputAction action = asset.FindAction(actionPath);
            Assert.IsNotNull(action, actionPath);
            Assert.IsTrue(HasGroup(action, "Keyboard&Mouse"), "Missing keyboard/mouse binding");
            Assert.IsTrue(HasGroup(action, "Gamepad"), "Missing gamepad binding");
        }

        private static bool HasGroup(InputAction action, string group)
        {
            foreach (InputBinding binding in action.bindings)
            {
                if (binding.groups != null && binding.groups.Contains(group))
                    return true;
            }

            return false;
        }
    }
}

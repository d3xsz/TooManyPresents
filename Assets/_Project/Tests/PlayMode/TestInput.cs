using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>
    /// Swaps the real mouse, keyboard and gamepads for a virtual gamepad and back. A test whose set-up fails
    /// gets no tear-down and a stopped run gets neither, so the player's devices also come back after each
    /// run and before Play mode starts.
    /// </summary>
    internal static class TestInput
    {
        private static bool _isTaken;
        private static InputSettings.BackgroundBehavior _previousBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode _previousEditorInput;

        public static Gamepad Take()
        {
            GiveBack();
            InputSettings settings = InputSystem.settings;
            _previousBackground = settings.backgroundBehavior;
            _previousEditorInput = settings.editorInputBehaviorInPlayMode;
            _isTaken = true;

            // The editor is usually not the focused window while tests run.
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;

            // Moving the real mouse while the tests run would turn the player away from the target.
            // Turning off a mouse that was just moved can make the Input System assert about an action map it has
            // already let go of; harmless, and not something the game did.
            bool ignored = LogAssert.ignoreFailingMessages;
            LogAssert.ignoreFailingMessages = true;
            foreach (InputDevice device in PlayerDevices())
                InputSystem.DisableDevice(device);
            LogAssert.ignoreFailingMessages = ignored;
            return InputSystem.AddDevice<Gamepad>();
        }

        public static void GiveBack()
        {
            foreach (InputDevice device in PlayerDevices())
            {
                if (!device.native)
                    InputSystem.RemoveDevice(device);
                else if (!device.enabled)
                    InputSystem.EnableDevice(device);
            }

            if (!_isTaken)
                return;

            _isTaken = false;
            InputSystem.settings.backgroundBehavior = _previousBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode = _previousEditorInput;
        }

        /// <summary>A copy, because adding and removing changes the list.</summary>
        private static List<InputDevice> PlayerDevices()
        {
            var devices = new List<InputDevice>();
            foreach (InputDevice device in InputSystem.devices)
            {
                if (device is Pointer || device is Keyboard || device is Gamepad)
                    devices.Add(device);
            }

            return devices;
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void WatchPlayMode()
        {
            UnityEditor.EditorApplication.playModeStateChanged += change =>
            {
                if (change == UnityEditor.PlayModeStateChange.ExitingEditMode || change == UnityEditor.PlayModeStateChange.EnteredEditMode)
                    GiveBack();
            };
        }
#endif
    }
}

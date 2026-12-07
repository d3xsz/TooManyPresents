using System.Collections;
using Noel.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Noel.Tests.PlayMode
{
    /// <summary>Drives the real Factory scene through a virtual gamepad.</summary>
    public sealed class PlayerControllerTests : FactorySceneTest
    {
        [UnityTest]
        public IEnumerator Player_StandsOnFloor()
        {
            yield return new WaitForSeconds(0.3f);

            Assert.IsTrue(Player.GetComponent<CharacterController>().isGrounded);
            Assert.AreEqual(0f, Player.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator LeftStick_WalksForward()
        {
            Vector3 start = Player.position;

            yield return Hold(new GamepadState { leftStick = Vector2.up }, 0.5f);

            Assert.Greater(Player.position.z - start.z, 1f);
            Assert.AreEqual(start.x, Player.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator Walls_StopPlayer()
        {
            // Longer than the walk takes, so a slow frame after loading does not matter.
            yield return Hold(new GamepadState { leftStick = Vector2.down }, 2.5f);

            Assert.Less(Player.position.z, -14f, "Should have reached the back wall");
            Assert.Greater(Player.position.z, -15f, "Should not pass through the back wall");
        }

        [UnityTest]
        public IEnumerator RightStick_TurnsAndClampsPitch()
        {
            Transform head = Player.GetComponentInChildren<Camera>().transform;

            yield return Hold(new GamepadState { rightStick = Vector2.right }, 0.3f);
            Assert.Greater(Player.eulerAngles.y, 10f);

            yield return Hold(new GamepadState { rightStick = Vector2.up }, 1f);
            float pitch = Mathf.DeltaAngle(0f, head.localEulerAngles.x);
            Assert.Less(pitch, -45f, "Stick up should look up");
            Assert.Greater(pitch, -90f, "Should never flip over");
        }

        [UnityTest]
        public IEnumerator Pause_StopsWalking_UntilPressedAgain()
        {
            var gate = Player.GetComponent<PlayerInputGate>();

            yield return Press(GamepadButton.Start);
            Assert.IsTrue(gate.IsPaused);
            Assert.IsTrue(Cursor.visible);

            Vector3 start = Player.position;
            yield return Hold(new GamepadState { leftStick = Vector2.up }, 0.3f);
            Assert.AreEqual(start.z, Player.position.z, 0.01f);

            yield return Press(GamepadButton.Start);
            Assert.IsFalse(gate.IsPaused);

            yield return Hold(new GamepadState { leftStick = Vector2.up }, 0.5f);
            Assert.Greater(Player.position.z - start.z, 1f);
        }
    }
}

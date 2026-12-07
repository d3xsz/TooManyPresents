using UnityEngine;

namespace Noel.Gameplay
{
    [CreateAssetMenu(menuName = "Noel/Player Config", fileName = "PlayerConfig")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Header("Walking")]
        [SerializeField, Min(0f), Tooltip("Metres per second.")]
        private float _walkSpeed = 4f;

        [SerializeField, Min(0f), Tooltip("How fast the walk speed builds up and stops, in m/s².")]
        private float _acceleration = 30f;

        [SerializeField, Min(0f), Tooltip("Downward pull in m/s².")]
        private float _gravity = 20f;

        [Header("Looking")]
        [SerializeField, Min(0f), Tooltip("Degrees turned per pixel of mouse movement.")]
        private float _mouseSensitivity = 0.1f;

        [SerializeField, Min(0f), Tooltip("Degrees per second with the stick fully tilted.")]
        private float _gamepadLookSpeed = 160f;

        [SerializeField, Range(0f, 89f), Tooltip("How far the player can look up and down, in degrees.")]
        private float _maxPitch = 85f;

        [Header("Opening")]
        [SerializeField, Min(0f), Tooltip("How far away a gift can be opened, in metres.")]
        private float _interactDistance = 3.5f;

        public float WalkSpeed => _walkSpeed;
        public float Acceleration => _acceleration;
        public float Gravity => _gravity;
        public float MouseSensitivity => _mouseSensitivity;
        public float GamepadLookSpeed => _gamepadLookSpeed;
        public float MaxPitch => _maxPitch;
        public float InteractDistance => _interactDistance;
    }
}

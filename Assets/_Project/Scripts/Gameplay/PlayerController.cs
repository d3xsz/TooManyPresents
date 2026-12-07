using UnityEngine;
using UnityEngine.InputSystem;

namespace Noel.Gameplay
{
    /// <summary>
    /// First person walking and looking. Only reads input; PlayerInputGate decides when it is active.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        // Small constant push that keeps the controller in contact with the floor.
        private const float GroundedFallSpeed = -2f;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private InputActionAsset _input;
        [SerializeField, Tooltip("Pitched up and down; the body itself only turns sideways.")]
        private Transform _head;

        private CharacterController _controller;
        private InputAction _move;
        private InputAction _look;
        private Vector3 _walkVelocity;
        private float _fallSpeed;
        private float _pitch;
        private GameStats _stats;

        /// <summary>Called by GameBootstrap.</summary>
        public void Initialize(GameStats stats) => _stats = stats;

        /// <summary>The player's own look sensitivity from the settings; 1 is the default.</summary>
        public float LookScale { get; set; } = 1f;

        /// <summary>Puts the player somewhere else, looking straight ahead. Works while this is disabled.</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            _controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            _controller.enabled = true;

            _pitch = 0f;
            _head.localRotation = Quaternion.identity;
            _walkVelocity = Vector3.zero;
            _fallSpeed = 0f;
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _move = _input.FindAction("Player/Move", true);
            _look = _input.FindAction("Player/Look", true);
        }

        private void Update()
        {
            Look();
            Walk(Time.deltaTime);
        }

        private void Look()
        {
            Vector2 look = _look.ReadValue<Vector2>();
            if (look == Vector2.zero)
                return;

            // Mouse delta is already "movement this frame"; a stick is a speed and needs delta time.
            bool isStick = _look.activeControl?.device is Gamepad;
            look *= (isStick ? _config.GamepadLookSpeed * Time.deltaTime : _config.MouseSensitivity) * LookScale;

            transform.Rotate(0f, look.x, 0f);
            _pitch = Mathf.Clamp(_pitch - look.y, -_config.MaxPitch, _config.MaxPitch);
            _head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void Walk(float deltaTime)
        {
            Vector2 move = Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f);
            Vector3 target = (transform.right * move.x + transform.forward * move.y) * (_config.WalkSpeed * _stats.Get(StatId.WalkSpeed));
            _walkVelocity = Vector3.MoveTowards(_walkVelocity, target, _config.Acceleration * deltaTime);

            _fallSpeed = _controller.isGrounded
                ? GroundedFallSpeed
                : _fallSpeed - _config.Gravity * deltaTime;

            _controller.Move((_walkVelocity + Vector3.up * _fallSpeed) * deltaTime);
        }
    }
}

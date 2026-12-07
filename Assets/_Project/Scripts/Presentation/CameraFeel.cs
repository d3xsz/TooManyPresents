using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Shakes the camera for heavy boxes and lets the view breathe during a snowstorm. Only touches the
    /// local position and the field of view; looking around belongs to PlayerController.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFeel : MonoBehaviour
    {
        [Header("Shake")]
        [SerializeField, Tooltip("Boxes that are at least this much bigger in the hands shake the camera.")]
        private float _heavyBoxScale = 1.3f;
        [SerializeField, Tooltip("Metres the camera moves for a hit that does not open the box.")]
        private float _hitShake = 0.012f;
        [SerializeField] private float _openShake = 0.045f;
        [SerializeField] private float _goldenHitShake = 0.015f;
        [SerializeField] private float _goldenOpenShake = 0.14f;
        [SerializeField, Tooltip("For every box of a blast.")]
        private float _blastShake = 0.004f;
        [SerializeField] private float _maxBlastShake = 0.06f;
        [SerializeField] private float _giantLandShake = 0.12f;
        [SerializeField] private float _giantHitShake = 0.012f;
        [SerializeField] private float _giantOpenShake = 0.1f;
        [SerializeField, Tooltip("When a floor event target is caught.")]
        private float _eventCatchShake = 0.03f;
        [SerializeField, Min(0.01f)] private float _shakeSeconds = 0.35f;
        [SerializeField, Tooltip("Direction changes per second.")]
        private float _shakeSpeed = 22f;

        [Header("Snowstorm")]
        [SerializeField, Tooltip("Degrees the view widens for the whole storm.")]
        private float _stormWiden = 3f;
        [SerializeField, Tooltip("Degrees the view swings on top of that.")]
        private float _stormWave = 1.2f;
        [SerializeField, Min(0.1f)] private float _waveSeconds = 3.5f;
        [SerializeField, Min(0.01f)] private float _stormBlendSeconds = 1.2f;

        private Camera _camera;
        private Vector3 _restPosition;
        private float _restFieldOfView;
        private float _shake;
        private float _shakeTimeLeft;
        private float _stormBlend;
        private float _waveTime;
        private bool _isStorm;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _restPosition = transform.localPosition;
            _restFieldOfView = _camera.fieldOfView;
        }

        private void OnEnable()
        {
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.GiftBlasted += OnGiftBlasted;
            GameEvents.GoldenGiftStepped += OnGoldenGiftStepped;
            GameEvents.GiantGiftLanded += OnGiantGiftLanded;
            GameEvents.GiantGiftStepped += OnGiantGiftStepped;
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
            GameEvents.EventTargetPaid += OnEventTargetPaid;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.GiftBlasted -= OnGiftBlasted;
            GameEvents.GoldenGiftStepped -= OnGoldenGiftStepped;
            GameEvents.GiantGiftLanded -= OnGiantGiftLanded;
            GameEvents.GiantGiftStepped -= OnGiantGiftStepped;
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
            GameEvents.EventTargetPaid -= OnEventTargetPaid;
        }

        // What the elf opens somewhere else does not shake the player.
        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (box.IsHeld && box.Type.HeldScale >= _heavyBoxScale)
                Shake(box.State == GiftBoxState.Opened ? _openShake : _hitShake);
        }

        private void OnGiftBlasted(Vector3 origin, int count) => Shake(Mathf.Min(_maxBlastShake, count * _blastShake));

        private void OnGoldenGiftStepped(int step, int totalSteps) =>
            Shake(step >= totalSteps ? _goldenOpenShake : _goldenHitShake);

        private void OnGiantGiftLanded() => Shake(_giantLandShake);

        private void OnGiantGiftStepped(float progress) => Shake(progress >= 1f ? _giantOpenShake * 1.8f : _giantHitShake * (1f + 2f * progress));

        private void OnEventTargetPaid(Vector3 at, double joy) => Shake(_eventCatchShake);

        private void OnSnowstormStarted(float duration) => _isStorm = true;

        private void OnSnowstormEnded() => _isStorm = false;

        private void Shake(float strength)
        {
            _shake = strength;
            _shakeTimeLeft = _shakeSeconds;
        }

        private void LateUpdate()
        {
            UpdateShake(Time.deltaTime);
            UpdateFieldOfView(Time.deltaTime);
        }

        private void UpdateShake(float deltaTime)
        {
            if (_shakeTimeLeft <= 0f)
                return;

            _shakeTimeLeft = Mathf.Max(0f, _shakeTimeLeft - deltaTime);
            float fade = _shakeTimeLeft / _shakeSeconds;
            float time = Time.time * _shakeSpeed;
            var offset = new Vector3(Mathf.PerlinNoise(time, 0.5f) - 0.5f, Mathf.PerlinNoise(0.5f, time) - 0.5f, 0f);
            transform.localPosition = _restPosition + offset * (2f * _shake * fade * fade);
        }

        private void UpdateFieldOfView(float deltaTime)
        {
            if (!_isStorm && _stormBlend <= 0f)
                return;

            _stormBlend = Mathf.MoveTowards(_stormBlend, _isStorm ? 1f : 0f, deltaTime / _stormBlendSeconds);
            _waveTime = _stormBlend > 0f ? _waveTime + deltaTime : 0f;
            float wave = Mathf.Sin(_waveTime / _waveSeconds * 2f * Mathf.PI) * _stormWave;
            _camera.fieldOfView = _restFieldOfView + (_stormWiden + wave) * Mathf.SmoothStep(0f, 1f, _stormBlend);
        }
    }
}

using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Christmas lights on a tree or a wall that switch on once enough gifts are opened.</summary>
    public sealed class LightString : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField, Tooltip("The bulbs have their own colours in the mesh or the texture.")]
        private Renderer _bulbs;
        [SerializeField, Tooltip("Which material of the renderer belongs to the bulbs.")]
        private int _bulbMaterial;
        [SerializeField, Tooltip("Optional light that shines on the surroundings.")]
        private Light _glow;
        [SerializeField, Range(0f, 1f), Tooltip("Share of the gifts that must be opened.")]
        private float _lightsUpAt;

        [Header("Looks")]
        [SerializeField] private float _offBrightness = 0.2f;
        [SerializeField] private float _onBrightness = 2.4f;
        [SerializeField] private float _glowIntensity = 7f;
        [SerializeField, Min(0.01f)] private float _switchSeconds = 1.5f;
        [SerializeField, Range(0f, 1f)] private float _twinkle = 0.2f;
        [SerializeField] private float _twinkleSpeed = 2f;

        private MaterialPropertyBlock _properties;
        private float _level;
        private float _phase;
        private bool _hasStarted;

        public bool IsOn { get; private set; }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _phase = _lightsUpAt * 40f;
            Apply();
        }

        private void OnEnable() => GameEvents.PileProgressChanged += OnPileProgressChanged;

        private void OnDisable() => GameEvents.PileProgressChanged -= OnPileProgressChanged;

        private void OnPileProgressChanged(int remaining, int total)
        {
            IsOn = total - remaining >= _lightsUpAt * total;

            // What was on in the saved game is on from the first moment.
            if (!_hasStarted)
                _level = IsOn ? 1f : 0f;
            _hasStarted = true;
        }

        private void Update()
        {
            if (!IsOn)
                return;

            _level = Mathf.MoveTowards(_level, 1f, Time.deltaTime / _switchSeconds);
            Apply();
        }

        private void Apply()
        {
            float twinkle = 1f + Mathf.Sin(Time.time * _twinkleSpeed + _phase) * _twinkle;
            float brightness = Mathf.Lerp(_offBrightness, _onBrightness * twinkle, _level);
            _properties.SetColor(BaseColorId, new Color(brightness, brightness, brightness, 1f));
            _bulbs.SetPropertyBlock(_properties, _bulbMaterial);

            if (_glow != null)
                _glow.intensity = _glowIntensity * twinkle * _level;
        }
    }
}

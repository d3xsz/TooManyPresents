using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// The fire in the fireplace: glowing coals, two layers of flames, sparks, light and crackling, all as big as
    /// its heat. Every ball of paper that lands in it makes the flames jump and the fire grow a step.
    /// </summary>
    public sealed class StoveView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Stove _stove;
        [SerializeField] private Transform _body;
        [SerializeField] private Light _light;
        [SerializeField] private Vector2 _lightIntensity = new Vector2(0.6f, 7f);
        [SerializeField] private ParticleSystem _flames;
        [SerializeField] private Vector2 _flameRate = new Vector2(10f, 110f);
        [SerializeField, Tooltip("Factor for the size and speed of the flames when cold and when hottest.")]
        private Vector2 _flameSize = new Vector2(0.55f, 2f);
        [SerializeField, Tooltip("The bright inside of the flames.")]
        private ParticleSystem _core;
        [SerializeField] private Vector2 _coreRate = new Vector2(8f, 70f);
        [SerializeField] private Renderer _coals;
        [SerializeField] private Color _coalColor = new Color(1f, 0.3f, 0.05f);
        [SerializeField, Tooltip("The coals are unlit: their color is their light.")]
        private Vector2 _coalGlow = new Vector2(0.25f, 2.5f);
        [SerializeField] private ParticleSystem _embers;
        [SerializeField] private ParticleSystem _smoke;
        [SerializeField] private ParticleSystem _burst;
        [SerializeField] private AudioSource _crackle;
        [SerializeField] private Vector2 _crackleVolume = new Vector2(0.12f, 0.9f);
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _landClip;
        [SerializeField] private AudioClip _roarClip;
        [SerializeField] private AudioClip _refuseClip;
        [SerializeField] private float _coolSpeed = 0.2f;
        [SerializeField] private float _flareSeconds = 0.3f;

        private float _shown;
        private float _from;
        private int _coming;
        private float _flare;
        private Vector2 _flameBase;
        private Vector2 _flameSpeed;
        private Vector2 _coreBase;
        private Vector2 _coreSpeed;
        private MaterialPropertyBlock _properties;

        /// <summary>The landed-th ball of the last sack has fallen into the fire.</summary>
        public void Flare(int landed)
        {
            if (_coming > 0)
                _shown = Mathf.Max(_shown, Mathf.Lerp(_from, _stove.Heat, landed / (float)_coming));
            _flare = 1f;
            _burst.Emit(12);
            _audio.pitch = Random.Range(0.85f, 1.25f);
            _audio.PlayOneShot(_landClip, 0.6f);
            if (landed == _coming)
            {
                _coming = 0;
                _audio.pitch = 1f;
                _audio.PlayOneShot(_roarClip);
                _burst.Emit(60);
            }
        }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            Read(_flames, out _flameBase, out _flameSpeed);
            Read(_core, out _coreBase, out _coreSpeed);
        }

        private static void Read(ParticleSystem system, out Vector2 size, out Vector2 speed)
        {
            ParticleSystem.MainModule main = system.main;
            size = new Vector2(main.startSize.constantMin, main.startSize.constantMax);
            speed = new Vector2(main.startSpeed.constantMin, main.startSpeed.constantMax);
        }

        // Bigger flames rise faster, so they also reach higher.
        private static void Grow(ParticleSystem system, Vector2 size, Vector2 speed, float factor, float rate)
        {
            ParticleSystem.MainModule main = system.main;
            main.startSize = new ParticleSystem.MinMaxCurve(size.x * factor, size.y * factor);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x * factor, speed.y * factor);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
        }

        private void OnEnable()
        {
            GameEvents.StoveFed += OnStoveFed;
            GameEvents.StoveRefused += OnStoveRefused;
        }

        private void OnDisable()
        {
            GameEvents.StoveFed -= OnStoveFed;
            GameEvents.StoveRefused -= OnStoveRefused;
        }

        private void OnStoveFed(int paper, bool byPlayer, Vector3 from)
        {
            _from = _shown;
            _coming = Mathf.Min(paper, 24);
        }

        private void OnStoveRefused()
        {
            _audio.pitch = 1f;
            _audio.PlayOneShot(_refuseClip);
        }

        private void Update()
        {
            float heat = _stove.CanOpen ? _stove.Heat : 0f;

            // It grows with the landing paper and cools down slowly by itself.
            if (_coming == 0 || heat < _shown)
                _shown = Mathf.MoveTowards(_shown, heat, Time.deltaTime * _coolSpeed);
            _flare = Mathf.Max(0f, _flare - Time.deltaTime / _flareSeconds);
            float strength = Mathf.Clamp01(_shown + _flare * 0.25f);
            float flicker = 0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 6f, 0.3f) + 0.1f * Mathf.Sin(Time.time * 23f);
            _light.intensity = Mathf.Lerp(_lightIntensity.x, _lightIntensity.y, strength) * flicker;

            float size = Mathf.Lerp(_flameSize.x, _flameSize.y, strength) * (1f + _flare * 0.35f);
            Grow(_flames, _flameBase, _flameSpeed, size, Mathf.Lerp(_flameRate.x, _flameRate.y, strength));
            Grow(_core, _coreBase, _coreSpeed, size, Mathf.Lerp(_coreRate.x, _coreRate.y, strength));
            _properties.SetColor(BaseColorId, _coalColor * (Mathf.Lerp(_coalGlow.x, _coalGlow.y, strength) * flicker));
            _coals.SetPropertyBlock(_properties);
            ParticleSystem.EmissionModule embers = _embers.emission;
            embers.rateOverTime = Mathf.Lerp(1f, 25f, strength);
            ParticleSystem.EmissionModule smoke = _smoke.emission;
            smoke.rateOverTime = Mathf.Lerp(0.5f, 6f, strength);
            _crackle.volume = Mathf.Lerp(_crackleVolume.x, _crackleVolume.y, strength);

            float swell = _flare * 0.03f;
            _body.localScale = new Vector3(1f + swell, 1f - swell * 0.5f, 1f + swell);
        }
    }
}

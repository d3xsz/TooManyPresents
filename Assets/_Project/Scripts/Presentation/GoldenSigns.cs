using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// What gives the Golden Gift away from the first minute: a light, glitter on the surface above
    /// it and a distant bell. Every piece of ribbon makes them stronger and narrows the glitter.
    /// </summary>
    public sealed class GoldenSigns : MonoBehaviour
    {
        [SerializeField] private GoldenGiftController _controller;
        [SerializeField] private GoldenGiftConfig _config;
        [SerializeField] private Light _light;
        [SerializeField] private ParticleSystem _glitter;
        [SerializeField] private AudioSource _bell;
        [SerializeField, Range(0f, 1f), Tooltip("How much the light breathes.")]
        private float _breathing = 0.25f;

        private float _strength;
        private float _glitterDue;
        private float _untilBell = 2f;

        private void OnEnable()
        {
            GameEvents.GoldenRibbonCollected += OnRibbonCollected;
            GameEvents.GoldenGiftAppeared += OnAppeared;
            GameEvents.GoldenGiftOpened += OnOpened;
        }

        private void OnDisable()
        {
            GameEvents.GoldenRibbonCollected -= OnRibbonCollected;
            GameEvents.GoldenGiftAppeared -= OnAppeared;
            GameEvents.GoldenGiftOpened -= OnOpened;
        }

        private void Start()
        {
            if (_controller.IsFinished || !_controller.HasSecret)
                gameObject.SetActive(false);
        }

        private void OnRibbonCollected(int collected, int total) =>
            _strength = total > 0 ? collected / (float)total : 1f;

        private void OnAppeared() => _strength = 1f;

        private void OnOpened() => gameObject.SetActive(false);

        private void Update()
        {
            float breath = 1f + Mathf.Sin(Time.time * 2f) * _breathing;
            _light.intensity = _config.Glow.Evaluate(_strength) * breath;

            _glitterDue += _config.Glitter.Evaluate(_strength) * Time.deltaTime;
            for (; _glitterDue >= 1f; _glitterDue--)
                EmitGlitter();

            _untilBell -= Time.deltaTime;
            if (_untilBell > 0f)
                return;

            _untilBell = _config.BellInterval.Evaluate(_strength);
            _bell.volume = _config.BellVolume.Evaluate(_strength);
            _bell.Play();
        }

        private void EmitGlitter()
        {
            Vector2 offset = Random.insideUnitCircle * _config.SearchRadius.Evaluate(_strength);
            Vector3 position = _controller.transform.position + new Vector3(offset.x, 0f, offset.y);
            position.y = _controller.Pile.GroundAt(position);
            _glitter.Emit(new ParticleSystem.EmitParams { position = position }, 1);
        }
    }
}

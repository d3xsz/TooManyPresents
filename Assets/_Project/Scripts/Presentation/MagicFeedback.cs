using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The boom of a blast in the pile and the glitter of a golden toy.</summary>
    public sealed class MagicFeedback : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _sparks;
        [SerializeField] private ParticleSystem _glitter;
        [SerializeField] private Light _flash;
        [SerializeField] private float _flashIntensity = 60f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 0.35f;
        [SerializeField] private int _sparksPerBox = 5;
        [SerializeField] private int _maxSparks = 150;
        [SerializeField] private int _glitterCount = 30;

        [Header("Sounds")]
        [SerializeField] private AudioSource _boomAudio;
        [SerializeField] private AudioClip _boomClip;
        [SerializeField] private AudioSource _goldAudio;
        [SerializeField] private AudioClip _goldClip;

        private float _flashLeft;

        private void OnEnable()
        {
            GameEvents.GiftBlasted += OnGiftBlasted;
            GameEvents.GoldenToyFound += OnGoldenToyFound;
            _flash.enabled = false;
        }

        private void OnDisable()
        {
            GameEvents.GiftBlasted -= OnGiftBlasted;
            GameEvents.GoldenToyFound -= OnGoldenToyFound;
        }

        private void OnGiftBlasted(Vector3 origin, int count)
        {
            Vector3 position = origin + Vector3.up * 0.4f;
            Emit(_sparks, position, Mathf.Min(_maxSparks, 20 + count * _sparksPerBox));
            _flash.transform.position = position + Vector3.up * 0.8f;
            _flash.enabled = true;
            _flashLeft = 1f;

            _boomAudio.transform.position = position;
            _boomAudio.pitch = Random.Range(0.9f, 1.1f);
            _boomAudio.PlayOneShot(_boomClip);
        }

        private void OnGoldenToyFound(GiftBox box)
        {
            Emit(_glitter, box.BurstPoint, _glitterCount);
            _goldAudio.PlayOneShot(_goldClip);
        }

        private static void Emit(ParticleSystem system, Vector3 position, int count) =>
            system.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, count);

        private void Update()
        {
            if (!_flash.enabled)
                return;

            _flashLeft -= Time.deltaTime / _flashSeconds;
            _flash.enabled = _flashLeft > 0f;
            _flash.intensity = _flashIntensity * _flashLeft * _flashLeft;
        }
    }
}

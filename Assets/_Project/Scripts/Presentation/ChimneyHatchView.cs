using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The lid of the chimney: dark while locked, glowing once it can be opened, then swinging up.</summary>
    public sealed class ChimneyHatchView : MonoBehaviour
    {
        [SerializeField] private ChimneyHatch _hatch;
        [SerializeField] private Transform _lidHinge;
        [SerializeField] private Light _glow;
        [SerializeField, Tooltip("Rises through the gaps once it is unlocked.")]
        private ParticleSystem _sparks;

        [Header("Sounds")]
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _unlockClip;
        [SerializeField] private AudioClip _refuseClip;
        [SerializeField] private AudioClip _openClip;

        [Header("Movement")]
        [SerializeField] private float _openAngle = 105f;
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.7f;
        [SerializeField, Min(0.01f)] private float _shakeSeconds = 0.35f;
        [SerializeField] private float _shakeAngle = 3f;

        [Header("Glow")]
        [SerializeField] private float _unlockedGlow = 14f;
        [SerializeField] private float _openGlow = 40f;
        [SerializeField] private float _glowSpeed = 12f;
        [SerializeField] private float _breathSpeed = 3f;

        private float _open;
        private float _shake;

        private void OnEnable()
        {
            GameEvents.HatchUnlocked += OnUnlocked;
            GameEvents.HatchRefused += OnRefused;
            GameEvents.HatchOpened += OnOpened;
            _glow.intensity = 0f;
        }

        private void OnDisable()
        {
            GameEvents.HatchUnlocked -= OnUnlocked;
            GameEvents.HatchRefused -= OnRefused;
            GameEvents.HatchOpened -= OnOpened;
        }

        private void OnUnlocked()
        {
            _sparks.Play();
            _audio.PlayOneShot(_unlockClip);
        }

        private void OnRefused(int giftsMissing)
        {
            _shake = 1f;
            _audio.PlayOneShot(_refuseClip);
        }

        private void OnOpened() => _audio.PlayOneShot(_openClip);

        private void Update()
        {
            float glow = _hatch.IsOpened ? _openGlow : _hatch.IsUnlocked ? _unlockedGlow : 0f;
            glow *= 1f + 0.25f * Mathf.Sin(Time.time * _breathSpeed);
            _glow.intensity = Mathf.MoveTowards(_glow.intensity, glow, _glowSpeed * Time.deltaTime * 4f);

            if (_hatch.IsOpened)
                _open = Mathf.Min(1f, _open + Time.deltaTime / _openSeconds);
            _shake = Mathf.Max(0f, _shake - Time.deltaTime / _shakeSeconds);
            float angle = Ease.OutBack(_open) * _openAngle + Mathf.Abs(Mathf.Sin(_shake * 20f)) * _shake * _shakeAngle;
            _lidHinge.localRotation = Quaternion.Euler(-angle, 0f, 0f);
        }
    }
}

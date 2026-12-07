using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Sounds and sparks for the golden ribbon and for every step of the Golden Gift.</summary>
    public sealed class GoldenFeedback : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _sparks;
        [SerializeField] private AudioSource _audio;

        [Header("Sounds")]
        [SerializeField] private AudioClip _ribbonClip;
        [SerializeField] private AudioClip _appearClip;
        [SerializeField] private AudioClip _stepClip;
        [SerializeField] private AudioClip _openClip;
        [SerializeField, Tooltip("The ribbon is cut at the first step.")]
        private AudioClip _snipClip;
        [SerializeField, Tooltip("Paper ripped off at the steps between.")]
        private AudioClip[] _tearClips = new AudioClip[0];
        [SerializeField, Tooltip("With the opening: the box bursts and the fanfare plays.")]
        private AudioClip _boomClip;
        [SerializeField] private AudioClip _fanfareClip;
        [SerializeField, Tooltip("The bell climbs this much over the whole opening.")]
        private float _pitchClimb = 0.8f;

        [Header("Sparks")]
        [SerializeField] private int _ribbonSparks = 40;
        [SerializeField] private int _stepSparks = 15;
        [SerializeField] private int _openSparks = 200;

        private Vector3 _lastOpenedBox;
        private int _ribbons = -1;

        private void OnEnable()
        {
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.GoldenRibbonCollected += OnRibbonCollected;
            GameEvents.GoldenGiftAppeared += OnAppeared;
            GameEvents.GoldenGiftStepped += OnGoldenGiftStepped;
        }

        private void OnDisable()
        {
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.GoldenRibbonCollected -= OnRibbonCollected;
            GameEvents.GoldenGiftAppeared -= OnAppeared;
            GameEvents.GoldenGiftStepped -= OnGoldenGiftStepped;
        }

        // This comes before the pile counts the box, so the ribbon knows where it was found.
        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (box.State == GiftBoxState.Opened)
                _lastOpenedBox = box.BurstPoint;
        }

        private void OnRibbonCollected(int collected, int total)
        {
            // The first call only tells the saved number.
            bool isNew = _ribbons >= 0;
            _ribbons = collected;
            if (!isNew)
                return;

            Play(_ribbonClip, 1f);
            Burst(_lastOpenedBox, _ribbonSparks);
        }

        private void OnAppeared()
        {
            Play(_appearClip, 1f);
            Burst(transform.position, _ribbonSparks);
        }

        private void OnGoldenGiftStepped(int step, int totalSteps)
        {
            bool opened = step >= totalSteps;
            Play(opened ? _openClip : _stepClip, opened ? 1f : 1f + _pitchClimb * step / totalSteps);
            if (opened)
            {
                _audio.PlayOneShot(_boomClip);
                _audio.PlayOneShot(_fanfareClip);
            }
            else if (step == 1)
            {
                _audio.PlayOneShot(_snipClip);
            }
            else if (_tearClips.Length > 0)
            {
                _audio.PlayOneShot(_tearClips[step % _tearClips.Length]);
            }

            Burst(transform.position + Vector3.up * 0.5f, opened ? _openSparks : _stepSparks + step * 5);
        }

        private void Play(AudioClip clip, float pitch)
        {
            _audio.pitch = pitch;
            _audio.PlayOneShot(clip);
        }

        private void Burst(Vector3 position, int count) =>
            _sparks.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, count);
    }
}

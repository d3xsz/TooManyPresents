using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Sound and glitter of keys, locks, boxes in boxes and boxes that run away.</summary>
    public sealed class SpecialGiftFeedback : MonoBehaviour
    {
        [SerializeField, Tooltip("Shared with the golden toys; right in front of the eyes.")]
        private ParticleSystem _glitter;
        [SerializeField] private int _keyGlitter = 24;
        [SerializeField] private int _innerGlitter = 14;

        [Header("Sounds")]
        [SerializeField, Tooltip("Without a place in the hall.")]
        private AudioSource _flatAudio;
        [SerializeField] private AudioClip _keyClip;
        [SerializeField] private AudioClip _unlockClip;
        [SerializeField] private AudioClip _refuseClip;
        [SerializeField] private AudioClip _innerClip;
        [SerializeField, Tooltip("Pitch added with every box further inside.")]
        private float _innerPitch = 0.2f;
        [SerializeField] private AudioSource _hopAudio;

        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private GiftPile _pile;

        private void OnEnable()
        {
            GameEvents.KeyFound += OnKeyFound;
            GameEvents.LockRefused += OnLockRefused;
            GameEvents.GiftOpenStepped += OnGiftOpenStepped;
            GameEvents.InnerBoxFound += OnInnerBoxFound;
            GameEvents.GiftRanAway += OnGiftRanAway;
        }

        private void OnDisable()
        {
            GameEvents.KeyFound -= OnKeyFound;
            GameEvents.LockRefused -= OnLockRefused;
            GameEvents.GiftOpenStepped -= OnGiftOpenStepped;
            GameEvents.InnerBoxFound -= OnInnerBoxFound;
            GameEvents.GiftRanAway -= OnGiftRanAway;
        }

        private void OnKeyFound(GiftBox box)
        {
            Emit(box.BurstPoint, _keyGlitter);
            Play(_keyClip, 1f);
        }

        private void OnLockRefused() => Play(_refuseClip, 1f);

        // The first stroke on a locked box takes off its chains.
        private void OnGiftOpenStepped(GiftBox box, int step, int totalSteps)
        {
            if (box.IsHeld && box.Type.NeedsKey && step == 1)
                Play(_unlockClip, 1f);
        }

        private void OnInnerBoxFound(GiftBox box)
        {
            Emit(box.Center, _innerGlitter);
            Play(_innerClip, 1f + box.Layer * _innerPitch);
        }

        private void OnGiftRanAway(PileCell from, PileCell to)
        {
            _hopAudio.transform.position = _pile.PositionOf(from);
            _hopAudio.pitch = Random.Range(0.9f, 1.25f);
            _hopAudio.Play();
        }

        private void Emit(Vector3 position, int count) =>
            _glitter.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, count);

        private void Play(AudioClip clip, float pitch)
        {
            _flatAudio.pitch = pitch;
            _flatAudio.PlayOneShot(clip);
        }
    }
}

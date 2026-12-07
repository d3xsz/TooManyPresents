using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>One note per box of the combo, climbing a scale that fits the music.</summary>
    public sealed class ComboChime : MonoBehaviour
    {
        [SerializeField, Tooltip("Used in turn, because every note has its own pitch.")]
        private AudioSource[] _sources;
        [SerializeField, Tooltip("Semitones of one octave; the major pentatonic scale never clashes.")]
        private int[] _scale = { 0, 2, 4, 7, 9 };
        [SerializeField, Tooltip("Pitch of the first note.")]
        private float _firstPitch = 0.5f;
        [SerializeField, Tooltip("After this note the top notes repeat. An AudioSource ends at pitch 3.")]
        private int _highestNote = 13;

        private int _count;
        private int _nextSource;

        private void OnEnable() => GameEvents.ComboChanged += OnComboChanged;

        private void OnDisable() => GameEvents.ComboChanged -= OnComboChanged;

        private void OnComboChanged(int count, float multiplier)
        {
            // A fading combo is silent, and a single box is no combo yet.
            bool isClimbing = count > _count && count > 1;
            _count = count;
            if (!isClimbing)
                return;

            AudioSource source = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Length;
            source.pitch = PitchFor(count);
            source.Play();
        }

        public float PitchFor(int count)
        {
            int note = Mathf.Max(0, count - 2);
            if (note > _highestNote)
                note = _highestNote - _scale.Length + 1 + (note - _highestNote - 1) % _scale.Length;

            int semitones = note / _scale.Length * 12 + _scale[note % _scale.Length];
            return _firstPitch * Mathf.Pow(2f, semitones / 12f);
        }
    }
}

using Noel.Gameplay;
using UnityEngine;
using UnityEngine.Audio;

namespace Noel.Presentation
{
    public enum MusicMood
    {
        Calm,
        Combo,
        Storm
    }

    /// <summary>
    /// One piece of music for every mood. All of them play; the mixer snapshots decide which one is heard.
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        [SerializeField, Tooltip("In the order of MusicMood.")]
        private AudioSource[] _layers;
        [SerializeField] private AudioMixerSnapshot _calm;
        [SerializeField] private AudioMixerSnapshot _combo;
        [SerializeField] private AudioMixerSnapshot _storm;
        [SerializeField, Tooltip("The combo music comes from this multiplier on.")]
        private float _comboMultiplier = 5f;
        [SerializeField] private float _riseSeconds = 0.8f;
        [SerializeField] private float _calmDownSeconds = 2.5f;

        private bool _isStorm;
        private bool _isCombo;

        public MusicMood Mood { get; private set; }

        private void OnEnable()
        {
            GameEvents.ComboChanged += OnComboChanged;
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
        }

        private void OnDisable()
        {
            GameEvents.ComboChanged -= OnComboChanged;
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
        }

        private void Start()
        {
            // The mixer keeps its last snapshot when the scene is loaded again.
            _calm.TransitionTo(0f);
            for (int i = 0; i < _layers.Length; i++)
                _layers[i].Play();
        }

        private void OnComboChanged(int count, float multiplier)
        {
            _isCombo = multiplier >= _comboMultiplier;
            UpdateMood();
        }

        private void OnSnowstormStarted(float duration)
        {
            _isStorm = true;
            UpdateMood();
        }

        private void OnSnowstormEnded()
        {
            _isStorm = false;
            UpdateMood();
        }

        private void UpdateMood()
        {
            MusicMood mood = _isStorm ? MusicMood.Storm : _isCombo ? MusicMood.Combo : MusicMood.Calm;
            if (mood == Mood)
                return;

            // A storm is short, so it always gets the beginning of its music.
            if (mood == MusicMood.Storm)
                _layers[(int)mood].Play();

            float seconds = mood > Mood ? _riseSeconds : _calmDownSeconds;
            Mood = mood;
            AudioMixerSnapshot snapshot = mood == MusicMood.Storm ? _storm : mood == MusicMood.Combo ? _combo : _calm;
            snapshot.TransitionTo(seconds);
        }
    }
}

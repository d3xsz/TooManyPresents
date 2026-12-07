using Noel.Gameplay;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Sounds and particles of the floor events.</summary>
    public sealed class FloorEventFeedback : MonoBehaviour
    {
        [SerializeField] private FloorEventDefinition[] _events;
        [SerializeField, Tooltip("One for every event; runs as long as it does.")]
        private ParticleSystem[] _weather;
        [SerializeField, Tooltip("One for every event; may be empty.")]
        private AudioClip[] _loopClips;
        [SerializeField] private ParticleSystem _confetti;
        [SerializeField] private int _hitCount = 8;
        [SerializeField] private int _catchCount = 35;

        [Header("Sounds")]
        [SerializeField] private AudioSource _flat;
        [SerializeField] private AudioSource _loop;
        [SerializeField] private AudioClip _startClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _catchClip;
        [SerializeField] private float _loopVolume = 0.5f;
        [SerializeField, Tooltip("Every catch in a row sounds this much higher.")]
        private float _pitchStep = 0.07f;
        [SerializeField] private float _maxPitch = 1.8f;
        [SerializeField, Tooltip("Played with the catch, louder towards the last one.")]
        private AudioClip _chimeClip;

        private bool _isRunning;
        private int _caught;

        private void OnEnable()
        {
            GameEvents.FloorEventStarted += OnStarted;
            GameEvents.FloorEventEnded += OnEnded;
            GameEvents.EventTargetHit += OnTargetHit;
        }

        private void OnDisable()
        {
            GameEvents.FloorEventStarted -= OnStarted;
            GameEvents.FloorEventEnded -= OnEnded;
            GameEvents.EventTargetHit -= OnTargetHit;
        }

        private void OnStarted(FloorEventDefinition definition)
        {
            _isRunning = true;
            _caught = 0;
            _flat.pitch = 1f;
            _flat.PlayOneShot(_startClip);
            int index = System.Array.IndexOf(_events, definition);
            if (index < 0)
                return;

            _weather[index].Play();
            _loop.clip = _loopClips[index];
            if (_loop.clip != null)
                _loop.Play();
        }

        private void OnEnded(FloorEventDefinition definition)
        {
            _isRunning = false;
            foreach (ParticleSystem weather in _weather)
                weather.Stop();
        }

        private void OnTargetHit(EventTarget target)
        {
            bool isCaught = target.HitsLeft == 0;
            _confetti.transform.position = target.Center;
            _confetti.Emit(isCaught ? _catchCount : _hitCount);
            if (!isCaught)
            {
                _flat.pitch = 1f;
                _flat.PlayOneShot(_hitClip);
                return;
            }

            // Each catch rings higher than the one before, so a run of them climbs.
            _flat.pitch = Mathf.Min(_maxPitch, 1f + _caught * _pitchStep);
            _flat.PlayOneShot(_catchClip);
            if (_chimeClip != null)
                _flat.PlayOneShot(_chimeClip, 0.6f);
            _caught++;
        }

        private void Update()
        {
            if (!_loop.isPlaying)
                return;

            _loop.volume = Mathf.MoveTowards(_loop.volume, _isRunning ? _loopVolume : 0f, Time.deltaTime * 0.5f);
            if (!_isRunning && _loop.volume <= 0f)
                _loop.Stop();
        }
    }
}

using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>
    /// Makes a floor event an event: a big card when it starts, a live count while it runs and a result card
    /// at the end whose Joy counts up, with the card it won or lost.
    /// </summary>
    public sealed class FloorEventHud : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private FloorEventSystem _events;
        [SerializeField] private TextTable _texts;

        [Header("Card")]
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _line;
        [SerializeField] private TMP_Text _joy;
        [SerializeField] private UiPunch _titlePunch;
        [SerializeField] private UiPunch _joyPunch;
        [SerializeField, Min(0.1f)] private float _startSeconds = 3.2f;
        [SerializeField, Min(0.1f)] private float _resultSeconds = 4.5f;
        [SerializeField, Min(0.1f)] private float _countSeconds = 1.4f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.35f;
        [SerializeField] private Color _goodColor = new Color(1f, 0.82f, 0.3f);
        [SerializeField] private Color _badColor = new Color(0.75f, 0.85f, 1f);

        [Header("Live")]
        [SerializeField] private TMP_Text _live;
        [SerializeField] private UiPunch _livePunch;

        [Header("Sounds")]
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _allClip;
        [SerializeField] private AudioClip _missClip;
        [SerializeField] private AudioClip _countClip;

        private float _cardTime = float.MaxValue;
        private float _cardSeconds;
        private bool _isResult;
        private double _joyTarget;
        private float _ticked;
        private int _shownSeconds = -1;
        private int _shownCaught = -1;

        private void Awake()
        {
            ShowCard(false);
            _live.enabled = false;
        }

        private void OnEnable()
        {
            GameEvents.FloorEventStarted += OnStarted;
            GameEvents.FloorEventScored += OnScored;
            GameEvents.FloorEventEnded += OnEnded;
        }

        private void OnDisable()
        {
            GameEvents.FloorEventStarted -= OnStarted;
            GameEvents.FloorEventScored -= OnScored;
            GameEvents.FloorEventEnded -= OnEnded;
        }

        private void OnStarted(FloorEventDefinition definition)
        {
            _isResult = false;
            _title.text = _texts.Get(definition.NameKey);
            _title.color = _goodColor;
            _line.text = _texts.Get(definition.StartKey);
            _joy.text = string.Empty;
            OpenCard(_startSeconds);
            _shownSeconds = -1;
            _shownCaught = -1;
            _live.enabled = true;
        }

        private void OnScored(int caught, int count, double joy)
        {
            bool isAll = caught >= count;
            BoostDefinition result = isAll ? _events.Event.AllBoost : _events.Event.MissBoost;
            _isResult = true;
            _title.text = _texts.Get(isAll ? "event.result_all" : "event.result");
            _title.color = isAll ? _goodColor : _badColor;
            _line.text = result != null
                ? string.Format(_texts.Get("event.result_line"), caught, count, _texts.Get(result.TextKey))
                : string.Format(_texts.Get("event.result_count"), caught, count);
            _joyTarget = joy;
            _ticked = 0f;
            _joy.text = joy > 0d ? string.Format(_texts.Get("event.result_joy"), NumberFormatter.Short(0d)) : string.Empty;
            OpenCard(_resultSeconds);
            _audio.PlayOneShot(isAll ? _allClip : _missClip);
        }

        private void OnEnded(FloorEventDefinition definition) => _live.enabled = false;

        private void OpenCard(float seconds)
        {
            _cardTime = 0f;
            _cardSeconds = seconds;
            ShowCard(true);
            _titlePunch.Play();
        }

        private void Update()
        {
            UpdateLive();
            if (_cardTime >= _cardSeconds)
                return;

            _cardTime += Time.deltaTime;
            if (_cardTime >= _cardSeconds)
            {
                ShowCard(false);
                return;
            }

            float alpha = Mathf.Clamp01(Mathf.Min(_cardTime, _cardSeconds - _cardTime) / _fadeSeconds);
            _title.alpha = alpha;
            _line.alpha = alpha;
            _joy.alpha = alpha;
            if (_isResult && _joyTarget > 0d)
                CountJoy();
        }

        // The Joy runs up with a tick, then lands with a punch.
        private void CountJoy()
        {
            float share = Mathf.Clamp01(_cardTime / _countSeconds);
            _joy.text = string.Format(_texts.Get("event.result_joy"), NumberFormatter.Short(_joyTarget * Ease.OutCubic(share)));
            if (_ticked < 1f && share >= _ticked + 0.1f)
            {
                _ticked = share >= 1f ? 1f : _ticked + 0.1f;
                _audio.pitch = 1f + share * 0.6f;
                _audio.PlayOneShot(_countClip, 0.5f);
                if (_ticked >= 1f)
                {
                    _audio.pitch = 1f;
                    _joyPunch.Play();
                }
            }
        }

        private void UpdateLive()
        {
            if (!_live.enabled)
                return;

            if (!_events.IsRunning)
            {
                _live.enabled = false;
                return;
            }

            int seconds = Mathf.CeilToInt(_events.SecondsLeft);
            if (seconds == _shownSeconds && _events.Caught == _shownCaught)
                return;

            if (_events.Caught != _shownCaught && _shownCaught >= 0)
                _livePunch.Play();
            _shownSeconds = seconds;
            _shownCaught = _events.Caught;
            string name = _texts.Get(_events.Event.NameKey);
            _live.text = _events.Count > 0
                ? string.Format(_texts.Get("event.live"), name, _events.Caught, _events.Count, seconds)
                : string.Format(_texts.Get("event.live_time"), name, seconds);
        }

        private void ShowCard(bool isShown)
        {
            _title.enabled = isShown;
            _line.enabled = isShown;
            _joy.enabled = isShown;
            if (!isShown)
                _cardTime = _cardSeconds = 0f;
        }
    }
}

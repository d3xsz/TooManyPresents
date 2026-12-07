using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    public sealed class SnowstormDisplay : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _seconds;
        [SerializeField, Tooltip("Shrinks from full width to nothing.")]
        private RectTransform _bar;
        [SerializeField] private UiPunch _punch;

        private float _duration;
        private float _secondsLeft;
        private int _shownSeconds;

        private void Awake()
        {
            _title.text = _texts.Get("hud.snowstorm");
            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.SnowstormStarted += OnSnowstormStarted;
            GameEvents.SnowstormEnded += OnSnowstormEnded;
        }

        private void OnDisable()
        {
            GameEvents.SnowstormStarted -= OnSnowstormStarted;
            GameEvents.SnowstormEnded -= OnSnowstormEnded;
        }

        private void OnSnowstormStarted(float duration)
        {
            _duration = duration;
            _secondsLeft = duration;
            _shownSeconds = -1;
            _panel.SetActive(true);
            _punch.Play();
        }

        private void OnSnowstormEnded()
        {
            _secondsLeft = 0f;
            _panel.SetActive(false);
        }

        private void Update()
        {
            if (_secondsLeft <= 0f)
                return;

            _secondsLeft = Mathf.Max(0f, _secondsLeft - Time.deltaTime);
            _bar.anchorMax = new Vector2(_secondsLeft / _duration, 1f);

            int seconds = Mathf.CeilToInt(_secondsLeft);
            if (seconds == _shownSeconds)
                return;

            _shownSeconds = seconds;
            _seconds.SetText("{0}", seconds);
        }
    }
}

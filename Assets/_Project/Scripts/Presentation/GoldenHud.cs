using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Counts the pieces of golden ribbon and tells the player what has just been found.</summary>
    public sealed class GoldenHud : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField, Tooltip("Hidden until the first piece is found.")]
        private GameObject _panel;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private float _messageSeconds = 5f;
        [SerializeField] private float _messageFade = 1f;

        private float _messageTime;
        private bool _isLoaded;

        private void Awake()
        {
            _panel.SetActive(false);
            _message.enabled = false;
        }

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

        private void OnRibbonCollected(int collected, int total)
        {
            _panel.SetActive(collected > 0);
            _count.text = string.Format(_texts.Get("golden.ribbons"), collected, total);

            // The first call only tells the saved number.
            if (_isLoaded)
            {
                _punch.Play();
                Show(_texts.Get("golden.ribbon_found"));
            }

            _isLoaded = true;
        }

        private void OnAppeared() => Show(_texts.Get("golden.appeared"));

        private void OnOpened() => _message.enabled = false;

        private void Show(string text)
        {
            _message.text = text;
            _message.alpha = 1f;
            _message.enabled = true;
            _messageTime = 0f;
        }

        private void Update()
        {
            if (!_message.enabled)
                return;

            _messageTime += Time.deltaTime;
            _message.alpha = Mathf.Clamp01((_messageSeconds - _messageTime) / _messageFade);
            _message.enabled = _messageTime < _messageSeconds;
        }
    }
}

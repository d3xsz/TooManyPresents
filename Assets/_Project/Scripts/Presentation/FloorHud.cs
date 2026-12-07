using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The name of the floor and what the hatch has to say.</summary>
    public sealed class FloorHud : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private FloorSystem _floors;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _floor;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private float _messageSeconds = 5f;
        [SerializeField] private float _messageFade = 1f;

        private float _messageTime;

        private void Awake()
        {
            _message.enabled = false;
            _floor.text = string.Format(_texts.Get("floor.label"), _floors.Index + 1, _floors.Config.Floors.Count,
                _texts.Get(_floors.Current.NameKey));
        }

        private void OnEnable()
        {
            GameEvents.HatchUnlocked += OnUnlocked;
            GameEvents.HatchRefused += OnRefused;
        }

        private void OnDisable()
        {
            GameEvents.HatchUnlocked -= OnUnlocked;
            GameEvents.HatchRefused -= OnRefused;
        }

        private void OnUnlocked() => Show(_texts.Get("hatch.unlocked"));

        private void OnRefused(int giftsMissing) => Show(giftsMissing > 0
            ? string.Format(_texts.Get("hatch.locked"), giftsMissing)
            : _texts.Get("hatch.covered"));

        private void Show(string text)
        {
            _message.text = text;
            _message.alpha = 1f;
            _message.enabled = true;
            _messageTime = 0f;
            _punch.Play();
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

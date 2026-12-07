using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    public sealed class JoyCounter : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private UiPunch _punch;

        private void Awake() => _label.text = _texts.Get("hud.joy");

        private void OnEnable() => GameEvents.CurrencyChanged += OnCurrencyChanged;

        private void OnDisable() => GameEvents.CurrencyChanged -= OnCurrencyChanged;

        private void OnCurrencyChanged(CurrencyId id, double newValue, double delta)
        {
            if (id != CurrencyId.Joy)
                return;

            _value.text = NumberFormatter.Short(newValue);
            if (delta > 0d)
                _punch.Play();
        }
    }
}

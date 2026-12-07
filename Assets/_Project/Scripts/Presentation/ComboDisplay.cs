using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    public sealed class ComboDisplay : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _multiplier;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private UiPunch _punch;
        [SerializeField, Tooltip("Shorter combos are not worth showing.")]
        private int _minimumCount = 2;
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _activeColor = new Color(1f, 0.8f, 0.25f);

        private string _countFormat;
        private int _lastCount;

        private void Awake()
        {
            _countFormat = _texts.Get("hud.combo");
            _panel.SetActive(false);
        }

        private void OnEnable() => GameEvents.ComboChanged += OnComboChanged;

        private void OnDisable() => GameEvents.ComboChanged -= OnComboChanged;

        private void OnComboChanged(int count, float multiplier)
        {
            bool visible = count >= _minimumCount;
            _panel.SetActive(visible);

            if (visible)
            {
                _multiplier.SetText("x{0}", multiplier);
                _multiplier.color = multiplier > 1f ? _activeColor : _idleColor;
                _count.SetText(_countFormat, count);

                // Only a growing combo bounces; a fading one slips away quietly.
                if (count > _lastCount)
                    _punch.Play();
            }

            _lastCount = count;
        }
    }
}

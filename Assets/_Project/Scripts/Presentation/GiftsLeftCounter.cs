using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Stays hidden until the pile reports its size for the first time.</summary>
    public sealed class GiftsLeftCounter : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField, Tooltip("Full at first; shrinks with every gift of this floor.")]
        private UiBar _bar;

        private void Awake()
        {
            _label.text = _texts.Get("hud.gifts_left");
            _panel.SetActive(false);
        }

        private void OnEnable() => GameEvents.PileProgressChanged += OnPileProgressChanged;

        private void OnDisable() => GameEvents.PileProgressChanged -= OnPileProgressChanged;

        private void OnPileProgressChanged(int remaining, int total)
        {
            _panel.SetActive(true);
            _value.SetText("{0}", remaining);
            _bar.Show(remaining / (float)Mathf.Max(1, total));
        }
    }
}

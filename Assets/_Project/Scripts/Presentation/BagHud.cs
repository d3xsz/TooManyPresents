using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>How full the bag is. Turns golden when it is time to visit the grinder.</summary>
    public sealed class BagHud : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private UiBar _bar;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _fullColor = Color.yellow;

        private int _count = -1;

        private void Awake() => _label.text = _texts.Get("hud.bag");

        private void OnEnable()
        {
            GameEvents.BagChanged += OnBagChanged;
            GameEvents.BagRefused += OnBagRefused;
        }

        private void OnDisable()
        {
            GameEvents.BagChanged -= OnBagChanged;
            GameEvents.BagRefused -= OnBagRefused;
        }

        private void OnBagChanged(int count, int capacity)
        {
            _value.SetText("{0} / {1}", (float)count, (float)capacity);
            _value.color = count >= capacity ? _fullColor : _normalColor;
            _bar.Show(count / (float)capacity);
            if (count > _count && _count >= 0)
                _punch.Play();
            _count = count;
        }

        private void OnBagRefused() => _punch.Play();
    }
}

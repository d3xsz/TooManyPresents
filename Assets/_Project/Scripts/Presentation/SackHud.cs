using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>The paper in the sack; it shows up with the first paper.</summary>
    public sealed class SackHud : MonoBehaviour
    {
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private UiBar _bar;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _fullColor = Color.yellow;
        [SerializeField, Tooltip("Hidden until there is paper anywhere.")]
        private CanvasGroup _group;

        private int _count = -1;

        private void Awake()
        {
            _label.text = _texts.Get("hud.sack");
            _group.alpha = 0f;
        }

        private void OnEnable()
        {
            GameEvents.TrashChanged += OnTrashChanged;
            GameEvents.SackRefused += OnSackRefused;
        }

        private void OnDisable()
        {
            GameEvents.TrashChanged -= OnTrashChanged;
            GameEvents.SackRefused -= OnSackRefused;
        }

        private void OnTrashChanged(int onFloor, int inSack, int capacity)
        {
            if (onFloor > 0 || inSack > 0)
                _group.alpha = 1f;
            _value.SetText("{0} / {1}", (float)inSack, (float)capacity);
            _value.color = inSack >= capacity ? _fullColor : _normalColor;
            _bar.Show(inSack / (float)capacity);
            if (inSack > _count && _count >= 0)
                _punch.Play();
            _count = inSack;
        }

        private void OnSackRefused() => _punch.Play();
    }
}

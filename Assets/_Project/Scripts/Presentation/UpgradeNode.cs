using System;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>One upgrade in the tree. The whole node is the buy button.</summary>
    public sealed class UpgradeNode : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("Takes the colour of the branch.")]
        private Image _background;
        [SerializeField, Tooltip("Lights up while the player can pay.")]
        private Image _border;
        [SerializeField, Tooltip("Only there while this upgrade is selected.")]
        private Image _selected;
        [SerializeField, Tooltip("Bought levels.")]
        private UiBar _bar;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _level;
        [SerializeField] private TMP_Text _cost;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private UiPunch _costPunch;
        [SerializeField] private Color _affordable = new Color(1f, 0.8f, 0.25f);
        [SerializeField] private Color _idle = new Color(0f, 0f, 0f, 0.5f);
        [SerializeField, Tooltip("The price while the player cannot pay it.")]
        private Color _tooExpensive = new Color(0.98f, 0.94f, 0.85f, 0.6f);
        [SerializeField, Range(0f, 1f), Tooltip("Brightness of the branch colour while the player cannot pay.")]
        private float _waitingShade = 0.55f;
        [SerializeField] private Color _maxed = new Color(0.45f, 0.85f, 0.5f);
        [SerializeField, Range(0f, 1f), Tooltip("Opacity while it is locked.")]
        private float _lockedOpacity = 0.9f;
        [SerializeField, Range(0f, 1f), Tooltip("Brightness of the branch colour while it is locked.")]
        private float _lockedShade = 0.22f;

        private Color _branch;
        private UpgradeService _service;
        private TextTable _texts;
        private Action<UpgradeNode, bool> _focused;

        public UpgradeDefinition Definition { get; private set; }
        public Button Button => _button;

        /// <summary>focused gets the node and whether the mouse did it.</summary>
        public void Bind(UpgradeDefinition definition, UpgradeService service, TextTable texts, Color branch,
            Action<UpgradeNode> clicked, Action<UpgradeNode, bool> focused)
        {
            Definition = definition;
            _service = service;
            _texts = texts;
            _focused = focused;
            _name.text = texts.Get(definition.NameKey);
            _branch = branch;
            _button.onClick.AddListener(() => clicked(this));
            gameObject.SetActive(service.IsVisible(definition));
            Refresh();
        }

        /// <summary>Returns whether the purchase went through.</summary>
        public bool TryBuy()
        {
            bool bought = _service.TryBuy(Definition);
            (bought ? _punch : _costPunch).Play();
            return bought;
        }

        public void Refresh()
        {
            bool isVisible = _service.IsVisible(Definition);
            if (isVisible && !gameObject.activeSelf)
            {
                gameObject.SetActive(true);
                _punch.Play();
            }

            if (!isVisible)
                return;

            int level = _service.LevelOf(Definition);
            bool isMaxed = _service.IsMaxed(Definition);
            bool isUnlocked = _service.IsUnlocked(Definition) && (level > 0 || _service.IsFloorReached(Definition));
            _level.text = string.Format(_texts.Get("tree.level"), level, Definition.MaxLevel);
            _bar.Show(level / (float)Definition.MaxLevel);
            _bar.Color = isMaxed ? _maxed : _affordable;
            _cost.text = CostText(isUnlocked, isMaxed);
            _group.alpha = isUnlocked ? 1f : _lockedOpacity;

            bool canBuy = _service.CanBuy(Definition);
            _border.color = isMaxed ? _maxed : canBuy ? _affordable : _idle;
            _cost.color = isMaxed ? _maxed : canBuy ? _affordable : _tooExpensive;
            _name.alpha = isUnlocked ? 1f : _tooExpensive.a;
            Color shade = _branch * (isMaxed || canBuy ? 1f : isUnlocked ? _waitingShade : _lockedShade);
            shade.a = 1f;
            _background.color = shade;
        }

        public void OnSelect(BaseEventData data)
        {
            _selected.enabled = true;
            _focused(this, false);
        }

        public void OnDeselect(BaseEventData data) => _selected.enabled = false;

        public void OnPointerEnter(PointerEventData data) => _focused(this, true);

        private string CostText(bool isUnlocked, bool isMaxed)
        {
            if (isMaxed)
                return _texts.Get("shop.maxed");
            if (!_service.IsFloorReached(Definition))
                return string.Format(_texts.Get("tree.floor"), _service.FloorOf(Definition));
            return isUnlocked
                ? string.Format(_texts.Get("shop.cost"), NumberFormatter.Short(_service.CostOf(Definition)))
                : _texts.Get("shop.locked_cost");
        }
    }
}

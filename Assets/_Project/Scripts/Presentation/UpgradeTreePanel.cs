using System.Collections.Generic;
using System.Globalization;
using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Noel.Presentation
{
    /// <summary>
    /// The big tree of upgrades. It grows with every purchase, can be dragged and zoomed, and follows
    /// the selection of a gamepad. The game goes on behind it.
    /// </summary>
    public sealed class UpgradeTreePanel : MonoBehaviour
    {
        private struct Line
        {
            public Image Image;
            public UpgradeNode Child;
        }

        // Bigger numbers are written like 24K.
        private const float ShortFrom = 10000f;

        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private UpgradeSystem _upgrades;
        [SerializeField] private TextTable _texts;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _closeHint;
        [SerializeField] private TMP_Text _joy;

        [Header("Tree")]
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _lineRoot;
        [SerializeField] private RectTransform _nodeRoot;
        [SerializeField] private UpgradeNode _nodePrefab;
        [SerializeField] private Image _linePrefab;
        [SerializeField, Tooltip("Distance between two nodes.")]
        private Vector2 _spacing = new Vector2(275f, 165f);
        [SerializeField, Tooltip("In the order of UpgradeBranch.")]
        private Color[] _branchColors;
        [SerializeField] private Color _openLine = new Color(1f, 0.8f, 0.25f, 0.9f);
        [SerializeField] private Color _closedLine = new Color(1f, 1f, 1f, 0.18f);
        [SerializeField] private float _lineWidth = 6f;
        [SerializeField, Tooltip("How fast the tree follows the selection.")]
        private float _followSpeed = 10f;

        [Header("Details of the selected upgrade")]
        [SerializeField] private TMP_Text _detailName;
        [SerializeField] private TMP_Text _detailLevel;
        [SerializeField] private TMP_Text _detailText;
        [SerializeField] private TMP_Text _detailChange;
        [SerializeField] private TMP_Text _detailCost;
        [SerializeField, Tooltip("Takes the colour of the branch.")]
        private Image _detailHeader;
        [SerializeField, Tooltip("Bought levels.")]
        private UiBar _detailBar;
        [SerializeField, Tooltip("Behind the price.")]
        private Image _detailPlate;
        [SerializeField] private Color _affordablePlate = new Color(1f, 0.79f, 0.3f);
        [SerializeField] private Color _affordableText = new Color(0.2f, 0.11f, 0.03f);
        [SerializeField] private Color _idlePlate = new Color(0.11f, 0.2f, 0.17f);
        [SerializeField] private Color _idleText = new Color(0.98f, 0.94f, 0.85f);
        [SerializeField] private Color _maxedPlate = new Color(0.24f, 0.56f, 0.32f);

        [Header("Sounds")]
        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _buyClip;
        [SerializeField] private AudioClip _denyClip;

        private readonly List<UpgradeNode> _nodes = new List<UpgradeNode>();
        private readonly List<Line> _lines = new List<Line>();
        private UpgradeNode _selected;
        private bool _isFollowing;
        private bool _isSelecting;
        private double _joyValue;

        private UpgradeService Service => _upgrades.Service;

        // The service is ready: GameBootstrap wakes up before everything else.
        private void Awake()
        {
            _title.text = _texts.Get("shop.title");
            _closeHint.text = _texts.Get("tree.help");

            foreach (UpgradeDefinition definition in Service.Definitions)
            {
                UpgradeNode node = Instantiate(_nodePrefab, _nodeRoot);
                node.name = "Node_" + definition.Id;
                ((RectTransform)node.transform).anchoredPosition = PlaceOf(definition);
                node.Bind(definition, Service, _texts, _branchColors[(int)definition.Branch], OnClicked, OnFocused);
                _nodes.Add(node);
                if (definition.Requires != null)
                    AddLine(definition, node);
            }

            _selected = _nodes[0];
            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.ShopToggled += OnShopToggled;
            GameEvents.CurrencyChanged += OnCurrencyChanged;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
        }

        private void OnDisable()
        {
            GameEvents.ShopToggled -= OnShopToggled;
            GameEvents.CurrencyChanged -= OnCurrencyChanged;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
        }

        private void AddLine(UpgradeDefinition definition, UpgradeNode child)
        {
            Vector2 from = PlaceOf(definition.Requires);
            Vector2 way = PlaceOf(definition) - from;
            Image image = Instantiate(_linePrefab, _lineRoot);
            image.gameObject.SetActive(true);
            RectTransform rect = image.rectTransform;
            rect.anchoredPosition = from + way * 0.5f;
            rect.sizeDelta = new Vector2(way.magnitude, _lineWidth);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            _lines.Add(new Line { Image = image, Child = child });
        }

        private Vector2 PlaceOf(UpgradeDefinition definition) => Vector2.Scale(definition.TreePosition, _spacing);

        private void OnShopToggled(bool isOpen)
        {
            _panel.SetActive(isOpen);
            if (isOpen)
                RefreshAll();

            // A gamepad needs a starting point, and a hidden node must not react to Submit.
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(isOpen ? _selected.gameObject : null);
        }

        private void OnCurrencyChanged(CurrencyId id, double newValue, double delta)
        {
            if (id != CurrencyId.Joy)
                return;

            _joyValue = newValue;
            if (_panel.activeSelf)
                RefreshAll();
        }

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel)
        {
            if (_panel.activeSelf)
                RefreshAll();
        }

        private void RefreshAll()
        {
            _joy.text = string.Format(_texts.Get("shop.cost"), NumberFormatter.Short(_joyValue));
            for (int i = 0; i < _nodes.Count; i++)
                _nodes[i].Refresh();
            for (int i = 0; i < _lines.Count; i++)
            {
                UpgradeDefinition child = _lines[i].Child.Definition;
                _lines[i].Image.enabled = Service.IsVisible(child);
                _lines[i].Image.color = Service.IsUnlocked(child) && (Service.LevelOf(child) > 0 || Service.IsFloorReached(child)) ? _openLine : _closedLine;
            }

            RefreshDetails();
        }

        private void OnClicked(UpgradeNode node) => _audio.PlayOneShot(node.TryBuy() ? _buyClip : _denyClip);

        private void OnFocused(UpgradeNode node, bool byMouse)
        {
            if (_isSelecting)
                return;

            _selected = node;
            // The node under the mouse must not run away from it.
            _isFollowing = !byMouse;
            if (byMouse && EventSystem.current.currentSelectedGameObject != node.gameObject)
            {
                _isSelecting = true;
                EventSystem.current.SetSelectedGameObject(node.gameObject);
                _isSelecting = false;
            }

            RefreshDetails();
        }

        private void RefreshDetails()
        {
            UpgradeDefinition definition = _selected.Definition;
            int level = Service.LevelOf(definition);
            bool isMaxed = Service.IsMaxed(definition);
            _detailName.text = _texts.Get(definition.NameKey);
            _detailLevel.text = string.Format(_texts.Get("shop.level"), level, definition.MaxLevel);
            _detailText.text = _texts.Get(definition.DescriptionKey);
            _detailChange.text = isMaxed
                ? ValueText(definition, level)
                : string.Format(_texts.Get("shop.change"), ValueText(definition, level), ValueText(definition, level + 1));
            _detailCost.text = CostText(definition, isMaxed);

            bool canBuy = Service.CanBuy(definition);
            _detailHeader.color = _branchColors[(int)definition.Branch];
            _detailBar.Show(level / (float)definition.MaxLevel);
            _detailPlate.color = isMaxed ? _maxedPlate : canBuy ? _affordablePlate : _idlePlate;
            _detailCost.color = canBuy ? _affordableText : _idleText;
        }

        private string CostText(UpgradeDefinition definition, bool isMaxed)
        {
            if (isMaxed)
                return _texts.Get("shop.maxed");
            if (!Service.IsFloorReached(definition))
                return string.Format(_texts.Get("tree.floor_long"), Service.FloorOf(definition));
            return Service.IsUnlocked(definition)
                ? string.Format(_texts.Get("shop.cost"), NumberFormatter.Short(Service.CostOf(definition)))
                : string.Format(_texts.Get("shop.locked"), _texts.Get(definition.Requires.NameKey), definition.RequiredLevel);
        }

        /// <summary>The name of the level if it has one, otherwise the number behind it.</summary>
        private string ValueText(UpgradeDefinition definition, int level)
        {
            string key = definition.LevelKey(level);
            string name = _texts.Get(key);
            if (name != key)
                return name;

            // Text ignores the number format inside the braces.
            float value = definition.Effect.ValueAt(level);
            object shown = value < ShortFrom ? value : NumberFormatter.Short(value);
            return string.Format(CultureInfo.InvariantCulture, _texts.Get(definition.ValueKey), shown);
        }

        private void Update()
        {
            if (!_panel.activeSelf || !_isFollowing)
                return;

            Vector2 target = -PlaceOf(_selected.Definition) * _content.localScale.x;
            _content.anchoredPosition = Vector2.Lerp(_content.anchoredPosition, target,
                1f - Mathf.Exp(-_followSpeed * Time.unscaledDeltaTime));
            _isFollowing = (target - _content.anchoredPosition).sqrMagnitude > 1f;
        }
    }
}

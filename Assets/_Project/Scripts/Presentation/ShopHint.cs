using Noel.Core;
using Noel.Gameplay;
using TMPro;
using UnityEngine;

namespace Noel.Presentation
{
    /// <summary>Tells how to open the shop and lights up as soon as something can be bought.</summary>
    public sealed class ShopHint : MonoBehaviour
    {
        [SerializeField, Tooltip("Set on the instance in the scene.")]
        private UpgradeSystem _upgrades;
        [SerializeField] private TextTable _texts;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private UiPunch _punch;
        [SerializeField] private Color _idleColor = Color.grey;
        [SerializeField] private Color _affordableColor = Color.yellow;

        private bool _canBuy;

        private void Awake()
        {
            _label.text = _texts.Get("shop.open_hint");
            _label.color = _idleColor;
        }

        private void OnEnable()
        {
            GameEvents.CurrencyChanged += OnCurrencyChanged;
            GameEvents.UpgradePurchased += OnUpgradePurchased;
        }

        private void OnDisable()
        {
            GameEvents.CurrencyChanged -= OnCurrencyChanged;
            GameEvents.UpgradePurchased -= OnUpgradePurchased;
        }

        private void OnCurrencyChanged(CurrencyId id, double newValue, double delta) => Refresh();

        private void OnUpgradePurchased(UpgradeDefinition definition, int newLevel) => Refresh();

        private void Refresh()
        {
            bool canBuy = _upgrades.Service.CanBuyAny();
            if (canBuy == _canBuy)
                return;

            _canBuy = canBuy;
            _label.color = canBuy ? _affordableColor : _idleColor;
            if (canBuy)
                _punch.Play();
        }
    }
}

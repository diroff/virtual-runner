using System.Threading;
using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Data.PowerUps;
using Reflex.Attributes;
using Services;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Mechanics.UI
{
    public sealed class UIPowerUpUpgradeButton : UIButtonBase
    {
        [Header("References")]
        [SerializeField] private TMP_Text _priceText;

        [Header("Messages")]
        [SerializeField] private string _priceFormat = "{0}";
        [SerializeField] private string _maxLevelText = "MAX";
        [SerializeField] private string _unavailableText = "—";

        [Header("Events")]
        [SerializeField] private UnityEvent _onPurchased;
        [SerializeField] private UnityEvent _onPurchaseFailed;

        [Inject] private WalletService _wallet;
        [Inject] private PowerUpUpgradeService _upgrades;

        private PowerUpDefinition _definition;

        protected override void OnEnable()
        {
            base.OnEnable();
            _wallet.OnBalanceChanged += HandleBalanceChanged;
            _upgrades.Progression.OnLevelChanged += HandleLevelChanged;
            _upgrades.OnPurchaseStateChanged += Refresh;
            Refresh();
        }

        protected override void OnDisable()
        {
            _wallet.OnBalanceChanged -= HandleBalanceChanged;
            _upgrades.Progression.OnLevelChanged -= HandleLevelChanged;
            _upgrades.OnPurchaseStateChanged -= Refresh;
            base.OnDisable();
        }

        public void Bind(PowerUpDefinition definition)
        {
            _definition = definition;
            if (isActiveAndEnabled)
                Refresh();
        }

        protected override async UniTask OnClickAsync(CancellationToken cancellationToken)
        {
            bool purchased = await _upgrades.TryBuyNextLevelAsync(_definition, cancellationToken);
            if (cancellationToken.IsCancellationRequested)
                return;

            if (purchased)
                _onPurchased?.Invoke();
            else
                _onPurchaseFailed?.Invoke();
        }

        private void HandleBalanceChanged(long previousBalance, long currentBalance)
        {
            SetInteractable(_upgrades.CanBuyNextLevel(_definition));
        }

        private void HandleLevelChanged(string id, int level)
        {
            if (_definition != null && id == _definition.Id)
                Refresh();
        }

        private void Refresh()
        {
            string price = GetPriceText();
            if (_priceText.text != price)
                _priceText.text = price;

            SetInteractable(_upgrades.CanBuyNextLevel(_definition));
        }

        private string GetPriceText()
        {
            if (_upgrades.TryGetNextUpgrade(_definition, out var settings))
                return settings.UpgradeCost > 0 ? string.Format(_priceFormat, settings.UpgradeCost) : _unavailableText;

            return _definition != null && _definition.MaxLevel > 0 ? _maxLevelText : _unavailableText;
        }
    }
}

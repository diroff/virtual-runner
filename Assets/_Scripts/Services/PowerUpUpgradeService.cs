using System;
using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Data.PowerUps;
using Gameplay.Models;

namespace Services
{
    public sealed class PowerUpUpgradeService : IService
    {
        private readonly SaveLoadService _saveLoadService;
        private readonly WalletService _wallet;
        private bool _isInitialized;
        private bool _isBuying;

        public PowerUpProgression Progression { get; }
        public bool IsBuying => _isBuying;

        public event Action OnPurchaseStateChanged;

        public PowerUpUpgradeService(SaveLoadService saveLoadService, WalletService wallet)
        {
            _saveLoadService = saveLoadService;
            _wallet = wallet;
            Progression = new PowerUpProgression(_saveLoadService.Data.PowerUps.Levels);
        }

        public UniTask Initialize()
        {
            if (_isInitialized)
                return UniTask.CompletedTask;

            HandleLoaded();
            _saveLoadService.OnLoaded += HandleLoaded;
            _isInitialized = true;
            return UniTask.CompletedTask;
        }

        public bool TryGetNextUpgrade(PowerUpDefinition definition, out PowerUpLevelSettings settings)
        {
            settings = default;
            if (definition == null || string.IsNullOrWhiteSpace(definition.Id))
                return false;

            int level = Progression.GetLevel(definition);
            if (level >= definition.MaxLevel)
                return false;

            settings = definition.GetSettings(level + 1);
            return true;
        }

        public bool CanBuyNextLevel(PowerUpDefinition definition)
        {
            return _isInitialized && !_isBuying &&
                   TryGetNextUpgrade(definition, out var settings) &&
                   settings.UpgradeCost > 0 && _wallet.CanAfford(settings.UpgradeCost);
        }

        public UniTask<bool> TryBuyNextLevelAsync(PowerUpDefinition definition)
        {
            return TryBuyNextLevelAsync(definition, CancellationToken.None);
        }

        public async UniTask<bool> TryBuyNextLevelAsync(PowerUpDefinition definition,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!CanBuyNextLevel(definition))
                return false;

            int previousLevel = 0;
            long price = 0;
            _isBuying = true;
            try
            {
                OnPurchaseStateChanged?.Invoke();
                return await _saveLoadService.TryCommitAsync(
                    () => TryApplyPurchase(definition, out previousLevel, out price),
                    () => RollbackPurchase(definition, previousLevel, price),
                    cancellationToken);
            }
            finally
            {
                _isBuying = false;
                OnPurchaseStateChanged?.Invoke();
            }
        }

        private bool TryApplyPurchase(PowerUpDefinition definition, out int previousLevel, out long price)
        {
            previousLevel = Progression.GetLevel(definition);
            price = 0;
            if (!TryGetNextUpgrade(definition, out var settings) || settings.UpgradeCost <= 0)
                return false;

            price = settings.UpgradeCost;
            if (!_wallet.TrySpend(price))
                return false;

            if (Progression.TrySetLevel(definition, previousLevel + 1))
                return true;

            _wallet.Add(price);
            return false;
        }

        private void RollbackPurchase(PowerUpDefinition definition, int previousLevel, long price)
        {
            Progression.TrySetLevel(definition, previousLevel);
            _wallet.Add(price);
        }

        private void HandleLoaded()
        {
            Progression.ReplaceLevels(_saveLoadService.Data.PowerUps.Levels);
        }
    }
}

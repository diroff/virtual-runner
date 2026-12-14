using System;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Gameplay.Models;

namespace Services
{
    public class WalletService : IService
    {
        private readonly SaveLoadService _saveLoadService;
        private Wallet _wallet;

        public Wallet Wallet => _wallet;
        public long Balance => _wallet?.Balance ?? 0;

        public event Action<long, long> OnBalanceChanged;
        public event Action<long> OnMoneyAdded;
        public event Action<long> OnMoneyRemoved;

        public WalletService(SaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }

        public UniTask Initialize()
        {
            if (_wallet != null)
                return UniTask.CompletedTask;

            _wallet = new Wallet(_saveLoadService.Data.WalletBalance);
            _wallet.OnBalanceChanged += HandleBalanceChanged;
            _wallet.OnMoneyAdded += HandleMoneyAdded;
            _wallet.OnMoneyRemoved += HandleMoneyRemoved;
            _saveLoadService.OnLoaded += HandleLoaded;

            return UniTask.CompletedTask;
        }

        public bool CanAfford(long amount) => _wallet != null && _wallet.CanAfford(amount);
        public void Add(long amount) => _wallet.Add(amount);
        public void Remove(long amount) => _wallet.Remove(amount);
        public bool TrySpend(long amount) => _wallet.TrySpend(amount);
        public void SetBalance(long balance) => _wallet.SetBalance(balance);

        public UniTask<bool> AddAndSaveAsync(long amount)
        {
            Add(amount);
            return _saveLoadService.TrySaveAsync();
        }

        private void HandleBalanceChanged(long previousBalance, long currentBalance)
        {
            _saveLoadService.Data.WalletBalance = currentBalance;
            OnBalanceChanged?.Invoke(previousBalance, currentBalance);
        }

        private void HandleMoneyAdded(long amount)
        {
            OnMoneyAdded?.Invoke(amount);
        }

        private void HandleMoneyRemoved(long amount)
        {
            OnMoneyRemoved?.Invoke(amount);
        }

        private void HandleLoaded()
        {
            _wallet.SetBalance(_saveLoadService.Data.WalletBalance);
        }
    }
}

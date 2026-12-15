using Gameplay.Components.Animations;
using Gameplay.Components.Audio;
using Gameplay.Components.Interaction;
using Gameplay.Models;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Mechanics.Collectables
{
    public class CoinCollectionHandler : MonoBehaviour
    {
        [Header("Collection")]
        [SerializeField] private List<CoinCollector> _coinCollectors = new();
        [SerializeField, Min(0.01f)] private float _multiplier = 1f;

        [Header("View")]
        [SerializeField] private PooledEffectPlayer _collectEffectsPlayer;
        [SerializeField] private AudioPlayer _collectAudioPlayer;

        private readonly HashSet<CoinCollector> _registeredCollectors = new();
        private Wallet _sessionWallet;
        private readonly Dictionary<UnityEngine.Object, float> _multiplierContributions = new();
        private float _baseMultiplier;
        private bool _isCollecting;

        public float Multiplier => _multiplier;
        public IReadOnlyCollection<CoinCollector> Collectors => _registeredCollectors;
        public Wallet SessionWallet => _sessionWallet;

        public event Action<Wallet> OnWalletInitialized;
        public event Action<long> OnCoinsCollected;
        public event Action<Coin> OnCoinCollected;
        public event Action<Coin, GameObject> OnCoinCollectedFrom;
        public event Action<float> OnMultiplierChanged;
        public event Action<CoinCollector> OnCollectorRegistered;
        public event Action<CoinCollector> OnCollectorUnregistered;

        public void Initialize(Wallet sessionWallet)
        {
            _sessionWallet = sessionWallet ?? throw new ArgumentNullException(nameof(sessionWallet));
            _isCollecting = true;
            OnWalletInitialized?.Invoke(_sessionWallet);
        }

        private void Awake()
        {
            _baseMultiplier = _multiplier;
        }

        private void OnEnable()
        {
            foreach (CoinCollector collector in _coinCollectors)
                RegisterCollector(collector);
        }

        private void OnDisable()
        {
            foreach (CoinCollector collector in _registeredCollectors)
                collector.OnCoinCollectedFrom -= HandleCoinCollected;

            _registeredCollectors.Clear();
        }

        private void OnDestroy()
        {
            foreach (CoinCollector collector in _registeredCollectors)
                collector.OnCoinCollectedFrom -= HandleCoinCollected;

            _registeredCollectors.Clear();
        }

        public void StopCollection()
        {
            _isCollecting = false;
        }

        public bool RegisterCollector(CoinCollector collector)
        {
            if (collector == null || !_registeredCollectors.Add(collector))
                return false;

            collector.OnCoinCollectedFrom += HandleCoinCollected;
            OnCollectorRegistered?.Invoke(collector);

            return true;
        }

        public bool UnregisterCollector(CoinCollector collector)
        {
            if (collector == null || !_registeredCollectors.Remove(collector))
                return false;

            collector.OnCoinCollectedFrom -= HandleCoinCollected;
            OnCollectorUnregistered?.Invoke(collector);

            return true;
        }

        public void SetMultiplier(float multiplier)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier <= 0f)
                return;

            _baseMultiplier = multiplier;
            RecalculateMultiplier();
        }

        public void AddMultiplier(float amount)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
                return;

            SetMultiplier(_baseMultiplier + amount);
        }

        public void RemoveMultiplier(float amount)
        {
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
                return;

            SetMultiplier(_baseMultiplier - amount);
        }

        public void SetMultiplierContribution(UnityEngine.Object source, float amount)
        {
            if (source == null || float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
                return;

            _multiplierContributions[source] = amount;
            RecalculateMultiplier();
        }

        public void RemoveMultiplierContribution(UnityEngine.Object source)
        {
            if (source != null && _multiplierContributions.Remove(source))
                RecalculateMultiplier();
        }

        private void RecalculateMultiplier()
        {
            float result = _baseMultiplier;
            foreach (float value in _multiplierContributions.Values)
                result *= value;

            if (Mathf.Approximately(result, _multiplier))
                return;

            _multiplier = result;
            OnMultiplierChanged?.Invoke(_multiplier);
        }

        private void HandleCoinCollected(Coin coin, GameObject origin)
        {
            if (!_isCollecting || _sessionWallet == null || coin == null)
                return;

            long reward = (long)Math.Floor(coin.Value * (double)_multiplier);

            if (reward <= 0)
                return;

            _collectEffectsPlayer.Play(coin.transform.position);
            _collectAudioPlayer?.PlayOneShot();
            _sessionWallet.Add(reward);
            OnCoinsCollected?.Invoke(reward);
            OnCoinCollected?.Invoke(coin);
            OnCoinCollectedFrom?.Invoke(coin, origin);
        }
    }
}

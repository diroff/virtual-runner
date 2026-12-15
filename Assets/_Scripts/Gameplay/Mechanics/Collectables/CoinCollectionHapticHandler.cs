using Abstractions.Interfaces;
using Data.Haptics;
using Gameplay.Components.Interaction;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Collectables
{
    public sealed class CoinCollectionHapticHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Interactor _leftInteractor;
        [SerializeField] private Interactor _rightInteractor;

        [Header("Settings")]
        [SerializeField] private HapticPulse _pulse = new(0.25f, 0.045f);

        [Inject] private CoinCollectionHandler _collection;
        [Inject] private IHapticsService _haptics;

        private void OnEnable() => _collection.OnCoinCollectedFrom += HandleCollected;
        private void OnDisable() => _collection.OnCoinCollectedFrom -= HandleCollected;

        private void HandleCollected(Coin coin, GameObject origin)
        {
            var hand = origin == _leftInteractor.gameObject ? HapticHand.Left :
                origin == _rightInteractor.gameObject ? HapticHand.Right : HapticHand.Both;

            _haptics.Play(hand, _pulse);
        }
    }
}

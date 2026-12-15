using Abstractions.Interfaces;
using Gameplay.Mechanics.Collectables;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Magnet
{
    public sealed class MagnetCoinCollectionHandler : MonoBehaviour
    {
        [Inject] private CoinCollectionHandler _collection;
        [Inject] private IGameplayEvents _events;
        [Inject] private PowerUpContext _context;

        private void OnEnable() => _collection.OnCoinCollected += HandleCollected;
        private void OnDisable() => _collection.OnCoinCollected -= HandleCollected;

        private void HandleCollected(Coin coin)
        {
            var attractable = coin.GetComponentInParent<MagnetAttractable>();
            if (attractable != null && attractable.Interactable == coin && attractable.LastAttractor == _context.Player)
                _events.Publish(new MagnetCoinCollected(coin, attractable.LastAttractor));
        }
    }
}

using Abstractions.Interfaces;
using Gameplay.Mechanics.Collectables;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class CoinCollectionEventsHandler : MonoBehaviour
    {
        [Inject] private CoinCollectionHandler _collection;
        [Inject] private IGameplayEvents _events;

        private void OnEnable()
        {
            _collection.OnCoinsCollected += HandleCollected;
        }

        private void OnDisable()
        {
            _collection.OnCoinsCollected -= HandleCollected;
        }

        private void HandleCollected(long amount) => _events.Publish(new CoinsCollected(amount));
    }
}

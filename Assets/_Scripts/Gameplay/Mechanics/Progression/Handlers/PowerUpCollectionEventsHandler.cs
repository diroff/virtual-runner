using Abstractions.Interfaces;
using Gameplay.Mechanics.PowerUps;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class PowerUpCollectionEventsHandler : MonoBehaviour
    {
        [Inject] private PowerUpHandler _powerUps;
        [Inject] private IGameplayEvents _events;

        private void OnEnable()
        {
            _powerUps.OnStarted += HandleCollected;
            _powerUps.OnRefreshed += HandleCollected;
        }

        private void OnDisable()
        {
            _powerUps.OnStarted -= HandleCollected;
            _powerUps.OnRefreshed -= HandleCollected;
        }

        private void HandleCollected(PowerUpBase powerUp) => _events.Publish(new PowerUpCollected(powerUp));
    }
}

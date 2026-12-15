using Abstractions.Interfaces;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class DistanceEventsHandler : MonoBehaviour
    {
        [Inject] private MovementDistanceTracker _tracker;
        [Inject] private IGameplayEvents _events;

        private void OnEnable()
        {
            _tracker.OnDistanceAdvanced += HandleAdvanced;
        }

        private void OnDisable()
        {
            _tracker.OnDistanceAdvanced -= HandleAdvanced;
        }

        private void HandleAdvanced(float distance) => _events.Publish(new DistanceAdvanced(distance));
    }
}

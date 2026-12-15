using Abstractions.Interfaces;
using Gameplay.Mechanics.LevelGeneration;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class RunLifecycleEventsHandler : MonoBehaviour
    {
        [Inject] private LevelSegmentSpawner _spawner;
        [Inject] private IGameplayEvents _events;

        private bool _isRunning;

        private void OnEnable()
        {
            _spawner.OnRunStarted += HandleStarted;
            _spawner.OnRunStopped += HandleStopped;
            if (_spawner.IsRunning)
            {
                _isRunning = true;
                _events.Publish(new RunStarted(false));
            }
        }

        private void OnDisable()
        {
            _spawner.OnRunStarted -= HandleStarted;
            _spawner.OnRunStopped -= HandleStopped;
            HandleStopped();
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                _events.Publish(new RunCheckpointRequested());
        }

        private void HandleStarted()
        {
            _isRunning = true;
            _events.Publish(new RunStarted(true));
        }

        private void HandleStopped()
        {
            if (!_isRunning)
                return;

            _isRunning = false;
            _events.Publish(new RunStopped());
        }
    }
}

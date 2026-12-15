using Abstractions.Interfaces;
using Gameplay.Mechanics.Scoring;
using Gameplay.Models;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class ScoreEventsHandler : MonoBehaviour
    {
        [Inject] private DistanceScoreTracker _tracker;
        [Inject] private IGameplayEvents _events;

        private Score _score;

        private void OnEnable()
        {
            _tracker.OnScoreInitialized += BindScore;
            BindScore(_tracker.Score);
        }

        private void OnDisable()
        {
            _tracker.OnScoreInitialized -= BindScore;
            BindScore(null);
        }

        private void BindScore(Score score)
        {
            if (_score != null)
                _score.OnValueChanged -= HandleScoreChanged;

            _score = score;
            if (_score != null)
                _score.OnValueChanged += HandleScoreChanged;
        }

        private void HandleScoreChanged(long previous, long current)
        {
            if (current > previous)
                _events.Publish(new ScoreEarned(current - previous));
        }
    }
}

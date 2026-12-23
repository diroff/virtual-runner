using Abstractions.Components.Movement;
using Gameplay.Mechanics.Collectables;
using Gameplay.Mechanics.Scoring;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Components.Health
{
    public sealed class DamagePenaltyHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HealthComponent _health;

        [Header("Settings")]
        [SerializeField, Range(0, 100)] private int _coinLossPercent = 15;
        [SerializeField, Min(0)] private int _scoreLoss = 50;

        [Inject] private MovementBase _movement;
        [Inject] private CoinCollectionHandler _coins;
        [Inject] private DistanceScoreTracker _scoring;

        private void OnEnable()
        {
            _health.OnDamage += ApplyPenalty;
        }

        private void OnDisable()
        {
            _health.OnDamage -= ApplyPenalty;
        }

        private void ApplyPenalty(GameObject sender)
        {
            if (!_movement.IsMoving || Time.timeScale <= 0f)
                return;

            var wallet = _coins.SessionWallet;
            long loss = (long)decimal.Ceiling(wallet.Balance * (decimal)_coinLossPercent / 100);
            _scoring.Score.Remove(_scoreLoss);
            wallet.Remove(loss);
        }
    }
}

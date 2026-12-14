using Abstractions.Components.Movement;
using Abstractions.Mechanics.Lifecycle;
using Cysharp.Threading.Tasks;
using Gameplay.Mechanics.Collectables;
using Gameplay.Mechanics.Creatures;
using Gameplay.Mechanics.LevelGeneration;
using Gameplay.Mechanics.PowerUps;
using Gameplay.Mechanics.Scoring;
using Reflex.Attributes;
using Services;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Mechanics.Lifecycle
{
    public class GameplayLevelFinisher : LevelFinisher
    {
        [SerializeField] private UnityEvent _onRewardSaveFailed;

        [Inject] protected Player Player;
        [Inject] private LevelSegmentSpawner _levelSpawner;
        [Inject] private CoinCollectionHandler _coinCollectionHandler;
        [Inject] private DistanceScoreTracker _distanceScoreTracker;

        [Inject] private PowerUpHandler _powerUpHandler;
        [Inject] private MovementBase _movement;
        [Inject] private WalletService _walletService;

        protected override void OnBeforeFinish()
        {
            _coinCollectionHandler.StopCollection();
            _powerUpHandler.StopHandling();
            _levelSpawner.StopRun();

            _movement.StopMovement();
            _distanceScoreTracker.StopScoring();

            Player.DisableInteractors();
        }

        protected override async UniTask OnFinishProcessAsync(CancellationToken cancellationToken)
        {
            long reward = _coinCollectionHandler.SessionWallet?.Balance ?? 0;
            if (!await _walletService.AddAndSaveAsync(reward) && !cancellationToken.IsCancellationRequested)
                _onRewardSaveFailed?.Invoke();
        }
    }
}

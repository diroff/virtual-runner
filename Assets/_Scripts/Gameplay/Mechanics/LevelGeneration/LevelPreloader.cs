using System;
using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Services;
using UnityEngine;

namespace Gameplay.Mechanics.LevelGeneration
{
    public sealed class LevelPreloader : MonoBehaviour, ISceneInitializer
    {
        [SerializeField, Min(0)] private int _additionalSegmentCount = 1;
        [SerializeField] private bool _preloadOnStart;

        [Inject] private LevelSegmentSpawner _spawner;
        [Inject] private SceneManagerService _sceneManager;

        private void Awake()
        {
            if (_preloadOnStart && !_sceneManager.IsLoading)
                Preload();
        }

        public void Preload()
        {
            PreloadAsync(destroyCancellationToken).Forget();
        }

        public async UniTask InitializeSceneAsync(CancellationToken cancellationToken)
        {
            if (!_preloadOnStart)
                return;

            var isReady = await PreloadAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (!isReady)
                throw new InvalidOperationException($"{name} failed to prepare initial segments in {gameObject.scene.name}.");
        }

        public async UniTask<bool> PreloadAsync(CancellationToken cancellationToken = default)
        {
            if (_spawner == null)
                return false;

            if (!await _spawner.PrepareLevelAsync(cancellationToken))
                return false;

            return !cancellationToken.IsCancellationRequested && _spawner.EnsureInitialSegments(_additionalSegmentCount);
        }
    }
}

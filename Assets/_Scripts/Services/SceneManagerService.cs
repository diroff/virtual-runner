using System;
using System.Collections.Generic;
using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Services
{
    public class SceneManagerService : IService
    {
        private readonly string _menuSceneName;
        private readonly ILoadingScreenService _loadingScreenService;
        private readonly Func<Scene, IEnumerable<ISceneInitializer>> _getInitializers;
        private UniTaskCompletionSource _transition;

        public bool IsLoading => _transition != null;

        public SceneManagerService(string menuSceneName, ILoadingScreenService loadingScreenService,
            Func<Scene, IEnumerable<ISceneInitializer>> getInitializers)
        {
            _menuSceneName = menuSceneName;
            _loadingScreenService = loadingScreenService;
            _getInitializers = getInitializers;
        }

        public UniTask Initialize()
        {
            return UniTask.CompletedTask;
        }

        public UniTask WaitForRevealAsync(CancellationToken cancellationToken)
        {
            return _transition == null
                ? UniTask.CompletedTask
                : _transition.Task.AttachExternalCancellation(cancellationToken);
        }

        public void LoadScene(string name)
        {
            LoadSceneAsync(name).Forget();
        }

        public void LoadScene(int index)
        {
            LoadSceneAsync(index).Forget();
        }

        public UniTask LoadSceneAsync(string name)
        {
            if (!Application.CanStreamedLevelBeLoaded(name))
                return UniTask.FromException(new ArgumentException($"Scene '{name}' is unavailable.", nameof(name)));

            return LoadSceneInternalAsync(() => SceneManager.LoadSceneAsync(name));
        }

        public UniTask LoadSceneAsync(int index)
        {
            if (!Application.CanStreamedLevelBeLoaded(index))
                return UniTask.FromException(new ArgumentOutOfRangeException(nameof(index), index, "Scene is unavailable."));

            return LoadSceneInternalAsync(() => SceneManager.LoadSceneAsync(index));
        }

        public void LoadMenuScene()
        {
            LoadMenuSceneAsync().Forget();
        }

        public UniTask LoadMenuSceneAsync()
        {
            return LoadSceneAsync(_menuSceneName);
        }

        public void ReloadScene()
        {
            ReloadSceneAsync().Forget();
        }

        public UniTask ReloadSceneAsync()
        {
            return LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private async UniTask LoadSceneInternalAsync(Func<AsyncOperation> loadAction)
        {
            if (IsLoading)
                return;

            _transition = new UniTaskCompletionSource();
            var eventSystem = EventSystem.current;
            try
            {
                if (eventSystem)
                    eventSystem.enabled = false;

                // The transition outlives the initiating scene and its UI.
                await TransitionAsync(loadAction, Application.exitCancellationToken);
                _transition.TrySetResult();
            }
            finally
            {
                _transition.TrySetCanceled();
                _transition = null;
                if (eventSystem)
                    eventSystem.enabled = true;
            }
        }

        private async UniTask TransitionAsync(Func<AsyncOperation> loadAction, CancellationToken cancellationToken)
        {
            await _loadingScreenService.ShowAsync(cancellationToken);
            await UniTask.NextFrame(cancellationToken);
            try
            {
                await LoadAndPrepareAsync(loadAction, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException &&
                                               SceneManager.GetActiveScene().name != _menuSceneName)
            {
                // Keep the failed level covered until the menu is ready.
                cancellationToken.ThrowIfCancellationRequested();
                await LoadAndPrepareAsync(() => SceneManager.LoadSceneAsync(_menuSceneName), cancellationToken);
                await _loadingScreenService.HideAsync(cancellationToken);
                throw;
            }

            await _loadingScreenService.HideAsync(cancellationToken);
        }

        private async UniTask LoadAndPrepareAsync(Func<AsyncOperation> loadAction, CancellationToken cancellationToken)
        {
            var operation = loadAction() ?? throw new InvalidOperationException("Unity could not load the scene.");
            await operation.ToUniTask(cancellationToken: cancellationToken);
            await UniTask.NextFrame(cancellationToken);

            var scene = SceneManager.GetActiveScene();
            foreach (var initializer in _getInitializers(scene))
            {
                cancellationToken.ThrowIfCancellationRequested();
                await initializer.InitializeSceneAsync(cancellationToken);
            }
        }
    }
}

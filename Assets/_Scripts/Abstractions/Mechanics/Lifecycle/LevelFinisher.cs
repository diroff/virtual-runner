using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace Abstractions.Mechanics.Lifecycle
{
    public abstract class LevelFinisher : MonoBehaviour
    {
        [Header("Base Events")]
        [SerializeField] private UnityEvent _onBeforeFinish;
        [SerializeField] private UnityEvent _onAfterFinish;

        private bool _isFinished;

        public UnityAction OnBeforeFinished;
        public UnityAction OnAfterFinished;

        public async UniTaskVoid ExecuteFinishAsync(CancellationToken cancellationToken = default)
        {
            var lifetimeToken = destroyCancellationToken;
            if (_isFinished || lifetimeToken.IsCancellationRequested || cancellationToken.IsCancellationRequested)
                return;

            _isFinished = true;
            var linkedSource = cancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(lifetimeToken, cancellationToken)
                : null;
            var token = linkedSource?.Token ?? lifetimeToken;

            try
            {
                _onBeforeFinish?.Invoke();
                OnBeforeFinished?.Invoke();
                OnBeforeFinish();

                if (await OnFinishProcessAsync(token).SuppressCancellationThrow() || token.IsCancellationRequested)
                    return;

                OnAfterFinish();
                _onAfterFinish?.Invoke();
                OnAfterFinished?.Invoke();
            }
            finally
            {
                linkedSource?.Dispose();
            }
        }

        protected virtual void OnBeforeFinish() { }
        protected abstract UniTask OnFinishProcessAsync(CancellationToken cancellationToken);
        protected virtual void OnAfterFinish() { }
    }
}

using System.Threading;
using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Mechanics.Lifecycle;
using UnityEngine;

namespace Gameplay.Mechanics.UI
{
    public sealed class UIResumeButton : UIButtonBase
    {
        [SerializeField] private PauseHandler _pauseHandler;

        protected override UniTask OnClickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return _pauseHandler.ResumeAsync();
        }
    }
}

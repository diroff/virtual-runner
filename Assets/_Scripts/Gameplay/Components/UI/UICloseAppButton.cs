using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Services;
using System.Threading;

namespace Gameplay.Mechanics.UI
{
    public class UICloseAppButton : UIButtonBase
    {
        [Inject] private SceneManagerService _sceneLoader;
        [Inject] private SaveLoadService _saveLoadService;

        protected override async UniTask OnClickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _saveLoadService.TrySaveAsync();
            cancellationToken.ThrowIfCancellationRequested();
            _sceneLoader.QuitGame();
        }
    }
}

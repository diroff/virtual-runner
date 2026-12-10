using System.Threading;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Reflex.Core;
using Services;
using UnityEngine;

namespace Installers
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private string _calibrationSceneName = "Calibration";

        [Inject]
        private void Initialize(Container container)
        {
            InitializeAsync(container, this.GetCancellationTokenOnDestroy()).Forget();
        }

        private async UniTask InitializeAsync(Container container, CancellationToken cancellationToken)
        {
            foreach (var service in container.All<IService>())
            {
                cancellationToken.ThrowIfCancellationRequested();
                await service.Initialize();
            }

            cancellationToken.ThrowIfCancellationRequested();
            var sceneManager = container.Resolve<SceneManagerService>();
            if (container.Resolve<IPlayerCalibrationService>().HasCalibration)
                await sceneManager.LoadMenuSceneAsync();
            else
                sceneManager.LoadScene(_calibrationSceneName);
        }
    }
}

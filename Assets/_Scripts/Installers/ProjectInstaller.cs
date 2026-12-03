using Abstractions.Interfaces;
using Reflex.Core;
using Reflex.Enums;
using Services;
using UnityEngine;
using UnityEngine.Audio;
using Resolution = Reflex.Enums.Resolution;

namespace Installers
{
    public class ProjectInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private string _menuSceneName;
        [SerializeField] private AudioMixerGroup _mixerGroup;

        public void InstallBindings(ContainerBuilder builder)
        {
            builder.RegisterType(typeof(WalletService),
                new[] { typeof(IService) }, 
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterType(typeof(LoadingScreenStubService), 
                new[] { typeof(ILoadingScreenService), typeof(IService) }, 
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new SceneManagerService(_menuSceneName,container.Resolve<ILoadingScreenService>()),
                new[] { typeof(SceneManagerService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new AudioMusicService(_mixerGroup),
                new[] { typeof(AudioMusicService), typeof(IService) }, 
                Lifetime.Singleton, Resolution.Lazy);
        }
    }
}

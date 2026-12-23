using Abstractions.Interfaces;
using Gameplay.Models;
using Data.Quests;
using Reflex.Core;
using Reflex.Enums;
using Reflex.Extensions;
using Services;
using Services.Haptics;
using UnityEngine;
using UnityEngine.Audio;
#if UNITY_EDITOR || VR_OPENXR_HAPTICS
using UnityEngine.InputSystem;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
#endif
using Resolution = Reflex.Enums.Resolution;

namespace Installers
{
    public class ProjectInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private string _menuSceneName;
        [SerializeField] private LoadingScreenService _loadingScreenPrefab;
        [SerializeField] private AudioMixerGroup _mixerGroup;
        [SerializeField] private AudioEffectsService _audioEffectsServicePrefab;
        [SerializeField] private QuestCatalog _questCatalog;

#if UNITY_EDITOR || VR_OPENXR_HAPTICS
        [Header("OpenXR Haptics")]
        [SerializeField] private InputActionReference _leftHapticAction;
        [SerializeField] private InputActionReference _rightHapticAction;
#endif

        public void InstallBindings(ContainerBuilder builder)
        {
            builder.RegisterType(typeof(JsonToFileStorageService),
                new[] { typeof(IStorageService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new SaveLoadService(container.Resolve<IStorageService>()),
                new[] { typeof(SaveLoadService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterType(typeof(GameplayEvents), new[] { typeof(IGameplayEvents) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new QuestService(container.Resolve<SaveLoadService>(),
                    container.Resolve<IGameplayEvents>(), _questCatalog),
                new[] { typeof(IQuestBoard), typeof(IQuestRewards), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new WalletService(container.Resolve<SaveLoadService>()),
                new[] { typeof(WalletService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new PowerUpUpgradeService(
                    container.Resolve<SaveLoadService>(), container.Resolve<WalletService>()),
                new[] { typeof(PowerUpUpgradeService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => container.Resolve<PowerUpUpgradeService>().Progression,
                new[] { typeof(PowerUpProgression) },
                Lifetime.Singleton, Resolution.Lazy);

            if (!_loadingScreenPrefab)
                throw new MissingReferenceException($"{name}: assign {nameof(_loadingScreenPrefab)}.");

            builder.RegisterValue(Instantiate(_loadingScreenPrefab), new[] { typeof(ILoadingScreenService) });

            builder.RegisterFactory(container => new AudioMusicService(_mixerGroup),
                new[] { typeof(AudioMusicService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new AudioSettingsService(_mixerGroup.audioMixer,
                    container.Resolve<SaveLoadService>()),
                new[] { typeof(AudioSettingsService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            var audioEffectsService = Instantiate(_audioEffectsServicePrefab);
            builder.RegisterValue(audioEffectsService, new[] {typeof(AudioEffectsService), typeof(IService) });

            builder.RegisterFactory(container => new SceneManagerService(_menuSceneName,
                    container.Resolve<ILoadingScreenService>(), scene => scene.GetSceneContainer().All<ISceneInitializer>()),
                new[] { typeof(SceneManagerService), typeof(IService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(_ => new XRHapticsService(CreateHapticOutput()),
                new[] { typeof(IHapticsService) }, Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterType(typeof(XRHeadTrackingService),
                new[] { typeof(IXRHeadTrackingService) },
                Lifetime.Singleton, Resolution.Lazy);

            builder.RegisterFactory(container => new PlayerCalibrationService(container.Resolve<IXRHeadTrackingService>()),
                new[] { typeof(IPlayerCalibrationService), typeof(PlayerCalibrationService) },
                Lifetime.Singleton, Resolution.Lazy);
        }

        private IHapticOutput CreateHapticOutput()
        {
#if UNITY_EDITOR || VR_OPENXR_HAPTICS
            if (XRGeneralSettings.Instance?.Manager?.activeLoader is OpenXRLoader &&
                _leftHapticAction != null && _rightHapticAction != null)
                return new OpenXRHapticOutput(_leftHapticAction, _rightHapticAction);
#endif
            return new XRHapticOutput();
        }
    }
}

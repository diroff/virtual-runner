using System;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace Services
{
    public class AudioSettingsService : IService
    {
        private const string MUSIC_PARAM = "Music";
        private const string SFX_PARAM = "SFX";
        private const float SAVE_DELAY = 0.25f;

        private readonly AudioMixer _audioMixer;
        private readonly SaveLoadService _saveLoadService;
        private bool _saveRequested;
        private bool _isSaving;

        public float MusicVolume => _saveLoadService.Data.Settings.MusicVolume;
        public float SfxVolume => _saveLoadService.Data.Settings.SfxVolume;

        public event Action<float> OnMusicVolumeChanged;
        public event Action<float> OnSfxVolumeChanged;

        public AudioSettingsService(AudioMixer audioMixer, SaveLoadService saveLoadService)
        {
            _audioMixer = audioMixer;
            _saveLoadService = saveLoadService;
        }

        public async UniTask Initialize()
        {
            await UniTask.WaitForEndOfFrame();
            var settings = _saveLoadService.Data.Settings;
            settings.MusicVolume = Mathf.Clamp01(settings.MusicVolume);
            settings.SfxVolume = Mathf.Clamp01(settings.SfxVolume);
            ApplyVolume(MUSIC_PARAM, MusicVolume);
            ApplyVolume(SFX_PARAM, SfxVolume);
        }

        public void SetMusicVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);
            if (Mathf.Approximately(MusicVolume, volume))
                return;

            _saveLoadService.Data.Settings.MusicVolume = volume;
            ApplyVolume(MUSIC_PARAM, volume);
            OnMusicVolumeChanged?.Invoke(volume);
            RequestSave();
        }

        public async UniTask SetSfxVolume(float volume)
        {
            if (ApplySfxVolume(volume))
                await _saveLoadService.SaveAsync();
        }

        public void SetSfxVolumeDeferred(float volume)
        {
            if (ApplySfxVolume(volume))
                RequestSave();
        }

        private bool ApplySfxVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);
            if (Mathf.Approximately(SfxVolume, volume))
                return false;

            _saveLoadService.Data.Settings.SfxVolume = volume;
            ApplyVolume(SFX_PARAM, volume);
            OnSfxVolumeChanged?.Invoke(volume);
            return true;
        }

        private void RequestSave()
        {
            _saveRequested = true;
            if (!_isSaving)
                SaveChangesAsync().Forget();
        }

        private async UniTask SaveChangesAsync()
        {
            _isSaving = true;
            try
            {
                while (_saveRequested)
                {
                    _saveRequested = false;
                    await UniTask.Delay(TimeSpan.FromSeconds(SAVE_DELAY), ignoreTimeScale: true);
                    if (!_saveRequested)
                        await _saveLoadService.TrySaveAsync();
                }
            }
            finally
            {
                _isSaving = false;
            }
        }

        private void ApplyVolume(string parameterName, float linearVolume)
        {
            float db = linearVolume > 0.0001f ? Mathf.Log10(linearVolume) * 20f : -80f;
            _audioMixer.SetFloat(parameterName, db);
        }
    }
}

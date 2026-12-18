using Abstractions.UI;
using Reflex.Attributes;
using Services;

namespace Common.Components.UI.Settings
{
    public sealed class UIMusicVolumeSetting : UIValueSettingBase
    {
        [Inject] private AudioSettingsService _audioSettings;

        protected override float Value => _audioSettings.MusicVolume;

        protected override void Subscribe() => _audioSettings.OnMusicVolumeChanged += Refresh;
        protected override void Unsubscribe() => _audioSettings.OnMusicVolumeChanged -= Refresh;
        protected override void SetValue(float value) => _audioSettings.SetMusicVolume(value);
    }
}

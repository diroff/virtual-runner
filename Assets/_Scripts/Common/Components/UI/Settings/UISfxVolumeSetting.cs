using Abstractions.UI;
using Reflex.Attributes;
using Services;

namespace Common.Components.UI.Settings
{
    public sealed class UISfxVolumeSetting : UIValueSettingBase
    {
        [Inject] private AudioSettingsService _audioSettings;

        protected override float Value => _audioSettings.SfxVolume;

        protected override void Subscribe() => _audioSettings.OnSfxVolumeChanged += Refresh;
        protected override void Unsubscribe() => _audioSettings.OnSfxVolumeChanged -= Refresh;
        protected override void SetValue(float value) => _audioSettings.SetSfxVolumeDeferred(value);
    }
}

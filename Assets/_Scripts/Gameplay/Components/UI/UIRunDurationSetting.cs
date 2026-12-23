using Abstractions.UI;
using Gameplay.Mechanics.Lifecycle;
using UnityEngine;

namespace Gameplay.Mechanics.UI
{
    public sealed class UIRunDurationSetting : UIValueSettingBase
    {
        [SerializeField] private RunDuration _duration;

        protected override float Value => _duration.Minutes;

        protected override void Subscribe() => _duration.OnMinutesChanged += Refresh;
        protected override void Unsubscribe() => _duration.OnMinutesChanged -= Refresh;
        protected override void SetValue(float value) => _duration.SetMinutes(Mathf.RoundToInt(value));
    }
}

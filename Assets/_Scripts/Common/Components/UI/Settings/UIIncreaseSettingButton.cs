using System.Threading;
using Abstractions.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Common.Components.UI.Settings
{
    public sealed class UIIncreaseSettingButton : UIButtonBase
    {
        [SerializeField] private UIValueSettingBase _setting;

        protected override void Reset()
        {
            base.Reset();
            if (_setting == null)
                _setting = GetComponentInParent<UIValueSettingBase>(true);
        }

        protected override UniTask OnClickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _setting.Increase();
            return UniTask.CompletedTask;
        }
    }
}

using System.Threading;
using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Mechanics.Calibration;
using UnityEngine;

namespace Gameplay.Mechanics.UI
{
    public abstract class UICalibrationButton : UIButtonBase
    {
        [SerializeField] private PlayerCalibrationSession _session;

        protected PlayerCalibrationSession Session => _session;
        protected virtual bool CanExecute => Session.HasDraft;

        protected override void Awake()
        {
            base.Awake();
            if (_session == null)
                _session = GetComponentInParent<PlayerCalibrationSession>(true);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Session.OnChanged += Refresh;
            Refresh();
        }

        protected override void OnDisable()
        {
            Session.OnChanged -= Refresh;
            base.OnDisable();
        }

        protected sealed override UniTask OnClickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (CanExecute)
                Execute();

            return UniTask.CompletedTask;
        }

        protected abstract void Execute();

        private void Refresh()
        {
            SetInteractable(CanExecute);
        }
    }
}

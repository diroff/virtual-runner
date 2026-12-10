namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationCancelButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanCancel;

        protected override void Execute()
        {
            Session.Cancel();
        }
    }
}

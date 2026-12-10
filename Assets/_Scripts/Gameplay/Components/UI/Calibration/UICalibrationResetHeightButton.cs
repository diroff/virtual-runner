namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationResetHeightButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanResetHeight;

        protected override void Execute()
        {
            Session.ResetHeight();
        }
    }
}

namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationDecreaseHeightButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanDecreaseHeight;

        protected override void Execute()
        {
            Session.DecreaseHeight();
        }
    }
}

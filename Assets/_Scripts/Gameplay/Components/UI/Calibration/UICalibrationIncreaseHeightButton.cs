namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationIncreaseHeightButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanIncreaseHeight;

        protected override void Execute()
        {
            Session.IncreaseHeight();
        }
    }
}

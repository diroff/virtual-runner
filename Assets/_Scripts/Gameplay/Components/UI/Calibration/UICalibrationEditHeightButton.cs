namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationEditHeightButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanEditHeight;

        protected override void Execute()
        {
            Session.EditHeight();
        }
    }
}

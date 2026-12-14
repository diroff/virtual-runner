namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationRecaptureButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanRecapture;

        protected override void Execute()
        {
            Session.Recapture();
        }
    }
}

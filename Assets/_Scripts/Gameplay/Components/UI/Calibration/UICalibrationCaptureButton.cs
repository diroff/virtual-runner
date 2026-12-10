namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationCaptureButton : UICalibrationButton
    {
        protected override bool CanExecute => Session.CanCapture;

        protected override void Execute()
        {
            Session.Capture();
        }
    }
}

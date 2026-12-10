namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationRecaptureButton : UICalibrationButton
    {
        protected override void Execute()
        {
            Session.Recapture();
        }
    }
}

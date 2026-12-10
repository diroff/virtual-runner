namespace Gameplay.Mechanics.UI
{
    public sealed class UICalibrationConfirmButton : UICalibrationButton
    {
        protected override void Execute()
        {
            Session.Confirm();
        }
    }
}

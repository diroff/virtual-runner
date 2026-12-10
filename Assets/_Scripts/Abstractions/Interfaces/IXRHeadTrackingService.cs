using Data.Calibration;

namespace Abstractions.Interfaces
{
    public interface IXRHeadTrackingService
    {
        bool TryGetPose(out XRHeadPose pose);
    }
}

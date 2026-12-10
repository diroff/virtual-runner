using Abstractions.Interfaces;
using Data.Calibration;
using UnityEngine;
using UnityEngine.XR;

namespace Services
{
    public sealed class XRHeadTrackingService : IXRHeadTrackingService
    {
        public bool TryGetPose(out XRHeadPose pose)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
            if (TryReadPose(device, out pose))
                return true;

            return TryReadPose(InputDevices.GetDeviceAtXRNode(XRNode.Head), out pose);
        }

        private static bool TryReadPose(InputDevice device, out XRHeadPose pose)
        {
            pose = default;
            if (!device.isValid)
                return false;

            var subsystem = device.subsystem;
            if (subsystem == null || !subsystem.running)
                return false;

            if (device.TryGetFeatureValue(CommonUsages.isTracked, out bool isTracked) && !isTracked)
                return false;

            if (device.TryGetFeatureValue(CommonUsages.trackingState, out InputTrackingState state) &&
                (state & InputTrackingState.Position) == 0)
                return false;

            if (!TryReadPosition(device, out var position))
                return false;

            pose = new XRHeadPose(position, subsystem.GetTrackingOriginMode(), subsystem);
            return true;
        }

        private static bool TryReadPosition(InputDevice device, out Vector3 position)
        {
            if (!device.TryGetFeatureValue(CommonUsages.centerEyePosition, out position) &&
                !device.TryGetFeatureValue(CommonUsages.devicePosition, out position))
                return false;

            return IsFinite(position.x) && IsFinite(position.y) && IsFinite(position.z);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}

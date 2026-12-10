using UnityEngine;
using UnityEngine.XR;

namespace Data.Calibration
{
    public readonly struct XRHeadPose
    {
        public Vector3 Position { get; }
        public TrackingOriginModeFlags OriginMode { get; }
        public XRInputSubsystem Subsystem { get; }
        public bool IsFloorRelative => OriginMode == TrackingOriginModeFlags.Floor;

        public XRHeadPose(Vector3 position, TrackingOriginModeFlags originMode, XRInputSubsystem subsystem)
        {
            Position = position;
            OriginMode = originMode;
            Subsystem = subsystem;
        }

        public bool HasSameTrackingSpace(XRHeadPose other)
        {
            return Subsystem != null && ReferenceEquals(Subsystem, other.Subsystem) && OriginMode == other.OriginMode;
        }
    }
}

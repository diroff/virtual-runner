using UnityEngine;

namespace Data.Calibration
{
    public readonly struct PlayerCalibrationData
    {
        public const float MINIMUM_HEIGHT = 0.5f;
        public const float MAXIMUM_HEIGHT = 2.5f;

        public float MeasuredHeight { get; }
        public float StandingHeight { get; }
        public float HeightOffset => StandingHeight - MeasuredHeight;
        public Vector2 TrackingCenter { get; }
        public int CenterRevision { get; }

        public PlayerCalibrationData(float measuredHeight, float standingHeight, Vector2 trackingCenter)
            : this(measuredHeight, standingHeight, trackingCenter, 0)
        {
        }

        public PlayerCalibrationData(float measuredHeight, float standingHeight, Vector2 trackingCenter, int centerRevision)
        {
            MeasuredHeight = measuredHeight;
            StandingHeight = standingHeight;
            TrackingCenter = trackingCenter;
            CenterRevision = centerRevision;
        }

        public static bool IsValidHeight(float height)
        {
            return height >= MINIMUM_HEIGHT && height <= MAXIMUM_HEIGHT;
        }
    }
}

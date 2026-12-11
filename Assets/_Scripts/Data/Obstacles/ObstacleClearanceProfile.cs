using Data.Calibration;
using UnityEngine;

namespace Data.Obstacles
{
    [CreateAssetMenu(menuName = "Data/Obstacles/Obstacle Clearance Profile")]
    public sealed class ObstacleClearanceProfile : ScriptableObject
    {
        [SerializeField, Range(0.1f, 0.95f)] private float _clearanceRatio = 0.75f;
        [SerializeField, Range(PlayerCalibrationData.MINIMUM_HEIGHT, PlayerCalibrationData.MAXIMUM_HEIGHT)] private float _fallbackStandingHeight = 1.7f;

        public float FallbackStandingHeight => _fallbackStandingHeight;

        public float GetClearance(float standingHeight)
        {
            return standingHeight * _clearanceRatio;
        }
    }
}

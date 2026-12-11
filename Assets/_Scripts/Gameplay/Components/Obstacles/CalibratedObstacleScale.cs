using UnityEngine;

namespace Gameplay.Components.Obstacles
{
    public sealed class CalibratedObstacleScale : CalibratedObstacleHeightBase
    {
        [Header("Settings")]
        [SerializeField, Min(0f)] private float _baseScaleY;

        protected override void ApplyClearance(float clearance)
        {
            var scale = HeightRoot.localScale;
            float currentHeight = ClearancePoint.position.y - HeightRoot.position.y;

            if (scale.y <= 0f || currentHeight <= 0f)
                return;

            float heightPerScale = currentHeight / scale.y;
            float targetHeight = _baseScaleY > 0f
                ? heightPerScale * _baseScaleY + clearance - ReferenceClearance
                : FloorPoint.position.y + clearance - HeightRoot.position.y;

            if (targetHeight <= 0f || Mathf.Approximately(currentHeight, targetHeight))
                return;

            scale.y = targetHeight / heightPerScale;
            HeightRoot.localScale = scale;
        }
    }
}

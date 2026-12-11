using UnityEngine;

namespace Gameplay.Components.Obstacles
{
    public sealed class CalibratedObstaclePosition : CalibratedObstacleHeightBase
    {
        protected override void ApplyClearance(float clearance)
        {
            float targetHeight = FloorPoint.position.y + clearance;
            float currentHeight = ClearancePoint.position.y;

            if (Mathf.Approximately(currentHeight, targetHeight))
                return;

            HeightRoot.position += Vector3.up * (targetHeight - currentHeight);
        }
    }
}

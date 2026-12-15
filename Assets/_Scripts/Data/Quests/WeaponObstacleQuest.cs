using Gameplay.Models.Events;
using Gameplay.Mechanics.Obstacles;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Weapon Obstacles")]
    public sealed class WeaponObstacleQuest : EventQuestBase<PlayerProjectileTargetDestroyed>
    {
        protected override double GetAmount(PlayerProjectileTargetDestroyed value) => value.Target.GetComponentInParent<ObstacleBase>(true) != null ? 1 : 0;
    }
}

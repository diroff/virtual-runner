using Abstractions.Mechanics.Lifecycle;
using Gameplay.Mechanics.Lifecycle;
using Reflex.Core;
using UnityEngine;

namespace Installers
{
    public sealed class GameplayTimeAttackInstaller : BaseGameplayInstaller
    {
        [SerializeField] private GameplayTimeAttackLevelStarter _levelStarter;
        [SerializeField] private GameplayTimeAttackLevelFinisher _levelFinisher;
        [SerializeField] private RunDuration _duration;
        [SerializeField] private RunTimer _timer;

        protected override void RegisterLevelFlow(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(_levelStarter, new[] { typeof(LevelStarter), typeof(GameplayTimeAttackLevelStarter) });
            containerBuilder.RegisterValue(_levelFinisher, new[] { typeof(LevelFinisher), typeof(GameplayTimeAttackLevelFinisher) });
            containerBuilder.RegisterValue(_duration);
            containerBuilder.RegisterValue(_timer);
        }
    }
}

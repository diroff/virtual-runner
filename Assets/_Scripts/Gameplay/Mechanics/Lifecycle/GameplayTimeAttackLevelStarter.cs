using Reflex.Attributes;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class GameplayTimeAttackLevelStarter : GameplayLevelStarter
    {
        [Inject] private RunDuration _duration;
        [Inject] private RunTimer _timer;

        protected override void OnAfterStart()
        {
            base.OnAfterStart();

            if (IsRunStarted)
                _timer.Begin(_duration.Minutes * 60);
        }
    }
}

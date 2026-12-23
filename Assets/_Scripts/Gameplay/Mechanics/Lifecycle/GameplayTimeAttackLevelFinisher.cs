using Reflex.Attributes;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class GameplayTimeAttackLevelFinisher : GameplayLevelFinisher
    {
        [Inject] private RunTimer _timer;

        private void Awake()
        {
            _timer.OnExpired += Finish;
        }

        private void OnDestroy()
        {
            _timer.OnExpired -= Finish;
        }

        protected override void OnBeforeFinish()
        {
            _timer.Stop();
            base.OnBeforeFinish();
        }

        private void Finish()
        {
            ExecuteFinishAsync().Forget();
        }
    }
}

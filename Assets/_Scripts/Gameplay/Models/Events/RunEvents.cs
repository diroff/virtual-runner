namespace Gameplay.Models.Events
{
    public readonly struct RunStarted
    {
        public bool IsNewRun { get; }

        public RunStarted(bool isNewRun)
        {
            IsNewRun = isNewRun;
        }
    }

    public readonly struct RunStopped { }

    public readonly struct RunCheckpointRequested { }
}

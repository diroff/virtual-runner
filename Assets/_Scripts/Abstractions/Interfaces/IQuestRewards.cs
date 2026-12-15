using System;

namespace Abstractions.Interfaces
{
    public interface IQuestRewards
    {
        long RewardPoints { get; }
        event Action<long> OnRewardPointsChanged;
    }
}

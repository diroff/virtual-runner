using Data.Haptics;

namespace Abstractions.Interfaces
{
    public interface IHapticsService
    {
        void Play(HapticHand hand, HapticPulse pulse);
        void StartLoop(object owner, HapticHand hand, float amplitude);
        void StopLoop(object owner);
    }
}

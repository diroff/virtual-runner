using UnityEngine.XR;

namespace Abstractions.Interfaces
{
    public interface IHapticOutput
    {
        bool TryPlay(XRNode hand, float amplitude, float duration);
        void Stop(XRNode hand);
    }
}

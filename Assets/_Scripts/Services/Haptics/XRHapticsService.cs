using Abstractions.Interfaces;
using Data.Haptics;
using UnityEngine.XR;

namespace Services.Haptics
{
    public sealed class XRHapticsService : IHapticsService
    {
        private readonly HapticChannel _left;
        private readonly HapticChannel _right;

        public XRHapticsService(IHapticOutput output)
        {
            _left = new HapticChannel(output, XRNode.LeftHand);
            _right = new HapticChannel(output, XRNode.RightHand);
        }

        public void Play(HapticHand hand, HapticPulse pulse)
        {
            if (hand == HapticHand.Left || hand == HapticHand.Both)
                _left.Play(pulse);

            if (hand == HapticHand.Right || hand == HapticHand.Both)
                _right.Play(pulse);
        }

        public void StartLoop(object owner, HapticHand hand, float amplitude)
        {
            if (hand == HapticHand.Left || hand == HapticHand.Both)
                _left.StartLoop(owner, amplitude);
            else
                _left.StopLoop(owner);

            if (hand == HapticHand.Right || hand == HapticHand.Both)
                _right.StartLoop(owner, amplitude);
            else
                _right.StopLoop(owner);
        }

        public void StopLoop(object owner)
        {
            _left.StopLoop(owner);
            _right.StopLoop(owner);
        }
    }
}

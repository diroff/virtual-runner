#if UNITY_EDITOR || VR_OPENXR_HAPTICS
using Abstractions.Interfaces;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using UnityEngine.XR.OpenXR.Input;

namespace Services.Haptics
{
    public sealed class OpenXRHapticOutput : IHapticOutput
    {
        private readonly InputAction _leftAction;
        private readonly InputAction _rightAction;

        public OpenXRHapticOutput(InputActionReference leftAction, InputActionReference rightAction)
        {
            _leftAction = leftAction.action;
            _rightAction = rightAction.action;
            _leftAction.Enable();
            _rightAction.Enable();
        }

        public bool TryPlay(XRNode hand, float amplitude, float duration)
        {
            var action = GetAction(hand);
            if (!action.enabled || action.controls.Count == 0)
                return false;

            OpenXRInput.SendHapticImpulse(action, amplitude, 0f, duration);
            return true;
        }

        public void Stop(XRNode hand)
        {
            OpenXRInput.StopHaptics(GetAction(hand));
        }

        private InputAction GetAction(XRNode hand)
        {
            return hand == XRNode.LeftHand ? _leftAction : _rightAction;
        }
    }
}
#endif

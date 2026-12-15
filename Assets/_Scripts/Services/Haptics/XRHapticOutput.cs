using System.Collections.Generic;
using Abstractions.Interfaces;
using UnityEngine.XR;

namespace Services.Haptics
{
    public sealed class XRHapticOutput : IHapticOutput
    {
        private readonly Dictionary<XRNode, InputDevice> _playingDevices = new();
        private readonly List<InputDevice> _devices = new();

        public bool TryPlay(XRNode hand, float amplitude, float duration)
        {
            _devices.Clear();
            InputDevices.GetDevicesAtXRNode(hand, _devices);

            foreach (var device in _devices)
            {
                if (!device.isValid || !device.TryGetHapticCapabilities(out var capabilities) ||
                    !capabilities.supportsImpulse || capabilities.numChannels == 0)
                    continue;

                if (_playingDevices.TryGetValue(hand, out var previousDevice) && !previousDevice.Equals(device))
                    Stop(hand);

                if (!device.SendHapticImpulse(0, amplitude, duration))
                    continue;

                _playingDevices[hand] = device;
                return true;
            }

            Stop(hand);
            return false;
        }

        public void Stop(XRNode hand)
        {
            if (!_playingDevices.TryGetValue(hand, out var device))
                return;

            _playingDevices.Remove(hand);
            if (device.isValid)
                device.StopHaptics();
        }
    }
}

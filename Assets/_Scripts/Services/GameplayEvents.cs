using System;
using System.Collections.Generic;
using Abstractions.Interfaces;

namespace Services
{
    public sealed class GameplayEvents : IGameplayEvents
    {
        private readonly Dictionary<Type, Delegate> _listeners = new();

        public void Subscribe<T>(Action<T> listener)
        {
            _listeners.TryGetValue(typeof(T), out var current);
            _listeners[typeof(T)] = Delegate.Combine(current, listener);
        }

        public void Unsubscribe<T>(Action<T> listener)
        {
            if (!_listeners.TryGetValue(typeof(T), out var current))
                return;

            var remaining = Delegate.Remove(current, listener);
            if (remaining == null)
                _listeners.Remove(typeof(T));
            else
                _listeners[typeof(T)] = remaining;
        }

        public void Publish<T>(T value)
        {
            if (_listeners.TryGetValue(typeof(T), out var listeners))
                ((Action<T>)listeners).Invoke(value);
        }
    }
}

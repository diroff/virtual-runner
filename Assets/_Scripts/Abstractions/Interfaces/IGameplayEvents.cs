using System;

namespace Abstractions.Interfaces
{
    public interface IGameplayEvents
    {
        void Subscribe<T>(Action<T> listener);
        void Unsubscribe<T>(Action<T> listener);
        void Publish<T>(T value);
    }
}

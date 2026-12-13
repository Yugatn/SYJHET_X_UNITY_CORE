using System;

namespace AmbivalentSolipsism.Core.Services
{
    public interface IEventBus
    {
        void Subscribe<T>(Action<T> handler);
        void Unsubscribe<T>(Action<T> handler);
        void Publish<T>(T gameEvent);
        void Clear();
    }
}

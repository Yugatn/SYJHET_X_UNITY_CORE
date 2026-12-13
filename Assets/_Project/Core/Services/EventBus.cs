using System;
using System.Collections.Generic;

namespace AmbivalentSolipsism.Core.Services
{
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<T>(Action<T> handler)
        {
            if (handler == null) return;
            Type type = typeof(T);
            if (!_handlers.TryGetValue(type, out List<Delegate> list))
            {
                list = new List<Delegate>();
                _handlers[type] = list;
            }
            if (!list.Contains(handler)) list.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null) return;
            if (_handlers.TryGetValue(typeof(T), out List<Delegate> list)) list.Remove(handler);
        }

        public void Publish<T>(T gameEvent)
        {
            if (!_handlers.TryGetValue(typeof(T), out List<Delegate> list) || list.Count == 0) return;
            Delegate[] snapshot = list.ToArray();
            for (int i = 0; i < snapshot.Length; i++) ((Action<T>)snapshot[i])?.Invoke(gameEvent);
        }

        public void Clear() { _handlers.Clear(); }
    }
}

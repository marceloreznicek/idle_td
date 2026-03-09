using System;
using System.Collections.Generic;

namespace IdleTD.Core
{
    /// <summary>
    /// Static typed event bus for decoupled system communication.
    /// Subscribe with EventBus.Subscribe, publish with EventBus.Publish.
    /// Always unsubscribe when the listener is destroyed to prevent leaks.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new();

        public static void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            var type = typeof(T);
            if (!_subscribers.TryGetValue(type, out var handlers))
            {
                handlers = new List<Delegate>();
                _subscribers[type] = handlers;
            }
            handlers.Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            var type = typeof(T);
            if (_subscribers.TryGetValue(type, out var handlers))
            {
                handlers.Remove(handler);
                if (handlers.Count == 0)
                    _subscribers.Remove(type);
            }
        }

        public static void Publish<T>(T gameEvent) where T : struct, IGameEvent
        {
            var type = typeof(T);
            if (!_subscribers.TryGetValue(type, out var handlers))
                return;

            // Iterate over a copy to allow subscribe/unsubscribe during publish
            var snapshot = handlers.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                ((Action<T>)snapshot[i])?.Invoke(gameEvent);
            }
        }

        /// <summary>
        /// Removes all subscribers. Use in tests or on application quit.
        /// </summary>
        public static void Clear()
        {
            _subscribers.Clear();
        }
    }
}

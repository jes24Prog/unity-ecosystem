using System;
using System.Collections.Generic;

namespace UnityEcosystem.Core.Events
{
    /// <summary>
    /// Decoupled, strongly-typed event communication system (Event Bus).
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new();

        /// <summary>
        /// Subscribe an action to a specific event type.
        /// </summary>
        public static void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            Type eventType = typeof(T);
            if (!_subscribers.TryGetValue(eventType, out var handlers))
            {
                handlers = new List<Delegate>();
                _subscribers[eventType] = handlers;
            }
            handlers.Add(handler);
        }

        /// <summary>
        /// Unsubscribe an action from a specific event type.
        /// </summary>
        public static void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            Type eventType = typeof(T);
            if (_subscribers.TryGetValue(eventType, out var handlers))
            {
                handlers.Remove(handler);
                if (handlers.Count == 0)
                {
                    _subscribers.Remove(eventType);
                }
            }
        }

        /// <summary>
        /// Publish an event, notifying all subscribers immediately.
        /// </summary>
        public static void Publish<T>(T @event) where T : IEvent
        {
            Type eventType = typeof(T);
            if (_subscribers.TryGetValue(eventType, out var handlers))
            {
                // Create a copy to prevent issues if a subscriber modifies the list during invocation
                var handlersCopy = new List<Delegate>(handlers);
                foreach (var handler in handlersCopy)
                {
                    try
                    {
                        ((Action<T>)handler).Invoke(@event);
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogError($"[EventBus] Error executing handler for event {eventType.Name}: {ex}");
                    }
                }
            }
        }

        /// <summary>
        /// Clear all subscribers. Useful during scene transitions or teardowns.
        /// </summary>
        public static void Clear()
        {
            _subscribers.Clear();
        }
    }
}

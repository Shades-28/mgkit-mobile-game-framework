using System;
using System.Collections.Generic;

namespace Rinval.MSKit
{
    /// <summary>Typed pub/sub. Define an event as a struct (e.g. struct CoinsChangedEvent : IEvent { public int newTotal; }) and Publish allocates nothing. Subscribers are stored per-type so Publish only iterates the relevant list. Subscriber exceptions are caught and logged so one bad listener can't break the publish loop.</summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _subs = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler) where T : struct, IEvent
        {
            if (handler == null) return;
            if (_subs.TryGetValue(typeof(T), out var existing))
                _subs[typeof(T)] = Delegate.Combine(existing, handler);
            else
                _subs[typeof(T)] = handler;
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct, IEvent
        {
            if (handler == null) return;
            if (!_subs.TryGetValue(typeof(T), out var existing)) return;
            var removed = Delegate.Remove(existing, handler);
            if (removed == null) _subs.Remove(typeof(T));
            else _subs[typeof(T)] = removed;
        }

        public static void Publish<T>(in T evt) where T : struct, IEvent
        {
            if (!_subs.TryGetValue(typeof(T), out var d)) return;
            // Snapshot the invocation list so handlers that subscribe/unsubscribe during dispatch don't break iteration.
            var list = d.GetInvocationList();
            for (int i = 0; i < list.Length; i++)
            {
                try { ((Action<T>)list[i]).Invoke(evt); }
                catch (Exception e) { MSLogger.Error($"EventBus: subscriber for {typeof(T).Name} threw: {e}"); }
            }
        }

        public static int SubscriberCount<T>() where T : struct, IEvent
        {
            return _subs.TryGetValue(typeof(T), out var d) ? d.GetInvocationList().Length : 0;
        }

        public static void Clear()
        {
            _subs.Clear();
        }
    }
}

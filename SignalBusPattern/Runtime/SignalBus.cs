using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SignalBusPattern
{
    public interface ISignal { }

    public static class SignalBus
    {
        private static readonly Dictionary<Type, object> _listeners = new();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Subscribe<T>(Action<T> handler) where T : struct, ISignal
        {
            var type = typeof(T);
            if (!_listeners.TryGetValue(type, out var list))
            {
                list = new SignalListeners<T>();
                _listeners[type] = list;
            }

            ((SignalListeners<T>)list).Add(handler);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Unsubscribe<T>(Action<T> handler) where T : struct, ISignal
        {
            var type = typeof(T);
            if (_listeners.TryGetValue(type, out var list))
            {
                ((SignalListeners<T>)list).Remove(handler);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Emit<T>(T signal) where T : struct, ISignal
        {
            var type = typeof(T);
            if (_listeners.TryGetValue(type, out var list))
            {
                ((SignalListeners<T>)list).Dispatch(signal);
            }
        }

        public static void Clear()
        {
            foreach (var list in _listeners.Values)
            {
                if (list is ISignalListeners clearable)
                {
                    clearable.Clear();
                }
            }
            _listeners.Clear();
        }

        public static void Clear<T>() where T : struct, ISignal
        {
            var type = typeof(T);
            if (_listeners.TryGetValue(type, out var list))
            {
                ((SignalListeners<T>)list).Clear();
                _listeners.Remove(type);
            }
        }

        public static int GetListenerCount<T>() where T : struct, ISignal
        {
            var type = typeof(T);
            return _listeners.TryGetValue(type, out var list) ? ((SignalListeners<T>)list).Count : 0;
        }
    }
}

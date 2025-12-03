using System;
using System.Runtime.CompilerServices;

namespace SignalBusPattern
{
    internal interface ISignalListeners
    {
        void Clear();
    }

    internal sealed class SignalListeners<T> : ISignalListeners where T : struct, ISignal
    {
        private Action<T>[] _listeners = new Action<T>[4];
        private int _count = 0;

        public int Count => _count;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(Action<T> listener)
        {
            if (_count == _listeners.Length)
            {
                Array.Resize(ref _listeners, _listeners.Length * 2);
            }
            _listeners[_count++] = listener;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Remove(Action<T> listener)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_listeners[i] == listener)
                {
                    _count--;

                    if (i < _count)
                    {
                        _listeners[i] = _listeners[_count];
                    }

                    _listeners[_count] = null;
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispatch(T signal)
        {
            int count = _count;
            for (int i = 0; i < count; i++)
            {
                _listeners[i]?.Invoke(signal);
            }
        }

        public void Clear()
        {
            Array.Clear(_listeners, 0, _count);
            _count = 0;
        }
    }

}

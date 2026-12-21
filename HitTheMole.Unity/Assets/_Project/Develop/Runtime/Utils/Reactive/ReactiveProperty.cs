using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public sealed class ReactiveProperty<T> : IReadOnlyReactiveProperty<T>
    {
        private readonly IEqualityComparer<T> _comparer;

        private Action<T> _observers;
        private T _value;

        public ReactiveProperty(T initialValue = default, IEqualityComparer<T> comparer = null)
        {
            _value = initialValue;
            _comparer = comparer ?? EqualityComparer<T>.Default;
        }

        public T Value
        {
            get => _value;
            set
            {
                if (_comparer.Equals(_value, value))
                    return;

                _value = value;
                _observers?.Invoke(_value);
            }
        }

        public IDisposable Subscribe(Action<T> observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            _observers += observer;
            observer(_value);

            return new Subscription(this, observer);
        }

        private void Unsubscribe(Action<T> observer)
            => _observers -= observer;

        private sealed class Subscription : IDisposable
        {
            private ReactiveProperty<T> _owner;
            private Action<T> _observer;

            public Subscription(ReactiveProperty<T> owner, Action<T> observer)
            {
                _owner = owner;
                _observer = observer;
            }

            public void Dispose()
            {
                if (_owner == null)
                    return;

                _owner.Unsubscribe(_observer);
                _owner = null;
                _observer = null;
            }
        }
    }
}

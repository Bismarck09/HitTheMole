using System;
using System.Collections;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public sealed class ObservableList<T> : IReadOnlyObservableList<T>
    {
        private readonly List<T> _items;

        public ObservableList(int capacity = 0)
        {
            _items = new List<T>(capacity);
        }

        public event Action<T> Added;
        public event Action<T> Removed;
        public event Action Cleared;

        public int Count => _items.Count;

        public T this[int index] => _items[index];

        public void Add(T item)
        {
            _items.Add(item);
            Added?.Invoke(item);
        }

        public bool Remove(T item)
        {
            if (_items.Remove(item) == false)
                return false;

            Removed?.Invoke(item);
            return true;
        }

        public void Clear()
        {
            if (_items.Count == 0)
                return;

            _items.Clear();
            Cleared?.Invoke();
        }

        public List<T>.Enumerator GetEnumerator()
            => _items.GetEnumerator();

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
            => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator()
            => _items.GetEnumerator();
    }
}

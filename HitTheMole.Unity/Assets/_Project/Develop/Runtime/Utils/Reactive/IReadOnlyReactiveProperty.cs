using System;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public interface IReadOnlyReactiveProperty<T>
    {
        T Value { get; }
        IDisposable Subscribe(Action<T> observer);
    }
}
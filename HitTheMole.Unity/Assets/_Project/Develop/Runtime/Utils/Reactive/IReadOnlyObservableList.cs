using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Utils.Reactive
{
    public interface IReadOnlyObservableList<T> : IReadOnlyList<T>
    {
        event Action<T> Added;
        event Action<T> Removed;
        event Action Cleared;
    }
}
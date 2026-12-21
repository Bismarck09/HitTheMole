using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.Presentation
{
    public interface IViewFactory
    {
        UniTask<TView> CreateAsync<TView>(string address, Transform parent, bool pool = false,
            CancellationToken cancellationToken = default)
            where TView : class, IView;

        void Release(IView view);
    }
}
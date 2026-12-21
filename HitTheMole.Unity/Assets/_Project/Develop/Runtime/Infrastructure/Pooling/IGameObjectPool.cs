using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.Pooling
{
    public interface IGameObjectPool : IDisposable
    {
        bool IsDisposed { get; }

        // Инстанс выдаётся неактивным: позицию и SetActive(true) выставляет вызывающий
        UniTask<GameObject> RentAsync(string key, Transform parent = null,
            CancellationToken cancellationToken = default);

        UniTask<T> RentAsync<T>(string key, Transform parent = null,
            CancellationToken cancellationToken = default) where T : Component;

        void Return(GameObject instance);

        UniTask PrewarmAsync(string key, int count, CancellationToken cancellationToken = default);

        // Звать, когда выданные инстансы ключа уже возвращены: иначе префаб выгрузится из-под них
        void ReleasePool(string key);

        void ReleaseAll();
    }
}

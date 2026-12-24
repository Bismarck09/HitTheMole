using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using _Project.Develop.Runtime.Infrastructure.Pooling;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.Infrastructure.Presentation
{
    public sealed class ViewFactory : IViewFactory, IInitializable, IDisposable
    {
        private readonly IAssetsLoader _assetsLoader;
        private readonly IObjectResolver _resolver;
        private readonly string _scopeName;

        private readonly Dictionary<IView, ActiveView> _activeViews = new Dictionary<IView, ActiveView>();

        private IGameObjectPool _pool;

        public ViewFactory(IAssetsLoader assetsLoader, IObjectResolver resolver, string scopeName)
        {
            _assetsLoader = assetsLoader;
            _resolver = resolver;
            _scopeName = scopeName;
        }

        public void Initialize() =>
            _pool = new GameObjectPool(
                _assetsLoader, _resolver, $"VIEW POOL ({_scopeName})", dontDestroyOnLoad: true);

        public void Dispose()
        {
            if (_activeViews.Count > 0 && Application.exitCancellationToken.IsCancellationRequested == false)
                Debug.LogWarning(
                    $"ViewFactory ({_scopeName}) disposed with {_activeViews.Count} active views: " +
                    "presenters should be disposed first");

            foreach (KeyValuePair<IView, ActiveView> pair in _activeViews)
                if (pair.Value.Pooled == false)
                    DestroyStandalone(pair.Value);

            _activeViews.Clear();
            _pool?.Dispose();
        }

        public UniTask<TView> CreateAsync<TView>(AssetReference reference, Transform parent, bool pool = false,
            CancellationToken cancellationToken = default)
            where TView : class, IView
            => CreateAsync<TView>(AssetReferenceKey.Get(reference), parent, pool, cancellationToken);

        public async UniTask<TView> CreateAsync<TView>(string address, Transform parent, bool pool = false,
            CancellationToken cancellationToken = default)
            where TView : class, IView
        {
            if (pool)
                return await CreatePooledAsync<TView>(address, parent, cancellationToken);

            return await CreateStandaloneAsync<TView>(address, parent, cancellationToken);
        }

        public void Release(IView view)
        {
            if (_activeViews.Remove(view, out ActiveView active) == false)
                return;

            if (active.Pooled && _pool.IsDisposed == false)
            {
                _pool.Return(active.GameObject);
                return;
            }

            DestroyStandalone(active);
        }

        private async UniTask<TView> CreatePooledAsync<TView>(
            string address, Transform parent, CancellationToken cancellationToken)
            where TView : class, IView
        {
            GameObject instance = await _pool.RentAsync(address, parent, cancellationToken);
            TView view = instance.GetComponent<TView>();

            if (view == null)
            {
                _pool.Return(instance);
                throw new InvalidOperationException(
                    $"Prefab at '{address}' has no {typeof(TView).Name} component on root");
            }

            // Пул отдаёт инстанс неактивным, а фабрика обещает активную вью: видимостью дальше рулит презентер
            instance.SetActive(true);

            _activeViews[view] = new ActiveView(instance, pooled: true, address);

            return view;
        }

        private async UniTask<TView> CreateStandaloneAsync<TView>(
            string address, Transform parent, CancellationToken cancellationToken)
            where TView : class, IView
        {
            GameObject prefab = await _assetsLoader.LoadAsync<GameObject>(address, cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                _assetsLoader.Release<GameObject>(address);
                throw new OperationCanceledException(cancellationToken);
            }

            GameObject instance = _resolver.Instantiate(prefab, parent);
            TView view = instance.GetComponent<TView>();

            if (view == null)
            {
                Object.Destroy(instance);
                _assetsLoader.Release<GameObject>(address);

                throw new InvalidOperationException(
                    $"Prefab at '{address}' has no {typeof(TView).Name} component on root");
            }

            _activeViews[view] = new ActiveView(instance, pooled: false, address);

            return view;
        }

        private void DestroyStandalone(ActiveView active)
        {
            if (active.GameObject != null)
                Object.Destroy(active.GameObject);

            _assetsLoader.Release<GameObject>(active.Address);
        }

        private readonly struct ActiveView
        {
            public readonly GameObject GameObject;
            public readonly bool Pooled;
            public readonly string Address;

            public ActiveView(GameObject gameObject, bool pooled, string address)
            {
                GameObject = gameObject;
                Pooled = pooled;
                Address = address;
            }
        }
    }
}

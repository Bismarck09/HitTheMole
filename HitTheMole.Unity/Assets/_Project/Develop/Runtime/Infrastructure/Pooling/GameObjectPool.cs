using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.Infrastructure.Pooling
{
    public sealed class GameObjectPool : IGameObjectPool
    {
        private readonly IAssetsLoader _assetsLoader;
        private readonly IObjectResolver _resolver;
        private readonly CancellationTokenSource _lifetimeCts = new CancellationTokenSource();

        private readonly Dictionary<string, PoolEntry> _pools = new Dictionary<string, PoolEntry>();
        private readonly Dictionary<GameObject, PoolEntry> _owners = new Dictionary<GameObject, PoolEntry>();

        private readonly Transform _container;

        public GameObjectPool(
            IAssetsLoader assetsLoader,
            IObjectResolver resolver,
            string containerName,
            bool dontDestroyOnLoad = false)
        {
            _assetsLoader = assetsLoader;
            _resolver = resolver;

            GameObject container = new GameObject(containerName);
            container.SetActive(false);

            if (dontDestroyOnLoad)
                Object.DontDestroyOnLoad(container);

            _container = container.transform;
        }

        public bool IsDisposed { get; private set; }

        public async UniTask<GameObject> RentAsync(
            string key, Transform parent = null, CancellationToken cancellationToken = default)
        {
            if (IsDisposed)
                return null;

            PoolEntry entry = await GetOrCreatePoolAsync(key, cancellationToken);

            if (entry == null)
                return null;

            GameObject instance = TryReuse(entry);

            if (instance == null)
            {
                // Под выключенным контейнером: свежий инстанс, как и реюзнутый, отдаётся без лишнего OnEnable
                instance = _resolver.Instantiate(entry.Prefab, _container);
                instance.SetActive(false);
            }

            instance.transform.SetParent(parent, worldPositionStays: false);
            _owners[instance] = entry;

            return instance;
        }

        public async UniTask<T> RentAsync<T>(
            string key, Transform parent = null, CancellationToken cancellationToken = default)
            where T : Component
        {
            GameObject instance = await RentAsync(key, parent, cancellationToken);

            if (instance == null)
                return null;

            T component = instance.GetComponent<T>();

            if (component == null)
            {
                Return(instance);
                throw new InvalidOperationException(
                    $"Prefab at '{key}' has no {typeof(T).Name} component on root");
            }

            return component;
        }

        public void Return(GameObject instance)
        {
            // Движок мог уничтожить инстанс раньше владельца: выход из Play, выгрузка сцены
            if (instance == null)
                return;

            if (IsDisposed || _container == null)
            {
                Object.Destroy(instance);
                return;
            }

            if (_owners.Remove(instance, out PoolEntry entry) == false)
                throw new InvalidOperationException(
                    $"Instance '{instance.name}' doesn't belong to this pool");

            instance.SetActive(false);
            instance.transform.SetParent(_container, worldPositionStays: false);
            entry.Free.Enqueue(instance);
        }

        public async UniTask PrewarmAsync(string key, int count, CancellationToken cancellationToken = default)
        {
            PoolEntry entry = await GetOrCreatePoolAsync(key, cancellationToken);

            if (entry == null)
                return;

            for (int i = 0; i < count; i++)
            {
                GameObject instance = _resolver.Instantiate(entry.Prefab, _container);
                instance.SetActive(false);
                entry.Free.Enqueue(instance);
            }
        }

        public void ReleasePool(string key)
        {
            if (_pools.Remove(key, out PoolEntry entry) == false)
                return;

            while (entry.Free.TryDequeue(out GameObject instance))
                if (instance != null)
                    Object.Destroy(instance);

            _assetsLoader.Release<GameObject>(key);
        }

        public void ReleaseAll()
        {
            List<string> keys = new List<string>(_pools.Keys);

            foreach (string key in keys)
                ReleasePool(key);
        }

        public void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;

            _lifetimeCts.Cancel();
            _lifetimeCts.Dispose();

            // На сносе пула выданными инстансами владеть больше некому
            foreach (GameObject rented in _owners.Keys)
                if (rented != null)
                    Object.Destroy(rented);

            _owners.Clear();

            ReleaseAll();

            if (_container != null)
                Object.Destroy(_container.gameObject);
        }

        private async UniTask<PoolEntry> GetOrCreatePoolAsync(string key, CancellationToken cancellationToken)
        {
            if (_pools.TryGetValue(key, out PoolEntry existing))
                return existing;

            using CancellationTokenSource linked =
                CancellationTokenSource.CreateLinkedTokenSource(_lifetimeCts.Token, cancellationToken);

            GameObject prefab = await _assetsLoader.LoadAsync<GameObject>(key, linked.Token);

            // Пока грузили, параллельный Rent мог создать пул этого ключа
            if (_pools.TryGetValue(key, out PoolEntry raced))
            {
                _assetsLoader.Release<GameObject>(key);
                return raced;
            }

            // Пул снесли, пока грузили: хэндл не должен остаться висеть
            if (IsDisposed)
            {
                _assetsLoader.Release<GameObject>(key);
                return null;
            }

            PoolEntry entry = new PoolEntry(prefab);
            _pools[key] = entry;

            return entry;
        }

        private static GameObject TryReuse(PoolEntry entry)
        {
            while (entry.Free.TryDequeue(out GameObject instance))
                if (instance != null)
                    return instance;

            return null;
        }

        private sealed class PoolEntry
        {
            public readonly GameObject Prefab;
            public readonly Queue<GameObject> Free = new Queue<GameObject>();

            public PoolEntry(GameObject prefab)
            {
                Prefab = prefab;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.Infrastructure.AssetsLoader
{
    public sealed class AddressablesAssetsLoader : IAssetsLoader
    {
        private readonly Dictionary<(string key, Type type), AssetHandle> _handles = new();
        private readonly Dictionary<string, AsyncOperationHandle> _labelHandles = new();

        public async UniTask<TAsset> LoadAsync<TAsset>(string key, CancellationToken cancellationToken)
            where TAsset : class
        {
            (string, Type) handleKey = (key, typeof(TAsset));

            if (_handles.TryGetValue(handleKey, out AssetHandle entry))
            {
                entry.RefCount++;

                try
                {
                    await entry.Handle.ToUniTask(cancellationToken: cancellationToken);
                }
                catch
                {
                    ReleaseInternal(handleKey);
                    throw;
                }

                return entry.Handle.Result as TAsset;
            }

            AsyncOperationHandle<TAsset> handle = Addressables.LoadAssetAsync<TAsset>(key);
            _handles[handleKey] = new AssetHandle { Handle = handle, RefCount = 1 };

            try
            {
                await handle.ToUniTask(cancellationToken: cancellationToken);
            }
            catch
            {
                ReleaseInternal(handleKey);
                throw;
            }

            return handle.Result;
        }

        public UniTask<TAsset> LoadAsync<TAsset>(AssetReference reference, CancellationToken cancellationToken)
            where TAsset : class
            => LoadAsync<TAsset>(AssetReferenceKey.Get(reference), cancellationToken);

        public async UniTask<int> GetAssetsCountByLabelAsync(string label, CancellationToken cancellationToken)
        {
            AsyncOperationHandle<IList<IResourceLocation>> handle = default;

            try
            {
                handle = Addressables.LoadResourceLocationsAsync(label);
                IList<IResourceLocation> locations = await handle.ToUniTask(cancellationToken: cancellationToken);

                return locations.Count;
            }
            finally
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }
        }

        public async UniTask<List<string>> GetAssetsListByLabelAsync(string label, CancellationToken cancellationToken)
        {
            AsyncOperationHandle<IList<IResourceLocation>> handle = default;

            try
            {
                handle = Addressables.LoadResourceLocationsAsync(label);
                IList<IResourceLocation> locations = await handle.ToUniTask(cancellationToken: cancellationToken);

                List<string> keys = new List<string>(locations.Count);

                foreach (IResourceLocation location in locations)
                    keys.Add(location.PrimaryKey);

                return keys;
            }
            finally
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }
        }

        public async UniTask WarmupByLabelAsync(
            string label,
            IProgress<float> progress,
            CancellationToken cancellationToken)
        {
            if (_labelHandles.TryGetValue(label, out AsyncOperationHandle existing))
            {
                await existing.ToUniTask(progress, cancellationToken: cancellationToken);
                progress?.Report(1f);
                return;
            }

            if (await HasLoadableAssetsAsync(label, cancellationToken) == false)
            {
                progress?.Report(1f);
                return;
            }

            AsyncOperationHandle<IList<Object>> handle =
                Addressables.LoadAssetsAsync<Object>(label, callback: null, releaseDependenciesOnFailure: true);

            _labelHandles[label] = handle;

            try
            {
                await handle.ToUniTask(progress, cancellationToken: cancellationToken);
            }
            catch
            {
                _labelHandles.Remove(label);

                if (handle.IsValid())
                    Addressables.Release(handle);

                throw;
            }
        }

        // Отпускает только хэндл прогрева метки; ключи, загруженные через LoadAsync, отпускают их владельцы
        public void ReleaseWarmupByLabel(string label)
        {
            if (_labelHandles.TryGetValue(label, out AsyncOperationHandle labelHandle) == false)
                return;

            if (labelHandle.IsValid())
                Addressables.Release(labelHandle);

            _labelHandles.Remove(label);
        }

        public void ReleaseAll()
        {
            foreach (AssetHandle entry in _handles.Values)
                if (entry.Handle.IsValid())
                    Addressables.Release(entry.Handle);

            foreach (AsyncOperationHandle labelHandle in _labelHandles.Values)
                if (labelHandle.IsValid())
                    Addressables.Release(labelHandle);

            _handles.Clear();
            _labelHandles.Clear();
        }

        public void Release<TAsset>(string key)
            where TAsset : class
            => ReleaseInternal((key, typeof(TAsset)));

        public void Release<TAsset>(AssetReference reference)
            where TAsset : class
            => Release<TAsset>(AssetReferenceKey.Get(reference));

        private void ReleaseInternal((string key, Type type) handleKey)
        {
            if (_handles.TryGetValue(handleKey, out AssetHandle entry) == false)
                return;

            entry.RefCount--;

            if (entry.RefCount <= 0)
            {
                if (entry.Handle.IsValid())
                    Addressables.Release(entry.Handle);

                _handles.Remove(handleKey);
            }
        }

        private async UniTask<bool> HasLoadableAssetsAsync(string label, CancellationToken cancellationToken)
        {
            AsyncOperationHandle<IList<IResourceLocation>> handle = default;

            try
            {
                handle = Addressables.LoadResourceLocationsAsync(label, typeof(Object));
                IList<IResourceLocation> locations = await handle.ToUniTask(cancellationToken: cancellationToken);

                return locations.Count > 0;
            }
            finally
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }
        }

        private sealed class AssetHandle
        {
            public AsyncOperationHandle Handle;
            public int RefCount;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime.Infrastructure.AssetsLoader
{
    public interface IAssetsLoader
    {
        UniTask<TAsset> LoadAsync<TAsset>(string key, CancellationToken cancellationToken)
            where TAsset : class;

        UniTask<TAsset> LoadAsync<TAsset>(AssetReference reference, CancellationToken cancellationToken)
            where TAsset : class;

        void Release<TAsset>(string key)
            where TAsset : class;

        void Release<TAsset>(AssetReference reference)
            where TAsset : class;

        UniTask<int> GetAssetsCountByLabelAsync(string label, CancellationToken cancellationToken);

        UniTask<List<string>> GetAssetsListByLabelAsync(string label, CancellationToken cancellationToken);

        UniTask WarmupByLabelAsync(string label, IProgress<float> progress, CancellationToken cancellationToken);

        void ReleaseWarmupByLabel(string label);

        void ReleaseAll();
    }
}
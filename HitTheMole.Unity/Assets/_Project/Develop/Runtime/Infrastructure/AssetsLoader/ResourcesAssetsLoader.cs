using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.AssetsLoader
{
    public class ResourcesAssetsLoader : IAssetsLoader
    {
        public async UniTask<TAsset> LoadAsync<TAsset>(string key, CancellationToken cancellationToken)
            where TAsset : class
        {
            UnityEngine.Object asset = await Resources
                .LoadAsync(key, typeof(TAsset))
                .ToUniTask(cancellationToken: cancellationToken);

            if (asset == null)
                throw new InvalidOperationException(
                    $"Asset '{key}' of type '{typeof(TAsset).Name}' is not found in Resources.");

            return asset as TAsset;
        }

        // Resources не отпускает ассет поштучно: память возвращает только Resources.UnloadUnusedAssets
        public void Release<TAsset>(string key)
            where TAsset : class
        {
        }
    }
}
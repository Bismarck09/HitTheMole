using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.AssetsLoader
{
    public interface IAssetsLoader
    {
        UniTask<TAsset> LoadAsync<TAsset>(string key, CancellationToken cancellationToken)
            where TAsset : class;

        void Release<TAsset>(string key)
            where TAsset : class;
    }
}
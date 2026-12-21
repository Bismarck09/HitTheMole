using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.LoadingScreen
{
    public interface ILoadingScreen
    {
        UniTask ShowAsync(CancellationToken cancellationToken);

        UniTask HideAsync(CancellationToken cancellationToken);
    }
}

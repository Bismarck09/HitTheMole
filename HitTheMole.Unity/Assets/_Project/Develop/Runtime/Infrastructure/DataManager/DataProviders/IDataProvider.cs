using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.DataProviders
{
    public interface IDataProvider
    {
        UniTask LoadAsync(CancellationToken cancellationToken);
        UniTask SaveAsync();
        UniTask ResetAsync();
        UniTask<bool> ExistsAsync(CancellationToken cancellationToken);
    }
}
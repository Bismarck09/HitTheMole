using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.Repository
{
    public interface IDataRepository
    {
        UniTask<string> ReadAsync(string key, CancellationToken token);
        UniTask WriteAsync(string key, string content);
        UniTask RemoveAsync(string key);
        UniTask<bool> ExistsAsync(string key, CancellationToken token);
        UniTask<bool> RestoreBackupAsync(string key);
    }
}
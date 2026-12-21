using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope
{
    public interface IViewCoordinator
    {
        void OnActivated(CancellationToken scopeCancellation);
        UniTask BootstrapAsync(CancellationToken cancellationToken);
        void OnDeactivated();
    }
}
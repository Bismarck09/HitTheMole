using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure.LoadingScreen
{
    public sealed class ShowLoadingScreenStep : IFlowStep
    {
        private readonly ILoadingScreen _loadingScreen;

        public ShowLoadingScreenStep(ILoadingScreen loadingScreen) => _loadingScreen = loadingScreen;

        public string Name => "Show loading screen";

        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken) =>
            _loadingScreen.ShowAsync(cancellationToken);
    }
}

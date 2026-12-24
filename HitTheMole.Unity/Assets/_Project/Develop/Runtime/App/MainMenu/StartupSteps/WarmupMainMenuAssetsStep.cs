using System.Threading;
using _Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.MainMenu.StartupSteps
{
    public sealed class WarmupMainMenuAssetsStep : IFlowStep
    {
        // Временно: подписи без локализации — ключи придут дальше
        private const string WARMUP_STAGE_TEXT = "Loading menu";

        private readonly IAssetsLoader _assetsLoader;

        public WarmupMainMenuAssetsStep(IAssetsLoader assetsLoader) => _assetsLoader = assetsLoader;

        public string Name => "Warmup main menu assets";

        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage(WARMUP_STAGE_TEXT);

            return _assetsLoader.WarmupByLabelAsync(AddressablesLabels.WARMUP_MENU, progress, cancellationToken);
        }
    }
}

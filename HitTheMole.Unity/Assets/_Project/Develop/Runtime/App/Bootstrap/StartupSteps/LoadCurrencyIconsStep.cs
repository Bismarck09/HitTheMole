using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Presentation.Economy.Configs;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Bootstrap.StartupSteps
{
    public sealed class LoadCurrencyIconsStep : IFlowStep
    {
        // Временно: подписи без локализации — ключи придут дальше
        private const string ICONS_STAGE_TEXT = "Loading currency icons";

        private readonly CurrencyPresentationProvider _currencyPresentation;

        public LoadCurrencyIconsStep(CurrencyPresentationProvider currencyPresentation)
        {
            _currencyPresentation = currencyPresentation;
        }

        public string Name => "Load currency icons";

        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage(ICONS_STAGE_TEXT);

            return _currencyPresentation.LoadIconsAsync(cancellationToken);
        }
    }
}

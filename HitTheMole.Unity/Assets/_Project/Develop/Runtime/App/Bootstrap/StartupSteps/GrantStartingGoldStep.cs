using System.Threading;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Bootstrap.StartupSteps
{
    public class GrantStartingGoldStep : IFlowStep
    {
        private readonly ConfigsProviderService _configsProviderService;
        private readonly WalletService _wallet;

        public string Name { get; } = "Grant starting gold";
        
        public GrantStartingGoldStep(ConfigsProviderService configsProviderService, WalletService wallet)
        {
            _configsProviderService = configsProviderService;
            _wallet = wallet;
        }
        
        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage("Loading starting gold");
            
            int startGold = _configsProviderService.GetConfig<MapDataConfig>().StartingGold;
            if (startGold > 0)
                _wallet.Add(CurrencyId.Gold, startGold);
            
            return UniTask.CompletedTask;
            
        }
    }
}
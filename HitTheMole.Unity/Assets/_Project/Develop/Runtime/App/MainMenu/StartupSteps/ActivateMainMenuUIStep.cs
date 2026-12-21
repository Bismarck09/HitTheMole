using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.MainMenu.StartupSteps
{
    public class ActivateMainMenuUIStep : IFlowStep
    {
        private readonly MainMenuUIScopeService _scopeService;
        
        public string Name => "Activate main menu UI";

        public ActivateMainMenuUIStep(MainMenuUIScopeService scopeService)
        {
            _scopeService = scopeService;
        }
        
        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken) => _scopeService.ActivateAsync(cancellationToken);
    }
}
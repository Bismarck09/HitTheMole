using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Bootstrap.StartupSteps
{
    public class ActivateGlobalUIStep : IFlowStep
    {
        private readonly GlobalUIScopeService _globalUIScopeService;
        
        public string Name => "Activate global UI";

        public ActivateGlobalUIStep(GlobalUIScopeService globalUIScopeService)
        {
            _globalUIScopeService = globalUIScopeService;
        }
        
        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            return _globalUIScopeService.ActivateAsync(cancellationToken);
        }
    }
}
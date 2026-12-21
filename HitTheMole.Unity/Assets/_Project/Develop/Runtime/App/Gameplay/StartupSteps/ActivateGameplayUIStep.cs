using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.GameplayScreen;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Presentation.GameplayScreen;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay.StartupSteps
{
    public sealed class ActivateGameplayUIStep : IFlowStep
    {
        private readonly GameplayUIScopeService _scope;

        public string Name => "Activate gameplay UI";

        public ActivateGameplayUIStep(GameplayUIScopeService scope)
        {
            _scope = scope;
        }

        public UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage(Name);
            return _scope.ActivateAsync(cancellationToken);
        }
    }
}
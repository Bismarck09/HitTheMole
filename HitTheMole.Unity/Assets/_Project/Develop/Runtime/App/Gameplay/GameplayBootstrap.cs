using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay
{
    internal sealed class GameplayBootstrap : ISceneBootstrap
    {
        private const string FLOW_NAME = "Gameplay startup";
        
        private readonly LoadHoleAndMoleStep _loadHoleAndMoleStep;
        private readonly GameplaySessionController _session;
        private readonly FlowRunner _runner;
        private readonly GameplayStartupSteps _startupSteps;
        private readonly FlowProgressLog _progressLog;

        public GameplayBootstrap(LoadHoleAndMoleStep loadHoleAndMoleStep, GameplaySessionController session, 
            FlowRunner flowRunner,
            GameplayStartupSteps startupSteps, 
            FlowProgressLog progressLog)
        {
            _loadHoleAndMoleStep = loadHoleAndMoleStep;
            _session = session;
            _runner = flowRunner;
            _startupSteps = startupSteps;
            _progressLog = progressLog;
        }

        public async UniTask InitializeAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            await _runner.RunAsync(FLOW_NAME, _startupSteps.Build(),  progress, cancellationToken);
        }

        public void Run()
        {
            _session.Start();
        }
    }
}

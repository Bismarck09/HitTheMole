using System.Collections.Generic;
using _Project.Develop.Runtime.App.Bootstrap.StartupSteps;
using _Project.Develop.Runtime.App.Gameplay.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.App.Gameplay
{
    public class GameplayStartupSteps
    {
        private readonly FlowStepsFactory _factory;

        public GameplayStartupSteps(FlowStepsFactory factory)
        {
            _factory = factory;
        }

        public IReadOnlyList<FlowStep> Build() => new[]
        {
            new FlowStep(_factory.Create<LoadMapStep>(), 2f),
            new FlowStep(_factory.Create<LoadHoleAndMoleStep>(), 1f),
            new FlowStep(_factory.Create<ActivateGameplayUIStep>(), 0.5f)
        };
    }
}
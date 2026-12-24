using System.Collections.Generic;
using _Project.Develop.Runtime.App.Bootstrap.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public class AppStartupSteps
    {
        private readonly FlowStepsFactory _factory;

        public AppStartupSteps(FlowStepsFactory factory)
        {
            _factory = factory;
        }

        public IReadOnlyList<FlowStep> Build() => new[]
        {
            new FlowStep(_factory.Create<ActivateGlobalUIStep>(), 1),
            new FlowStep(_factory.Create<ShowLoadingScreenStep>()),
            new FlowStep(_factory.Create<LoadConfigsStep>(), 2f),
            new FlowStep(_factory.Create<LoadCurrencyIconsStep>()),
            new FlowStep(_factory.Create<LoadPlayerDataStep>())
        };
    }
}
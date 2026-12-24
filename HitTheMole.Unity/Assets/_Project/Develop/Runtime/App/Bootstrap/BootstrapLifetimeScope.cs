using _Project.Develop.Runtime.App.Bootstrap.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public class BootstrapLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<AppBootstrap>(Lifetime.Scoped);
            builder.Register<AppStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.Register<ActivateGlobalUIStep>(Lifetime.Transient);
            builder.Register<LoadConfigsStep>(Lifetime.Transient);
            builder.Register<LoadPlayerDataStep>(Lifetime.Transient);
            builder.Register<ShowLoadingScreenStep>(Lifetime.Transient);
            builder.Register<LoadCurrencyIconsStep>(Lifetime.Transient);
        }
    }
}

using _Project.Develop.Runtime._Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.App.Bootstrap;
using _Project.Develop.Runtime.App.Bootstrap.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<GameFieldFactory>(Lifetime.Scoped);
            builder.Register<MoleHoleRepository>(Lifetime.Scoped);
            builder.Register<LoadHoleAndMoleStep>(Lifetime.Scoped);
            builder.Register<LevelData>(Lifetime.Scoped);
            builder.Register<ISceneBootstrap, GameplayBootstrap>(Lifetime.Scoped);

            builder.RegisterEntryPoint<GameplaySessionController>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<MoleGameService>(Lifetime.Scoped).AsSelf();
            
            builder.Register<GameplayStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.Register<LoadHoleAndMoleStep>(Lifetime.Transient);
        }
    }
}

using _Project.Develop.Runtime._Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime._Project.Develop.Runtime.Gameplay.Features.Level;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.GameplayScreen;
using _Project.Develop.Runtime.App.Bootstrap;
using _Project.Develop.Runtime.App.Bootstrap.StartupSteps;
using _Project.Develop.Runtime.App.Gameplay.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Presentation.GameplayScreen;
using _Project.Develop.Runtime.Presentation.Popups;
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
            builder.Register<ActivateGameplayUIStep>(Lifetime.Transient);
            builder.Register<LoadMapStep>(Lifetime.Transient);
            
            InstallUI(builder);
        }
        
        private static void InstallUI(IContainerBuilder builder)
        {
            builder.InstallViewCore("Gameplay");
            builder.InstallPopups();

            builder.Register<GameplayUIScopeService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<GameplayCoordinator>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<GameplayHudPresenter>(Lifetime.Transient);
            builder.Register<GameplayResultPresenter>(Lifetime.Transient);
            builder.Register<PopupPresenter>(Lifetime.Transient);
        }
    }
}

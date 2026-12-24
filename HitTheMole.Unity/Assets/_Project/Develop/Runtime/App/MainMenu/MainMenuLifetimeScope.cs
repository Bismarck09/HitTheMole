using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu;
using _Project.Develop.Runtime.App.MainMenu.StartupSteps;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection;
using _Project.Develop.Runtime.Presentation.MainMenu.Wallet;
using _Project.Develop.Runtime.Presentation.Popups;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MainMenuInput>(Lifetime.Scoped);
            
            InstallStartupSteps(builder);
            InstallUI(builder);
            InstallPresenters(builder);
        }
        
        private void InstallStartupSteps(IContainerBuilder builder)
        {
            builder.Register<ISceneBootstrap, MainMenuBootstrap>(Lifetime.Singleton);
            builder.Register<MainMenuStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.Register<WarmupMainMenuAssetsStep>(Lifetime.Transient);
            builder.Register<ActivateMainMenuUIStep>(Lifetime.Transient);
        }

        private void InstallPresenters(IContainerBuilder builder)
        {
            builder.Register<MainMenuScreenPresenter>(Lifetime.Transient);
            builder.Register<MetaWalletPresenter>(Lifetime.Transient);
            builder.Register<CurrencyPresenter>(Lifetime.Transient);
            builder.Register<LevelSelectionContentPresenter>(Lifetime.Transient);
            builder.Register<LevelPresenter>(Lifetime.Transient);
        }

        private void InstallUI(IContainerBuilder builder)
        {
            builder.InstallViewCore("MainMenu");
            
            builder.Register<MainMenuUIScopeService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<MainMenuCoordinator>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.InstallPopups();
        }
    }
}

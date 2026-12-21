using System;
using System.Collections.Generic;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Economy.Configs;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global.LoadingScreen;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.ConfigsService.ConfigLoader;
using _Project.Develop.Runtime.Infrastructure.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.Keys;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using _Project.Develop.Runtime.Infrastructure.Repository;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Infrastructure.Serializer;
using _Project.Develop.Runtime.Infrastructure.Serializer.Migrations;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.Meta.SaveData;
using _Project.Develop.Runtime.Presentation.Popups;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLifetimeScope : LifetimeScope
    {
        private const string _bufferSceneKey = "Empty";

        [SerializeField] private UIRoot _uiRootPrefab;
        
        protected override void Configure(IContainerBuilder builder)
        {
            InstallLoadingScreen(builder);
            InstallView(builder);
            InstallAssets(builder);
            InstallFlow(builder);
            InstallSceneLoading(builder);
            InstallNavigation(builder);
            InstallSaveLoad(builder);
            InstallConfigs(builder);
            InstallMeta(builder);
            InstallApplicationStatus(builder);
            builder.Register<InputService>(Lifetime.Singleton);
        }

        private void InstallSceneLoading(IContainerBuilder builder)
        {
            builder.Register<ISceneLoader, BuiltInSceneLoader>(Lifetime.Singleton);
            builder.Register<ScenesService>(Lifetime.Singleton).WithParameter("bufferSceneKey", _bufferSceneKey);
        }

        private void InstallNavigation(IContainerBuilder builder)
        {
            builder.Register<GameNavigation>(Lifetime.Singleton);
            builder.Register<GameTransitionService>(Lifetime.Singleton);
        }

        private void InstallApplicationStatus(IContainerBuilder builder)
        {
            builder.RegisterComponentOnNewGameObject<ApplicationLifecycleNotifier>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<IApplicationLifecycleNotifier>();
        }

        private void InstallAssets(IContainerBuilder builder)
        {
            builder.Register<IAssetsLoader, ResourcesAssetsLoader>(Lifetime.Singleton);
        }

        private void InstallMeta(IContainerBuilder builder)
        {
            builder.Register<WalletService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<PlayerProgressService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }

        private void InstallConfigs(IContainerBuilder builder)
        {
            builder.Register<ConfigsProviderService>(Lifetime.Singleton);

            builder.Register<IConfigLoader, ResourcesConfigLoader>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(new Dictionary<Type, string>
                {
                    [typeof(GameNavigationConfig)] = "Configs/GameNavigationConfig",
                    [typeof(MapDataConfig)] = "Configs/MapDataConfig",
                    [typeof(CurrencyPresentationCatalog)] = "Configs/CurrencyPresentationCatalog",
                    [typeof(LevelsCatalog)] =  "Configs/LevelCatalog"
                });
        }
        
        private void InstallFlow(IContainerBuilder builder)
        {
            builder.Register<FlowRunner>(Lifetime.Singleton);
        }

        private void InstallSaveLoad(IContainerBuilder builder)
        {
            builder.Register<ISaveKeyProvider, SaveKeyProvider>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(new Dictionary<Type, string>
                {
                    [typeof(PlayerData)] = "PlayerData"
                });

            builder.Register<ISaveMigrator, SaveMigrator>(Lifetime.Singleton);
            builder.Register<ISaveSerializer,  JsonSaveSerializer>(Lifetime.Singleton);
            builder.Register<IDataRepository, LocalDataRepository>(Lifetime.Singleton);
            builder.Register<SaveLoadService>(Lifetime.Singleton);
            builder.Register<DataProvider<PlayerData>>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            builder.RegisterEntryPoint<SaveAllDataOnAppLifecycle>();
        }

        private void InstallView(IContainerBuilder builder)
        {
            builder.RegisterComponentInNewPrefab(_uiRootPrefab,  Lifetime.Singleton).DontDestroyOnLoad();
            builder.RegisterBuildCallback(resolver => resolver.Resolve<UIRoot>());
            builder.InstallViewCore("Global");
            builder.InstallPopups();
            builder.Register<GlobalUIScopeService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();

            builder.Register<PopupPresenter>(Lifetime.Transient);
        }

        private void InstallLoadingScreen(IContainerBuilder builder)
        {
            builder.Register<LoadingScreenModel>(Lifetime.Singleton);
            builder.Register<LoadingScreenCoordinator>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<LoadingScreenPresenter>(Lifetime.Transient);
        }
    }
}

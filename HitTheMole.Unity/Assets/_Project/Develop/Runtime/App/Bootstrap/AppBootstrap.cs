using System;
using System.Threading;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        private const string FLOW_NAME = "App startup";
        private const int TARGET_FRAME_RATE = 60;

        private readonly ConfigsProviderService _configsProviderService;
        private readonly GameNavigation _gameNavigation;
        private readonly WalletService _wallet;
        private readonly FlowRunner _runner;
        private readonly AppStartupSteps _startupSteps;
        private readonly LoadingScreenModel _loadingScreenModel;
        private readonly ILoadingScreen _loadingScreen;

        public AppBootstrap(ConfigsProviderService configsProviderService, GameNavigation gameNavigation, WalletService wallet,
            FlowRunner runner,
            AppStartupSteps startupSteps,
            LoadingScreenModel loadingScreenModel,
            ILoadingScreen loadingScreen)
        {
            _configsProviderService = configsProviderService;
            _gameNavigation = gameNavigation;
            _wallet = wallet;
            _runner = runner;
            _startupSteps = startupSteps;
            _loadingScreenModel = loadingScreenModel;
            _loadingScreen = loadingScreen;
        }

        public async UniTask StartAsync(CancellationToken token)
        {
            try
            {
                await StartAppAsync(token);
            }
            catch (OperationCanceledException)
            {
                
            }
        }

        private async UniTask StartAppAsync(CancellationToken token)
        {
            SetupApp();

            await _runner.RunAsync(FLOW_NAME, _startupSteps.Build(), _loadingScreenModel, token);

            _gameNavigation.OpenMainMenu();
            await _loadingScreen.HideAsync(token);
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}

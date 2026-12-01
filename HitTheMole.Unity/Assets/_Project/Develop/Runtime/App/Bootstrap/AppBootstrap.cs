using System;
using System.Threading;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IAsyncStartable
    {
        private const int TARGET_FRAME_RATE = 60;

        private readonly ConfigsProviderService _configsProviderService;
        private readonly GameNavigation _gameNavigation;
        private readonly WalletService _wallet;

        public AppBootstrap(ConfigsProviderService configsProviderService, GameNavigation gameNavigation, WalletService wallet)
        {
            _configsProviderService = configsProviderService;
            _gameNavigation = gameNavigation;
            _wallet = wallet;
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

            await  LoadConfigsAsync(token);

            LoadResources();

            _gameNavigation.OpenMainMenu();
            
        }

        private async UniTask LoadConfigsAsync(CancellationToken token)
        {
            try
            {
                await _configsProviderService.LoadAsync(new ConfigsLoadProgressLog(), token);
                Debug.Log("Конфиги подгружены.");
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Загрузка конфигов прервалась.");
            }
        }

        private void LoadResources()
        {
            int startingGold = _configsProviderService.GetConfig<MapDataConfig>().StartingGold;
            if (startingGold > 0)
                _wallet.Add(CurrencyId.Gold, startingGold);
            
            Debug.Log("Золото подгружено");
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TARGET_FRAME_RATE;
            QualitySettings.vSyncCount = 0;
        }
    }
}

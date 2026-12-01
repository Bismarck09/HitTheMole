using System;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigation
    {
        private readonly SceneService _sceneService;
        private readonly ConfigsProviderService _configsProviderService;

        private GameNavigationConfig _config;
        private bool _isLeaving;

        public int GameplayLevel { get; private set; }

        public GameNavigation(SceneService sceneService, ConfigsProviderService configsProviderService)
        {
            _sceneService = sceneService;
            _configsProviderService = configsProviderService;
        }

        private GameNavigationConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProviderService.GetConfig<GameNavigationConfig>();

                return _config;
            }
        }
  
        public void OpenMainMenu() => SwitchTo(Config.MainMenuSceneKey, null).Forget();

        public void OpenGameplay(int level) =>
            SwitchTo(Config.GameplaySceneKey, new GameplayInputSceneArgs(level)).Forget();

        private async UniTask SwitchTo(string sceneKey, GameplayInputSceneArgs args)
        {
            if (_isLeaving)
                return;

            _isLeaving = true;

            try
            {
                var token = Application.exitCancellationToken;
                token.ThrowIfCancellationRequested();

                Scene scene = await _sceneService.SwitchToAsync(sceneKey, token, args);
                token.ThrowIfCancellationRequested();

                if (args == null)
                    return;

                LifetimeScope scope = LifetimeScope.Find<GameplayLifetimeScope>(scene);

                if (scope == null || scope.Container == null)
                    throw new InvalidOperationException($"Скоп геймплея не найден в сцене '{scene.name}'.");

                GameplayLevel = args.Level;
                GameplayBootstrap bootstrap = scope.Container.Resolve<GameplayBootstrap>();
                await bootstrap.PrepareAndStartAsync(scope.destroyCancellationToken);
            }
            finally
            {
                _isLeaving = false;
            }
        }
    }
}

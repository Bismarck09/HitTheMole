using System;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigation
    {
        private readonly GameTransitionService _transitionService;
        private readonly ConfigsProviderService _configsProviderService;
        private readonly LoadingScreenModel _loadingScreenModel;

        private GameNavigationConfig _config;

        public GameNavigation(
            GameTransitionService transitionService,
            ConfigsProviderService configsProviderService,
            LoadingScreenModel loadingScreenModel)
        {
            _transitionService = transitionService;
            _configsProviderService = configsProviderService;
            _loadingScreenModel = loadingScreenModel;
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

        public void OpenMainMenu() => SwitchTo(Config.MainMenuSceneKey, null);

        public void OpenGameplay(int levelNumber) =>
            SwitchTo(Config.GameplaySceneKey, new GameplayInputSceneArgs(levelNumber));

        private void SwitchTo(string sceneKey, IInputSceneArgs sceneArgs)
        {
            _transitionService
                .SwitchToAsync(sceneKey, sceneArgs, _loadingScreenModel, Application.exitCancellationToken)
                .Forget();
        }
    }
}

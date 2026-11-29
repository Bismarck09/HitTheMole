using System;
using _Project.Develop.Runtime.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace _Project.Develop.Runtime.App.Navigation
{
    public sealed class GameNavigation
    {
        private readonly ISceneLoader _sceneLoader;
        private readonly ConfigsProviderService _configsProviderService;

        private GameNavigationConfig _config;
        

        public GameNavigation(ISceneLoader sceneLoader, ConfigsProviderService configsProviderService)
        {
            _sceneLoader = sceneLoader;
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
  
        public void OpenMainMenu() => SwitchTo(Config.MainMenuSceneKey, null);

        public void OpenGameplay(int level)
        {
            SwitchTo(Config.GameplaySceneKey, new GameplayInputSceneArgs(level));
        }

        private void SwitchTo(string sceneKey, IInputSceneArgs args)
        {
            _sceneLoader.LoadAsync(sceneKey, Application.exitCancellationToken, ToExtraRegistrations(args)).Forget();
        }

        private static Action<IContainerBuilder> ToExtraRegistrations(IInputSceneArgs args)
        {
            if (args == null)
                return null;
            
            return builder => builder.RegisterInstance(args).As(args.GetType());
        }
    }
}

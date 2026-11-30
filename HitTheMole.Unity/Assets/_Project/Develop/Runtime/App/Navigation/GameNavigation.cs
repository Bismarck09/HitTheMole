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
        private IInputSceneArgs _args;
        
        public IInputSceneArgs Args => _args;
        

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
  
        public void OpenMainMenu() => SwitchTo(Config.MainMenuSceneKey, null).Forget();

        public void OpenGameplay(int level)
        {
            _args = new GameplayInputSceneArgs(level);
            SwitchTo(Config.GameplaySceneKey, _args).Forget();
        }

        private async UniTaskVoid SwitchTo(string sceneKey, IInputSceneArgs args)
        {
            if (args == null)
            {
                await _sceneLoader.LoadAsync(sceneKey, Application.exitCancellationToken, ToExtraRegistrations(args));
                return;
            }
            
            args.IsLoaded = false;

            try
            {
                await _sceneLoader.LoadAsync(sceneKey, Application.exitCancellationToken, ToExtraRegistrations(args));
            }
            finally
            {
                args.IsLoaded = true;
            }
        }

        private static Action<IContainerBuilder> ToExtraRegistrations(IInputSceneArgs args)
        {
            if (args == null)
                return null;
            
            return builder => builder.RegisterInstance(args).As(args.GetType());
        }
    }
}

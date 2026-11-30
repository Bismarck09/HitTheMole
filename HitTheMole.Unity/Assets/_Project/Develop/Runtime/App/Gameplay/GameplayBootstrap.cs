using System.Threading;
using _Project.Develop.Runtime.App.Navigation;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    internal sealed class GameplayBootstrap : IAsyncStartable
    {
        private readonly GameFieldInitializer _gameFieldInitializer;
        private readonly GameplaySessionController _session;
        private readonly GameNavigation _navigation;

        public GameplayBootstrap(GameFieldInitializer gameFieldInitializer, GameplaySessionController session, GameNavigation gameNavigation)
        {
            _gameFieldInitializer = gameFieldInitializer;
            _session = session;
            _navigation = gameNavigation;
        }

        public async UniTask StartAsync(CancellationToken cancellation = new CancellationToken())
        {
            await UniTask.WaitUntil(() =>_navigation.Args.IsLoaded);
            Debug.Log("Загрузка уровня завершена");
            
            await _gameFieldInitializer.InitializeAsync(new HoleAndMoleLoadProgressLog(), cancellation);
            _session.Start();
        }
    }
}

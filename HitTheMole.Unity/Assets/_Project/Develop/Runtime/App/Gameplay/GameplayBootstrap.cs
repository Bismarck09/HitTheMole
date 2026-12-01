using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay
{
    internal sealed class GameplayBootstrap
    {
        private readonly GameFieldInitializer _gameFieldInitializer;
        private readonly GameplaySessionController _session;

        public GameplayBootstrap(GameFieldInitializer gameFieldInitializer, GameplaySessionController session)
        {
            _gameFieldInitializer = gameFieldInitializer;
            _session = session;
        }

        public async UniTask PrepareAndStartAsync(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            await _gameFieldInitializer.InitializeAsync(new HoleAndMoleLoadProgressLog(), token);
            token.ThrowIfCancellationRequested();

            _session.Start();
        }
    }
}

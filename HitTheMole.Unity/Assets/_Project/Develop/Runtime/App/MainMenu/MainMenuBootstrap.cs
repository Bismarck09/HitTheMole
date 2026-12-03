using System.Text;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public sealed class MainMenuBootstrap : ISceneBootstrap
    {
        private const string FLOW_NAME = "Main menu startup";
        
        private readonly PlayerProgressService _playerProgress;
        private readonly WalletService _wallet;
        private readonly MainMenuStartupSteps _mainMenuStartupSteps;
        private readonly FlowRunner _runner;

        public MainMenuBootstrap(PlayerProgressService playerProgress, WalletService wallet,  MainMenuStartupSteps mainMenuStartupSteps,  FlowRunner runner)
        {
            _playerProgress = playerProgress;
            _wallet = wallet;
            _mainMenuStartupSteps = mainMenuStartupSteps;
            _runner = runner;
        }

        public async UniTask InitializeAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            // Пока никаких подгрузок нет, поэтому пока ничего не добавил
            await _runner.RunAsync(FLOW_NAME, _mainMenuStartupSteps.Build(), progress, cancellationToken);
        }

        public void Run()
        {
            Debug.Log($"Главное меню запущено, уровеней открыто: {_playerProgress.LevelCount}");
            
            Debug.Log("Бей крота");
            Debug.Log($"Золото: {_wallet.Get(CurrencyId.Gold)}");

            for (int level = 1; level <= _playerProgress.LevelCount; level++)
            {
                string status = _playerProgress.IsUnlocked(level) ? "открыт" : "закрыт";
                Debug.Log($"{level}. Уровень {level} — {status}");
            }

            Debug.Log("Нажмите цифру для выбора уровня.");
        }
    }
}

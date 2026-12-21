using System;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime._Project.Develop.Runtime.Gameplay.Features.Level;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.DataProviders;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.Meta.SaveData;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay
{
    internal sealed class GameplaySessionController : IDisposable
    {
        private readonly GameplayInputSceneArgs _args;
        private readonly ConfigsProviderService _configs;
        private readonly PlayerProgressService _playerProgress;
        private readonly WalletService _wallet;
        private readonly MoleGameService _moles;
        private readonly LevelData _levelData;
        private readonly DataProvider<PlayerData> _playerData;

        private LevelDefinition _definition;

        public GameplaySessionController(GameplayInputSceneArgs args, ConfigsProviderService configs,
            PlayerProgressService playerProgress, WalletService wallet, MoleGameService moles,
            LevelData levelData, DataProvider<PlayerData> playerData)
        {
            _args = args;
            _configs = configs;
            _playerProgress = playerProgress;
            _wallet = wallet;
            _moles = moles;
            _levelData = levelData;
            _playerData = playerData;
        }

        public void Prepare()
        {
            _definition = _configs.GetConfig<LevelsCatalog>().Levels[_args.Level - 1];
            _levelData.Initialize(_definition);
            _levelData.OnFinished += Finish;
        }

        public void Start() => _moles.Start(_definition);

        public void Dispose() => _levelData.OnFinished -= Finish;

        private void Finish()
        {
            _moles.Stop();

            if (_levelData.IsWon)
                ApplyVictoryAsync().Forget();
        }

        private async UniTask ApplyVictoryAsync()
        {
            if (_levelData.AccumulatedGold > 0)
                _wallet.Add(CurrencyId.Gold, _levelData.AccumulatedGold);

            _playerProgress.CompleteLevel(_args.Level);
            await _playerData.SaveAsync();
        }
    }
}
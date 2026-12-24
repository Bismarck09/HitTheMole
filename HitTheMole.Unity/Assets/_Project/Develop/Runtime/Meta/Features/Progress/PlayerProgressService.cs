using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.DataProviders;
using _Project.Develop.Runtime.Meta.SaveData;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public sealed class PlayerProgressService : IDataHandler<PlayerData>
    {
        private readonly ConfigsProviderService _configsProvider;
        private int _highestUnlockedLevel = 1;

        private bool _isAllLevelCompleted;

        public PlayerProgressService(ConfigsProviderService configsProvider)
        {
            _configsProvider = configsProvider;
        }

        public int LevelCount => _configsProvider.GetConfig<LevelsCatalog>().Levels.Count;

        public bool IsUnlocked(int level) => level >= 1 && level <= _highestUnlockedLevel && level <= LevelCount;
        public bool IsPassed(int level) => level < _highestUnlockedLevel || _isAllLevelCompleted;

        public void CompleteLevel(int completedLevel)
        {
            if (completedLevel == _highestUnlockedLevel && completedLevel < LevelCount)
                _highestUnlockedLevel++;
            
            if (completedLevel == LevelCount)
                _isAllLevelCompleted = true;
        }

        public void ReadFrom(PlayerData data)
        {
            ProgressData progress = data.Progress ?? new ProgressData();
            _highestUnlockedLevel = progress.CurrentLevel;
            _isAllLevelCompleted = progress.IsAllLevelCompleted;
        }

        public void WriteTo(PlayerData data) => data.Progress = new ProgressData { CurrentLevel = _highestUnlockedLevel, IsAllLevelCompleted = _isAllLevelCompleted };
    }
}

using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.DataProviders;
using _Project.Develop.Runtime.Meta.SaveData;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public sealed class PlayerProgressService : IDataHandler<PlayerData>
    {
        private readonly ConfigsProviderService _configsProvider;
        private int _highestUnlockedLevel = 1;

        public PlayerProgressService(ConfigsProviderService configsProvider)
        {
            _configsProvider = configsProvider;
        }

        public int LevelCount => _configsProvider.GetConfig<LevelsCatalog>().Levels.Count;

        public bool IsUnlocked(int level) => level >= 1 && level <= _highestUnlockedLevel && level <= LevelCount;

        public void CompleteLevel(int completedLevel)
        {
            if (completedLevel == _highestUnlockedLevel && completedLevel < LevelCount)
                _highestUnlockedLevel++;
        }

        public void ReadFrom(PlayerData data)
        {
            ProgressData progress = data.Progress ?? new ProgressData();
            _highestUnlockedLevel = progress.CurrentLevel;
        }

        public void WriteTo(PlayerData data) => data.Progress = new ProgressData { CurrentLevel = _highestUnlockedLevel };
    }
}

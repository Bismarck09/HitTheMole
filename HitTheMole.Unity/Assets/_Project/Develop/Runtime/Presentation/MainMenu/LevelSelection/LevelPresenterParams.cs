using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;

namespace _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection
{
    public sealed class LevelPresenterParams : IPresenterParams
    {
        public readonly int LevelNumber;
        public readonly bool IsPassed;
        public readonly bool IsLocked;

        public LevelPresenterParams(int levelNumber, bool isPassed, bool isLocked)
        {
            LevelNumber = levelNumber;
            IsPassed = isPassed;
            IsLocked = isLocked;
        }
    }
}

using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection
{
    public class LevelSelectionContentView : ViewBase
    {
        [SerializeField] private Transform _levelsContainer;

        public Transform LevelsContainer => _levelsContainer;
    }
}

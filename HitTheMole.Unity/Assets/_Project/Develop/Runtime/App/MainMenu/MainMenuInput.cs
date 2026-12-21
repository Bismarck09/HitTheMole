using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    internal sealed class MainMenuInput : ITickable
    {
        private readonly GameNavigation _gameNavigation;
        private readonly PlayerProgressService _playerProgress;
        private readonly InputService _inputService;

        public MainMenuInput(GameNavigation gameNavigation, PlayerProgressService playerProgress, InputService inputService)
        {
            _gameNavigation = gameNavigation;
            _playerProgress = playerProgress;
            _inputService = inputService;
        }

        public void Tick()
        {
            
        }
    }
}

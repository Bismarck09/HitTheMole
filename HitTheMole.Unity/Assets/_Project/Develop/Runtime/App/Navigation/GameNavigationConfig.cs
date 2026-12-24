using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime.App.Navigation
{
    [CreateAssetMenu(fileName = "GameNavigationConfig", menuName = "Configs/GameNavigationConfig")]
    public sealed class GameNavigationConfig : ScriptableObject
    {
        [SerializeField] private AssetReference _mainMenuSceneName;
        [SerializeField] private AssetReference _gameplaySceneName;

        public string MainMenuSceneKey => _mainMenuSceneName.AssetGUID;

        public string GameplaySceneKey => _gameplaySceneName.AssetGUID;
    }
}

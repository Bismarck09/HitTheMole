using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.App.Gameplay.StartupSteps
{
    public class LoadMapStep : IFlowStep
    {
        private const string MAP_STAGE_TEXT = "Loading map";
        
        private readonly ScenesService _scenesService;
        private readonly ConfigsProviderService _configs;
        private readonly GameplayInputSceneArgs _sceneArgs;
        
        public string Name => "Load Map";

        public LoadMapStep(ScenesService scenesService, ConfigsProviderService configs,
            GameplayInputSceneArgs sceneArgs)
        {
            _scenesService = scenesService;
            _configs = configs;
            _sceneArgs = sceneArgs;
        }
        
        public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
        {
            progress.SetStage(MAP_STAGE_TEXT);

            LevelDefinition level = _configs.GetConfig<LevelsCatalog>().Levels[_sceneArgs.Level - 1];
            
            await _scenesService.LoadAdditiveAsync(level.MapScene.AssetGUID, cancellationToken, progress: progress);
        }
    }
}
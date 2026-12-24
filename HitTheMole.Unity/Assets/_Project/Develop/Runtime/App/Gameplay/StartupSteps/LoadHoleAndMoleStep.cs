using System.Threading;
using _Project.Develop.Runtime;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using UnityEngine;

internal sealed class LoadHoleAndMoleStep : IFlowStep
{
    private readonly GameFieldFactory _gameFieldFactory;
    private readonly LevelsCatalog _levelsCatalog;
    private readonly MapDataConfig _mapDataConfig;
    private readonly MoleHoleRepository _repository;
    private readonly GameplayInputSceneArgs  _sceneArgs;

    public string Name => "Load Hole and Mole";
    
    public LoadHoleAndMoleStep(GameFieldFactory gameFieldFactory, ConfigsProviderService configsProviderService,
        MoleHoleRepository repository, GameplayInputSceneArgs sceneArgs)
    {
        _levelsCatalog = configsProviderService.GetConfig<LevelsCatalog>();
        _mapDataConfig = configsProviderService.GetConfig<MapDataConfig>();
        
        _gameFieldFactory = gameFieldFactory;
        _repository = repository;
        _sceneArgs = sceneArgs;
    }


    public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
    {
        progress.SetStage("Creating Hole and Mole");
        
        LevelDefinition definition = _levelsCatalog.Levels[_sceneArgs.Level - 1];
        HoleField field = _gameFieldFactory.Create(_mapDataConfig.Field, Vector3.zero, Quaternion.identity);
        int rows = definition.Rows;
        int columns = definition.Columns;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = field.GetHolePosition(row, column, rows, columns);
                CreateHoleWithMole(field, position, row * columns + column + 1);
                progress.Report((column + 1) * (row + 1) / (columns * rows));
                
                await UniTask.NextFrame(cancellationToken);
            }
        }
    }
    
    private void CreateHoleWithMole(HoleField field, Vector3 localPosition, int number)
    {
        Transform hole = _gameFieldFactory.Create(field.HolePrefab, field.transform, localPosition);
        hole.name = $"Pit{number}";

        MoleData mole = _gameFieldFactory.Create(_mapDataConfig.MolePrefab, hole.position, hole.rotation);
        mole.Hide();
        mole.transform.SetParent(hole, true);
        _repository.Add(mole);
    }
}

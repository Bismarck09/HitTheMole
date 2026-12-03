using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using UnityEngine;

internal sealed class LoadHoleAndMoleStep : IFlowStep
{
    private readonly GameFieldFactory _gameFieldFactory;
    private readonly MapDataConfig _mapDataConfig;
    private readonly MoleHoleRepository _repository;
    private readonly GameplayInputSceneArgs  _sceneArgs;

    public string Name { get; } = "Load Hole and Mole";
    
    public LoadHoleAndMoleStep(GameFieldFactory gameFieldFactory, ConfigsProviderService configsProviderService,
        MoleHoleRepository repository, GameplayInputSceneArgs sceneArgs)
    {
        _gameFieldFactory = gameFieldFactory;
        _mapDataConfig = configsProviderService.GetConfig<MapDataConfig>();
        _repository = repository;
        _sceneArgs = sceneArgs;
    }


    public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
    {
        progress.SetStage("Creating Hole and Mole");
        
        LevelConditions conditions = _mapDataConfig.GetLevel(_sceneArgs.Level);
        HoleField field = _gameFieldFactory.Create(_mapDataConfig.Field, Vector3.zero, Quaternion.identity);
        int rows = conditions.Rows;
        int columns = conditions.Columns;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = field.GetHolePosition(row, column, rows, columns);
                CreateHoleWithMole(field, position, row * columns + column + 1);
                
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

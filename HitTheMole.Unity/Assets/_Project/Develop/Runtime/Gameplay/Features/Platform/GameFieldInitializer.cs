using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using Cysharp.Threading.Tasks;
using UnityEngine;

internal sealed class GameFieldInitializer
{
    private readonly GameFieldFactory _gameFieldFactory;
    private readonly MapDataConfig _mapDataConfig;
    private readonly MoleHoleRepository _repository;
    private readonly GameNavigation _gameNavigation;

    public GameFieldInitializer(GameFieldFactory gameFieldFactory, ConfigsProviderService configsProviderService,
        MoleHoleRepository repository, GameNavigation gameNavigation)
    {
        _gameFieldFactory = gameFieldFactory;
        _mapDataConfig = configsProviderService.GetConfig<MapDataConfig>();
        _repository = repository;
        _gameNavigation = gameNavigation;
    }

    public async UniTask InitializeAsync(IProgress<HoleAndMoleLoadProgress> progress, CancellationToken token)
    {
        LevelConditions conditions = _mapDataConfig.GetLevel(_gameNavigation.GameplayLevel);
        HoleField field = _gameFieldFactory.Create(_mapDataConfig.Field, Vector3.zero, Quaternion.identity);
        int rows = conditions.Rows;
        int columns = conditions.Columns;
        
        int total =  rows * columns;

        int created = 0;
        progress?.Report(new HoleAndMoleLoadProgress(created, total));

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = field.GetHolePosition(row, column, rows, columns);
                CreateHoleWithMole(field, position, row * columns + column + 1);
                await UniTask.NextFrame(token);
                
                created++;
                progress?.Report(new HoleAndMoleLoadProgress(created, total));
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

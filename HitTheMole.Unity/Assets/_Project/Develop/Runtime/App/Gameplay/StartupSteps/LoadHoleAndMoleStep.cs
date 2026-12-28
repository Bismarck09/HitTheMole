using System;
using System.Threading;
using _Project.Develop.Runtime;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using UnityEngine;

internal sealed class LoadHoleAndMoleStep : IFlowStep, IDisposable
{
    private readonly GameFieldFactory _gameFieldFactory;
    private readonly LevelsCatalog _levelsCatalog;
    private readonly MapDataConfig _mapDataConfig;
    private readonly MoleHoleRepository _repository;
    private readonly GameplayInputSceneArgs  _sceneArgs;
    private readonly IAssetsLoader _assetsLoader;

    private bool _isHoleLoaded;
    private bool _isMoleLoaded;

    public string Name => "Load Hole and Mole";
    
    public LoadHoleAndMoleStep(GameFieldFactory gameFieldFactory, ConfigsProviderService configsProviderService,
        MoleHoleRepository repository, GameplayInputSceneArgs sceneArgs, IAssetsLoader assetsLoader)
    {
        _levelsCatalog = configsProviderService.GetConfig<LevelsCatalog>();
        _mapDataConfig = configsProviderService.GetConfig<MapDataConfig>();
        
        _gameFieldFactory = gameFieldFactory;
        _repository = repository;
        _sceneArgs = sceneArgs;
        _assetsLoader = assetsLoader;
    }


    public async UniTask ExecuteAsync(IFlowProgress progress, CancellationToken cancellationToken)
    {
        progress.SetStage("Creating Hole and Mole");
        
        LevelDefinition definition = _levelsCatalog.Levels[_sceneArgs.Level - 1];
        (HoleField holeField, MoleData moleData) = await LoadPrefabsAsync(cancellationToken); 
        
        HoleField field = _gameFieldFactory.Create(holeField, Vector3.zero, Quaternion.identity);
        int rows = definition.Rows;
        int columns = definition.Columns;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = field.GetHolePosition(row, column, rows, columns);
                
                CreateHoleWithMole(field, moleData, position, row * columns + column + 1);
                progress.Report((column + 1) * (row + 1) / (columns * rows));
                
                await UniTask.NextFrame(cancellationToken);
            }
        }
    }
    
    private void CreateHoleWithMole(HoleField field, MoleData molePrefab, Vector3 localPosition, int number)
    {
        Transform hole = _gameFieldFactory.Create(field.HolePrefab, field.transform, localPosition);
        hole.name = $"Pit{number}";

        MoleData mole = _gameFieldFactory.Create(molePrefab, hole.position, hole.rotation);
        
        mole.Hide();
        mole.transform.SetParent(hole, true);
        _repository.Add(mole);
    }

    private async UniTask<(HoleField, MoleData)> LoadPrefabsAsync(CancellationToken token)
    {
        try
        {
            GameObject holeField = await _assetsLoader.LoadAsync<GameObject>(_mapDataConfig.Field, token);
            _isHoleLoaded = true;
            
            GameObject molePrefab = await _assetsLoader.LoadAsync<GameObject>(_mapDataConfig.MolePrefab, token);
            _isMoleLoaded = true;
            
            if (!holeField.TryGetComponent(out HoleField hole))
                throw new InvalidOperationException("Не найден компонент HoleField на объекте Field");
            
            if (!molePrefab.TryGetComponent(out MoleData mole))
                throw new InvalidOperationException("Не найден компонент MoleData на объекте MolePrefab");
            
            return (hole, mole);
        }
        catch
        {
            ReleasePrefabs();
            throw;
        }
    }
    
    private void ReleasePrefabs()
    {
        if (_isMoleLoaded)
        {
            _assetsLoader.Release<GameObject>(_mapDataConfig.MolePrefab);
            _isMoleLoaded = false;
        }

        if (_isHoleLoaded)
        {
            _assetsLoader.Release<GameObject>(_mapDataConfig.Field);
            _isHoleLoaded = false;
        }
    }

    public void Dispose() => ReleasePrefabs();
}

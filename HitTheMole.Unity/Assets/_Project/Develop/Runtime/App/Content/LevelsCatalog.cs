using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.App.Content
{
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "Configs/LevelCatalog")]
    public class LevelsCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelDefinition> _levels;
        
        public IReadOnlyList<LevelDefinition> Levels => _levels;
    }

    [Serializable]
    public class LevelDefinition
    {
        [SerializeField, Range(1, 3)] private int _rows;
        [SerializeField, Range(1, 3)] private int _columns;
        [SerializeField, Min(1)] private int _countPointsRequiredToWin;
        [SerializeField, Min(1)] private int _health;
        [SerializeField, Min(0.01f)] private float _popUpInterval;
        [SerializeField, Min(0.01f)] private float _popUpDuration ;
        [SerializeField, Min(0)] private int _goldPerClick;
        [SerializeField] private AssetReference _mapScene;

        public int Rows => Mathf.Clamp(_rows, 1, 3);
        public int Columns => Mathf.Clamp(_columns, 1, 3);
        public int CountPointsRequiredToWin => _countPointsRequiredToWin;
        public int Health => _health;
        public float PopUpInterval => _popUpInterval;
        public float PopUpDuration => _popUpDuration;
        public int GoldPerClick => _goldPerClick;
        public int HoleCount => _rows * _columns;
        public AssetReference MapScene => _mapScene;
    }
}
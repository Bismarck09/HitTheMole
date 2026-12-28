using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime
{
    [CreateAssetMenu(fileName = "MapDataConfig", menuName = "Configs/MapDataConfig")]
    public class MapDataConfig : ScriptableObject
    {
        [SerializeField] private AssetReferenceGameObject _holeField;
        [SerializeField] private AssetReferenceGameObject _molePrefab;
        [SerializeField, Min(0)] private int _startingGold;

        public AssetReferenceGameObject Field => _holeField;
        public AssetReferenceGameObject MolePrefab => _molePrefab;
        public int StartingGold => _startingGold;

    }
}

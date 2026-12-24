using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ConfigsService.ConfigLoader
{
    public class AddresablesConfigLoader : IConfigLoader
    {
        private readonly IAssetsLoader _assetsLoader;
        private readonly string _label;

        private List<string> _configsIDs;

        public AddresablesConfigLoader(IAssetsLoader assetsLoader, string label)
        {
            _assetsLoader = assetsLoader;
            _label = label;
        }
        
        public async UniTask<int> CountConfigsAsync(CancellationToken token)
        {
            _configsIDs = await _assetsLoader.GetAssetsListByLabelAsync(_label, token);
            
            return _configsIDs.Count;
        }

        public async UniTask LoadAsync(Action<Type, object> addConfig, CancellationToken token)
        {
            if (_configsIDs == null)
                await CountConfigsAsync(token);
            
            List<UniTask> tasks = new List<UniTask>();

            foreach (string configID in _configsIDs)
            {
                tasks.Add(LoadConfigAsync(configID, addConfig, token));
            }
            
            await UniTask.WhenAll(tasks);
        }

        private async UniTask LoadConfigAsync(string configID, Action<Type, object> addConfig, CancellationToken token)
        {
            ScriptableObject config = await _assetsLoader.LoadAsync<ScriptableObject>(configID, token);
            
            if (config == null)
                throw new InvalidOperationException($"Config {configID} not found");
            
            addConfig(config.GetType(), config);
        }
    }
}
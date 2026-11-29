using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ConfigsService.ConfigLoader
{
    public sealed class ResourcesConfigLoader : IConfigLoader
    {
        private readonly IReadOnlyDictionary<Type, string> _configPaths;

        public ResourcesConfigLoader(IReadOnlyDictionary<Type, string> configPaths)
        {
            _configPaths = configPaths;
        }

        public UniTask<int> CountConfigsAsync(CancellationToken token)
        {
            return UniTask.FromResult(_configPaths.Count);
        }

        public async UniTask LoadAsync(Action<Type, object> addConfig, CancellationToken token)
        {
            List<UniTask> tasks = new List<UniTask>();
            
            foreach (KeyValuePair<Type, string> configPath in _configPaths)
                tasks.Add(LoadConfigAsync(configPath.Key, configPath.Value, addConfig, token));
            
            await UniTask.WhenAll(tasks);
        }

        private async UniTask LoadConfigAsync(Type type, string path, Action<Type, object> addConfig,
            CancellationToken token)
        {
            UnityEngine.Object result = await Resources.LoadAsync(path).ToUniTask(cancellationToken: token);
            
            if (result == null)
                throw new InvalidOperationException($"Can't load config {path}");
            
            addConfig(type, result);
        }
    }
}

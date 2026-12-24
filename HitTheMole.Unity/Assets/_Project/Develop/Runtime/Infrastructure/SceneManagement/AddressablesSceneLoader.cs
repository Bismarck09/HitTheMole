using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public class AddressablesSceneLoader : ISceneLoader, IDisposable
    {
        private readonly Dictionary<string, TrackedScene> _loadedScene = new();

        private IDisposable _registrationWindow;
        
        public async UniTask<Scene> LoadAsync(string sceneKey, CancellationToken token, Action<IContainerBuilder> extraRegistrations = null,
            IProgress<float> progress = null)
        {
            if (_loadedScene.TryGetValue(sceneKey, out TrackedScene tracked))
            {
                tracked.RefCount++;

                try
                {
                    await tracked.Handle.ToUniTask(progress, cancellationToken: token);
                }
                catch
                {
                    await ReleaseInternalAsync(sceneKey);
                    throw;
                }

                return tracked.Handle.Result.Scene;
            }
            
            AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(sceneKey, LoadSceneMode.Additive);
            
            _loadedScene.Add(sceneKey, new TrackedScene { Handle = handle, RefCount = 1 });

            try
            {
                if (extraRegistrations == null)
                {
                    SceneInstance sceneInstance = await handle.ToUniTask(progress, cancellationToken: token);
                    return sceneInstance.Scene;
                }

                _registrationWindow = LifetimeScope.Enqueue(extraRegistrations);

                try
                {
                    SceneInstance sceneInstance = await handle.ToUniTask(progress, cancellationToken: token);
                    return sceneInstance.Scene;
                }
                finally
                {
                    CloseRegistrationWindow();
                }
            }
            catch
            {
                await ReleaseInternalAsync(sceneKey);
                throw;
            }
        }

        public  UniTask UnloadAsync(string sceneKey) => ReleaseInternalAsync(sceneKey);
        
        public void Dispose() => CloseRegistrationWindow();
        
        private void CloseRegistrationWindow()
        {
            _registrationWindow?.Dispose();
            _registrationWindow = null;
        }

        private async UniTask ReleaseInternalAsync(string sceneKey)
        {
            if (_loadedScene.TryGetValue(sceneKey, out TrackedScene tracked) == false)
                return;
            
            tracked.RefCount--;

            if (tracked.RefCount > 0)
                return;
            
            _loadedScene.Remove(sceneKey);
            
            if (tracked.Handle.IsValid())
                await Addressables.UnloadSceneAsync(tracked.Handle).ToUniTask();
        }
        
        
        private sealed class TrackedScene
        {
            public AsyncOperationHandle<SceneInstance> Handle;
            public int RefCount;
        }
    }
}
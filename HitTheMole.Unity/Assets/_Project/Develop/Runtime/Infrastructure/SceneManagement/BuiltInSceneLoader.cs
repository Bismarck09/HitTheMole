using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoader : ISceneLoader, IDisposable
    {
        private IDisposable _registrationWindow;
        
        public async UniTask<Scene> LoadAsync(string sceneKey, CancellationToken token, Action<IContainerBuilder> extraRegistrations,
            IProgress<float> progress = null)
        {
            if (extraRegistrations == null)
            {
                await SceneManager.LoadSceneAsync(sceneKey, LoadSceneMode.Additive).ToUniTask(progress, cancellationToken:  token);
                return SceneManager.GetSceneByName(sceneKey);
            }
            
            _registrationWindow = LifetimeScope.Enqueue(extraRegistrations);

            try
            {
                await SceneManager.LoadSceneAsync(sceneKey, LoadSceneMode.Additive).ToUniTask(progress, cancellationToken:  token);
                return SceneManager.GetSceneByName(sceneKey);
            }
            finally
            {
                CloseRegistrationWindow();   
            }
        }

        private void CloseRegistrationWindow()
        {
            _registrationWindow?.Dispose();
            _registrationWindow = null;
        }

        public UniTask UnloadAsync(string sceneKey) => SceneManager.UnloadSceneAsync(sceneKey).ToUniTask();

        public void Dispose() => CloseRegistrationWindow();
    }
}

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
        
        public async UniTask LoadAsync(string sceneKey, CancellationToken token, Action<IContainerBuilder> extraRegistrations, IProgress<float> progress = null)
        {
            if (extraRegistrations == null)
            {
                await SceneManager.LoadSceneAsync(sceneKey).ToUniTask(progress, cancellationToken:  token);
                return;
            }
            
            _registrationWindow = LifetimeScope.Enqueue(extraRegistrations);

            try
            {
                await SceneManager.LoadSceneAsync(sceneKey).ToUniTask(progress, cancellationToken:  token);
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

        public void Dispose() => CloseRegistrationWindow();
    }
}

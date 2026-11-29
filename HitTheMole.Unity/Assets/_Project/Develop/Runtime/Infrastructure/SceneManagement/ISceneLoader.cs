using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoader
    { 
        UniTask LoadAsync(string sceneKey, CancellationToken token, 
            Action<IContainerBuilder> extraRegistrations = null, IProgress<float> progress = null);
    }
}

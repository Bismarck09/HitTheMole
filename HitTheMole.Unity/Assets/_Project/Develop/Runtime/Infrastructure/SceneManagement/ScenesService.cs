using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public class ScenesService
    {
        private readonly ISceneLoader _sceneLoader;
        private readonly List<LoadedScene> _loadedScenes = new();
        private readonly List<Scene> _unmanagedScenes = new();
        private bool _unmanagedScenesCaptured;
        private string _bufferSceneKey;

        public ScenesService(ISceneLoader sceneLoader, string bufferSceneKey)
        {
            _sceneLoader = sceneLoader;
            _bufferSceneKey = bufferSceneKey;
        }

        public async UniTask<Scene> SwitchToAsync(string sceneKey, CancellationToken cancellationToken,
            IInputSceneArgs sceneArgs = null,
            IProgress<float> progress = null)
        {
            CapturedUnmanagedScenesOnce();
            
            await SwitchInternalAsync(_bufferSceneKey, cancellationToken, null, null);
            cancellationToken.ThrowIfCancellationRequested();
            
            return await SwitchInternalAsync(sceneKey, cancellationToken, progress, sceneArgs);
        }

        private async UniTask<Scene> SwitchInternalAsync(string sceneKey, CancellationToken cancellationToken,
            IProgress<float> progress = null,
            IInputSceneArgs args = null)
        {
            Scene scene = await _sceneLoader.LoadAsync(sceneKey, cancellationToken, ToExtraRegistrations(args),  progress);
            
            _loadedScenes.Add(new LoadedScene(scene, sceneKey));
            
            SceneManager.SetActiveScene(scene);

            for (int i = _loadedScenes.Count - 1; i >= 0; i--)
            {
                if (_loadedScenes[i].SceneKey == sceneKey)
                    continue;
                
                string unloadedScene = _loadedScenes[i].SceneKey;
                _loadedScenes.RemoveAt(i);
                await _sceneLoader.UnloadAsync(unloadedScene);
            }
            
            await UnloadUnmanagedScenesAsync();
            return scene;
        }

        public async UniTask<Scene> LoadAdditiveAsync(string sceneKey, CancellationToken cancellationToken,
            IProgress<float> progress = null,
            IInputSceneArgs args = null)
        {
            int index = IndexOf(sceneKey);

            if (index >= 0)
            {
                Scene loadedScene = _loadedScenes[index].Scene;
                Debug.Log($"Scene {loadedScene.name} is already loaded");
                return _loadedScenes[index].Scene;
            }
            
            Scene scene = await _sceneLoader.LoadAsync(sceneKey, cancellationToken, ToExtraRegistrations(args), progress);
            _loadedScenes.Add(new LoadedScene(scene, sceneKey));

            return scene;
        }

        public async UniTask UnloadAsync(string sceneKey)
        {
            int index = IndexOf(sceneKey);

            if (index < 0)
                return;
            
            _loadedScenes.RemoveAt(index);
            await _sceneLoader.UnloadAsync(sceneKey);
        }

        private int IndexOf(string sceneKey)
        {
            for (int i = 0; i < _loadedScenes.Count; i++)
            {
                if (_loadedScenes[i].SceneKey == sceneKey)
                    return i;
            }

            return -1;
        }

        private void CapturedUnmanagedScenesOnce()
        {
            if (_unmanagedScenesCaptured)
                return;

            _unmanagedScenesCaptured = true;

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                
                if (scene.isLoaded && IsTracked(scene) == false)
                    _unmanagedScenes.Add(scene);
            }
        }

        private async UniTask UnloadUnmanagedScenesAsync()
        {
            for (int i = _unmanagedScenes.Count - 1; i >= 0; i--)
            {
                Scene scene = _unmanagedScenes[i];
                _unmanagedScenes.RemoveAt(i);
                
                if (scene.isLoaded)
                    await SceneManager.UnloadSceneAsync(scene).ToUniTask();
            }
        }

        private bool IsTracked(Scene scene)
        {
            foreach (LoadedScene loadedScene in _loadedScenes)
            {
                if (loadedScene.Scene == scene)
                    return true;
            }
            
            return false;
        }
        
        private static Action<IContainerBuilder> ToExtraRegistrations(IInputSceneArgs args)
        {
            if (args == null)
                return null;
            
            return builder => builder.RegisterInstance(args).As(args.GetType());
        }
        
        private readonly struct LoadedScene
        {
            public readonly Scene Scene;
            public readonly string SceneKey;

            public LoadedScene(Scene scene, string sceneKey)
            {
                Scene = scene;
                SceneKey = sceneKey;
            }
        }
    }

    
}
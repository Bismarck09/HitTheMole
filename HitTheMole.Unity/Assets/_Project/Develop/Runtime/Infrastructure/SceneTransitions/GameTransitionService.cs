using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public class GameTransitionService
    {
        private const float SCENE_LOAD_SHARE = 0.3f;
        // Временно: подпись без локализации — ключ придёт дальше
        private const string TRANSITION_STAGE_TEXT = "Loading...";

        private readonly ScenesService _scenesService;
        private readonly ILoadingScreen _loadingScreen;

        private bool _isRunning;

        public GameTransitionService(
            ScenesService scenesService,
            ILoadingScreen loadingScreen)
        {
            _scenesService = scenesService;
            _loadingScreen = loadingScreen;
        }

        public async UniTask SwitchToAsync(
            string sceneKey,
            IInputSceneArgs sceneArgs,
            IFlowProgress progress,
            CancellationToken cancellationToken)
        {
            if (_isRunning)
            {
                Debug.LogWarning($"Transition is already running, switch to {sceneKey} ignored");
                return;
            }

            _isRunning = true;
            ISceneBootstrap bootstrap;

            try
            {
                await _loadingScreen.ShowAsync(cancellationToken);
                progress.SetStage(TRANSITION_STAGE_TEXT);
                progress.Report(0f);

                Scene scene = await _scenesService.SwitchToAsync(
                    sceneKey, cancellationToken, sceneArgs, new RangeProgress(progress, 0f, SCENE_LOAD_SHARE));
                bootstrap = ResolveBootstrap(scene, sceneKey);

                await bootstrap.InitializeAsync(new RangeProgress(progress, SCENE_LOAD_SHARE, 1f), cancellationToken);
            }
            finally
            {
                _isRunning = false;
                await _loadingScreen.HideAsync(cancellationToken);
            }

            bootstrap.Run();
        }

        private static ISceneBootstrap ResolveBootstrap(Scene scene, string sceneKey)
        {
            LifetimeScope scope = LifetimeScope.Find<LifetimeScope>(scene);

            if (scope == null || scope.Container == null)
                throw new InvalidOperationException(
                    $"Scene {sceneKey}: no built LifetimeScope found — scope missing or its build failed");

            return scope.Container.Resolve<ISceneBootstrap>();
        }
    }
}
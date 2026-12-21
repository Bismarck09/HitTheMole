using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Progress;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection
{
    public sealed class LevelSelectionContentPresenter : Presenter<LevelSelectionContentView>
    {
        private const string LEVEL_VIEW_ADDRESS = "UI/LevelView";
        private const float LEVEL_APPEAR_STAGGER = 0.12f;

        private readonly ConfigsProviderService _configs;
        private readonly PlayerProgressService _playerProgress;
        private readonly GameNavigation _gameNavigation;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;

        private readonly List<LevelPresenter> _levelPresenters = new List<LevelPresenter>();

        private bool _isSwitching;

        public LevelSelectionContentPresenter(
            ConfigsProviderService configs,
            PlayerProgressService playerProgress,
            GameNavigation gameNavigation,
            IViewFactory viewFactory,
            IPresenterFactory presenterFactory)
            : base(viewFactory)
        {
            _configs = configs;
            _playerProgress = playerProgress;
            _gameNavigation = gameNavigation;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        protected override async UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            IReadOnlyList<LevelDefinition> levels = _configs.GetConfig<LevelsCatalog>().Levels;

            for (int i = 0; i < levels.Count; i++)
            {
                int levelNumber = i + 1;

                LevelView levelView = await _viewFactory.CreateAsync<LevelView>(
                    LEVEL_VIEW_ADDRESS,
                    View.LevelsContainer,
                    pool: true,
                    cancellationToken: cancellationToken);

                LevelPresenter levelPresenter = _presenterFactory.Create<LevelPresenter>(
                    levelView,
                    new LevelPresenterParams(
                        levelNumber,
                        levelNumber < _playerProgress.LevelCount,
                        levelNumber > _playerProgress.LevelCount));

                levelPresenter.Pressed += OnLevelPressed;

                AttachChild(levelPresenter);
                _levelPresenters.Add(levelPresenter);
            }
        }

        protected override UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            List<UniTask> shows = new List<UniTask>(_levelPresenters.Count);

            for (int i = 0; i < _levelPresenters.Count; i++)
                shows.Add(ShowLevelAsync(
                    _levelPresenters[i],
                    i * LEVEL_APPEAR_STAGGER,
                    cancellationToken));

            return UniTask.WhenAll(shows);
        }

        protected override void DisposeInternal()
        {
            foreach (LevelPresenter levelPresenter in _levelPresenters)
                levelPresenter.Pressed -= OnLevelPressed;

            _levelPresenters.Clear();
        }

        private async UniTask ShowLevelAsync(
            Presenter levelPresenter,
            float delay,
            CancellationToken cancellationToken)
        {
            await UniTask.Delay(
                TimeSpan.FromSeconds(delay),
                DelayType.UnscaledDeltaTime,
                cancellationToken: cancellationToken);

            await levelPresenter.ShowAsync(cancellationToken);
        }

        private void OnLevelPressed(int levelNumber)
        {
            if (_isSwitching)
                return;

            _isSwitching = true;

            foreach (LevelPresenter levelPresenter in _levelPresenters)
                levelPresenter.SetInteractable(false);

            _gameNavigation.OpenGameplay(levelNumber);
        }
    }
}

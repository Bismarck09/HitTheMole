using System;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Gameplay.Features.Level;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Common;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using _Project.Develop.Runtime.Presentation.GameplayScreen;
using _Project.Develop.Runtime.Presentation.Popups;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.GameplayScreen
{
    public class GameplayHudPresenter : Presenter<GameplayHUDView>
    {
        private const string RESULT_POPUP_ADDRESS = "UI/GameplayResultPopup";

        private readonly LevelData _levelData;
        private readonly IPopupService _popupService;

        private IDisposable _healthSubscription;
        private IDisposable _pointsSubscription;

        public GameplayHudPresenter(IViewFactory viewFactory, LevelData levelData, IPopupService popupService)
            : base(viewFactory)
        {
            _levelData = levelData;
            _popupService = popupService;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            View.SetHitTarget(_levelData.RequiredPoints);
            _healthSubscription = _levelData.RemainingHealth.Subscribe(View.Lives.SetValueAnimated);
            _pointsSubscription = _levelData.Points.Subscribe(View.Hits.SetValueAnimated);
            _levelData.OnFinished += OnFinished;

            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            _levelData.OnFinished -= OnFinished;
            _healthSubscription?.Dispose();
            _pointsSubscription?.Dispose();
        }

        private void OnFinished()
        {
            var result = new GameplayResultParams(_levelData.IsWon, _levelData.AccumulatedGold);
            ShowResultAsync(result, DisposeCancellation.Token).Forget();
        }

        private async UniTask ShowResultAsync(GameplayResultParams result, CancellationToken cancellationToken)
        {
            Presenter popup = await _popupService.ShowPopupAsync<GameplayResultPresenter>(
                RESULT_POPUP_ADDRESS, result, cancellationToken, ContentShowTiming.AfterOpen);

            if (popup != null)
                AttachChild(popup);
        }
    }
}
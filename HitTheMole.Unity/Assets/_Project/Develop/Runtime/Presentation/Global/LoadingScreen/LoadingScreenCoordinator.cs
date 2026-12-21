using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global.LoadingScreen
{
    public class LoadingScreenCoordinator : ViewCoordinatorBase, IGlobalUICoordinator, ILoadingScreen
    {
        private const string LOADING_SCREEN_ADDRESS = "UI/MainLoadingScreen";

        private readonly UIRoot _uiRoot;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;
        private readonly LoadingScreenModel _model;

        private LoadingScreenPresenter _presenter;
        private State _state;
        private int _holds;

        public LoadingScreenCoordinator(
            UIRoot uiRoot,
            IViewFactory viewFactory,
            IPresenterFactory presenterFactory,
            LoadingScreenModel model)
        {
            _uiRoot = uiRoot;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
            _model = model;
        }

        public async UniTask ShowAsync(CancellationToken cancellationToken)
        {
            _holds++;
            Reconcile();

            await UniTask.WaitUntil(() => _state == State.Shown, cancellationToken: cancellationToken);
        }

        public async UniTask HideAsync(CancellationToken cancellationToken)
        {
            if (_holds == 0)
                throw new InvalidOperationException("Loading screen is hidden more times than shown");

            _holds--;
            Reconcile();

            await UniTask.WaitUntil(() => _holds > 0 || _state == State.Hidden, cancellationToken: cancellationToken);
        }

        private void Reconcile()
        {
            if (_state == State.Showing || _state == State.Hiding)
                return;

            if (_holds > 0 && _state == State.Hidden)
                ShowInternalAsync(ScopeCancellation).Forget();
            else if (_holds == 0 && _state == State.Shown)
                HideInternalAsync(ScopeCancellation).Forget();
        }

        private async UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            _state = State.Showing;
            _uiRoot.LoadingBackdrop.SetActive(true);
            _model.Reset();

            LoadingScreenView view = await _viewFactory.CreateAsync<LoadingScreenView>(
                LOADING_SCREEN_ADDRESS,
                _uiRoot.LoadingScreenLayer,
                pool: true,
                cancellationToken: cancellationToken);

            _presenter = _presenterFactory.Create<LoadingScreenPresenter>(view, new LoadingScreenPresenterParams(_model));
            _presenter.DisposingStarted += OnPresenterDisposingStarted;
            AttachChild(_presenter);

            await _presenter.InitializeAndShowAsync(cancellationToken);

            _state = State.Shown;
            Reconcile();
        }

        private async UniTask HideInternalAsync(CancellationToken cancellationToken)
        {
            _state = State.Hiding;
            _uiRoot.LoadingBackdrop.SetActive(false);

            if (_presenter != null)
                await _presenter.HideAndDisposeAsync(cancellationToken);

            _state = State.Hidden;
            Reconcile();
        }

        private void OnPresenterDisposingStarted(Presenter presenter)
        {
            presenter.DisposingStarted -= OnPresenterDisposingStarted;
            _presenter = null;
        }

        private enum State
        {
            Hidden,
            Showing,
            Shown,
            Hiding,
        }
    }
}
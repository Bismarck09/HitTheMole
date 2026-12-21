using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters
{
    public abstract class Presenter : IDisposable
    {
        public event Action<Presenter> DisposingStarted;
        
        private readonly IViewFactory _viewFactory;
        private readonly CancellationTokenSource _disposeCancellation = new();
        private readonly List<Presenter> _childPresenters = new();

        private IView _view;
        private CancellationTokenSource _showSkipCancellation;

        private PresenterState _state = PresenterState.NotInitialized;
        
        public CancellationTokenSource DisposeCancellation => _disposeCancellation;

        public Presenter(IViewFactory viewFactory)
        {
            _viewFactory = viewFactory;
        }

        public void AttachChild(Presenter presenter)
        {
            _childPresenters.Add(presenter);
            presenter.DisposingStarted += OnChildDisposingStarted;
        }

        public void AttachTo(Presenter presenter)
            => presenter.AttachChild(this);

        public async UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            if (_view == null)
                throw new InvalidOperationException(
                    $"{GetType().Name} was not set up: presenters must be created via IPresenterFactory");

            if (_state != PresenterState.NotInitialized)
                return;

            _state = PresenterState.Initializing;
            _view.Hide();

            using CancellationTokenSource linkedCancellation = CancellationTokenSource
                .CreateLinkedTokenSource(cancellationToken, _disposeCancellation.Token);
            CancellationToken linkedToken = linkedCancellation.Token;

            try
            {
                await InitializeInternalAsync(linkedToken);

                List<UniTask> tasks = new List<UniTask>();

                foreach (Presenter childPresenter in _childPresenters)
                    tasks.Add(childPresenter.InitializeAsync(linkedToken));

                await UniTask.WhenAll(tasks);

                OnInitialized();

                _state = PresenterState.Initialized;
            }
            catch
            {
                if (_state == PresenterState.Initializing)
                    _state = PresenterState.NotInitialized;

                throw;
            }
        }

        public async UniTask ShowAsync(CancellationToken cancellationToken)
        {
            if (_state != PresenterState.Initialized && _state != PresenterState.Hidden)
                return;

            PresenterState stateBeforeShow = _state;

            _showSkipCancellation?.Dispose();
            _showSkipCancellation = new CancellationTokenSource();

            _state = PresenterState.Showing;

            _view.Show();

            using CancellationTokenSource linkedCancellation = CancellationTokenSource
                .CreateLinkedTokenSource(cancellationToken, _disposeCancellation.Token, _showSkipCancellation.Token);
            CancellationToken linkedToken = linkedCancellation.Token;

            try
            {
                await ShowInternalAsync(linkedToken);

                List<UniTask> tasks = new List<UniTask>();

                foreach (Presenter childPresenter in _childPresenters)
                    tasks.Add(childPresenter.ShowAsync(linkedToken));

                await UniTask.WhenAll(tasks);

                _state = PresenterState.Shown;
            }
            catch (OperationCanceledException) when (IsShowSkipRequested(cancellationToken))
            {
                if (_state == PresenterState.Showing)
                    _state = PresenterState.Shown;
            }
            catch
            {
                if (_state == PresenterState.Showing)
                    _state = stateBeforeShow;

                throw;
            }
        }

        public async UniTask InitializeAndShowAsync(CancellationToken cancellationToken)
        {
            await InitializeAsync(cancellationToken);
            await ShowAsync(cancellationToken);
        }

        public async UniTask HideAsync(CancellationToken cancellationToken)
        {
            if (_state == PresenterState.Showing)
            {
                _showSkipCancellation.Cancel();
                await UniTask.WaitUntil(() => _state != PresenterState.Showing, cancellationToken: cancellationToken);
            }

            if (_state != PresenterState.Shown)
                return;

            _state = PresenterState.Hiding;

            using CancellationTokenSource linkedCancellation = CancellationTokenSource
                .CreateLinkedTokenSource(cancellationToken, _disposeCancellation.Token);
            CancellationToken linkedToken = linkedCancellation.Token;

            try
            {
                await HideInternalAsync(linkedToken);

                List<UniTask> tasks = new List<UniTask>();

                foreach (Presenter childPresenter in _childPresenters)
                    tasks.Add(childPresenter.HideAsync(linkedToken));

                await UniTask.WhenAll(tasks);

                _view.Hide();

                _state = PresenterState.Hidden;
            }
            catch
            {
                if (_state == PresenterState.Hiding)
                    _state = PresenterState.Shown;

                throw;
            }
        }

        public async UniTask HideAndDisposeAsync(CancellationToken cancellationToken)
        {
            await HideAsync(cancellationToken);
            Dispose();
        }

        public void Dispose()
        {
            if (_state == PresenterState.Disposing || _state == PresenterState.Disposed)
                return;

            _state = PresenterState.Disposing;

            try
            {
                _disposeCancellation.Cancel();
                DisposingStarted?.Invoke(this);

                DisposeInternal();

                foreach (Presenter childPresenter in new List<Presenter>(_childPresenters))
                    childPresenter.Dispose();
            }
            finally
            {
                _viewFactory.Release(_view);

                foreach (Presenter childPresenter in _childPresenters)
                    childPresenter.DisposingStarted -= OnChildDisposingStarted;

                _childPresenters.Clear();
                _disposeCancellation.Dispose();
                _showSkipCancellation?.Dispose();

                _state = PresenterState.Disposed;
            }
        }

        public void Setup(IView view, IPresenterParams presenterParams)
        {
            _view = view;
            OnSetup(view, presenterParams);
        }

        protected virtual UniTask InitializeInternalAsync(CancellationToken cancellationToken)
            => UniTask.CompletedTask;

        protected virtual UniTask ShowInternalAsync(CancellationToken cancellationToken)
            => UniTask.CompletedTask;

        protected virtual UniTask HideInternalAsync(CancellationToken cancellationToken)
            => UniTask.CompletedTask;

        protected virtual void DisposeInternal()
        {
        }

        protected virtual void OnInitialized()
        {
        }

        protected virtual void OnSetup(IView view, IPresenterParams presenterParams)
        {
        }

        private bool IsShowSkipRequested(CancellationToken showCancellationToken)
            => _showSkipCancellation.IsCancellationRequested
               && showCancellationToken.IsCancellationRequested == false
               && _disposeCancellation.IsCancellationRequested == false;

        private void OnChildDisposingStarted(Presenter childPresenter)
        {
            childPresenter.DisposingStarted -= OnChildDisposingStarted;
            _childPresenters.Remove(childPresenter);
        }
    }

    public abstract class Presenter<TView> : Presenter
        where TView : class, IView
    {
        protected Presenter(IViewFactory viewFactory)
            : base(viewFactory)
        {
        }

        protected TView View { get; private set; }

        protected override void OnSetup(IView view, IPresenterParams presenterParams)
        {
            View = (TView)view;
        }
    }

    public abstract class Presenter<TView, TParams> : Presenter<TView>
        where TView : class, IView
        where TParams : class, IPresenterParams
    {
        protected Presenter(IViewFactory viewFactory)
            : base(viewFactory)
        {
        }

        protected TParams Params { get; private set; }

        protected override void OnSetup(IView view, IPresenterParams presenterParams)
        {
            base.OnSetup(view, presenterParams);

            if (presenterParams == null)
                throw new InvalidOperationException(
                    $"{GetType().Name} requires {typeof(TParams).Name}, but no params were passed to Create");

            Params = (TParams)presenterParams;
        }
    }
}
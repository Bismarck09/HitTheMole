using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using _Project.Develop.Runtime.Utils.Extensions;
using Cysharp.Threading.Tasks;
using PrimeTween;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public sealed class PopupPresenter : Presenter<PopupView, PopupPresenterParams>
    {
        private Sequence _currentAnimation;

        public PopupPresenter(IViewFactory viewFactory)
            : base(viewFactory)
        {
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            Params.ContentPresenter.DisposingStarted += OnContentDisposingStarted;
            View.CloseRequested += OnCloseRequested;
            return UniTask.CompletedTask;
        }

        protected override async UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            View.SetCloseInteractable(true);

            switch (Params.ContentShowTiming)
            {
                case ContentShowTiming.WithOpen:
                    _currentAnimation = View.BuildOpenAnimation();

                    await UniTask.WhenAll(
                        Params.ContentPresenter.ShowAsync(cancellationToken),
                        _currentAnimation.ToUniTask(completeOnCancel: true, cancellationToken));
                    break;

                case ContentShowTiming.AfterOpen:
                    _currentAnimation = View.BuildOpenAnimation();
                    await _currentAnimation.ToUniTask(completeOnCancel: true, cancellationToken);

                    await Params.ContentPresenter.ShowAsync(cancellationToken);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(Params.ContentShowTiming), Params.ContentShowTiming, null);
            }
        }

        protected override async UniTask HideInternalAsync(CancellationToken cancellationToken)
        {
            View.SetCloseInteractable(false);

            _currentAnimation = View.BuildCloseAnimation();
            await _currentAnimation.ToUniTask(cancellationToken: cancellationToken);
        }

        protected override void DisposeInternal()
        {
            Params.ContentPresenter.DisposingStarted -= OnContentDisposingStarted;
            View.CloseRequested -= OnCloseRequested;

            if (_currentAnimation.isAlive)
                _currentAnimation.Complete();
        }

        private void OnContentDisposingStarted(Presenter contentPresenter)
        {
            contentPresenter.DisposingStarted -= OnContentDisposingStarted;
            HideAndDisposeAsync(CancellationToken.None).Forget();
        }

        private void OnCloseRequested()
        {
            View.SetCloseInteractable(false);
            HideAndDisposeAsync(CancellationToken.None).Forget();
        }
    }
}

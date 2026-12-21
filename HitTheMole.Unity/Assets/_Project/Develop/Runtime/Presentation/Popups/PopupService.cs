using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public sealed class PopupService : IPopupService, IDisposable
    {
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;
        private readonly UIRoot _uiRoot;
        private readonly Dictionary<Type, PopupPresenter> _activePopups = new Dictionary<Type, PopupPresenter>();

        public PopupService(IViewFactory viewFactory, IPresenterFactory presenterFactory, UIRoot uiRoot)
        {
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
            _uiRoot = uiRoot;
        }

        public UniTask<Presenter> ShowPopupAsync<TContentPresenter>(
            string popupAddress,
            IPresenterParams presenterParams = null,
            CancellationToken cancellationToken = default,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
            where TContentPresenter : Presenter
        {
            return ShowPopupInternalAsync<TContentPresenter>(
                popupAddress, _uiRoot.PopupLayer, presenterParams, contentShowTiming, cancellationToken);
        }

        public UniTask<Presenter> ShowErrorPopupAsync<TContentPresenter>(
            string popupAddress,
            IPresenterParams presenterParams = null,
            CancellationToken cancellationToken = default,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
            where TContentPresenter : Presenter
        {
            return ShowPopupInternalAsync<TContentPresenter>(
                popupAddress, _uiRoot.ErrorPopupLayer, presenterParams, contentShowTiming, cancellationToken);
        }

        public void Dispose()
        {
            if (Application.exitCancellationToken.IsCancellationRequested)
                return;

            foreach (PopupPresenter popupPresenter in new List<PopupPresenter>(_activePopups.Values))
                popupPresenter?.Dispose();

            _activePopups.Clear();
        }

        private async UniTask<Presenter> ShowPopupInternalAsync<TContentPresenter>(
            string popupAddress,
            Transform layer,
            IPresenterParams presenterParams,
            ContentShowTiming contentShowTiming,
            CancellationToken cancellationToken)
            where TContentPresenter : Presenter
        {
            Type contentKey = typeof(TContentPresenter);

            if (_activePopups.TryAdd(contentKey, null) == false)
                return null;

            PopupView popupView = null;
            TContentPresenter contentPresenter = null;
            PopupPresenter popupPresenter = null;

            try
            {
                popupView = await _viewFactory.CreateAsync<PopupView>(
                    popupAddress, layer, pool: false, cancellationToken);

                contentPresenter = _presenterFactory.Create<TContentPresenter>(popupView.ContentView, presenterParams);
                popupPresenter = _presenterFactory.Create<PopupPresenter>(
                    popupView, new PopupPresenterParams(contentPresenter, contentShowTiming));

                contentPresenter.AttachTo(popupPresenter);
                _activePopups[contentKey] = popupPresenter;
                SubscribeContentKeyRelease(contentKey, popupPresenter);

                await popupPresenter.InitializeAndShowAsync(cancellationToken);

                return popupPresenter;
            }
            catch
            {
                CleanupFailedShow(contentKey, popupView, contentPresenter, popupPresenter);
                throw;
            }
        }

        private void SubscribeContentKeyRelease(Type contentKey, PopupPresenter popupPresenter)
        {
            void OnDisposingStarted(Presenter presenter)
            {
                presenter.DisposingStarted -= OnDisposingStarted;
                _activePopups.Remove(contentKey);
            }

            popupPresenter.DisposingStarted += OnDisposingStarted;
        }

        private void CleanupFailedShow(Type contentKey, PopupView popupView,
            Presenter contentPresenter, PopupPresenter popupPresenter)
        {
            if (popupPresenter != null)
            {
                popupPresenter.Dispose();
                return;
            }

            if (contentPresenter != null)
                contentPresenter.Dispose();

            if (popupView != null)
                _viewFactory.Release(popupView);

            _activePopups.Remove(contentKey);
        }
    }
}

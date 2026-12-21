using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public interface IPopupService
    {
        UniTask<Presenter> ShowPopupAsync<TContentPresenter>(
            string popupAddress,
            IPresenterParams presenterParams = null,
            CancellationToken cancellationToken = default,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
            where TContentPresenter : Presenter;

        UniTask<Presenter> ShowErrorPopupAsync<TContentPresenter>(
            string popupAddress,
            IPresenterParams presenterParams = null,
            CancellationToken cancellationToken = default,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
            where TContentPresenter : Presenter;
    }
}


using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public sealed class PopupPresenterParams : IPresenterParams
    {
        public readonly Presenter ContentPresenter;
        public readonly ContentShowTiming ContentShowTiming;

        public PopupPresenterParams(Presenter contentPresenter,
            ContentShowTiming contentShowTiming = ContentShowTiming.WithOpen)
        {
            ContentPresenter = contentPresenter;
            ContentShowTiming = contentShowTiming;
        }
    }
}

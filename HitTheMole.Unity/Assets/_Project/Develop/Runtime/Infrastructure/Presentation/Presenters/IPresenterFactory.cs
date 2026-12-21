using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters
{
    public interface IPresenterFactory
    {
        TPresenter Create<TPresenter>(IView view, IPresenterParams presenterParams = null)
            where TPresenter : Presenter;
    }
}
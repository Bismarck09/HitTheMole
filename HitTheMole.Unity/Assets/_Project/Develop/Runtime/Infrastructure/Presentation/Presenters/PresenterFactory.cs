using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using VContainer;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters
{
    public class PresenterFactory : IPresenterFactory
    {
        private readonly IObjectResolver _resolver;

        public PresenterFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public TPresenter Create<TPresenter>(IView view, IPresenterParams presenterParams = null)
            where TPresenter : Presenter
        {
            TPresenter presenter = _resolver.Resolve<TPresenter>();
            presenter.Setup(view, presenterParams);

            return presenter;
        }
    }
}
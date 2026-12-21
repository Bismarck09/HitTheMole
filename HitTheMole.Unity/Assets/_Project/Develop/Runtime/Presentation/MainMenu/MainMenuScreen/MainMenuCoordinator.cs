using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu
{
    public sealed class MainMenuCoordinator : ViewCoordinatorBase, IMainMenuUICoordinator
    {
        private const string MAIN_MENU_SCREEN_ADDRESS = "UI/MainMenuScreenView";

        private readonly UIRoot _uiRoot;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;

        public MainMenuCoordinator(UIRoot uiRoot, IViewFactory viewFactory, IPresenterFactory presenterFactory)
        {
            _uiRoot = uiRoot;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        public override async UniTask BootstrapAsync(CancellationToken cancellationToken)
        {
            MainMenuScreenView view = await _viewFactory.CreateAsync<MainMenuScreenView>(MAIN_MENU_SCREEN_ADDRESS, _uiRoot.HudLayer, 
                cancellationToken: cancellationToken);

            MainMenuScreenPresenter presenter = _presenterFactory.Create<MainMenuScreenPresenter>(view);

            AttachChild(presenter);

            await presenter.InitializeAndShowAsync(cancellationToken);
        }
    }
}
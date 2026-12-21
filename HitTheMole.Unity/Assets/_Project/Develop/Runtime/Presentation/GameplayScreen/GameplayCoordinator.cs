using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Common;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.GameplayScreen
{
    public class GameplayCoordinator : ViewCoordinatorBase, IGameplayUICoordinator
    {
        private const string HUD_ADDRESS = "UI/GameplayHudView";

        private readonly UIRoot _uiRoot;
        private readonly IViewFactory _viewFactory;
        private readonly IPresenterFactory _presenterFactory;

        public GameplayCoordinator(UIRoot uiRoot, IViewFactory viewFactory, IPresenterFactory presenterFactory)
        {
            _uiRoot = uiRoot;
            _viewFactory = viewFactory;
            _presenterFactory = presenterFactory;
        }

        public override async UniTask BootstrapAsync(CancellationToken cancellationToken)
        {
            GameplayHUDView view = await _viewFactory.CreateAsync<GameplayHUDView>(
                HUD_ADDRESS, _uiRoot.HudLayer, cancellationToken: cancellationToken);

            GameplayHudPresenter presenter = _presenterFactory.Create<GameplayHudPresenter>(view);
            AttachChild(presenter);
            await presenter.InitializeAndShowAsync(cancellationToken);
        }
    }
}
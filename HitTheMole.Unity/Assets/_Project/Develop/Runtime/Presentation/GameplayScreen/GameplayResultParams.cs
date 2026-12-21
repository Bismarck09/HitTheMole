using System.Threading;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Presentation.GameplayScreen
{
    public sealed class GameplayResultParams : IPresenterParams
    {
        public bool IsWon { get; }
        public int EarnedGold { get; }

        public GameplayResultParams(bool isWon, int earnedGold)
        {
            IsWon = isWon;
            EarnedGold = earnedGold;
        }
    }

    public sealed class GameplayResultPresenter : Presenter<GameplayResultView, GameplayResultParams>
    {
        private readonly GameNavigation _navigation;
        private readonly GameplayInputSceneArgs _args;
        private bool _isLeaving;

        public GameplayResultPresenter(IViewFactory viewFactory, GameNavigation navigation, GameplayInputSceneArgs args)
            : base(viewFactory)
        {
            _navigation = navigation;
            _args = args;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            View.SetResult(Params.IsWon, Params.EarnedGold);
            View.MenuButton.Pressed += OpenMenu;
            View.RetryButton.Pressed += Retry;
            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            View.MenuButton.Pressed -= OpenMenu;
            View.RetryButton.Pressed -= Retry;
        }

        private void OpenMenu()
        {
            if (TryBeginTransition())
                _navigation.OpenMainMenu();
        }

        private void Retry()
        {
            if (TryBeginTransition())
                _navigation.OpenGameplay(_args.Level);
        }

        private bool TryBeginTransition()
        {
            if (_isLeaving)
                return false;

            _isLeaving = true;
            View.SetButtonsInteractable(false);
            return true;
        }
    }
}
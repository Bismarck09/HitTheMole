using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection;
using _Project.Develop.Runtime.Presentation.MainMenu.Wallet;
using _Project.Develop.Runtime.Presentation.Popups;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu
{
    public class MainMenuScreenPresenter : Presenter<MainMenuScreenView>
    {
        private const string LEVEL_SELECTION_POPUP_ADDRESS = "UI/LevelSelectionPopup";

        private readonly IPopupService _popupService;
        private readonly IPresenterFactory _presenterFactory;

        public MainMenuScreenPresenter(
            IPopupService popupService,
            IViewFactory viewFactory,
            IPresenterFactory presenterFactory)
            : base(viewFactory)
        {
            _popupService = popupService;
            _presenterFactory = presenterFactory;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            View.PlayButton.Pressed += OnPlayPressed;

            AttachChild(_presenterFactory.Create<MetaWalletPresenter>(View.Wallet));

            return UniTask.CompletedTask;
        }

        protected override UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            View.SetInteractable(true);

            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            View.PlayButton.Pressed -= OnPlayPressed;
        }

        private void OnPlayPressed() =>
            ShowPopupAsync<LevelSelectionContentPresenter>(LEVEL_SELECTION_POPUP_ADDRESS).Forget();

        private async UniTask ShowPopupAsync<TContentPresenter>(string address)
            where TContentPresenter : Presenter
        {
            Presenter popupPresenter = await _popupService.ShowPopupAsync<TContentPresenter>(
                address,
                cancellationToken: DisposeCancellation.Token);

            if (popupPresenter != null)
                AttachChild(popupPresenter);
        }
    }
}
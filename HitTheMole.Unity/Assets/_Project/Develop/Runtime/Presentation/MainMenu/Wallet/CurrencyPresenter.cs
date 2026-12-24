using System;
using System.Threading;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using _Project.Develop.Runtime.Presentation.Economy.Configs;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Presentation.MainMenu.Wallet
{
    public sealed class CurrencyPresenter : Presenter<ResourceView, CurrencyPresenterParams>
    {
        private readonly CurrencyPresentationProvider _currencyPresentation;

        private IDisposable _amountSubscription;

        public CurrencyPresenter(
            CurrencyPresentationProvider currencyPresentation,
            IViewFactory viewFactory)
            : base(viewFactory)
        {
            _currencyPresentation = currencyPresentation;
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            View.SetIcon(_currencyPresentation.GetIcon(Params.Currency));

            _amountSubscription = Params.Amount.Subscribe(OnAmountChanged);

            return UniTask.CompletedTask;
        }

        protected override void DisposeInternal()
        {
            _amountSubscription?.Dispose();
        }

        private void OnAmountChanged(int amount) => View.SetAmountAnimated(amount);
    }
}

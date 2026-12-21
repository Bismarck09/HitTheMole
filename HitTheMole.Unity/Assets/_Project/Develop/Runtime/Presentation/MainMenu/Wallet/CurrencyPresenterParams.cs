using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Utils.Reactive;

namespace _Project.Develop.Runtime.Presentation.MainMenu.Wallet
{
    public sealed class CurrencyPresenterParams : IPresenterParams
    {
        public readonly CurrencyId Currency;
        public readonly IReadOnlyReactiveProperty<int> Amount;

        public CurrencyPresenterParams(CurrencyId currency, IReadOnlyReactiveProperty<int> amount)
        {
            Currency = currency;
            Amount = amount;
        }
    }
}

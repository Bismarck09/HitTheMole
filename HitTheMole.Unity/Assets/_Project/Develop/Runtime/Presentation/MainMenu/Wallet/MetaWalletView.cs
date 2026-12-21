using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.MainMenu.Wallet
{
    public class MetaWalletView : ViewBase
    {
        [SerializeField] private Transform _currencyContainer;

        public Transform CurrencyContainer => _currencyContainer;
    }
}

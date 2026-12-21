using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.DataProviders;
using _Project.Develop.Runtime.Meta.SaveData;
using _Project.Develop.Runtime.Utils.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.Economy
{
    public sealed class WalletService : IDataHandler<PlayerData>
    {
        private readonly Dictionary<CurrencyId, ReactiveProperty<int>> _amounts = new();
        private readonly ConfigsProviderService _providerService;

        public IReadOnlyCollection<CurrencyId> Currencies => _amounts.Keys;
        
        public WalletService(ConfigsProviderService providerService)
        {
            ResetAmounts();
            
            _providerService = providerService;

            foreach (CurrencyId currency in Enum.GetValues(typeof(CurrencyId)))
                _amounts[currency] = new ReactiveProperty<int>();
        }

        public IReadOnlyReactiveProperty<int> Get(CurrencyId currency) => _amounts[currency];

        public bool CanAfford(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);

            return Get(currency).Value >= amount;
        }

        public void Add(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);

            _amounts[currency].Value += amount;
        }

        public void Spend(CurrencyId currency, int amount)
        {
            if (TrySpend(currency, amount) == false)
                throw new InvalidOperationException($"Not enough {currency}: {Get(currency)} < {amount}");
        }

        public bool TrySpend(CurrencyId currency, int amount)
        {
            if (CanAfford(currency, amount) == false)
                return false;

            _amounts[currency].Value -= amount;

            return true;
        }

        private static void ValidateAmount(int amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        }

        public void ReadFrom(PlayerData data)
        {
            ResetAmounts();

            WalletData wallet = data.Wallet ?? InitializeAmounts();
            
            foreach (KeyValuePair<CurrencyId, int> saved in wallet.Amounts)
                _amounts[saved.Key].Value = Mathf.Max(0, saved.Value);
        }

        public void WriteTo(PlayerData data)
        {
            WalletData wallet = new WalletData();

            foreach (KeyValuePair<CurrencyId, ReactiveProperty<int>> amount in _amounts)
                wallet.Amounts[amount.Key] = amount.Value.Value;

            data.Wallet = wallet;
        }
        
        private void ResetAmounts()
        {
            foreach (ReactiveProperty<int> amount in _amounts.Values)
                amount.Value = 0;
        }

        private WalletData InitializeAmounts()
        {
            WalletData wallet = new WalletData();
            
            int startingGold = _providerService.GetConfig<MapDataConfig>().StartingGold;
            Add(CurrencyId.Gold, startingGold);
            
            return wallet;
        }
    }
}

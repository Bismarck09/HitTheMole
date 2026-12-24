using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Economy;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime.Presentation.Economy.Configs
{
    [CreateAssetMenu(fileName = "CurrencyPresentationCatalog", menuName = "Configs/CurrencyPresentationCatalog")]
    public class CurrencyPresentationCatalog : ScriptableObject
    {
        [SerializeField] private List<Entry> _entries = new List<Entry>();

        public AssetReferenceSprite GetIcon(CurrencyId currency)
        {
            foreach (Entry entry in _entries)
            {
                if (entry.Currency == currency)
                    return entry.Icon;
            }

            throw new ArgumentException($"Catalog '{name}': no icon for currency '{currency}'.");
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            HashSet<CurrencyId> currencies = new HashSet<CurrencyId>();

            foreach (Entry entry in _entries)
            {
                if (currencies.Add(entry.Currency) == false)
                    Debug.LogError($"Catalog '{name}': duplicate currency '{entry.Currency}'.", this);

                if (entry.Icon == null || entry.Icon.RuntimeKeyIsValid() == false)
                    Debug.LogError($"Catalog '{name}': icon is not set for currency '{entry.Currency}'.", this);
            }

            foreach (CurrencyId currency in Enum.GetValues(typeof(CurrencyId)))
            {
                if (currencies.Contains(currency) == false)
                    Debug.LogError($"Catalog '{name}': currency '{currency}' is not covered.", this);
            }
        }
#endif

        [Serializable]
        private struct Entry
        {
            public CurrencyId Currency;
            public AssetReferenceSprite Icon;
        }
    }
}
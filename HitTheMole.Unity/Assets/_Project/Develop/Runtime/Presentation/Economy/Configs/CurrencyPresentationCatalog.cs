using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Economy;
using UnityEngine;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Economy.Configs
{
    [CreateAssetMenu(fileName = "CurrencyPresentationCatalog", menuName = "Configs/CurrencyPresentationCatalog")]
    public class CurrencyPresentationCatalog : ScriptableObject
    {
        [SerializeField] private List<Entry> _entries = new();

        public Sprite GetIcon(CurrencyId currency)
        {
            foreach (Entry entry in _entries)
            {
                if (entry.Currency == currency)
                    return entry.Icon;
            }
            
            throw new ArgumentException($"Catalog '{name}': no icon for currency '{currency}'.");
        }
    }

    [Serializable]
    public struct Entry
    {
        public CurrencyId Currency;
        public Sprite Icon;
    }
}
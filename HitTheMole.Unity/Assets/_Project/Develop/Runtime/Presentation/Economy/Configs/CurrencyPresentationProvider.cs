using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure.AssetsLoader;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Economy;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime.Presentation.Economy.Configs
{
    public sealed class CurrencyPresentationProvider : IDisposable
    {
        private readonly ConfigsProviderService _configs;
        private readonly IAssetsLoader _assetsLoader;

        private readonly Dictionary<CurrencyId, Sprite> _icons = new Dictionary<CurrencyId, Sprite>();
        private readonly List<AssetReferenceSprite> _loadedIcons = new List<AssetReferenceSprite>();

        public CurrencyPresentationProvider(ConfigsProviderService configs, IAssetsLoader assetsLoader)
        {
            _configs = configs;
            _assetsLoader = assetsLoader;
        }

        public async UniTask LoadIconsAsync(CancellationToken cancellationToken)
        {
            CurrencyPresentationCatalog catalog = _configs.GetConfig<CurrencyPresentationCatalog>();

            foreach (CurrencyId currency in Enum.GetValues(typeof(CurrencyId)))
            {
                AssetReferenceSprite icon = catalog.GetIcon(currency);

                _icons[currency] = await _assetsLoader.LoadAsync<Sprite>(icon, cancellationToken);
                _loadedIcons.Add(icon);
            }
        }

        public Sprite GetIcon(CurrencyId currency)
        {
            if (_icons.TryGetValue(currency, out Sprite icon) == false)
                throw new InvalidOperationException(
                    $"Icon for currency '{currency}' is not loaded: load icons before asking for them.");

            return icon;
        }

        public void Dispose()
        {
            foreach (AssetReferenceSprite icon in _loadedIcons)
                _assetsLoader.Release<Sprite>(icon);

            _loadedIcons.Clear();
            _icons.Clear();
        }
    }
}

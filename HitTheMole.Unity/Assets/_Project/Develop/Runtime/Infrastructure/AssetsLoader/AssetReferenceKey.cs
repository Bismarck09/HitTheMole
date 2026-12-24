using System;
using UnityEngine.AddressableAssets;

namespace _Project.Develop.Runtime.Infrastructure.AssetsLoader
{
    internal static class AssetReferenceKey
    {
        public static string Get(AssetReference reference)
        {
            if (reference == null || reference.RuntimeKeyIsValid() == false)
                throw new ArgumentException("Asset reference is not set.", nameof(reference));

            return (string)reference.RuntimeKey;
        }
    }
}
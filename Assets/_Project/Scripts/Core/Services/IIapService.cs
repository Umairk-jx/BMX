using System;

namespace BMX.Core.Services
{
    /// <summary>D23: in-app purchases on the Settings popup (Remove Ads, Restore Purchase). SDK chosen later.</summary>
    public interface IIapService
    {
        bool AdsRemoved { get; }

        /// <summary>Raised when <see cref="AdsRemoved"/> changes.</summary>
        event Action Changed;

        /// <summary>Buys Remove Ads; <paramref name="onResult"/> gets true on success.</summary>
        void RemoveAds(Action<bool> onResult);

        /// <summary>Restores earlier purchases; <paramref name="onResult"/> gets true when the request completed.</summary>
        void Restore(Action<bool> onResult);
    }
}

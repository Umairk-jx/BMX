using System;
using BMX.Core.Save;
using BMX.Core.Services;
using UnityEngine;

namespace BMX.App.Services
{
    /// <summary>D23 stand-in until an IAP SDK is chosen: Remove Ads always succeeds and is kept in the save data.</summary>
    public sealed class EditorFakeIap : IIapService
    {
        private readonly SaveData _data;
        private readonly Action _save;

        /// <param name="save">Called after a purchase changes the data (GameRoot saves at once).</param>
        public EditorFakeIap(SaveData data, Action save)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _save = save;
        }

        public bool AdsRemoved => _data.AdsRemoved;

        public event Action Changed;

        public void RemoveAds(Action<bool> onResult)
        {
            Debug.Log($"{nameof(EditorFakeIap)}: Remove Ads purchased.");
            if (!_data.AdsRemoved)
            {
                _data.AdsRemoved = true;
                _save?.Invoke();
                Changed?.Invoke();
            }

            onResult?.Invoke(true);
        }

        public void Restore(Action<bool> onResult)
        {
            Debug.Log($"{nameof(EditorFakeIap)}: Restore (nothing to restore beyond the save data).");
            onResult?.Invoke(true);
        }
    }
}

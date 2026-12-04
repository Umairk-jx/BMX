using System;
using BMX.Core.Services;
using UnityEngine;

namespace BMX.App.Services
{
    /// <summary>D23 stand-in until an ads SDK is chosen: answers at once with success, or failure while the toggle says so.</summary>
    public sealed class EditorFakeAds : IAdsService
    {
        private readonly Func<bool> _fail;

        /// <param name="fail">Read on every request (GameRoot's "Fake Ads Fail" toggle); null = always succeed.</param>
        public EditorFakeAds(Func<bool> fail)
        {
            _fail = fail;
        }

        public void ShowRewarded(RewardedPlacement placement, Action<bool> onResult)
        {
            bool rewarded = _fail == null || !_fail();
            Debug.Log($"{nameof(EditorFakeAds)}: rewarded '{placement}' → {(rewarded ? "rewarded" : "failed")}.");
            onResult?.Invoke(rewarded);
        }
    }
}

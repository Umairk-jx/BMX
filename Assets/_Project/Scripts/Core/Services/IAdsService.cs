using System;

namespace BMX.Core.Services
{
    /// <summary>D23: rewarded ads (2x coins on Level Complete, Revive on Level Fail). SDK chosen later.</summary>
    public interface IAdsService
    {
        /// <summary>Plays a rewarded ad; <paramref name="onResult"/> gets true only when the reward was earned.</summary>
        void ShowRewarded(RewardedPlacement placement, Action<bool> onResult);
    }
}

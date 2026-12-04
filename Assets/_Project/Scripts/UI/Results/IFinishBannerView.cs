using System;

namespace BMX.UI.Results
{
    public interface IFinishBannerView
    {
        /// <summary>Raised once the banner has played for its full duration (time to open Results).</summary>
        event Action Completed;
        void Show(int position, int racerCount);
        void Hide();
    }
}

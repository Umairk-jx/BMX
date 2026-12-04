using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    public interface IResultsView
    {
        event Action RestartRequested;
        event Action NextRequested;
        event Action MenuRequested;

        /// <summary>Shows or hides the app-flow buttons (Menu, Next).</summary>
        void SetNavigation(bool menu, bool next);

        void Show(int position, int racerCount, float raceTime, int coins, int stunts, int knockouts);

        /// <summary>Coin breakdown (finish reward, clean-stunt bonus, knockout coins, collected); called right after <see cref="Show"/>.</summary>
        void ShowRewards(RaceRewards rewards);
        void Hide();
    }
}

using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    public interface IResultsView
    {
        event Action RestartRequested;
        event Action NextRequested;
        event Action MenuRequested;
        /// <summary>G3: 2x Coins pressed (rewarded ad).</summary>
        event Action DoubleCoinsRequested;
        /// <summary>G3: No thanks pressed (shown a few seconds after the panel opens).</summary>
        event Action NoThanksRequested;

        /// <summary>2x Coins button: hidden, or shown and (not) pressable while an ad plays.</summary>
        void SetDoubleCoins(bool visible, bool interactable);

        /// <summary>New coin stack total (after 2x); replays the bounce.</summary>
        void SetCoinsTotal(int coins);

        /// <summary>Shows or hides the app-flow buttons (Menu, Next).</summary>
        void SetNavigation(bool menu, bool next);

        void Show(int position, int racerCount, float raceTime, int coins, int stunts, int knockouts);

        /// <summary>Coin breakdown (finish reward, clean-stunt bonus, knockout coins, collected); called right after <see cref="Show"/>.</summary>
        void ShowRewards(RaceRewards rewards);
        void Hide();
    }
}

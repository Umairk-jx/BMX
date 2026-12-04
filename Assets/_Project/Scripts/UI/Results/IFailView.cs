using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    public interface IFailView
    {
        /// <summary>Retry (restart the level).</summary>
        event Action RestartRequested;
        /// <summary>G4: Revive pressed (rewarded ad).</summary>
        event Action ReviveRequested;
        /// <summary>G4: No thanks pressed (costs a life).</summary>
        event Action NoThanksRequested;
        /// <summary>G4: Home pressed.</summary>
        event Action HomeRequested;
        /// <summary>G4: the broken-heart animation finished.</summary>
        event Action LifeLostShown;

        /// <summary>Opens on the first step: header + icon by reason, stats, Revive (see <see cref="SetRevive"/>), No thanks.</summary>
        void Show(RaceFailReason reason, int coinsLost, int stunts, int knockouts);

        void SetRevive(bool visible, bool interactable);

        /// <summary>Hides Revive / No thanks and plays the broken heart with the lives left; raises <see cref="LifeLostShown"/> when done.</summary>
        void ShowLifeLost(int livesLeft);

        /// <summary>Final step: Retry and / or Home.</summary>
        void ShowEndChoices(bool retry, bool home);

        void Hide();
    }
}

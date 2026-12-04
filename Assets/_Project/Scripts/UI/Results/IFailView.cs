using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    public interface IFailView
    {
        event Action RestartRequested;
        void Show(RaceFailReason reason, int coinsLost, int stunts, int knockouts);
        void Hide();
    }
}

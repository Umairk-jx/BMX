using System;

namespace BMX.UI.Hud
{
    /// <summary>G2 race status part of the Gameplay HUD: level progress, race timer (D24), Pause button and the tutorial hint.</summary>
    public interface IHudRaceView
    {
        event Action PauseClicked;

        /// <summary>Level progress 0–1 (player distance / finish distance).</summary>
        void SetProgress(float normalized);
        /// <summary>Hidden when the level has no time limit.</summary>
        void SetTimerVisible(bool visible);
        /// <summary>Whole seconds left, shown as m:ss.</summary>
        void SetTimer(int secondsLeft);
        void SetPauseEnabled(bool enabled);
        void ShowHint(string text);
        void HideHint();
    }
}

using System;

namespace BMX.UI.Pause
{
    /// <summary>G5 pause popup content: Resume, Restart, Home.</summary>
    public interface IPauseView
    {
        event Action ResumeRequested;
        event Action RestartRequested;
        event Action HomeRequested;

        /// <summary>Home is hidden when the race runs standalone (no app flow).</summary>
        void SetHomeVisible(bool visible);
    }
}

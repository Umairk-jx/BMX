using System;

namespace BMX.UI.Intro
{
    public interface IIntroView
    {
        /// <summary>Start button pressed or the screen tapped while the panel is shown.</summary>
        event Action StartRequested;
        void Show();
        void FadeOut();
    }
}

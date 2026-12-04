using System;
using BMX.Gameplay.Race;
using BMX.UI.Popups;

namespace BMX.UI.Pause
{
    /// <summary>
    /// G5: <see cref="RequestPause"/> (HUD Pause button, app focus loss) pauses game time and opens the popup — only while Racing.
    /// Closing the popup in any way (Resume, device back, Restart, Home) resumes time first (D21); Restart then restarts the race,
    /// Home goes to Main (standalone: restarts). A race reset or disposal never leaves the game paused.
    /// </summary>
    public sealed class PausePresenter : IDisposable
    {
        private readonly IPauseView _view;
        private readonly PopupStack _popups;
        private readonly IPopup _popup;
        private readonly IRacePause _pause;
        private readonly RaceEvents _events;
        private readonly Action _restart;
        private readonly IAppNavigator _navigator;
        private bool _racing;
        private bool _disposed;

        public PausePresenter(IPauseView view, PopupStack popups, IPopup popup, IRacePause pause, RaceEvents events, Action restart,
            IAppNavigator navigator, bool racing)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _popups = popups ?? throw new ArgumentNullException(nameof(popups));
            _popup = popup ?? throw new ArgumentNullException(nameof(popup));
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _restart = restart ?? throw new ArgumentNullException(nameof(restart));
            _navigator = navigator;
            _racing = racing;

            _view.ResumeRequested += OnResumeRequested;
            _view.RestartRequested += OnRestartRequested;
            _view.HomeRequested += OnHomeRequested;
            _popups.Closed += OnPopupClosed;
            _events.RaceStarted += OnRacing;
            _events.Revived += OnRacing;
            _events.RaceFinished += OnRaceFinished;
            _events.RaceFailed += OnRaceFailed;
            _events.RaceReset += OnRaceReset;
            _view.SetHomeVisible(_navigator != null);
        }

        /// <summary>Pauses and opens the popup; ignored outside Racing or when already paused.</summary>
        public void RequestPause()
        {
            if (_disposed || !_racing || _pause.IsPaused) return;

            _pause.Pause();
            _popups.Open(_popup);
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _view.ResumeRequested -= OnResumeRequested;
            _view.RestartRequested -= OnRestartRequested;
            _view.HomeRequested -= OnHomeRequested;
            _popups.Closed -= OnPopupClosed;
            _events.RaceStarted -= OnRacing;
            _events.Revived -= OnRacing;
            _events.RaceFinished -= OnRaceFinished;
            _events.RaceFailed -= OnRaceFailed;
            _events.RaceReset -= OnRaceReset;
            _pause.Resume();
        }

        private void Close()
        {
            if (!_popups.Close(_popup)) _pause.Resume();
        }

        private void OnPopupClosed(IPopup popup)
        {
            if (popup == _popup) _pause.Resume();
        }

        private void OnResumeRequested() => Close();

        private void OnRestartRequested()
        {
            Close();
            _restart();
        }

        private void OnHomeRequested()
        {
            Close();
            if (_navigator != null) _navigator.GoToMenu();
            else _restart();
        }

        private void OnRacing() => _racing = true;

        private void OnRaceFinished(RaceResult result) => _racing = false;

        private void OnRaceFailed(RaceFailReason reason) => _racing = false;

        private void OnRaceReset()
        {
            _racing = false;
            Close();
        }
    }
}

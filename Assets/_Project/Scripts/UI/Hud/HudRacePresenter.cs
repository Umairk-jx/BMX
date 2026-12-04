using System;
using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.UI.Hud
{
    /// <summary>
    /// G2: level progress (one write per HUD tick, skipped by the view when unchanged), race timer from
    /// <see cref="RaceEvents.TimeChanged"/> (hidden when the level has no limit), Pause (Racing only → <see cref="PauseRequested"/>)
    /// and the tutorial hint for the first seconds of Racing.
    /// </summary>
    public sealed class HudRacePresenter : IDisposable
    {
        private readonly IHudRaceView _view;
        private readonly RaceSession _session;
        private readonly RaceEvents _events;
        private readonly IRacer _player;
        private readonly float _finishDistance;
        private readonly string _hint;
        private readonly float _hintSeconds;
        private float _hintLeft;
        private bool _racing;
        private bool _disposed;

        /// <param name="hint">Tutorial hint text; null or empty = no hint (not a tutorial level).</param>
        public HudRacePresenter(IHudRaceView view, RaceSession session, RaceEvents events, IRacer player, float finishDistance,
            string hint, float hintSeconds, bool racing)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _finishDistance = finishDistance;
            _hint = hint;
            _hintSeconds = hintSeconds;

            _events.RaceReset += OnRaceReset;
            _events.RaceStarted += OnRaceStarted;
            _events.RaceFinished += OnRaceFinished;
            _events.RaceFailed += OnRaceFailed;
            _events.Revived += OnRevived;
            _events.TimeChanged += OnTimeChanged;
            _view.PauseClicked += OnPauseClicked;

            ShowTimer();
            _view.HideHint();
            SetRacing(racing);
            Tick(0f);
        }

        /// <summary>The player pressed Pause while racing (G5 opens the pause popup).</summary>
        public event Action PauseRequested;

        public bool HasHint => !string.IsNullOrEmpty(_hint) && _hintSeconds > 0f;

        /// <summary>Once per HUD frame with game delta time: progress and the hint countdown.</summary>
        public void Tick(float deltaTime)
        {
            _view.SetProgress(_finishDistance > 0f ? Mathf.Clamp01(_player.Distance / _finishDistance) : 0f);
            if (_hintLeft <= 0f) return;

            _hintLeft -= deltaTime;
            if (_hintLeft <= 0f) _view.HideHint();
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _events.RaceReset -= OnRaceReset;
            _events.RaceStarted -= OnRaceStarted;
            _events.RaceFinished -= OnRaceFinished;
            _events.RaceFailed -= OnRaceFailed;
            _events.Revived -= OnRevived;
            _events.TimeChanged -= OnTimeChanged;
            _view.PauseClicked -= OnPauseClicked;
        }

        private void ShowTimer()
        {
            _view.SetTimerVisible(_session.HasTimeLimit);
            if (_session.HasTimeLimit) _view.SetTimer(_session.SecondsLeft);
        }

        private void SetRacing(bool racing)
        {
            _racing = racing;
            _view.SetPauseEnabled(racing);
        }

        private void EndHint()
        {
            _hintLeft = 0f;
            _view.HideHint();
        }

        private void OnRaceReset()
        {
            SetRacing(false);
            EndHint();
            ShowTimer();
        }

        private void OnRaceStarted()
        {
            SetRacing(true);
            if (!HasHint) return;

            _hintLeft = _hintSeconds;
            _view.ShowHint(_hint);
        }

        private void OnRaceFinished(RaceResult result) => OnRaceEnded();

        private void OnRaceFailed(RaceFailReason reason) => OnRaceEnded();

        private void OnRaceEnded()
        {
            SetRacing(false);
            EndHint();
        }

        private void OnRevived() => SetRacing(true);

        private void OnTimeChanged(int secondsLeft)
        {
            _view.SetTimerVisible(true);
            _view.SetTimer(secondsLeft);
        }

        private void OnPauseClicked()
        {
            if (_racing) PauseRequested?.Invoke();
        }
    }
}

using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    /// <summary>Shows the fail screen on RaceFailed (forfeited run coins, stunts, knockouts), hides on RaceReset, forwards Restart.</summary>
    public sealed class FailPresenter : IDisposable
    {
        private readonly IFailView _view;
        private readonly RaceEvents _events;
        private readonly RaceSession _session;
        private readonly Action _restart;

        public FailPresenter(IFailView view, RaceEvents events, RaceSession session, Action restart)
        {
            _view = view;
            _events = events;
            _session = session;
            _restart = restart;

            _events.RaceFailed += OnRaceFailed;
            _events.RaceReset += OnRaceReset;
            _view.RestartRequested += OnRestartRequested;
            _view.Hide();
        }

        public void Dispose()
        {
            _events.RaceFailed -= OnRaceFailed;
            _events.RaceReset -= OnRaceReset;
            _view.RestartRequested -= OnRestartRequested;
        }

        private void OnRaceFailed(RaceFailReason reason) =>
            _view.Show(reason, _session.RunCoins, _session.Stunts, _session.Knockouts);

        private void OnRaceReset() => _view.Hide();

        private void OnRestartRequested() => _restart();
    }
}

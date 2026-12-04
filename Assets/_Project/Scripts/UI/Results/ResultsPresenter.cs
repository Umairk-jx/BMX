using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Results
{
    /// <summary>
    /// RaceFinished → "FINISH / position" banner; when the banner completes → Results (banked coins, stunts, knockouts).
    /// RaceReset hides both and drops a pending result; Restart is forwarded; Next / Menu go through the app navigator (hidden when null).
    /// </summary>
    public sealed class ResultsPresenter : IDisposable
    {
        private readonly IResultsView _view;
        private readonly IFinishBannerView _banner;
        private readonly RaceEvents _events;
        private readonly RaceSession _session;
        private readonly Action _restart;
        private readonly IAppNavigator _navigator;
        private RaceResult _result;
        private bool _pending;

        public ResultsPresenter(IResultsView view, IFinishBannerView banner, RaceEvents events, RaceSession session, Action restart,
            IAppNavigator navigator = null)
        {
            _view = view;
            _banner = banner;
            _events = events;
            _session = session;
            _restart = restart;
            _navigator = navigator;

            _events.RaceFinished += OnRaceFinished;
            _events.RaceReset += OnRaceReset;
            _banner.Completed += OnBannerCompleted;
            _view.RestartRequested += OnRestartRequested;
            _view.NextRequested += OnNextRequested;
            _view.MenuRequested += OnMenuRequested;
            _banner.Hide();
            _view.Hide();
        }

        public void Dispose()
        {
            _events.RaceFinished -= OnRaceFinished;
            _events.RaceReset -= OnRaceReset;
            _banner.Completed -= OnBannerCompleted;
            _view.RestartRequested -= OnRestartRequested;
            _view.NextRequested -= OnNextRequested;
            _view.MenuRequested -= OnMenuRequested;
        }

        private void OnRaceFinished(RaceResult result)
        {
            _result = result;
            _pending = true;
            _banner.Show(result.Position, result.RacerCount);
        }

        private void OnBannerCompleted()
        {
            if (!_pending) return;

            _pending = false;
            _view.SetNavigation(_navigator != null, _navigator != null && _navigator.HasNextLevel);
            _view.Show(_result.Position, _result.RacerCount, _result.RaceTime, _result.BankedCoins, _session.Stunts, _session.Knockouts);
            _view.ShowRewards(_result.Rewards);
        }

        private void OnRaceReset()
        {
            _pending = false;
            _banner.Hide();
            _view.Hide();
        }

        private void OnRestartRequested() => _restart();

        private void OnNextRequested() => _navigator?.StartNextRace();

        private void OnMenuRequested() => _navigator?.GoToMenu();
    }
}

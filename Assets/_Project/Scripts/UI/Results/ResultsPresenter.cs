using System;
using BMX.Core.Services;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;

namespace BMX.UI.Results
{
    /// <summary>
    /// RaceFinished → "FINISH / position" banner; when the banner completes → Results (banked coins, stunts, knockouts).
    /// RaceReset hides both and drops a pending result; Restart is forwarded; Next / Menu go through the app navigator (hidden when null).
    /// G3: 2x Coins plays a rewarded ad and, when earned, adds the banked coins to the wallet once more (button then hidden; an ad that
    /// ends after a restart is ignored). No thanks → next level, else Main, else (standalone) restart.
    /// </summary>
    public sealed class ResultsPresenter : IDisposable
    {
        private readonly IResultsView _view;
        private readonly IFinishBannerView _banner;
        private readonly RaceEvents _events;
        private readonly RaceSession _session;
        private readonly Action _restart;
        private readonly IAppNavigator _navigator;
        private readonly IAdsService _ads;
        private readonly IWallet _wallet;
        private readonly Action<bool> _onDoubleCoinsResult;
        private RaceResult _result;
        private bool _pending;
        private bool _shown;
        private bool _doubled;
        private bool _adPlaying;
        private int _run;
        private int _adRun;

        public ResultsPresenter(IResultsView view, IFinishBannerView banner, RaceEvents events, RaceSession session, Action restart,
            IAppNavigator navigator = null, IAdsService ads = null, IWallet wallet = null)
        {
            _ads = ads;
            _wallet = wallet;
            _onDoubleCoinsResult = OnDoubleCoinsResult;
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
            _view.DoubleCoinsRequested += OnDoubleCoinsRequested;
            _view.NoThanksRequested += OnNoThanksRequested;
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
            _view.DoubleCoinsRequested -= OnDoubleCoinsRequested;
            _view.NoThanksRequested -= OnNoThanksRequested;
            _run++; // an ad still playing reports into nothing
        }

        private bool CanDouble => _shown && !_doubled && _ads != null && _wallet != null && _result.BankedCoins > 0;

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
            _shown = true;
            _doubled = false;
            _adPlaying = false;
            _view.SetNavigation(_navigator != null, _navigator != null && _navigator.HasNextLevel);
            _view.Show(_result.Position, _result.RacerCount, _result.RaceTime, _result.BankedCoins, _session.Stunts, _session.Knockouts);
            _view.ShowRewards(_result.Rewards);
            _view.SetDoubleCoins(CanDouble, true);
        }

        private void OnDoubleCoinsRequested()
        {
            if (_adPlaying || !CanDouble) return;

            _adPlaying = true;
            _adRun = _run;
            _view.SetDoubleCoins(true, false);
            _ads.ShowRewarded(RewardedPlacement.DoubleCoins, _onDoubleCoinsResult);
        }

        private void OnDoubleCoinsResult(bool rewarded)
        {
            if (_adRun != _run) return; // restarted or left while the ad played

            _adPlaying = false;
            if (!rewarded || !CanDouble)
            {
                _view.SetDoubleCoins(CanDouble, true);
                return;
            }

            _doubled = true;
            _wallet.Add(_result.BankedCoins);
            _view.SetDoubleCoins(false, false);
            _view.SetCoinsTotal(_result.BankedCoins * 2);
        }

        private void OnNoThanksRequested()
        {
            if (_navigator == null) _restart();
            else if (_navigator.HasNextLevel) _navigator.StartNextRace();
            else _navigator.GoToMenu();
        }

        private void OnRaceReset()
        {
            _run++;
            _shown = false;
            _adPlaying = false;
            _pending = false;
            _banner.Hide();
            _view.Hide();
        }

        private void OnRestartRequested() => _restart();

        private void OnNextRequested() => _navigator?.StartNextRace();

        private void OnMenuRequested() => _navigator?.GoToMenu();
    }
}

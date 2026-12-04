using System;
using BMX.Core.Services;
using BMX.Gameplay.Race;
using BMX.Meta.Lives;

namespace BMX.UI.Results
{
    /// <summary>
    /// Level Fail (G4): shows the reason, forfeited run coins, stunts and knockouts on RaceFailed; hides on RaceReset and Revived.
    /// Revive (only while the race can revive and ads exist) → rewarded ad → <see cref="IRevivable.Revive"/>; an ad that ends after a
    /// restart is ignored. No thanks → one life consumed (D25) with the broken-heart step → Retry (lives left) and / or Home.
    /// Standalone (no lives / navigator): No thanks goes straight to Retry.
    /// </summary>
    public sealed class FailPresenter : IDisposable
    {
        private readonly IFailView _view;
        private readonly RaceEvents _events;
        private readonly RaceSession _session;
        private readonly Action _restart;
        private readonly IRevivable _revivable;
        private readonly IAppNavigator _navigator;
        private readonly IAdsService _ads;
        private readonly ILives _lives;
        private readonly Action<bool> _onReviveResult;
        private bool _shown;
        private bool _decided;
        private bool _adPlaying;
        private int _run;
        private int _adRun;

        public FailPresenter(IFailView view, RaceEvents events, RaceSession session, Action restart, IRevivable revivable = null,
            IAppNavigator navigator = null, IAdsService ads = null, ILives lives = null)
        {
            _view = view;
            _events = events;
            _session = session;
            _restart = restart;
            _revivable = revivable;
            _navigator = navigator;
            _ads = ads;
            _lives = lives;
            _onReviveResult = OnReviveResult;

            _events.RaceFailed += OnRaceFailed;
            _events.RaceReset += OnRaceReset;
            _events.Revived += OnRevived;
            _view.RestartRequested += OnRestartRequested;
            _view.ReviveRequested += OnReviveRequested;
            _view.NoThanksRequested += OnNoThanksRequested;
            _view.HomeRequested += OnHomeRequested;
            _view.LifeLostShown += OnLifeLostShown;
            _view.Hide();
        }

        public void Dispose()
        {
            _run++;
            _events.RaceFailed -= OnRaceFailed;
            _events.RaceReset -= OnRaceReset;
            _events.Revived -= OnRevived;
            _view.RestartRequested -= OnRestartRequested;
            _view.ReviveRequested -= OnReviveRequested;
            _view.NoThanksRequested -= OnNoThanksRequested;
            _view.HomeRequested -= OnHomeRequested;
            _view.LifeLostShown -= OnLifeLostShown;
        }

        private bool CanRevive => _shown && !_decided && _ads != null && _revivable != null && _revivable.CanRevive;

        private void OnRaceFailed(RaceFailReason reason)
        {
            _shown = true;
            _decided = false;
            _adPlaying = false;
            _view.Show(reason, _session.RunCoins, _session.Stunts, _session.Knockouts);
            _view.SetRevive(CanRevive, true);
        }

        private void OnReviveRequested()
        {
            if (_adPlaying || !CanRevive) return;

            _adPlaying = true;
            _adRun = _run;
            _view.SetRevive(true, false);
            _ads.ShowRewarded(RewardedPlacement.Revive, _onReviveResult);
        }

        private void OnReviveResult(bool rewarded)
        {
            if (_adRun != _run) return; // restarted or left while the ad played

            _adPlaying = false;
            if (rewarded && CanRevive && _revivable.Revive()) return; // Revived hides the panel

            _view.SetRevive(CanRevive, true);
        }

        private void OnNoThanksRequested()
        {
            if (!_shown || _decided || _adPlaying) return;

            _decided = true;
            _view.SetRevive(false, false);
            if (_lives == null)
            {
                ShowEndChoices();
                return;
            }

            if (_lives.Consume()) _view.ShowLifeLost(_lives.Current);
            else ShowEndChoices();
        }

        private void OnLifeLostShown()
        {
            if (_shown && _decided) ShowEndChoices();
        }

        private void ShowEndChoices()
        {
            bool retry = _lives == null || _lives.Current > 0;
            bool home = _navigator != null;
            _view.ShowEndChoices(retry || !home, home);
        }

        private void OnRestartRequested() => _restart();

        private void OnHomeRequested()
        {
            if (_navigator != null) _navigator.GoToMenu();
            else _restart();
        }

        private void OnRevived()
        {
            _run++;
            _shown = false;
            _view.Hide();
        }

        private void OnRaceReset()
        {
            _run++;
            _shown = false;
            _adPlaying = false;
            _view.Hide();
        }
    }
}

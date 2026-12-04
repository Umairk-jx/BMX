using BMX.Core.Audio;
using BMX.Gameplay.Race;
using BMX.UI.Airtime;
using BMX.UI.Effects;
using BMX.UI.Popups;
using UnityEngine;

namespace BMX.UI.Hud
{
    /// <summary>Binds the HUD when the race installer has built the race (no execution-order dependency).</summary>
    public sealed class HudBinder : MonoBehaviour
    {
        [SerializeField] private RaceInstaller _race;
        [SerializeField] private HudView _view;
        [SerializeField] private CoinFlyer _coinFlyer;
        [SerializeField] private KnockoutPopupView _knockoutPopups;
        [SerializeField] private KnockoutFeedbackSettings _knockoutFeedback;
        [SerializeField] private StuntFeedbackSettings _stuntFeedback;
        [SerializeField] private SfxPlayer _sfx;
        [SerializeField] private AirtimeCueView _airtimeCue;
        [SerializeField] private EffectTimersView _effectTimers;

        private HudPresenter _presenter;
        private AirtimeCuePresenter _airtime;
        private KnockoutFeedbackPresenter _knockout;
        private StuntFeedbackPresenter _stunts;
        private EffectTimersPresenter _effects;
        private HudRacePresenter _raceStatus;

        /// <summary>G2: Pause pressed while racing; the pause popup (G5) listens here.</summary>
        public event System.Action PauseRequested;

        private void Start()
        {
            if (_race.IsBuilt) Bind();
            else _race.Built += Bind;
        }

        private void Update()
        {
            _effects?.Tick();
            _raceStatus?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_race != null) _race.Built -= Bind;
            _presenter?.Dispose();
            _knockout?.Dispose();
            _stunts?.Dispose();
            _airtime?.Dispose();
            _effects?.Dispose();
            if (_raceStatus == null) return;

            _raceStatus.PauseRequested -= OnPauseRequested;
            _raceStatus.Dispose();
        }

        private void Bind()
        {
            _race.Built -= Bind;
            _presenter = new HudPresenter(_view, _race.Session, _race.PlayerBike.Nitro, _race.Events, _coinFlyer, _race.Positions, _race.PlayerBike);
            _knockout = new KnockoutFeedbackPresenter(_knockoutPopups, _sfx, _race.Events, _knockoutFeedback);
            _stunts = new StuntFeedbackPresenter(_knockoutPopups, _sfx, _race.Events, _stuntFeedback, _race.PlayerBike.transform);
            _airtimeCue.SetTarget(_race.PlayerBike.transform);
            _airtime = new AirtimeCuePresenter(_airtimeCue, _race.Events);
            _effects = new EffectTimersPresenter(_effectTimers, _race.PlayerBike.Effects);
            if (_race.Race.Phase == RacePhase.Intro) _view.SetVisible(false);

            LevelDefinition level = _race.Level;
            bool tutorial = level != null && level.IsTutorial;
            _raceStatus = new HudRacePresenter(_view, _race.Session, _race.Events, _race.PlayerBike, _race.Race.FinishDistance,
                tutorial ? level.TutorialHint : null, tutorial ? level.TutorialHintSeconds : 0f, _race.Race.Phase == RacePhase.Racing);
            _raceStatus.PauseRequested += OnPauseRequested;
        }

        private void OnPauseRequested() => PauseRequested?.Invoke();
    }
}

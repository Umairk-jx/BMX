using System;
using System.Collections.Generic;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Knockout;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;

namespace BMX.Gameplay.Race
{
    /// <summary>Owns the <see cref="RaceStateMachine"/>, holds/releases all racers and feeds it player events. Ticked by the scene installer.</summary>
    public sealed class RaceController : IDisposable, IRevivable
    {
        private readonly RaceStateMachine _states;
        private readonly List<Racer> _racers;
        private readonly KnockoutController _knockouts;
        private readonly float _respawnDelay;
        private readonly IBoundary _boundary;
        private readonly bool _returnToTrack;
        private readonly IReadOnlyList<int> _finishRewards;
        private readonly int _cleanStuntBonus;
        private readonly ReviveRule _revive = new ReviveRule();
        private readonly float _reviveBackoff;
        private readonly float _reviveGrace;
        private readonly float _outOfTimeReviveBonus;
        private bool _playerAirborne;

        public RaceController(
            IReadOnlyList<Racer> racers, RaceSession session, RaceEvents events, PositionTracker positions,
            RaceSettings settings, KnockoutSettings knockoutSettings, float finishDistance, IBoundary boundary, bool returnToTrack,
            IReadOnlyList<int> finishRewards = null, int cleanStuntBonus = 0, float timeLimit = 0f)
        {
            _boundary = boundary ?? throw new ArgumentNullException(nameof(boundary));
            _returnToTrack = returnToTrack;
            _finishRewards = finishRewards;
            _cleanStuntBonus = cleanStuntBonus;
            if (knockoutSettings == null) throw new ArgumentNullException(nameof(knockoutSettings));
            if (racers == null) throw new ArgumentNullException(nameof(racers));
            Session = session ?? throw new ArgumentNullException(nameof(session));
            Session.SetTimeLimit(timeLimit);
            Events = events ?? throw new ArgumentNullException(nameof(events));
            Positions = positions ?? throw new ArgumentNullException(nameof(positions));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            _reviveBackoff = settings.ReviveBackoff;
            _reviveGrace = settings.ReviveGrace;
            _outOfTimeReviveBonus = settings.OutOfTimeReviveBonus;
            FinishDistance = finishDistance;

            _racers = new List<Racer>(racers);
            for (int i = 0; i < _racers.Count; i++)
                if (_racers[i].IsPlayer) Player = _racers[i].Bike;
            if (Player == null) throw new ArgumentException("No player racer.", nameof(racers));

            _states = new RaceStateMachine(this);
            _knockouts = new KnockoutController(_racers, Player, Session, Events, knockoutSettings);
            _respawnDelay = knockoutSettings.RespawnDelay;
            Player.Crashed += OnPlayerCrashed;
            Player.StuntStarted += OnPlayerStuntStarted;
            Player.StuntLanded += OnPlayerStuntLanded;
            Player.Effects.Started += OnPlayerEffectChanged;
            Player.Effects.Ended += OnPlayerEffectChanged;
        }

        public Bike Player { get; }
        public IReadOnlyList<Racer> Racers => _racers;
        public RaceSession Session { get; }
        public RaceEvents Events { get; }
        public PositionTracker Positions { get; }
        public float FinishDistance { get; }
        public RacePhase Phase => _states.Phase;
        public float RaceTime => _states.RaceTime;
        /// <summary>D27: true while Failed and this race's single revive is unused.</summary>
        public bool CanRevive => _revive.CanRevive(Phase);
        /// <summary>Why the race last failed (valid in Failed).</summary>
        public RaceFailReason FailReason => _states.FailReason;

        /// <summary>Puts every racer back on its grid slot. Call before <see cref="Begin"/> on a restart.</summary>
        public void ResetRacers()
        {
            for (int i = 0; i < _racers.Count; i++) _racers[i].ResetToStart();
        }

        /// <summary>Starts (or restarts) from the intro; racers stay held until <see cref="RequestStart"/>.</summary>
        public void Begin()
        {
            Positions.Reset();
            _knockouts.Reset();
            _revive.Reset();
            _playerAirborne = false;
            Events.RaiseRaceReset();
            if (Session.HasTimeLimit) Events.RaiseTimeChanged(Session.SecondsLeft);
            _states.Begin();
        }

        /// <summary>Ends the intro and releases all racers (Start button / tap). Ignored outside the intro.</summary>
        public void RequestStart() => _states.StartRacing();

        /// <summary>
        /// D27: Failed → Racing, once per race. The player respawns on the ground, centre lane, a few metres behind the fail point,
        /// with full nitro and a short obstacle grace; AI are not moved; the run reopens with its coins; Out of time adds seconds.
        /// Returns false (nothing changed) when <see cref="CanRevive"/> is false.
        /// </summary>
        public bool Revive()
        {
            if (!_revive.TryUse(Phase)) return false;

            Session.AddTime(ReviveRule.TimeBonus(_states.FailReason, _outOfTimeReviveBonus));
            Session.Reopen();
            Player.Revive(ReviveRule.RespawnDistance(_states.FailDistance, _reviveBackoff), 0f, _reviveGrace);
            _playerAirborne = false;
            _states.Revive();
            Events.RaiseRevived();
            if (Session.HasTimeLimit) Events.RaiseTimeChanged(Session.SecondsLeft);
            return true;
        }

        public void Tick(float deltaTime)
        {
            _states.Tick(deltaTime);
            UpdateRaceTime(deltaTime);
            RecoverDownedOpponents(deltaTime);
            Positions.Tick();
            UpdateAirtime();
        }

        public void Dispose()
        {
            Player.Crashed -= OnPlayerCrashed;
            Player.StuntStarted -= OnPlayerStuntStarted;
            Player.StuntLanded -= OnPlayerStuntLanded;
            Player.Effects.Started -= OnPlayerEffectChanged;
            Player.Effects.Ended -= OnPlayerEffectChanged;
        }

        internal void Finish() => _states.Finish();

        /// <summary>Reward breakdown for the player finishing at <paramref name="position"/> with this run's session.</summary>
        internal RaceRewards CalculateRewards(int position) => RewardCalculator.Calculate(
            position, _finishRewards, _cleanStuntBonus, Session.Stunts, Session.Knockouts, Session.KnockoutCoins, Session.RunCoins);

        internal void HoldAll()
        {
            for (int i = 0; i < _racers.Count; i++) _racers[i].Bike.Hold();
        }

        internal void ReleaseAll()
        {
            for (int i = 0; i < _racers.Count; i++) _racers[i].Bike.Release();
        }

        /// <summary>AI racers that reached the finish distance coast out and lock their place.</summary>
        internal void FinishArrivedOpponents()
        {
            for (int i = 0; i < _racers.Count; i++)
            {
                Racer racer = _racers[i];
                if (racer.IsPlayer || racer.Bike.Distance < FinishDistance || Positions.HasFinished(racer.Bike)) continue;

                racer.Bike.Finish();
                Positions.MarkFinished(racer.Bike);
            }
        }

        internal void ResolveContacts() => _knockouts.Tick(RaceTime);

        /// <summary>Grounded player in a fail zone at the open edge: back to the track centre, or fail (OffTrack) and fall.</summary>
        internal void CheckBoundary()
        {
            if (!Player.IsGrounded) return;

            float distance = Player.Distance;
            if (!_boundary.IsOffCourse(distance, Player.Lateral)) return;

            if (_returnToTrack)
            {
                Player.Respawn(distance, 0f);
                Events.RaiseReturnedToTrack();
                return;
            }

            _states.Fail(RaceFailReason.OffTrack);
            Player.Crash();
        }

        /// <summary>Crashed or knocked AI get back up where they stopped after the respawn delay.</summary>
        private void RecoverDownedOpponents(float deltaTime)
        {
            for (int i = 0; i < _racers.Count; i++)
            {
                Racer racer = _racers[i];
                Bike bike = racer.Bike;
                if (racer.IsPlayer || !bike.IsDown)
                {
                    racer.DownTime = 0f;
                    continue;
                }

                racer.DownTime += deltaTime;
                if (racer.DownTime < _respawnDelay) continue;

                racer.DownTime = 0f;
                bike.Respawn(bike.Distance, bike.Lateral);
            }
        }

        private void OnPlayerCrashed() => _states.Fail(RaceFailReason.Crashed);

        /// <summary>D24: game time in Racing only; whole-second TimeChanged, Out of time fail at the limit.</summary>
        private void UpdateRaceTime(float deltaTime)
        {
            RaceTimeStep step = Session.AdvanceRaceTime(Phase, deltaTime);
            if (step == RaceTimeStep.None) return;

            Events.RaiseTimeChanged(Session.SecondsLeft);
            if (step == RaceTimeStep.Expired) _states.Fail(RaceFailReason.OutOfTime);
        }

        /// <summary>Feeds the airtime cue while the player is airborne, plus one remaining = 0 update on touchdown.</summary>
        private void UpdateAirtime()
        {
            if (Player.IsAirborne)
            {
                _playerAirborne = true;
                StuntController stunts = Player.Stunts;
                float remaining = Player.AirtimeRemaining;
                bool atRisk = AirtimeRisk.IsAtRisk(remaining, stunts.Current, stunts.Elapsed);
                Events.RaiseAirtimeUpdated(remaining, stunts.Progress, atRisk);
            }
            else if (_playerAirborne)
            {
                _playerAirborne = false;
                Events.RaiseAirtimeUpdated(0f, 0f, false);
            }
        }

        /// <summary>×2 pickup → session stunt score multiplier while the effect lasts.</summary>
        private void OnPlayerEffectChanged(ActiveEffectId id)
        {
            if (id != ActiveEffectId.ScoreMultiplier) return;

            ActiveEffects effects = Player.Effects;
            Session.SetScoreMultiplier(effects.IsActive(id) ? (int)(effects.Value(id) + 0.5f) : 1);
        }

        private void OnPlayerStuntStarted(IStunt stunt, RampJump jump) => Events.RaiseStuntStarted(stunt, jump);

        /// <summary>Clean only: score (× multiplier) and coins go to the run while it is open.</summary>
        private void OnPlayerStuntLanded(LandingResult result, IStunt stunt)
        {
            int score = 0;
            int coins = 0;
            if (result == LandingResult.Clean && Session.IsOpen)
            {
                score = Session.AddStunt(stunt.Score, stunt.Coins);
                coins = stunt.Coins;
            }

            Events.RaiseStuntLanded(new StuntLanding(stunt.Id, result, score, coins));
        }
    }
}

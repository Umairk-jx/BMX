using System;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.UI.Hud
{
    /// <summary>
    /// Pushes run coins and nitro state to the view only when the model raises Changed.
    /// Collected coins fly to the counter first: the shown count excludes coins still in flight and pops when they land.
    /// </summary>
    public sealed class HudPresenter : IDisposable
    {
        private readonly IHudView _view;
        private readonly RaceSession _session;
        private readonly NitroTank _nitro;
        private readonly RaceEvents _events;
        private readonly ICoinFlyer _flyer;
        private readonly PositionTracker _positions;
        private readonly IRacer _player;
        private int _inFlight;
        private bool _disposed;

        public HudPresenter(
            IHudView view, RaceSession session, NitroTank nitro, RaceEvents events, ICoinFlyer flyer, PositionTracker positions, IRacer player)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _nitro = nitro ?? throw new ArgumentNullException(nameof(nitro));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _flyer = flyer ?? throw new ArgumentNullException(nameof(flyer));
            _positions = positions ?? throw new ArgumentNullException(nameof(positions));
            _player = player ?? throw new ArgumentNullException(nameof(player));

            _positions.PositionChanged += OnPositionChanged;
            _view.SetPosition(_positions.PositionOf(_player), _positions.Count, false);
            _session.Changed += OnCoinsChanged;
            _nitro.Changed += OnNitroChanged;
            _events.CoinCollected += OnCoinCollected;
            _events.RaceReset += OnRaceReset;
            _events.IntroStarted += OnIntroStarted;
            _events.RaceStarted += OnRaceStarted;
            _flyer.Arrived += OnCoinArrived;
            OnCoinsChanged();
            OnNitroChanged();
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _positions.PositionChanged -= OnPositionChanged;
            _session.Changed -= OnCoinsChanged;
            _nitro.Changed -= OnNitroChanged;
            _events.CoinCollected -= OnCoinCollected;
            _events.RaceReset -= OnRaceReset;
            _events.IntroStarted -= OnIntroStarted;
            _events.RaceStarted -= OnRaceStarted;
            _flyer.Arrived -= OnCoinArrived;
        }

        private void OnPositionChanged(IRacer racer, int position)
        {
            if (ReferenceEquals(racer, _player)) _view.SetPosition(position, _positions.Count, true);
        }

        private void OnIntroStarted() => _view.SetVisible(false);

        private void OnRaceStarted() => _view.SetVisible(true);

        private void OnCoinsChanged() => _view.SetCoins(Mathf.Max(0, _session.RunCoins - _inFlight));

        private void OnNitroChanged() => _view.SetNitro(_nitro.Normalized, _nitro.IsBoosting);

        private void OnCoinCollected(Vector3 worldPosition, int amount)
        {
            _inFlight += amount;
            OnCoinsChanged();
            _flyer.Launch(worldPosition, amount);
        }

        private void OnCoinArrived(int amount)
        {
            _inFlight = Mathf.Max(0, _inFlight - amount);
            OnCoinsChanged();
            _view.PopCoins();
        }

        private void OnRaceReset()
        {
            _flyer.CancelAll();
            _inFlight = 0;
            OnCoinsChanged();
        }
    }
}

using System;
using BMX.Gameplay.Pickups;

namespace BMX.UI.Effects
{
    /// <summary>Active-effect icons: shown/hidden on Started/Ended; fills of active effects refreshed by <see cref="Tick"/> (one HUD tick).</summary>
    public sealed class EffectTimersPresenter : IDisposable
    {
        private readonly IEffectTimersView _view;
        private readonly ActiveEffects _effects;
        private readonly bool[] _active = new bool[ActiveEffects.Count];
        private bool _disposed;

        public EffectTimersPresenter(IEffectTimersView view, ActiveEffects effects)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _effects = effects ?? throw new ArgumentNullException(nameof(effects));

            for (int i = 0; i < ActiveEffects.Count; i++)
            {
                var id = (ActiveEffectId)i;
                if (_effects.IsActive(id)) OnStarted(id);
                else _view.SetActive(id, false);
            }

            _effects.Started += OnStarted;
            _effects.Ended += OnEnded;
        }

        public void Tick()
        {
            for (int i = 0; i < ActiveEffects.Count; i++)
            {
                if (!_active[i]) continue;

                var id = (ActiveEffectId)i;
                _view.SetFill(id, _effects.Normalized(id));
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _effects.Started -= OnStarted;
            _effects.Ended -= OnEnded;
        }

        private void OnStarted(ActiveEffectId id)
        {
            _active[(int)id] = true;
            _view.SetActive(id, true);
            _view.SetFill(id, _effects.Normalized(id));
        }

        private void OnEnded(ActiveEffectId id)
        {
            _active[(int)id] = false;
            _view.SetActive(id, false);
        }
    }
}

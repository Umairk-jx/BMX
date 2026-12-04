using System;
using BMX.Core.Audio;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Race;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BMX.UI.Popups
{
    /// <summary>On RaceEvents.Knockout shows a pooled "KNOCKOUT! +coins" popup over the victim and plays the SFX; RaceReset clears popups.</summary>
    public sealed class KnockoutFeedbackPresenter : IDisposable
    {
        private readonly IKnockoutPopupView _view;
        private readonly ISfxPlayer _sfx;
        private readonly RaceEvents _events;
        private readonly KnockoutFeedbackSettings _settings;

        public KnockoutFeedbackPresenter(IKnockoutPopupView view, ISfxPlayer sfx, RaceEvents events, KnockoutFeedbackSettings settings)
        {
            _view = view;
            _sfx = sfx;
            _events = events;
            _settings = settings;

            _events.Knockout += OnKnockout;
            _events.RaceReset += OnRaceReset;
        }

        public void Dispose()
        {
            _events.Knockout -= OnKnockout;
            _events.RaceReset -= OnRaceReset;
        }

        private void OnKnockout(Bike victim, int coins)
        {
            Vector3 position = victim.transform.position;
            _view.Show(position, coins);
            _sfx.Play(_settings.Sfx, _settings.Volume, Random.Range(_settings.PitchMin, _settings.PitchMax));
        }

        private void OnRaceReset() => _view.HideAll();
    }
}

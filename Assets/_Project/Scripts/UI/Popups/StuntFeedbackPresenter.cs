using System;
using BMX.Core.Audio;
using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BMX.UI.Popups
{
    /// <summary>On a Clean RaceEvents.StuntLanded shows a pooled "STUNT! +score" popup over the player and plays the SFX.</summary>
    public sealed class StuntFeedbackPresenter : IDisposable
    {
        private readonly IScorePopupView _view;
        private readonly ISfxPlayer _sfx;
        private readonly RaceEvents _events;
        private readonly StuntFeedbackSettings _settings;
        private readonly Transform _player;

        public StuntFeedbackPresenter(
            IScorePopupView view, ISfxPlayer sfx, RaceEvents events, StuntFeedbackSettings settings, Transform player)
        {
            _view = view;
            _sfx = sfx;
            _events = events;
            _settings = settings;
            _player = player;

            _events.StuntLanded += OnStuntLanded;
        }

        public void Dispose() => _events.StuntLanded -= OnStuntLanded;

        private void OnStuntLanded(StuntLanding landing)
        {
            if (landing.Result != LandingResult.Clean || landing.Score <= 0) return;

            Vector3 position = _player.position + Vector3.up * _settings.WorldOffset;
            _view.Show(position, _settings.FormatFor(landing.Id), landing.Score);
            _sfx.Play(_settings.Sfx, _settings.Volume, Random.Range(_settings.PitchMin, _settings.PitchMax));
        }
    }
}

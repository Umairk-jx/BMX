using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Airtime
{
    /// <summary>Shows the airtime cue while RaceEvents.AirtimeUpdated reports airtime left; hides it on touchdown (remaining ≤ 0) and race reset.</summary>
    public sealed class AirtimeCuePresenter : IDisposable
    {
        private readonly IAirtimeCueView _view;
        private readonly RaceEvents _events;
        private bool _visible;

        public AirtimeCuePresenter(IAirtimeCueView view, RaceEvents events)
        {
            _view = view;
            _events = events;

            _view.Hide();
            _events.AirtimeUpdated += OnAirtimeUpdated;
            _events.RaceReset += Hide;
        }

        public void Dispose()
        {
            _events.AirtimeUpdated -= OnAirtimeUpdated;
            _events.RaceReset -= Hide;
        }

        private void OnAirtimeUpdated(float remaining, float stuntProgress, bool atRisk)
        {
            if (remaining <= 0f)
            {
                Hide();
                return;
            }

            if (!_visible)
            {
                _visible = true;
                _view.Show();
            }

            _view.Set(remaining, stuntProgress, atRisk);
        }

        private void Hide()
        {
            _visible = false;
            _view.Hide();
        }
    }
}

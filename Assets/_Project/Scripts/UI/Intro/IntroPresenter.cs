using System;
using BMX.Gameplay.Race;

namespace BMX.UI.Intro
{
    /// <summary>D12: shows the controls panel on IntroStarted, forwards Start/tap to RequestStart, fades out on RaceStarted.</summary>
    public sealed class IntroPresenter : IDisposable
    {
        private readonly IIntroView _view;
        private readonly RaceEvents _events;
        private readonly Action _requestStart;

        public IntroPresenter(IIntroView view, RaceEvents events, Action requestStart)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _requestStart = requestStart ?? throw new ArgumentNullException(nameof(requestStart));

            _events.IntroStarted += OnIntroStarted;
            _events.RaceStarted += OnRaceStarted;
            _view.StartRequested += OnStartRequested;
        }

        public void Dispose()
        {
            _events.IntroStarted -= OnIntroStarted;
            _events.RaceStarted -= OnRaceStarted;
            _view.StartRequested -= OnStartRequested;
        }

        private void OnIntroStarted() => _view.Show();

        private void OnRaceStarted() => _view.FadeOut();

        private void OnStartRequested() => _requestStart();
    }
}

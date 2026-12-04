using System;
using BMX.Gameplay.Race;
using BMX.UI.Intro;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class IntroPresenterTests
    {
        private sealed class FakeIntroView : IIntroView
        {
            public int Shown;
            public int Faded;

            public event Action StartRequested;

            public void Show() => Shown++;
            public void FadeOut() => Faded++;
            public void Tap() => StartRequested?.Invoke();
        }

        private FakeIntroView _view;
        private RaceEvents _events;
        private IntroPresenter _presenter;
        private int _startRequests;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeIntroView();
            _events = new RaceEvents();
            _startRequests = 0;
            _presenter = new IntroPresenter(_view, _events, () => _startRequests++);
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void IntroStarted_ShowsPanel()
        {
            _events.RaiseIntroStarted();
            Assert.AreEqual(1, _view.Shown);
        }

        [Test]
        public void StartOrTap_RequestsStart()
        {
            _view.Tap();
            Assert.AreEqual(1, _startRequests);
        }

        [Test]
        public void RaceStarted_FadesPanelOut()
        {
            _events.RaiseRaceStarted();
            Assert.AreEqual(1, _view.Faded);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();
            _events.RaiseIntroStarted();
            _events.RaiseRaceStarted();
            _view.Tap();

            Assert.AreEqual(0, _view.Shown);
            Assert.AreEqual(0, _view.Faded);
            Assert.AreEqual(0, _startRequests);
        }
    }
}

using System;
using BMX.Gameplay.Race;
using BMX.UI.Hud;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class HudRacePresenterTests
    {
        private sealed class FakeRaceView : IHudRaceView
        {
            public float Progress = -1f;
            public int ProgressWrites;
            public bool TimerVisible = true;
            public int Seconds = -1;
            public int TimerWrites;
            public bool PauseEnabled = true;
            public string Hint;

            public event Action PauseClicked;

            public void SetProgress(float normalized) { Progress = normalized; ProgressWrites++; }
            public void SetTimerVisible(bool visible) => TimerVisible = visible;
            public void SetTimer(int secondsLeft) { Seconds = secondsLeft; TimerWrites++; }
            public void SetPauseEnabled(bool enabled) => PauseEnabled = enabled;
            public void ShowHint(string text) => Hint = text;
            public void HideHint() => Hint = null;
            public void ClickPause() => PauseClicked?.Invoke();
        }

        private sealed class FakeRacer : IRacer
        {
            public float Distance { get; set; }
        }

        private FakeRaceView _view;
        private RaceSession _session;
        private RaceEvents _events;
        private FakeRacer _player;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeRaceView();
            _session = new RaceSession();
            _events = new RaceEvents();
            _player = new FakeRacer();
        }

        private HudRacePresenter Create(string hint = null, float hintSeconds = 0f, bool racing = false) =>
            new HudRacePresenter(_view, _session, _events, _player, 200f, hint, hintSeconds, racing);

        [Test]
        public void Tick_ProgressIsDistanceOverFinish_Clamped()
        {
            using HudRacePresenter presenter = Create();
            _player.Distance = 50f;
            presenter.Tick(0.016f);
            Assert.AreEqual(0.25f, _view.Progress, 1e-5f);

            _player.Distance = 500f;
            presenter.Tick(0.016f);
            Assert.AreEqual(1f, _view.Progress);
        }

        [Test]
        public void NoTimeLimit_TimerHidden()
        {
            using HudRacePresenter presenter = Create();
            Assert.IsFalse(_view.TimerVisible);
            Assert.AreEqual(0, _view.TimerWrites);
        }

        [Test]
        public void TimeLimit_TimerShownWithSecondsLeft_UpdatedByEvent()
        {
            _session.SetTimeLimit(45f);
            using HudRacePresenter presenter = Create();
            Assert.IsTrue(_view.TimerVisible);
            Assert.AreEqual(45, _view.Seconds);

            _events.RaiseTimeChanged(44);
            Assert.AreEqual(44, _view.Seconds);
        }

        [Test]
        public void TimerNotWrittenPerTick()
        {
            _session.SetTimeLimit(45f);
            using HudRacePresenter presenter = Create();
            int writes = _view.TimerWrites;
            for (int i = 0; i < 30; i++) presenter.Tick(0.016f);
            Assert.AreEqual(writes, _view.TimerWrites);
        }

        [Test]
        public void Pause_OnlyWhileRacing()
        {
            using HudRacePresenter presenter = Create();
            int requests = 0;
            presenter.PauseRequested += () => requests++;
            Assert.IsFalse(_view.PauseEnabled);

            _view.ClickPause();
            Assert.AreEqual(0, requests);

            _events.RaiseRaceStarted();
            Assert.IsTrue(_view.PauseEnabled);
            _view.ClickPause();
            Assert.AreEqual(1, requests);

            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickPause();
            Assert.AreEqual(1, requests);
            Assert.IsFalse(_view.PauseEnabled);

            _events.RaiseRevived();
            _view.ClickPause();
            Assert.AreEqual(2, requests);
        }

        [Test]
        public void TutorialHint_ShownOnRaceStart_HiddenAfterSeconds()
        {
            using HudRacePresenter presenter = Create("Swipe to steer", 2f);
            Assert.IsNull(_view.Hint);

            _events.RaiseRaceStarted();
            Assert.AreEqual("Swipe to steer", _view.Hint);

            presenter.Tick(1.5f);
            Assert.IsNotNull(_view.Hint);
            presenter.Tick(0.6f);
            Assert.IsNull(_view.Hint);
        }

        [Test]
        public void NotTutorial_NoHint()
        {
            using HudRacePresenter presenter = Create();
            _events.RaiseRaceStarted();
            Assert.IsNull(_view.Hint);
        }

        [Test]
        public void RaceEnded_HidesHint()
        {
            using HudRacePresenter presenter = Create("Hint", 5f);
            _events.RaiseRaceStarted();
            _events.RaiseRaceFinished(default);
            Assert.IsNull(_view.Hint);
        }

        [Test]
        public void Dispose_StopsUpdates()
        {
            _session.SetTimeLimit(45f);
            HudRacePresenter presenter = Create();
            int requests = 0;
            presenter.PauseRequested += () => requests++;
            presenter.Dispose();

            _events.RaiseRaceStarted();
            _events.RaiseTimeChanged(10);
            _view.ClickPause();
            Assert.AreEqual(45, _view.Seconds);
            Assert.AreEqual(0, requests);
        }
    }
}

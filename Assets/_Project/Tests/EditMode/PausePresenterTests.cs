using System;
using BMX.Gameplay.Race;
using BMX.UI.Pause;
using BMX.UI.Popups;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class PausePresenterTests
    {
        private sealed class FakeTimeTarget : ITimeScaleTarget
        {
            public float FixedDeltaTime => 0.02f;
            public float TimeScale = 1f;
            public float Fixed = 0.02f;

            public void SetTime(float timeScale, float fixedDeltaTime)
            {
                TimeScale = timeScale;
                Fixed = fixedDeltaTime;
            }

            public void SetCameraIgnoresTimeScale(bool ignore) { }
            public void SetAudioPitch(float pitch) { }
        }

        private sealed class FakePauseView : IPauseView
        {
            public bool HomeVisible = true;

            public event Action ResumeRequested;
            public event Action RestartRequested;
            public event Action HomeRequested;

            public void SetHomeVisible(bool visible) => HomeVisible = visible;
            public void ClickResume() => ResumeRequested?.Invoke();
            public void ClickRestart() => RestartRequested?.Invoke();
            public void ClickHome() => HomeRequested?.Invoke();
        }

        private sealed class FakePopup : IPopup
        {
            public bool Visible;

            public void Show() => Visible = true;
            public void Hide() => Visible = false;
        }

        private FakeTimeTarget _time;
        private RacePause _pause;
        private FakePauseView _view;
        private FakePopup _popup;
        private PopupStack _stack;
        private RaceEvents _events;
        private int _restarts;

        [SetUp]
        public void SetUp()
        {
            _time = new FakeTimeTarget();
            _pause = new RacePause(_time, new SlowMotionController(_time));
            _view = new FakePauseView();
            _popup = new FakePopup();
            _stack = new PopupStack();
            _events = new RaceEvents();
            _restarts = 0;
        }

        private PausePresenter Create(bool racing = true, IAppNavigator navigator = null) =>
            new PausePresenter(_view, _stack, _popup, _pause, _events, () => _restarts++, navigator, racing);

        [Test]
        public void RacePause_PauseAndResume_RestoreBaseTime()
        {
            _pause.Pause();
            Assert.AreEqual(0f, _time.TimeScale);
            Assert.IsTrue(_pause.IsPaused);

            _pause.Resume();
            Assert.AreEqual(1f, _time.TimeScale);
            Assert.AreEqual(0.02f, _time.Fixed, 1e-6f);
            Assert.IsFalse(_pause.IsPaused);
        }

        [Test]
        public void RequestPause_WhileRacing_PausesAndOpensPopup()
        {
            using PausePresenter presenter = Create();
            presenter.RequestPause();

            Assert.AreEqual(0f, _time.TimeScale);
            Assert.IsTrue(_popup.Visible);
            Assert.AreSame(_popup, _stack.Top);
        }

        [Test]
        public void RequestPause_NotRacing_Ignored()
        {
            using PausePresenter presenter = Create(racing: false);
            presenter.RequestPause();
            Assert.AreEqual(1f, _time.TimeScale);
            Assert.IsFalse(_stack.IsOpen);

            _events.RaiseRaceStarted();
            presenter.RequestPause();
            Assert.IsTrue(_stack.IsOpen);
        }

        [Test]
        public void RequestPause_AfterFinishOrFail_Ignored()
        {
            using PausePresenter presenter = Create();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            presenter.RequestPause();
            Assert.IsFalse(_stack.IsOpen);

            _events.RaiseRevived();
            presenter.RequestPause();
            Assert.IsTrue(_stack.IsOpen);
        }

        [Test]
        public void Resume_ClosesAndRestoresTime()
        {
            using PausePresenter presenter = Create();
            presenter.RequestPause();
            _view.ClickResume();

            Assert.AreEqual(1f, _time.TimeScale);
            Assert.IsFalse(_popup.Visible);
            Assert.IsFalse(_stack.IsOpen);
        }

        [Test]
        public void DeviceBack_ResumesToo()
        {
            using PausePresenter presenter = Create();
            presenter.RequestPause();
            _stack.HandleBack();
            Assert.AreEqual(1f, _time.TimeScale);
        }

        [Test]
        public void Restart_ResumesThenRestarts()
        {
            using PausePresenter presenter = Create();
            presenter.RequestPause();
            _view.ClickRestart();

            Assert.AreEqual(1f, _time.TimeScale);
            Assert.AreEqual(1, _restarts);
            Assert.IsFalse(_stack.IsOpen);
        }

        [Test]
        public void Home_ResumesThenGoesToMenu()
        {
            var navigator = new FakeAppNavigator();
            using PausePresenter presenter = Create(navigator: navigator);
            Assert.IsTrue(_view.HomeVisible);
            presenter.RequestPause();
            _view.ClickHome();

            Assert.AreEqual(1f, _time.TimeScale);
            Assert.AreEqual(1, navigator.MenuRequests);
        }

        [Test]
        public void Standalone_HomeHidden()
        {
            using PausePresenter presenter = Create();
            Assert.IsFalse(_view.HomeVisible);
        }

        [Test]
        public void Dispose_WhilePaused_RestoresTime()
        {
            PausePresenter presenter = Create();
            presenter.RequestPause();
            presenter.Dispose();
            Assert.AreEqual(1f, _time.TimeScale);
        }
    }
}

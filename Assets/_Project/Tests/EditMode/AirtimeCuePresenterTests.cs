using BMX.Gameplay.Race;
using BMX.UI.Airtime;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class AirtimeCuePresenterTests
    {
        private sealed class FakeView : IAirtimeCueView
        {
            public int Shown;
            public int Hidden;
            public int Sets;
            public float Remaining;
            public float Progress;
            public bool AtRisk;

            public void Show() => Shown++;
            public void Hide() => Hidden++;

            public void Set(float remaining, float stuntProgress, bool atRisk)
            {
                Sets++;
                Remaining = remaining;
                Progress = stuntProgress;
                AtRisk = atRisk;
            }
        }

        private FakeView _view;
        private RaceEvents _events;
        private AirtimeCuePresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeView();
            _events = new RaceEvents();
            _presenter = new AirtimeCuePresenter(_view, _events);
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void StartsHidden() => Assert.AreEqual(1, _view.Hidden);

        [Test]
        public void Airborne_ShowsOnceAndForwardsValues()
        {
            _events.RaiseAirtimeUpdated(0.9f, 0.2f, false);
            _events.RaiseAirtimeUpdated(0.8f, 0.4f, true);

            Assert.AreEqual(1, _view.Shown);
            Assert.AreEqual(2, _view.Sets);
            Assert.AreEqual(0.8f, _view.Remaining);
            Assert.AreEqual(0.4f, _view.Progress);
            Assert.IsTrue(_view.AtRisk);
        }

        [Test]
        public void Touchdown_HidesAndNextJumpShowsAgain()
        {
            _events.RaiseAirtimeUpdated(0.9f, 0f, false);
            _events.RaiseAirtimeUpdated(0f, 0f, false);
            Assert.AreEqual(2, _view.Hidden);

            _events.RaiseAirtimeUpdated(0.9f, 0f, false);
            Assert.AreEqual(2, _view.Shown);
        }

        [Test]
        public void RaceReset_Hides()
        {
            _events.RaiseAirtimeUpdated(0.9f, 0f, false);
            _events.RaiseRaceReset();
            Assert.AreEqual(2, _view.Hidden);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();
            _events.RaiseAirtimeUpdated(0.9f, 0f, false);
            Assert.AreEqual(0, _view.Shown);
        }
    }
}

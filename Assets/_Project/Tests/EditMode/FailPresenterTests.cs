using System;
using BMX.Gameplay.Race;
using BMX.UI.Results;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class FailPresenterTests
    {
        private sealed class FakeFailView : IFailView
        {
            public int Shown;
            public int Hidden;
            public RaceFailReason Reason;
            public int CoinsLost;
            public int Stunts;
            public int Knockouts;

            public event Action RestartRequested;

            public void Show(RaceFailReason reason, int coinsLost, int stunts, int knockouts)
            {
                Shown++;
                Reason = reason;
                CoinsLost = coinsLost;
                Stunts = stunts;
                Knockouts = knockouts;
            }

            public void Hide() => Hidden++;
            public void ClickRestart() => RestartRequested?.Invoke();
        }

        private FakeFailView _view;
        private RaceEvents _events;
        private RaceSession _session;
        private FailPresenter _presenter;
        private int _restarts;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeFailView();
            _events = new RaceEvents();
            _session = new RaceSession();
            _restarts = 0;
            _presenter = new FailPresenter(_view, _events, _session, () => _restarts++);
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void Construct_HidesView() => Assert.AreEqual(1, _view.Hidden);

        [Test]
        public void RaceFailed_ShowsReasonForfeitedCoinsAndStats()
        {
            _session.AddRunCoins(7);
            _session.AddKnockout(10);
            _session.AddStunt(100, 0);
            _session.Forfeit();

            _events.RaiseRaceFailed(RaceFailReason.Crashed);

            Assert.AreEqual(1, _view.Shown);
            Assert.AreEqual(RaceFailReason.Crashed, _view.Reason);
            Assert.AreEqual(17, _view.CoinsLost);
            Assert.AreEqual(1, _view.Stunts);
            Assert.AreEqual(1, _view.Knockouts);
        }

        [Test]
        public void RaceFinished_DoesNotShowFail()
        {
            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, 0));
            Assert.AreEqual(0, _view.Shown);
        }

        [Test]
        public void RestartClicked_InvokesRestart()
        {
            _view.ClickRestart();
            Assert.AreEqual(1, _restarts);
        }

        [Test]
        public void RaceReset_HidesView()
        {
            _events.RaiseRaceReset();
            Assert.AreEqual(2, _view.Hidden);
        }
    }
}

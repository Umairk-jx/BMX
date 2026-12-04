using System;
using BMX.Core.Services;
using BMX.Gameplay.Race;
using BMX.Meta.Lives;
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
            public event Action ReviveRequested;
            public event Action NoThanksRequested;
            public event Action HomeRequested;
            public event Action LifeLostShown;

            public bool ReviveVisible;
            public bool ReviveInteractable;
            public int LifeLostShows;
            public int LivesLeft = -1;
            public int EndChoices;
            public bool Retry;
            public bool Home;

            public void SetRevive(bool visible, bool interactable)
            {
                ReviveVisible = visible;
                ReviveInteractable = interactable;
            }

            public void ShowLifeLost(int livesLeft)
            {
                LifeLostShows++;
                LivesLeft = livesLeft;
            }

            public void ShowEndChoices(bool retry, bool home)
            {
                EndChoices++;
                Retry = retry;
                Home = home;
            }

            public void ClickRevive() => ReviveRequested?.Invoke();
            public void ClickNoThanks() => NoThanksRequested?.Invoke();
            public void ClickHome() => HomeRequested?.Invoke();
            public void FinishHeart() => LifeLostShown?.Invoke();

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

        private sealed class FakeAds : IAdsService
        {
            public int Requests;
            public RewardedPlacement Placement;
            public Action<bool> Pending;

            public void ShowRewarded(RewardedPlacement placement, Action<bool> onResult)
            {
                Requests++;
                Placement = placement;
                Pending = onResult;
            }

            public void Finish(bool rewarded) => Pending?.Invoke(rewarded);
        }

        private sealed class FakeRevivable : IRevivable
        {
            public bool CanRevive { get; set; } = true;
            public int Revives;
            public RaceEvents Events;

            public bool Revive()
            {
                if (!CanRevive) return false;

                Revives++;
                CanRevive = false;
                Events.RaiseRevived();
                return true;
            }
        }

        private sealed class FakeLives : ILives
        {
            public int Current { get; set; } = 3;
            public int Max => 3;
            public bool IsFull => Current >= Max;
            public float SecondsToNextLife => 0f;

            public event Action Changed;

            public bool Consume()
            {
                if (Current <= 0) return false;

                Current--;
                Changed?.Invoke();
                return true;
            }
        }

        private FakeAds _ads;
        private FakeRevivable _revivable;
        private FakeLives _lives;
        private FakeAppNavigator _navigator;

        private void CreateFull(bool withLives = true)
        {
            _presenter.Dispose();
            _ads = new FakeAds();
            _revivable = new FakeRevivable { Events = _events };
            _lives = withLives ? new FakeLives() : null;
            _navigator = new FakeAppNavigator();
            _presenter = new FailPresenter(_view, _events, _session, () => _restarts++, _revivable, _navigator, _ads, _lives);
        }

        [Test]
        public void Revive_ShownWhenRevivable_HiddenWithoutAds()
        {
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            Assert.IsFalse(_view.ReviveVisible);

            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            Assert.IsTrue(_view.ReviveVisible);
        }

        [Test]
        public void Revive_HiddenWhenAlreadyUsed()
        {
            CreateFull();
            _revivable.CanRevive = false;
            _events.RaiseRaceFailed(RaceFailReason.OutOfTime);
            Assert.IsFalse(_view.ReviveVisible);
        }

        [Test]
        public void Revive_Rewarded_RevivesOnce_AndHidesPanel()
        {
            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            int hidden = _view.Hidden;

            _view.ClickRevive();
            Assert.AreEqual(RewardedPlacement.Revive, _ads.Placement);
            Assert.IsFalse(_view.ReviveInteractable);
            _view.ClickRevive();
            Assert.AreEqual(1, _ads.Requests);

            _ads.Finish(true);
            Assert.AreEqual(1, _revivable.Revives);
            Assert.AreEqual(hidden + 1, _view.Hidden);
            Assert.AreEqual(3, _lives.Current);
        }

        [Test]
        public void Revive_NotRewarded_NoRevive_ButtonUsableAgain()
        {
            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickRevive();
            _ads.Finish(false);

            Assert.AreEqual(0, _revivable.Revives);
            Assert.IsTrue(_view.ReviveVisible);
            Assert.IsTrue(_view.ReviveInteractable);
        }

        [Test]
        public void Revive_AdEndsAfterRestart_Ignored()
        {
            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickRevive();
            _events.RaiseRaceReset();
            _ads.Finish(true);
            Assert.AreEqual(0, _revivable.Revives);
        }

        [Test]
        public void NoThanks_ConsumesOneLife_HeartThenRetryAndHome()
        {
            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickNoThanks();
            _view.ClickNoThanks();

            Assert.AreEqual(2, _lives.Current);
            Assert.AreEqual(1, _view.LifeLostShows);
            Assert.AreEqual(2, _view.LivesLeft);
            Assert.IsFalse(_view.ReviveVisible);
            Assert.AreEqual(0, _view.EndChoices);

            _view.FinishHeart();
            Assert.AreEqual(1, _view.EndChoices);
            Assert.IsTrue(_view.Retry);
            Assert.IsTrue(_view.Home);
        }

        [Test]
        public void NoThanks_LastLife_OnlyHome()
        {
            CreateFull();
            _lives.Current = 1;
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickNoThanks();
            _view.FinishHeart();

            Assert.AreEqual(0, _lives.Current);
            Assert.IsFalse(_view.Retry);
            Assert.IsTrue(_view.Home);

            _view.ClickHome();
            Assert.AreEqual(1, _navigator.MenuRequests);
        }

        [Test]
        public void NoThanks_Standalone_NoLifeSpent_RetryOnly()
        {
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickNoThanks();

            Assert.AreEqual(0, _view.LifeLostShows);
            Assert.AreEqual(1, _view.EndChoices);
            Assert.IsTrue(_view.Retry);
            Assert.IsFalse(_view.Home);
        }

        [Test]
        public void NoThanks_RevivedAfterwards_NotPossible()
        {
            CreateFull();
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
            _view.ClickNoThanks();
            _view.ClickRevive();
            Assert.AreEqual(0, _ads.Requests);
        }
    }
}

using System;
using BMX.Gameplay.Race;
using BMX.UI.Results;
using NUnit.Framework;

namespace BMX.Tests
{
    public sealed class ResultsPresenterTests
    {
        private sealed class FakeResultsView : IResultsView
        {
            public int Shown;
            public int Hidden;
            public int Position;
            public int RacerCount;
            public float RaceTime;
            public int Coins;
            public int Stunts;
            public int Knockouts;
            public RaceRewards Rewards;
            public int RewardsShown;

            public bool MenuVisible;
            public bool NextVisible;

            public event Action RestartRequested;
            public event Action NextRequested;
            public event Action MenuRequested;

            public void SetNavigation(bool menu, bool next)
            {
                MenuVisible = menu;
                NextVisible = next;
            }

            public void Show(int position, int racerCount, float raceTime, int coins, int stunts, int knockouts)
            {
                Shown++;
                Position = position;
                RacerCount = racerCount;
                RaceTime = raceTime;
                Coins = coins;
                Stunts = stunts;
                Knockouts = knockouts;
            }

            public void ShowRewards(RaceRewards rewards)
            {
                RewardsShown++;
                Rewards = rewards;
            }

            public void Hide() => Hidden++;
            public void ClickRestart() => RestartRequested?.Invoke();
            public void ClickNext() => NextRequested?.Invoke();
            public void ClickMenu() => MenuRequested?.Invoke();
        }

        private sealed class FakeBannerView : IFinishBannerView
        {
            public int Shown;
            public int Hidden;
            public int Position;
            public int RacerCount;

            public event Action Completed;

            public void Show(int position, int racerCount)
            {
                Shown++;
                Position = position;
                RacerCount = racerCount;
            }

            public void Hide() => Hidden++;
            public void Complete() => Completed?.Invoke();
        }

        private FakeResultsView _view;
        private FakeBannerView _banner;
        private RaceEvents _events;
        private RaceSession _session;
        private ResultsPresenter _presenter;
        private int _restarts;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeResultsView();
            _banner = new FakeBannerView();
            _events = new RaceEvents();
            _session = new RaceSession();
            _restarts = 0;
            _presenter = new ResultsPresenter(_view, _banner, _events, _session, () => _restarts++);
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void Construct_HidesViewAndBanner()
        {
            Assert.AreEqual(1, _view.Hidden);
            Assert.AreEqual(1, _banner.Hidden);
        }

        [Test]
        public void RaceFinished_ShowsBannerFirst_NotResults()
        {
            _events.RaiseRaceFinished(new RaceResult(3, 4, 70f, 5));

            Assert.AreEqual(1, _banner.Shown);
            Assert.AreEqual(3, _banner.Position);
            Assert.AreEqual(4, _banner.RacerCount);
            Assert.AreEqual(0, _view.Shown);
        }

        [Test]
        public void BannerCompleted_WithoutFinish_DoesNothing()
        {
            _banner.Complete();
            Assert.AreEqual(0, _view.Shown);
        }

        [Test]
        public void RaceReset_DuringBanner_CancelsResults()
        {
            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, 0));
            _events.RaiseRaceReset();
            _banner.Complete();

            Assert.AreEqual(0, _view.Shown);
            Assert.AreEqual(2, _banner.Hidden);
        }

        [Test]
        public void BannerCompleted_ShowsResultAndSessionStatsOnce()
        {
            _session.AddKnockout(10);
            _session.AddStunt(100, 0);
            _session.AddStunt(100, 0);
            _session.Bank();

            _events.RaiseRaceFinished(new RaceResult(2, 4, 61.5f, 10));
            _banner.Complete();
            _banner.Complete();

            Assert.AreEqual(1, _view.Shown);
            Assert.AreEqual(2, _view.Position);
            Assert.AreEqual(4, _view.RacerCount);
            Assert.AreEqual(61.5f, _view.RaceTime);
            Assert.AreEqual(10, _view.Coins);
            Assert.AreEqual(2, _view.Stunts);
            Assert.AreEqual(1, _view.Knockouts);
        }

        [Test]
        public void BannerCompleted_ForwardsRewardBreakdown()
        {
            var rewards = new RaceRewards(60, 2, 20, 1, 10, 7);
            _events.RaiseRaceFinished(new RaceResult(2, 4, 61.5f, rewards.Total, rewards));
            _banner.Complete();

            Assert.AreEqual(1, _view.RewardsShown);
            Assert.AreEqual(60, _view.Rewards.FinishReward);
            Assert.AreEqual(20, _view.Rewards.StuntBonus);
            Assert.AreEqual(97, _view.Coins);
        }

        [Test]
        public void RaceFailed_DoesNotShowResults()
        {
            _events.RaiseRaceFailed(RaceFailReason.Crashed);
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

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();
            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, 0));
            _banner.Complete();
            _view.ClickRestart();

            Assert.AreEqual(0, _banner.Shown);
            Assert.AreEqual(0, _view.Shown);
            Assert.AreEqual(0, _restarts);
        }

        [Test]
        public void Standalone_HidesMenuAndNext()
        {
            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, 0));
            _banner.Complete();

            Assert.IsFalse(_view.MenuVisible);
            Assert.IsFalse(_view.NextVisible);
        }

        [Test]
        public void WithNavigator_ShowsButtons_AndRoutesNextAndMenu()
        {
            _presenter.Dispose();
            var navigator = new FakeAppNavigator { HasNextLevel = true };
            _presenter = new ResultsPresenter(_view, _banner, _events, _session, () => _restarts++, navigator);

            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, 0));
            _banner.Complete();
            _view.ClickNext();
            _view.ClickMenu();

            Assert.IsTrue(_view.MenuVisible);
            Assert.IsTrue(_view.NextVisible);
            Assert.AreEqual(1, navigator.NextRequests);
            Assert.AreEqual(1, navigator.MenuRequests);
        }

        [Test]
        public void LastLevel_HidesNext()
        {
            _presenter.Dispose();
            var navigator = new FakeAppNavigator { HasNextLevel = false };
            _presenter = new ResultsPresenter(_view, _banner, _events, _session, () => _restarts++, navigator);

            _events.RaiseRaceFinished(new RaceResult(2, 4, 50f, 0));
            _banner.Complete();

            Assert.IsTrue(_view.MenuVisible);
            Assert.IsFalse(_view.NextVisible);
        }
    }
}

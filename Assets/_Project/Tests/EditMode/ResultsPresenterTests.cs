using System;
using BMX.Core.Save;
using BMX.Core.Services;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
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
            public event Action DoubleCoinsRequested;
            public event Action NoThanksRequested;

            public bool DoubleVisible;
            public bool DoubleInteractable;
            public int CoinsTotal = -1;

            public void SetDoubleCoins(bool visible, bool interactable)
            {
                DoubleVisible = visible;
                DoubleInteractable = interactable;
            }

            public void SetCoinsTotal(int coins) => CoinsTotal = coins;
            public void ClickDouble() => DoubleCoinsRequested?.Invoke();
            public void ClickNoThanks() => NoThanksRequested?.Invoke();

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

        private ResultsPresenter CreateWithAds(FakeAds ads, IWallet wallet, IAppNavigator navigator = null)
        {
            _presenter.Dispose();
            _presenter = new ResultsPresenter(_view, _banner, _events, _session, () => _restarts++, navigator, ads, wallet);
            return _presenter;
        }

        private void FinishAndShow(int bankedCoins)
        {
            _events.RaiseRaceFinished(new RaceResult(1, 4, 50f, bankedCoins));
            _banner.Complete();
        }

        private static Wallet NewWallet() => new Wallet(new SaveData(), new InMemorySaveService());

        [Test]
        public void DoubleCoins_HiddenWithoutAds()
        {
            FinishAndShow(40);
            Assert.IsFalse(_view.DoubleVisible);
        }

        [Test]
        public void DoubleCoins_HiddenWhenNothingBanked()
        {
            CreateWithAds(new FakeAds(), NewWallet());
            FinishAndShow(0);
            Assert.IsFalse(_view.DoubleVisible);
        }

        [Test]
        public void DoubleCoins_Rewarded_AddsBankedCoinsOnce_AndHides()
        {
            var ads = new FakeAds();
            Wallet wallet = NewWallet();
            CreateWithAds(ads, wallet);
            FinishAndShow(40);
            Assert.IsTrue(_view.DoubleVisible);

            _view.ClickDouble();
            Assert.AreEqual(RewardedPlacement.DoubleCoins, ads.Placement);
            Assert.IsFalse(_view.DoubleInteractable);
            _view.ClickDouble();
            Assert.AreEqual(1, ads.Requests);

            ads.Finish(true);
            Assert.AreEqual(40, wallet.Coins);
            Assert.AreEqual(80, _view.CoinsTotal);
            Assert.IsFalse(_view.DoubleVisible);

            _view.ClickDouble();
            Assert.AreEqual(1, ads.Requests);
        }

        [Test]
        public void DoubleCoins_NotRewarded_NoCoins_ButtonUsableAgain()
        {
            var ads = new FakeAds();
            Wallet wallet = NewWallet();
            CreateWithAds(ads, wallet);
            FinishAndShow(40);

            _view.ClickDouble();
            ads.Finish(false);
            Assert.AreEqual(0, wallet.Coins);
            Assert.IsTrue(_view.DoubleVisible);
            Assert.IsTrue(_view.DoubleInteractable);
        }

        [Test]
        public void DoubleCoins_AdEndsAfterRestart_Ignored()
        {
            var ads = new FakeAds();
            Wallet wallet = NewWallet();
            CreateWithAds(ads, wallet);
            FinishAndShow(40);

            _view.ClickDouble();
            _events.RaiseRaceReset();
            ads.Finish(true);
            Assert.AreEqual(0, wallet.Coins);
        }

        [Test]
        public void NoThanks_GoesToNextLevel_ElseMenu_ElseRestart()
        {
            FinishAndShow(10);
            _view.ClickNoThanks();
            Assert.AreEqual(1, _restarts);

            var navigator = new FakeAppNavigator { HasNextLevel = true };
            CreateWithAds(null, null, navigator);
            FinishAndShow(10);
            _view.ClickNoThanks();
            Assert.AreEqual(1, navigator.NextRequests);

            navigator.HasNextLevel = false;
            _view.ClickNoThanks();
            Assert.AreEqual(1, navigator.MenuRequests);
        }
    }
}

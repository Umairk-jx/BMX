using System;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Race;
using BMX.UI.Hud;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class HudPresenterTests
    {
        private sealed class FakeHudView : IHudView
        {
            public int Coins = -1;
            public float Nitro = -1f;
            public bool Boosting;
            public int CoinWrites;
            public int NitroWrites;
            public int Pops;
            public bool Visible = true;

            public void SetCoins(int coins) { Coins = coins; CoinWrites++; }
            public void SetNitro(float normalized, bool boosting) { Nitro = normalized; Boosting = boosting; NitroWrites++; }
            public void PopCoins() => Pops++;
            public void SetVisible(bool visible) => Visible = visible;

            public int Position;
            public int Total;
            public int PositionPops;

            public void SetPosition(int position, int total, bool pop)
            {
                Position = position;
                Total = total;
                if (pop) PositionPops++;
            }
        }

        private sealed class FakeRacer : IRacer
        {
            public float Distance { get; set; }
        }

        private sealed class FakeCoinFlyer : ICoinFlyer
        {
            public int Launched;
            public int Cancelled;

            public event Action<int> Arrived;

            public void Launch(Vector3 worldPosition, int amount) => Launched++;
            public void CancelAll() => Cancelled++;
            public void Land(int amount) => Arrived?.Invoke(amount);
        }

        private FakeHudView _view;
        private FakeCoinFlyer _flyer;
        private RaceSession _session;
        private RaceEvents _events;
        private NitroTank _nitro;
        private PositionTracker _positions;
        private FakeRacer _player;
        private FakeRacer _rival;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeHudView();
            _flyer = new FakeCoinFlyer();
            _session = new RaceSession();
            _events = new RaceEvents();
            _nitro = new NitroTank(100f, 10f, 40f, 2f);
            _positions = new PositionTracker(1);
            _player = new FakeRacer { Distance = 0f };
            _rival = new FakeRacer { Distance = 5f };
            _positions.Register(_player);
            _positions.Register(_rival);
        }

        private HudPresenter Create() => new HudPresenter(_view, _session, _nitro, _events, _flyer, _positions, _player);

        [Test]
        public void Construct_ShowsPlayerPositionWithoutPop()
        {
            using HudPresenter presenter = Create();
            Assert.AreEqual(2, _view.Position);
            Assert.AreEqual(2, _view.Total);
            Assert.AreEqual(0, _view.PositionPops);
        }

        [Test]
        public void PlayerOvertakes_UpdatesPositionAndPops()
        {
            using HudPresenter presenter = Create();
            _player.Distance = 10f;
            _positions.Tick();

            Assert.AreEqual(1, _view.Position);
            Assert.AreEqual(1, _view.PositionPops);
        }

        [Test]
        public void Dispose_StopsPositionUpdates()
        {
            HudPresenter presenter = Create();
            presenter.Dispose();
            _player.Distance = 10f;
            _positions.Tick();

            Assert.AreEqual(2, _view.Position);
            Assert.AreEqual(0, _view.PositionPops);
        }

        // Mirrors runtime order: the effect adds coins, then CoinCollected is raised.
        private void Collect(int amount)
        {
            _session.AddRunCoins(amount);
            _events.RaiseCoinCollected(Vector3.zero, amount);
        }

        [Test]
        public void Construct_PushesInitialState()
        {
            using HudPresenter presenter = Create();
            Assert.AreEqual(0, _view.Coins);
            Assert.AreEqual(1f, _view.Nitro, 1e-5f);
            Assert.IsFalse(_view.Boosting);
        }

        [Test]
        public void SessionChanged_WithoutFlight_UpdatesCoins()
        {
            using HudPresenter presenter = Create();
            _session.AddKnockout(10);
            Assert.AreEqual(10, _view.Coins);
            Assert.AreEqual(0, _view.Pops);
        }

        [Test]
        public void CoinCollected_LaunchesFlight_CountWaitsForArrival()
        {
            using HudPresenter presenter = Create();
            Collect(1);
            Assert.AreEqual(1, _flyer.Launched);
            Assert.AreEqual(0, _view.Coins);

            _flyer.Land(1);
            Assert.AreEqual(1, _view.Coins);
            Assert.AreEqual(1, _view.Pops);
        }

        [Test]
        public void SeveralFlights_LandOneByOne()
        {
            using HudPresenter presenter = Create();
            Collect(1);
            Collect(1);
            Collect(1);
            _flyer.Land(1);
            Assert.AreEqual(1, _view.Coins);
            _flyer.Land(1);
            _flyer.Land(1);
            Assert.AreEqual(3, _view.Coins);
            Assert.AreEqual(3, _view.Pops);
        }

        [Test]
        public void RaceReset_CancelsFlights()
        {
            using HudPresenter presenter = Create();
            Collect(1);
            _session.Reset();
            _events.RaiseRaceReset();
            Assert.AreEqual(1, _flyer.Cancelled);
            Assert.AreEqual(0, _view.Coins);

            Collect(1);
            _flyer.Land(1);
            Assert.AreEqual(1, _view.Coins);
        }

        [Test]
        public void NitroActivated_UpdatesChargeAndBoosting()
        {
            using HudPresenter presenter = Create();
            _nitro.TryActivate();
            Assert.AreEqual(0.6f, _view.Nitro, 1e-5f);
            Assert.IsTrue(_view.Boosting);
        }

        [Test]
        public void NoModelChange_NoViewWrites()
        {
            using HudPresenter presenter = Create();
            int coinWrites = _view.CoinWrites;
            int nitroWrites = _view.NitroWrites;
            _nitro.Tick(0.1f);
            _session.AddRunCoins(0);
            Assert.AreEqual(coinWrites, _view.CoinWrites);
            Assert.AreEqual(nitroWrites, _view.NitroWrites);
        }

        [Test]
        public void IntroStarted_HidesHud_RaceStarted_ShowsIt()
        {
            using HudPresenter presenter = Create();
            _events.RaiseIntroStarted();
            Assert.IsFalse(_view.Visible);

            _events.RaiseRaceStarted();
            Assert.IsTrue(_view.Visible);
        }

        [Test]
        public void Dispose_StopsUpdates()
        {
            HudPresenter presenter = Create();
            presenter.Dispose();
            Collect(5);
            _flyer.Land(5);
            Assert.AreEqual(0, _view.Coins);
            Assert.AreEqual(0, _view.Pops);
        }
    }
}

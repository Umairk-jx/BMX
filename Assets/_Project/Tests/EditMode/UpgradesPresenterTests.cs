using System;
using BMX.Core.Save;
using BMX.Meta.Economy;
using BMX.Meta.Upgrades;
using BMX.UI.Popups;
using BMX.UI.Upgrades;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace BMX.Tests
{
    public sealed class UpgradesPresenterTests
    {
        private sealed class FakeView : IUpgradesView
        {
            public int Coins = -1;
            public readonly bool[] TabSelected = new bool[3];
            public readonly bool[] TabAvailable = new bool[3];
            public string Name;
            public int Level = -1;
            public int MaxLevel = -1;
            public float Current = -1f;
            public float Next = -1f;
            public int Cost = -1;
            public bool Maxed;
            public bool UpgradeInteractable;
            public bool PreviewVisible;
            public UpgradeBranch PreviewPart;

            public event Action BackRequested;
            public event Action UpgradeRequested;
            public event Action<UpgradeBranch> BranchSelected;

            public void SetCoins(int coins) => Coins = coins;

            public void SetTab(UpgradeBranch branch, bool selected, bool available)
            {
                TabSelected[(int)branch] = selected;
                TabAvailable[(int)branch] = available;
            }

            public void SetBranch(string displayName, int level, int maxLevel, float current, float next)
            {
                Name = displayName;
                Level = level;
                MaxLevel = maxLevel;
                Current = current;
                Next = next;
            }

            public void SetUpgradeButton(int cost, bool maxed, bool interactable)
            {
                Cost = cost;
                Maxed = maxed;
                UpgradeInteractable = interactable;
            }

            public void SetPreview(bool visible, UpgradeBranch part)
            {
                PreviewVisible = visible;
                PreviewPart = part;
            }

            public void ClickBack() => BackRequested?.Invoke();
            public void ClickUpgrade() => UpgradeRequested?.Invoke();
            public void ClickTab(UpgradeBranch branch) => BranchSelected?.Invoke(branch);
        }

        private sealed class FakePopup : IPopup
        {
            public bool Visible;
            public void Show() => Visible = true;
            public void Hide() => Visible = false;
        }

        private UpgradeBranchDefinition _tires;
        private UpgradeBranchDefinition _body;
        private SaveData _data;
        private Wallet _wallet;
        private UpgradeService _upgrades;
        private PopupStack _stack;
        private FakePopup _popup;
        private FakeView _view;

        [SetUp]
        public void SetUp()
        {
            _tires = TestUpgradeBranches.Create(UpgradeBranch.Tires, (100, 0.4f), (200, 0.6f));
            _body = TestUpgradeBranches.Create(UpgradeBranch.Body, (50, 1f));
            _data = new SaveData { Coins = 150 };
            var save = new InMemorySaveService();
            _wallet = new Wallet(_data, save);
            _upgrades = new UpgradeService(new[] { _tires, _body }, _data, save, _wallet);
            _stack = new PopupStack();
            _popup = new FakePopup();
            _view = new FakeView();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_tires);
            Object.DestroyImmediate(_body);
        }

        private UpgradesPresenter Create() => new UpgradesPresenter(_view, _upgrades, _wallet, _stack, _popup);

        [Test]
        public void OpenOn_OpensPopup_SelectsBranch_ShowsLevelCostAndGain()
        {
            using UpgradesPresenter presenter = Create();
            Assert.IsFalse(_popup.Visible);

            presenter.OpenOn(UpgradeBranch.Tires);

            Assert.IsTrue(_popup.Visible);
            Assert.AreSame(_popup, _stack.Top);
            Assert.IsTrue(_view.TabSelected[(int)UpgradeBranch.Tires]);
            Assert.IsFalse(_view.TabAvailable[(int)UpgradeBranch.Nitro]);
            Assert.AreEqual(150, _view.Coins);
            Assert.AreEqual(0, _view.Level);
            Assert.AreEqual(2, _view.MaxLevel);
            Assert.AreEqual(0f, _view.Current, 1e-5f);
            Assert.AreEqual(0.4f, _view.Next, 1e-5f);
            Assert.AreEqual(100, _view.Cost);
            Assert.IsTrue(_view.UpgradeInteractable);
            Assert.IsTrue(_view.PreviewVisible);
            Assert.AreEqual(UpgradeBranch.Tires, _view.PreviewPart);
        }

        [Test]
        public void Upgrade_BuysAndRefreshes_ThenDisabledWhenUnaffordable()
        {
            using UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Tires);

            _view.ClickUpgrade();

            Assert.AreEqual(1, _upgrades.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(50, _view.Coins);
            Assert.AreEqual(1, _view.Level);
            Assert.AreEqual(0.4f, _view.Current, 1e-5f);
            Assert.AreEqual(1f, _view.Next, 1e-5f);
            Assert.AreEqual(200, _view.Cost);
            Assert.IsFalse(_view.UpgradeInteractable);

            _view.ClickUpgrade();
            Assert.AreEqual(1, _upgrades.GetLevel(UpgradeBranch.Tires));
        }

        [Test]
        public void Maxed_ShowsMaxedAndDisabled()
        {
            using UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Body);
            _view.ClickUpgrade();

            Assert.IsTrue(_view.Maxed);
            Assert.IsFalse(_view.UpgradeInteractable);
            Assert.AreEqual(1f, _view.Current, 1e-5f);
            Assert.AreEqual(1f, _view.Next, 1e-5f);
        }

        [Test]
        public void Tab_SwitchesBranchAndPreviewPart()
        {
            using UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Tires);
            _view.ClickTab(UpgradeBranch.Body);

            Assert.AreEqual(UpgradeBranch.Body, presenter.Selected);
            Assert.IsTrue(_view.TabSelected[(int)UpgradeBranch.Body]);
            Assert.IsFalse(_view.TabSelected[(int)UpgradeBranch.Tires]);
            Assert.AreEqual(50, _view.Cost);
            Assert.AreEqual(UpgradeBranch.Body, _view.PreviewPart);
        }

        [Test]
        public void Back_ClosesPopupAndPreview()
        {
            using UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Tires);
            _view.ClickBack();

            Assert.IsFalse(_popup.Visible);
            Assert.IsFalse(_stack.IsOpen);
            Assert.IsFalse(presenter.IsOpen);
            Assert.IsFalse(_view.PreviewVisible);
        }

        [Test]
        public void DeviceBack_ClosesToo_ThenReopens()
        {
            using UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Tires);
            _stack.HandleBack();
            Assert.IsFalse(presenter.IsOpen);

            presenter.OpenOn(UpgradeBranch.Body);
            Assert.IsTrue(_popup.Visible);
            Assert.IsTrue(_view.PreviewVisible);
        }

        [Test]
        public void UpgradeWhileClosed_Ignored()
        {
            using UpgradesPresenter presenter = Create();
            _view.ClickUpgrade();
            Assert.AreEqual(0, _upgrades.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(150, _wallet.Coins);
        }

        [Test]
        public void WalletChange_RefreshesCoinsAndAffordability_UntilDisposed()
        {
            UpgradesPresenter presenter = Create();
            presenter.OpenOn(UpgradeBranch.Tires);
            _wallet.TrySpend(100);
            Assert.AreEqual(50, _view.Coins);
            Assert.IsFalse(_view.UpgradeInteractable);

            presenter.Dispose();
            _wallet.Add(500);
            Assert.AreEqual(50, _view.Coins);
        }
    }
}

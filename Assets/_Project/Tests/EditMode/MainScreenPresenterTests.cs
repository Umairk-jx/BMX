using System;
using BMX.Core.Save;
using BMX.Core.Timing;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using BMX.Meta.Lives;
using BMX.Meta.Progress;
using BMX.Meta.Upgrades;
using BMX.UI.Menu;
using BMX.UI.Popups;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BMX.Tests
{
    public sealed class MainScreenPresenterTests
    {
        private sealed class FakeView : IMainScreenView
        {
            public int Coins = -1;
            public int Lives = -1;
            public int MaxLives = -1;
            public bool TimerVisible;
            public int TimerMinutes;
            public int TimerSeconds;
            public int LevelNumber;
            public bool PlayAvailable;
            public bool SettingsAvailable;
            public bool ProfileAvailable = true;
            public bool StoreAvailable = true;

            public readonly int[] ShortcutLevels = new int[3];
            public readonly int[] ShortcutMax = new int[3];
            public readonly bool[] ShortcutAvailable = new bool[3];

            public event Action PlayRequested;
            public event Action SettingsRequested;
            public event Action<UpgradeBranch> UpgradeShortcutRequested;

            public void SetUpgradeShortcut(UpgradeBranch branch, int level, int maxLevel, bool available)
            {
                ShortcutLevels[(int)branch] = level;
                ShortcutMax[(int)branch] = maxLevel;
                ShortcutAvailable[(int)branch] = available;
            }

            public void ClickShortcut(UpgradeBranch branch) => UpgradeShortcutRequested?.Invoke(branch);

            public void SetCoins(int coins) => Coins = coins;

            public void SetLives(int current, int max)
            {
                Lives = current;
                MaxLives = max;
            }

            public void SetRefillTimer(bool visible, int minutes, int seconds)
            {
                TimerVisible = visible;
                TimerMinutes = minutes;
                TimerSeconds = seconds;
            }

            public void SetPlay(int levelNumber, bool available)
            {
                LevelNumber = levelNumber;
                PlayAvailable = available;
            }

            public void SetSettingsAvailable(bool available) => SettingsAvailable = available;
            public void SetProfileAvailable(bool available) => ProfileAvailable = available;
            public void SetStoreAvailable(bool available) => StoreAvailable = available;
            public void ClickPlay() => PlayRequested?.Invoke();
            public void ClickSettings() => SettingsRequested?.Invoke();
        }

        private sealed class FakeTime : ITimeSource
        {
            public DateTime Now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
            public float Time => 0f;
            public float DeltaTime => 0f;
            public float UnscaledTime => 0f;
            public DateTime UtcNow => Now;
        }

        private sealed class FakePopup : IPopup
        {
            public bool Visible;
            public void Show() => Visible = true;
            public void Hide() => Visible = false;
        }

        private LevelDefinition[] _levels;
        private SaveData _data;
        private InMemorySaveService _save;
        private LevelProgress _progress;
        private Wallet _wallet;
        private Lives _lives;
        private FakeTime _time;
        private FakeView _view;
        private FakeAppNavigator _navigator;

        [SetUp]
        public void SetUp()
        {
            _levels = new[] { CreateLevel("a"), CreateLevel("b"), CreateLevel("c") };
            _data = new SaveData { Coins = 120 };
            _save = new InMemorySaveService();
            _progress = new LevelProgress(_data);
            _wallet = new Wallet(_data, _save);
            _time = new FakeTime();
            _lives = new Lives(3, 900f, _data, _save, _time);
            _view = new FakeView();
            _navigator = new FakeAppNavigator();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (LevelDefinition level in _levels) Object.DestroyImmediate(level);
        }

        private MainScreenPresenter Create(IAppNavigator navigator, PopupStack popups = null, IPopup settings = null) =>
            new MainScreenPresenter(_view, _levels, _progress, _wallet, _lives, navigator, popups, settings);

        [Test]
        public void Initial_ShowsCoinsFullLives_Level1_ProfileStoreDisabled()
        {
            Create(_navigator);

            Assert.AreEqual(120, _view.Coins);
            Assert.AreEqual(3, _view.Lives);
            Assert.AreEqual(3, _view.MaxLives);
            Assert.IsFalse(_view.TimerVisible);
            Assert.AreEqual(1, _view.LevelNumber);
            Assert.IsTrue(_view.PlayAvailable);
            Assert.IsFalse(_view.ProfileAvailable);
            Assert.IsFalse(_view.StoreAvailable);
            Assert.IsFalse(_view.SettingsAvailable);
        }

        [Test]
        public void Play_StartsFurthestUnlockedLevel()
        {
            _progress.RecordFinish("a", 1, "b");
            MainScreenPresenter presenter = Create(_navigator);

            Assert.AreEqual(1, presenter.NextLevelIndex);
            Assert.AreEqual(2, _view.LevelNumber);

            _view.ClickPlay();
            Assert.AreSame(_levels[1], _navigator.StartedLevel);
        }

        [Test]
        public void ZeroLives_DisablesPlay_RefillReenables()
        {
            Create(_navigator);
            _lives.Consume();
            _lives.Consume();
            _lives.Consume();

            Assert.IsFalse(_view.PlayAvailable);
            _view.ClickPlay();
            Assert.AreEqual(0, _navigator.StartRequests);

            _time.Now = _time.Now.AddSeconds(900);
            _lives.Tick();
            Assert.AreEqual(1, _view.Lives);
            Assert.IsTrue(_view.PlayAvailable);
        }

        [Test]
        public void RefillTimer_ShowsMinutesAndSeconds()
        {
            Create(_navigator);
            _lives.Consume();
            _time.Now = _time.Now.AddSeconds(95);
            _lives.Tick();

            Assert.IsTrue(_view.TimerVisible);
            Assert.AreEqual(13, _view.TimerMinutes);
            Assert.AreEqual(25, _view.TimerSeconds);
        }

        [Test]
        public void WalletChange_UpdatesCoins_UntilDisposed()
        {
            MainScreenPresenter presenter = Create(_navigator);

            _wallet.Add(30);
            Assert.AreEqual(150, _view.Coins);

            presenter.Dispose();
            _wallet.Add(30);
            Assert.AreEqual(150, _view.Coins);
        }

        [Test]
        public void Settings_OpensPopupOnStack()
        {
            var stack = new PopupStack();
            var settings = new FakePopup();
            Create(_navigator, stack, settings);

            Assert.IsTrue(_view.SettingsAvailable);
            _view.ClickSettings();
            Assert.AreSame(settings, stack.Top);
            Assert.IsTrue(settings.Visible);
        }

        [Test]
        public void Standalone_PlayDisabled()
        {
            Create(null);

            Assert.IsFalse(_view.PlayAvailable);
            _view.ClickPlay();
            Assert.AreEqual(1, _view.LevelNumber);
        }

        [Test]
        public void UpgradeShortcuts_ShowLevels_OpenOnBranch_FollowPurchases()
        {
            UpgradeBranchDefinition tires = TestUpgradeBranches.Create(UpgradeBranch.Tires, (50, 0.5f), (50, 0.5f));
            UpgradeBranchDefinition nitro = TestUpgradeBranches.Create(UpgradeBranch.Nitro, (10, 1f));
            try
            {
                var upgrades = new UpgradeService(new[] { tires, nitro }, _data, _save, _wallet);
                UpgradeBranch? opened = null;
                new MainScreenPresenter(_view, _levels, _progress, _wallet, _lives, _navigator, null, null, upgrades, b => opened = b);

                Assert.AreEqual(2, _view.ShortcutMax[(int)UpgradeBranch.Tires]);
                Assert.IsTrue(_view.ShortcutAvailable[(int)UpgradeBranch.Tires]);
                Assert.IsFalse(_view.ShortcutAvailable[(int)UpgradeBranch.Body]);

                _view.ClickShortcut(UpgradeBranch.Body);
                Assert.IsNull(opened);
                _view.ClickShortcut(UpgradeBranch.Nitro);
                Assert.AreEqual(UpgradeBranch.Nitro, opened);

                Assert.IsTrue(upgrades.TryBuy(UpgradeBranch.Tires));
                Assert.AreEqual(1, _view.ShortcutLevels[(int)UpgradeBranch.Tires]);
            }
            finally
            {
                Object.DestroyImmediate(tires);
                Object.DestroyImmediate(nitro);
            }
        }

        [Test]
        public void NoUpgrades_ShortcutsDisabled()
        {
            Create(_navigator);
            Assert.IsFalse(_view.ShortcutAvailable[(int)UpgradeBranch.Tires]);
            Assert.IsFalse(_view.ShortcutAvailable[(int)UpgradeBranch.Nitro]);
        }

        private static LevelDefinition CreateLevel(string id)
        {
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.name = id + "_asset";
            var serialized = new SerializedObject(level);
            serialized.FindProperty("_id").stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return level;
        }
    }
}

using System;
using BMX.Core.Services;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using BMX.Meta.Lives;
using BMX.Meta.Progress;
using BMX.Meta.Settings;
using BMX.Meta.Upgrades;

namespace BMX.UI.Menu
{
    /// <summary>What the Menu scene gets from GameRoot (navigator, progress, catalog, current selection, wallet, lives, settings, IAP).</summary>
    public sealed class MenuContext
    {
        /// <param name="navigator">Null = standalone (Play disabled).</param>
        /// <param name="iap">Null = standalone (purchase buttons hidden).</param>
        public MenuContext(
            IAppNavigator navigator, ILevelProgress progress, LevelCatalog catalog, LevelDefinition selected, IWallet wallet, ILives lives,
            IGameSettings settings, IIapService iap, IUpgradeService upgrades = null)
        {
            Upgrades = upgrades;
            Navigator = navigator;
            Progress = progress;
            Catalog = catalog;
            Selected = selected;
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Lives = lives ?? throw new ArgumentNullException(nameof(lives));
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            Iap = iap;
        }

        public IAppNavigator Navigator { get; }
        public ILevelProgress Progress { get; }
        public LevelCatalog Catalog { get; }
        public LevelDefinition Selected { get; }
        public IWallet Wallet { get; }
        public ILives Lives { get; }
        public IGameSettings Settings { get; }
        public IIapService Iap { get; }
        /// <summary>G6 / D26: bought upgrades. Null = Upgrades screen and shortcuts disabled.</summary>
        public IUpgradeService Upgrades { get; }
    }
}

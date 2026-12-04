using System;
using BMX.Core.Save;
using BMX.Core.Services;
using BMX.Gameplay.Input;
using BMX.Meta.Lives;
using BMX.Meta.Economy;
using BMX.Meta.Upgrades;

namespace BMX.Gameplay.Race
{
    /// <summary>What the race scene gets from GameRoot: the level to race, save access, the wallet and app navigation.</summary>
    public sealed class RaceServices
    {
        public RaceServices(LevelDefinition level, ISaveService save, SaveData data, IWallet wallet, IAppNavigator navigator,
            IAdsService ads = null, ILives lives = null, IUpgradeService upgrades = null, Func<IRiderInput> playerInput = null)
        {
            PlayerInput = playerInput;
            Upgrades = upgrades;
            Ads = ads;
            Lives = lives;
            Level = level;
            Save = save ?? throw new ArgumentNullException(nameof(save));
            Data = data ?? throw new ArgumentNullException(nameof(data));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Navigator = navigator;
        }

        public LevelDefinition Level { get; }
        public ISaveService Save { get; }
        public SaveData Data { get; }
        /// <summary>§4.11: receives the banked coins on finish (D8).</summary>
        public IWallet Wallet { get; }

        /// <summary>Null when the race scene runs standalone (Editor Play without Boot).</summary>
        public IAppNavigator Navigator { get; }

        /// <summary>D23 rewarded ads (2x Coins, Revive). Null when standalone: those buttons stay hidden.</summary>
        public IAdsService Ads { get; }

        /// <summary>D25: a life is lost on Level Fail → No thanks. Null when standalone (no life is spent).</summary>
        public ILives Lives { get; }

        /// <summary>D26: the player's bought upgrades (applied when the player bike is built). Null when standalone: base stats.</summary>
        public IUpgradeService Upgrades { get; }

        /// <summary>Step 46: replaces the touch / keyboard input of the player (PlayMode smoke tests). Null = normal input.</summary>
        public Func<IRiderInput> PlayerInput { get; }

        public bool IsStandalone => Navigator == null;

        /// <summary>Editor defaults: the given level, in-memory save, fresh data, a wallet over them, no app flow.</summary>
        public static RaceServices Standalone(LevelDefinition level)
        {
            var save = new InMemorySaveService();
            var data = new SaveData();
            return new RaceServices(level, save, data, new Wallet(data, save), null);
        }

        /// <summary>Same services racing <paramref name="level"/> instead.</summary>
        public RaceServices WithLevel(LevelDefinition level) => new RaceServices(level, Save, Data, Wallet, Navigator, Ads, Lives, Upgrades, PlayerInput);
    }
}

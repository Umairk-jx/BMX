using BMX.Core.Save;
using BMX.Core.Timing;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using BMX.Meta.Lives;
using BMX.Meta.Progress;
using BMX.Meta.Settings;
using BMX.UI.Popups;
using BMX.Meta.Upgrades;
using BMX.UI.Settings;
using BMX.UI.Upgrades;
using UnityEngine;

namespace BMX.UI.Menu
{
    /// <summary>
    /// Menu scene root: GameRoot calls <see cref="Configure"/> after the scene loads (before Start); Start binds the D27 Main Screen
    /// and the G9 Settings popup. Played standalone, it uses <see cref="_standaloneCatalog"/> with fresh in-memory progress, coins,
    /// lives and settings, Play disabled and no purchases.
    /// </summary>
    public sealed class MenuBinder : MonoBehaviour
    {
        [SerializeField] private MainScreenView _mainScreen;
        [SerializeField, Tooltip("The scene's popup stack (device back closes the top popup). Empty = Settings disabled.")]
        private PopupStackHost _popups;
        [SerializeField, Tooltip("G9 Settings popup root (starts inactive), opened by the Settings button.")]
        private PopupView _settingsPopup;
        [SerializeField, Tooltip("G9 Settings content, usually on the same object as the popup root.")]
        private SettingsView _settingsView;
        [SerializeField, Tooltip("Privacy Policy / Contact Us URLs. Empty = both buttons hidden.")]
        private AppLinks _appLinks;
        [SerializeField, Tooltip("G6 Upgrades screen root (starts inactive), opened by the branch shortcuts.")]
        private PopupView _upgradesPopup;
        [SerializeField, Tooltip("G6 Upgrades content, usually on the same object as the screen root.")]
        private UpgradesView _upgradesView;
        [SerializeField, Tooltip("Only used when the Menu scene is played without Boot.")]
        private LevelCatalog _standaloneCatalog;

        private MenuContext _context;
        private MainScreenPresenter _presenter;
        private SettingsPresenter _settings;
        private UpgradesPresenter _upgrades;

        public void Configure(MenuContext context) => _context = context;

        private void Start()
        {
            if (_context == null) _context = CreateStandaloneContext();
            if (_context.Catalog == null)
            {
                Debug.LogError($"{nameof(MenuBinder)}: no level catalog (AppSceneSettings.Levels or the standalone catalog).", this);
                return;
            }

            if (_mainScreen == null)
            {
                Debug.LogError($"{nameof(MenuBinder)}: '{nameof(_mainScreen)}' is not assigned.", this);
                return;
            }

            PopupStack stack = _popups != null ? _popups.Stack : null;
            IPopup settingsPopup = BindSettings(stack);
            BindUpgrades(stack);
            _presenter = new MainScreenPresenter(
                _mainScreen, _context.Catalog.Levels, _context.Progress, _context.Wallet, _context.Lives, _context.Navigator,
                stack, settingsPopup, _context.Upgrades, _upgrades != null ? _upgrades.OpenOn : (System.Action<UpgradeBranch>)null);
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            _settings?.Dispose();
            _upgrades?.Dispose();
        }

        /// <summary>G6: no presenter (shortcuts disabled) unless upgrades, the stack, the screen root and content are all there.</summary>
        private void BindUpgrades(PopupStack stack)
        {
            if (_context.Upgrades == null) return;
            if (stack == null || _upgradesPopup == null || _upgradesView == null)
            {
                Debug.LogWarning($"{nameof(MenuBinder)}: popups, upgrades screen or upgrades view not assigned; Upgrades disabled.", this);
                return;
            }

            _upgrades = new UpgradesPresenter(_upgradesView, _context.Upgrades, _context.Wallet, stack, _upgradesPopup);
        }

        /// <summary>Null (Settings button disabled) unless the stack, popup root and content are all assigned.</summary>
        private IPopup BindSettings(PopupStack stack)
        {
            if (stack == null || _settingsPopup == null || _settingsView == null)
            {
                Debug.LogWarning($"{nameof(MenuBinder)}: popups, settings popup or settings view not assigned; Settings disabled.", this);
                return null;
            }

            _settings = new SettingsPresenter(
                _settingsView, _context.Settings, _context.Iap,
                _appLinks != null ? _appLinks.PrivacyPolicyUrl : null, _appLinks != null ? _appLinks.ContactUrl : null,
                Application.OpenURL, stack, _settingsPopup);
            return _settingsPopup;
        }

        private MenuContext CreateStandaloneContext()
        {
            var data = new SaveData();
            var save = new InMemorySaveService();
            LivesSettings defaults = ScriptableObject.CreateInstance<LivesSettings>();
            var lives = new Lives(defaults.Max, defaults.RefillSeconds, data, save, new UnityTimeSource());
            Destroy(defaults);
            return new MenuContext(
                null, new LevelProgress(data), _standaloneCatalog, null, new Wallet(data, save), lives,
                new GameSettings(data, save, null, null), null);
        }
    }
}

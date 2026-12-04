using System.Collections.Generic;
using BMX.App.Flow;
using BMX.App.Services;
using BMX.Core.Audio;
using BMX.Core.Save;
using BMX.Core.Services;
using BMX.Core.Timing;
using BMX.Gameplay.Input;
using BMX.Gameplay.Race;
using BMX.Meta.Economy;
using BMX.Meta.Lives;
using BMX.Meta.Progress;
using BMX.Meta.Settings;
using BMX.Meta.Upgrades;
using BMX.UI.Loading;
using BMX.UI.Menu;
using BMX.UI.Splash;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace BMX.App.Boot
{
    /// <summary>
    /// The only singleton: persistent composition root in the Boot scene (DontDestroyOnLoad). Creates the services (save, wallet, lives (D25), ads, IAP, haptics (D23),
    /// level progress, scene loader, app flow), owns <see cref="SelectedLevel"/> (D18), configures the Menu and race scenes
    /// after they load, records finishes (unlock next, best position) and saves on race end, app pause and quit.
    /// Race.unity or Menu played directly in the Editor run without it (defaults).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameRoot : MonoBehaviour, IAppNavigator
    {
        [SerializeField] private AppSceneSettings _scenes;
        [SerializeField, Tooltip("Optional child loading cover.")]
        private LoadingScreenView _loadingScreen;
        [SerializeField, Tooltip("D23 Editor fake ads: on = every rewarded ad fails (test Revive / 2x Coins failure paths). Read per request.")]
        private bool _fakeAdsFail;
        [SerializeField, Tooltip("D25 lives tuning. Empty = defaults (3 lives, 15 min refill) with a warning.")]
        private LivesSettings _livesSettings;
        [SerializeField, Tooltip("D26 upgrade branches (Tires / Body / Nitro), one each. A missing branch reads as level 0 and cannot be bought.")]
        private UpgradeBranchDefinition[] _upgradeBranches = new UpgradeBranchDefinition[0];
        [Header("Splash (D27)")]
        [SerializeField, Tooltip("Optional. Splash canvas in Boot.unity (not under GameRoot). Empty = straight to the Menu.")]
        private SplashView _splashView;
        [SerializeField] private SplashSettings _splashSettings;
        [Header("Audio (G9)")]
        [SerializeField, Tooltip("BMX_Mixer with exposed MusicVolume / SfxVolume (BMX → Setup → Audio Mixer). Empty = Music/SFX toggles are saved only.")]
        private AudioMixer _audioMixer;

        private readonly List<GameObject> _roots = new List<GameObject>();
        private Lives _lives;
        private GameSettings _settings;
        private float _livesTickTimer;
        private SplashPresenter _splash;

        public static GameRoot Instance { get; private set; }

        public ISaveService Save { get; private set; }
        public SaveData Data { get; private set; }
        public ILevelProgress Progress { get; private set; }
        /// <summary>§4.11: persistent coins, saved on every change.</summary>
        public IWallet Wallet { get; private set; }
        /// <summary>D26: upgrade levels per branch, bought with <see cref="Wallet"/> coins and saved at once.</summary>
        public IUpgradeService Upgrades { get; private set; }
        /// <summary>D25: lives with a timed refill (ticked once per second). Nothing consumes them until Level Fail (Day 6 G4).</summary>
        public ILives Lives => _lives;
        public SceneLoader Scenes { get; private set; }
        public GameStateMachine Flow { get; private set; }
        /// <summary>D23: rewarded ads (Editor fake until an SDK is chosen).</summary>
        public IAdsService Ads { get; private set; }
        /// <summary>D23: Remove Ads / Restore (Editor fake until an SDK is chosen).</summary>
        public IIapService Iap { get; private set; }
        public IHaptics Haptics { get; private set; }
        /// <summary>G9: Music / SFX / Haptics, saved and applied to the mixer and <see cref="Haptics"/>.</summary>
        public IGameSettings Settings => _settings;

        /// <summary>Level the next race loads; starts as the default (or first catalog) level. Null = Race.unity's Test Level.</summary>
        public LevelDefinition SelectedLevel { get; set; }

        /// <summary>Step 46: when set, races use this player input instead of touch / keyboard (PlayMode smoke tests).</summary>
        public System.Func<IRiderInput> PlayerInputOverride { get; set; }

        public bool HasNextLevel => NextLevel() != null;
        /// <summary>Services created (Awake succeeded); the splash waits for this.</summary>
        public bool IsReady => Flow != null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (_scenes == null)
            {
                Debug.LogError($"{nameof(GameRoot)}: '{nameof(_scenes)}' is not assigned.", this);
                enabled = false;
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Save = new JsonSaveService();
            Data = Save.Load();
            Progress = new LevelProgress(Data);
            Wallet = new Wallet(Data, Save);
            Upgrades = CreateUpgrades();
            _lives = CreateLives();
            Ads = new EditorFakeAds(() => _fakeAdsFail);
            Iap = new EditorFakeIap(Data, SaveNow);
            Haptics = new MobileHaptics();
            _settings = new GameSettings(Data, Save, _audioMixer != null ? new MixerAudioVolumes(_audioMixer) : null, Haptics);
            SelectedLevel = DefaultLevel();
            Scenes = new SceneLoader(_loadingScreen != null ? _loadingScreen : null);
            Flow = new GameStateMachine(Scenes, _scenes, CreateRaceServices, ConfigureMenu);
            Flow.RaceFinished += OnRaceFinished;
            Flow.RaceEnded += SaveNow;
        }

        private void Start()
        {
            _settings.Apply(); // not in Awake: AudioMixer.SetFloat is ignored there
            if (_splashView == null)
            {
                LeaveBoot();
                return;
            }

            if (_splashSettings == null)
            {
                Debug.LogWarning($"{nameof(GameRoot)}: '{nameof(_splashSettings)}' is not assigned; splash skipped.", this);
                LeaveBoot();
                return;
            }

            _splash = new SplashPresenter(_splashView, _splashSettings, () => IsReady, LeaveBoot);
        }

        private void Update()
        {
            _splash?.Tick(Time.unscaledDeltaTime);
            Scenes.Tick();
            Flow.Tick(Time.unscaledDeltaTime);
            TickLives(Time.unscaledDeltaTime);
        }

        private void OnApplicationPause(bool paused)
        {
            if (Instance != this) return;

            if (paused) SaveNow();
            else _lives.Tick(); // refills earned while in the background show at once
        }

        private void OnApplicationQuit()
        {
            if (Instance == this) SaveNow();
        }

        private void OnDestroy()
        {
            if (Instance != this) return;

            Flow.RaceFinished -= OnRaceFinished;
            Flow.RaceEnded -= SaveNow;
            Flow.Dispose();
            Scenes.Dispose();
            Instance = null;
        }

        public void SaveNow() => Save.Save(Data);

        public bool GoToMenu() => Flow.GoToMenu();

        public bool StartRace(LevelDefinition level)
        {
            if (level != null) SelectedLevel = level;
            return Flow.StartRace();
        }

        public bool StartNextRace()
        {
            LevelDefinition next = NextLevel();
            return next != null && StartRace(next);
        }

        /// <summary>Splash done (or none): Menu; without a Menu scene in the Build Profile, straight to the race.</summary>
        private void LeaveBoot()
        {
            _splash = null;
            if (!Flow.GoToMenu()) Flow.StartRace();
        }

        private Lives CreateLives()
        {
            LivesSettings settings = _livesSettings;
            if (settings == null)
            {
                Debug.LogWarning($"{nameof(GameRoot)}: '{nameof(_livesSettings)}' is not assigned; using default lives.", this);
                settings = ScriptableObject.CreateInstance<LivesSettings>();
            }

            return new Lives(settings.Max, settings.RefillSeconds, Data, Save, new UnityTimeSource());
        }

        private IUpgradeService CreateUpgrades()
        {
            if (_upgradeBranches == null || _upgradeBranches.Length == 0)
                Debug.LogWarning($"{nameof(GameRoot)}: '{nameof(_upgradeBranches)}' is empty; upgrades cannot be bought.", this);

            return new UpgradeService(_upgradeBranches, Data, Save, Wallet);
        }

        /// <summary>D25: no per-frame cost; the refill check runs about once per second.</summary>
        private void TickLives(float unscaledDeltaTime)
        {
            _livesTickTimer += unscaledDeltaTime;
            if (_livesTickTimer < 1f) return;

            _livesTickTimer = 0f;
            _lives.Tick();
        }

        private LevelDefinition DefaultLevel()
        {
            if (_scenes.DefaultLevel != null) return _scenes.DefaultLevel;
            return _scenes.Levels != null && _scenes.Levels.Count > 0 ? _scenes.Levels.Levels[0] : null;
        }

        private LevelDefinition NextLevel() => _scenes.Levels != null ? _scenes.Levels.NextAfter(SelectedLevel) : null;

        private RaceServices CreateRaceServices() =>
            new RaceServices(SelectedLevel, Save, Data, Wallet, this, Ads, _lives, Upgrades, PlayerInputOverride);

        private void OnRaceFinished(RaceResult result)
        {
            if (SelectedLevel == null || string.IsNullOrEmpty(SelectedLevel.Id))
            {
                Debug.LogWarning($"{nameof(GameRoot)}: the raced level has no id; progress not recorded.", SelectedLevel);
                return;
            }

            LevelDefinition next = NextLevel();
            Progress.RecordFinish(SelectedLevel.Id, result.Position, next != null ? next.Id : null);
        }

        private void ConfigureMenu(Scene scene)
        {
            scene.GetRootGameObjects(_roots);
            MenuBinder binder = null;
            for (int i = 0; i < _roots.Count && binder == null; i++)
                binder = _roots[i].GetComponentInChildren<MenuBinder>(true);
            _roots.Clear();

            if (binder != null) binder.Configure(new MenuContext(this, Progress, _scenes.Levels, SelectedLevel, Wallet, _lives, _settings, Iap, Upgrades));
            else Debug.LogError($"{nameof(GameRoot)}: no {nameof(MenuBinder)} in scene '{scene.name}'.");
        }
    }
}

using System;
using System.Collections.Generic;
using BMX.Core.Pooling;
using BMX.Core.Scenes;
using BMX.Core.Timing;
using BMX.Gameplay.AI;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Cameras;
using BMX.Gameplay.Input;
using BMX.Gameplay.Knockout;
using BMX.Gameplay.Levels;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Stunts;
using BMX.Gameplay.Track;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace BMX.Gameplay.Race
{
    /// <summary>
    /// Composition root of the race scene. Awake: validate data + services (Test Level with a level prefab is required).
    /// Start: <see cref="LevelLoader"/> builds the Test Level and calls <see cref="Init"/> with its <see cref="LevelRoot"/>, the only
    /// source of track, AI route, finish, boundary and pickups (D18, C1). Init: racers (player + AI from the level) →
    /// camera → track content → race, then <see cref="Built"/> (presenters bind here) and the intro begins (D12).
    /// </summary>
    public sealed class RaceInstaller : MonoBehaviour, ISceneReady
    {
        [Header("Scene")]
        [SerializeField] private RiderCameraController _rideCamera;
        [SerializeField] private IntroCameraController _introCamera;
        [SerializeField] private FinishCameraController _finishCamera;

        [Header("Level (D18)")]
        [SerializeField, Tooltip("Required. Level loaded at Start; its prefab's LevelRoot supplies track, AI route, finish, boundary and pickups.")]
        private LevelDefinition _testLevel;

        [Header("Data")]
        [SerializeField, Tooltip("Bike_Base prefab (logic + empty ModelRoot) used for the player and every AI racer.")]
        private Bike _bikePrefab;
        [SerializeField, Tooltip("D17: model used when a BikeDefinition has no model prefab (BikeModel_Greybox).")]
        private BikeVisualRig _defaultBikeModel;
        [SerializeField, Tooltip("Player's bike stats.")]
        private BikeDefinition _bikeDefinition;
        [SerializeField] private NitroSettings _nitroSettings;
        [SerializeField] private StuntSettings _stuntSettings;
        [SerializeField] private TouchInputSettings _inputSettings;
        [SerializeField] private RaceSettings _raceSettings;
        [SerializeField] private KnockoutSettings _knockoutSettings;

        [Header("Slow motion (D21)")]
        [SerializeField, Tooltip("Optional. Mixer whose exposed pitch parameter follows slow motion. Empty = audio pitch unchanged.")]
        private AudioMixer _audioMixer;
        [SerializeField, Tooltip("Exposed mixer parameter for pitch (1 = normal).")]
        private string _pitchParameter = "MasterPitch";

        [Header("Restart")]
        [SerializeField, Min(0f), Tooltip("Seconds after finish/fail before the race restarts. 0 = off (restart from the Results/Fail screen).")]
        private float _autoRestartDelay = 2f;

        private readonly List<Racer> _racers = new List<Racer>();
        private LevelDefinition _level;
        private TrackPath _track;
        private AIRoute _aiRoute;
        private TrackMarkers _markers;
        private FinishLine _finishLine;
        private Boundary _boundary;
        private PickupSpawner _pickupSpawner;
        private ITimeSource _time;
        private GestureDetector _gestures;
        private TouchRiderInput _touchInput;
        private PoolService _pools;
        private bool _restartPending;
        private float _restartTime;
        private LevelLoader _levelLoader;
        private bool _initRequested;
        private bool _initFailed;
        private RaceServices _services;
#if UNITY_EDITOR
        private KeyboardRiderInput _keyboardInput;
#endif

        public RaceSession Session { get; private set; }
        public RaceEvents Events { get; private set; }
        public PositionTracker Positions { get; private set; }
        public RaceController Race { get; private set; }
        public Bike PlayerBike { get; private set; }
        public bool IsBuilt { get; private set; }
        /// <summary>Loading screen hides once built, or once the build failed (errors logged).</summary>
        public bool IsReady => IsBuilt || _initFailed;
        /// <summary>From GameRoot via <see cref="Configure"/>, else <see cref="RaceServices.Standalone"/> with the Test Level. Null before Start.</summary>
        public RaceServices Services => _services;
        public LevelDefinition TestLevel => _testLevel;
        /// <summary>The level this race was built from (null until built).</summary>
        public LevelDefinition Level => _level;
        /// <summary>D21; a pause menu calls SlowMotion.Stop() before pausing. Null until built.</summary>
        public SlowMotionController SlowMotion { get; private set; }
        /// <summary>G5: time-scale pause for the pause popup (D21). Null until built.</summary>
        public IRacePause Pause { get; private set; }
        public AIRecoveryController AIRecovery { get; private set; }

        /// <summary>Raised once everything is built, right before the first countdown. Late subscribers check <see cref="IsBuilt"/>.</summary>
        public event Action Built;

        private void Awake()
        {
            if (!HasDataReferences())
            {
                Fail();
                return;
            }

            _time = new UnityTimeSource();
            _gestures = new GestureDetector(_inputSettings);
            _pools = new PoolService(transform);
            Session = new RaceSession();
            Events = new RaceEvents();
            Positions = new PositionTracker(_raceSettings.PositionSortInterval);
        }

        private void Start()
        {
            if (_initRequested) return;

            _initRequested = true;
            if (_services == null) _services = RaceServices.Standalone(_testLevel);
            Session.Wallet = _services.Wallet;
            LevelDefinition level = _services.Level;
            if (!HasLoadableLevel(level))
            {
                Fail();
                return;
            }

            Transform levelParent = new GameObject("Level").transform;
            SceneManager.MoveGameObjectToScene(levelParent.gameObject, gameObject.scene);
            _levelLoader = new LevelLoader(levelParent);
            _levelLoader.Load(level, root => Init(level, root));
        }

        /// <summary>
        /// App flow: called by GameRoot after the scene loaded and before Start. <paramref name="services"/>.Level replaces the
        /// Test Level (null Level = Test Level). Ignored once the race started building.
        /// </summary>
        public void Configure(RaceServices services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (_initRequested)
            {
                Debug.LogWarning($"{nameof(RaceInstaller)}: Configure after Start is ignored.", this);
                return;
            }

            _services = services.Level != null ? services : services.WithLevel(_testLevel);
        }

        /// <summary>
        /// D18: builds the race on a loaded level. <paramref name="levelRoot"/> (required, complete) supplies track, AI route,
        /// finish, boundary and pickups. Runs once; a later call is ignored.
        /// </summary>
        public void Init(LevelDefinition level, LevelRoot levelRoot)
        {
            if (IsBuilt || Session == null) return;

            _initRequested = true;
            _level = level;
            if (!HasLevelReferences(levelRoot))
            {
                Fail();
                return;
            }

            _track = levelRoot.Track;
            _aiRoute = levelRoot.AIRoute;
            _markers = TrackMarkers.Build(levelRoot.transform);
            _finishLine = levelRoot.FinishLine;
            _boundary = levelRoot.Boundary;
            _pickupSpawner = levelRoot.PickupSpawner;

            BuildRacers();
            _rideCamera.Init(PlayerBike, Events);
            _pickupSpawner.Init(_track, new PickupContext(PlayerBike, Session, new CoinMagnet()), _pools);
            _pickupSpawner.Collected += OnPickupCollected;
            BuildRace();
            AIRecovery = new AIRecoveryController(_racers, _boundary, _aiRoute, _track, CreateVisibilityTest(), _raceSettings);
            var timeTarget = new UnityTimeScaleTarget(_rideCamera.Brain, CreatePitchSink());
            SlowMotion = new SlowMotionController(timeTarget);
            Pause = new RacePause(timeTarget, SlowMotion);
            SlowMotion.Bind(Events, PlayerBike);

            IsBuilt = true;
            Built?.Invoke();
            Race.Begin();
        }

        private void Update()
        {
            if (!IsBuilt) return;

            float unscaled = _time.UnscaledTime;
            _gestures.Tick(unscaled);
#if UNITY_EDITOR
            _keyboardInput?.Tick(unscaled);
#endif
            Race.Tick(_time.DeltaTime);
            if (Race.Phase == RacePhase.Racing) AIRecovery.Tick(_time.DeltaTime);
            SlowMotion.Tick(Time.unscaledDeltaTime);
            if (_restartPending && _time.Time >= _restartTime) RestartRace();
        }

        /// <summary>D21: never leave the app (or a pause) in slow motion.</summary>
        private void OnApplicationPause(bool paused)
        {
            if (paused) SlowMotion?.Stop();
        }

        private void OnDestroy()
        {
            SlowMotion?.Dispose();
            if (Race != null)
            {
                _pickupSpawner.Collected -= OnPickupCollected;
                Events.IntroStarted -= OnIntroStarted;
                Events.RaceStarted -= OnRaceStarted;
                Events.RaceFinished -= OnRaceFinished;
                Events.RaceFailed -= OnRaceFailed;
                Events.Revived -= OnRevived;
                Events.ReturnedToTrack -= OnReturnedToTrack;
                Race.Dispose();
            }

            _touchInput?.Dispose();
            _pools?.Dispose();
            _levelLoader?.Unload();
        }

        /// <summary>Resets coins, pickups, all racers and the cameras, then runs the intro again.</summary>
        public void RestartRace()
        {
            if (!IsBuilt) return;

            _restartPending = false;
            SlowMotion.Stop();
            Session.Reset();
            _pickupSpawner.RestoreAll();
            Race.ResetRacers();
            AIRecovery.Reset();
            _finishCamera.Stop();
            _rideCamera.Snap();
            Race.Begin();
        }

        private void BuildRacers()
        {
            Transform parent = new GameObject("Racers").transform;
            SceneManager.MoveGameObjectToScene(parent.gameObject, gameObject.scene); // not into an active environment scene
            var factory = new RacerFactory(_bikePrefab, _defaultBikeModel, parent, _track, _aiRoute, _markers, _nitroSettings, _stuntSettings);

            Racer player = factory.CreatePlayer(_bikeDefinition, _level.SlotAt(_level.PlayerGridSlot), CreatePlayerInput, _services.Upgrades);
            PlayerBike = player.Bike;
            AddRacer(player);

            for (int i = 0; i < _level.AICount; i++)
                AddRacer(factory.CreateAI(_level.AIAt(i), i, _level.SlotAt(_level.AISlotIndex(i))));
        }

        private void AddRacer(Racer racer)
        {
            _racers.Add(racer);
            Positions.Register(racer.Bike);
        }

        private void BuildRace()
        {
            float finishDistance = Mathf.Clamp(_finishLine.Distance, 0f, _track.Length);
            Race = new RaceController(
                _racers, Session, Events, Positions, _raceSettings, _knockoutSettings, finishDistance, _boundary, _level.ReturnToTrack,
                _level.FinishRewards, _level.CleanStuntBonus, _level.TimeLimit);
            Events.ReturnedToTrack += OnReturnedToTrack;
            Events.IntroStarted += OnIntroStarted;
            Events.RaceStarted += OnRaceStarted;
            Events.RaceFinished += OnRaceFinished;
            Events.RaceFailed += OnRaceFailed;
            Events.Revived += OnRevived;
        }

        private IRiderInput CreatePlayerInput(Bike bike)
        {
            if (_services.PlayerInput != null) return _services.PlayerInput();

            Func<bool> isAirborne = () => bike.IsAirborne;
            _touchInput = new TouchRiderInput(_gestures, _inputSettings, isAirborne);
#if UNITY_EDITOR
            _keyboardInput = new KeyboardRiderInput(_inputSettings, isAirborne);
            return new CombinedRiderInput(_touchInput, _keyboardInput);
#else
            return _touchInput;
#endif
        }

        private Action<float> CreatePitchSink()
        {
            if (_audioMixer == null || string.IsNullOrEmpty(_pitchParameter)) return null;

            AudioMixer mixer = _audioMixer;
            string parameter = _pitchParameter;
            return pitch => mixer.SetFloat(parameter, pitch);
        }

        /// <summary>§4.8: frustum test on the ride brain's camera (looked up once here, never Camera.main).</summary>
        private IVisibilityTest CreateVisibilityTest()
        {
            Camera camera = null;
            if (_rideCamera.Brain != null) _rideCamera.Brain.TryGetComponent(out camera);
            if (camera == null)
                Debug.LogWarning($"{nameof(RaceInstaller)}: the ride camera's brain has no Camera; AI may respawn on screen.", this);
            return new CameraFrustumVisibility(camera, _raceSettings.AIRecoveryScreenMargin);
        }

        private void OnPickupCollected(Pickup pickup)
        {
            int coins = pickup.CoinValue;
            if (coins > 0) Events.RaiseCoinCollected(pickup.VisualPosition, coins);
        }

        private void OnIntroStarted() => _introCamera.Play(PlayerBike);

        private void OnRaceStarted() => _introCamera.Stop();

        private void OnRaceFinished(RaceResult result)
        {
            _finishCamera.Play(PlayerBike);
            ScheduleRestart();
        }

        private void OnRaceFailed(RaceFailReason reason) => ScheduleRestart();

        private void OnReturnedToTrack() => _rideCamera.Snap();

        /// <summary>D27: the run continues, so the fail auto-restart is cancelled and the ride camera jumps to the respawned bike.</summary>
        private void OnRevived()
        {
            _restartPending = false;
            _rideCamera.Snap();
        }

        private void ScheduleRestart()
        {
            if (_autoRestartDelay <= 0f) return;

            _restartPending = true;
            _restartTime = _time.Time + _autoRestartDelay;
        }

        /// <summary>Everything except the level content, checked in Awake.</summary>
        private bool HasDataReferences()
        {
            bool ok = Require(_rideCamera, nameof(_rideCamera));
            ok &= Require(_introCamera, nameof(_introCamera));
            ok &= Require(_finishCamera, nameof(_finishCamera));
            ok &= Require(_bikePrefab, nameof(_bikePrefab));
            ok &= Require(_defaultBikeModel, nameof(_defaultBikeModel));
            ok &= Require(_bikeDefinition, nameof(_bikeDefinition));
            ok &= Require(_nitroSettings, nameof(_nitroSettings));
            ok &= Require(_stuntSettings, nameof(_stuntSettings));
            ok &= Require(_inputSettings, nameof(_inputSettings));
            ok &= Require(_raceSettings, nameof(_raceSettings));
            ok &= Require(_knockoutSettings, nameof(_knockoutSettings));
            return ok;
        }

        /// <summary>The level, its complete LevelRoot and the level's AI entries, checked in Init.</summary>
        private bool HasLevelReferences(LevelRoot levelRoot)
        {
            if (!Require(_level, nameof(_level)) || !Require(levelRoot, nameof(LevelRoot))) return false;
            if (!levelRoot.IsComplete)
            {
                Debug.LogError($"{nameof(RaceInstaller)}: LevelRoot '{levelRoot.name}' is missing track, AI route, finish, boundary " +
                               "or pickups (use Collect on the prefab). Race not started.", levelRoot);
                return false;
            }

            bool ok = true;
            for (int i = 0; i < _level.AICount; i++)
            {
                AIRacerEntry entry = _level.AIAt(i);
                if (entry.Profile != null && entry.Bike != null) continue;

                Debug.LogError($"{nameof(RaceInstaller)}: AI racer {i} in '{_level.name}' needs a profile and a bike. Race not started.", _level);
                ok = false;
            }

            return ok;
        }

        /// <summary>The level to race (GameRoot.SelectedLevel, else the Test Level) must exist and have a level prefab.</summary>
        private bool HasLoadableLevel(LevelDefinition level)
        {
            if (level == null)
            {
                Debug.LogError($"{nameof(RaceInstaller)}: no level (GameRoot selected none and the Test Level is empty). Race not started.", this);
                return false;
            }

            if (level.LevelPrefab != null) return true;

            Debug.LogError($"{nameof(RaceInstaller)}: level '{level.name}' has no level prefab. Race not started.", level);
            return false;
        }

        /// <summary>Stops the installer but reports ready, so a loading screen does not wait forever.</summary>
        private void Fail()
        {
            _initFailed = true;
            enabled = false;
        }

        private bool Require(UnityEngine.Object reference, string field)
        {
            if (reference != null) return true;

            Debug.LogError($"{nameof(RaceInstaller)}: '{field}' is not assigned. Race not started.", this);
            return false;
        }
    }
}

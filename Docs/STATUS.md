# STATUS.md — BMX Stunt

Keep under 30 lines. Claude reads this at the start of each chat.

## Current
- **Milestone:** Sprint 2 — Day 5 (Menus GUI from the Milanote board, D27)
- **Active task:** Day 5 L5 wrap-up (run BMX/Setup/Rebuild Menu Scene first); V1 still pending (your test pass)
- **Unity version:** 6000.3 (URP 17.3)
- **Last updated:** 2026-12-03

## Done (latest first, 1 line each)
- G9 auto-setup (D28): Rebuild Menu Scene (and Create Boot + Menu) now also builds SettingsPopup.prefab (Milanote layout, PopupView + SettingsView wired, inactive), creates / assigns AppLinks, wires MenuBinder (_popups, _settingsPopup, _settingsView, _appLinks), runs the Audio Mixer setup and fills empty GameRoot._audioMixer (Boot) + SfxPlayer._output (Race); UiLayoutKit shared by the screen builders
- G9 Settings (popup over the Main Screen): SettingsView + SettingsPresenter (Music / SFX / Haptics, Remove Ads hidden once removed, Restore, Privacy / Contact from the AppLinks SO, Close); IGameSettings / GameSettings applied to the mixer (MixerAudioVolumes) and IHaptics; SaveData v3 + SaveMigrationV2Settings; SfxPlayer output group; BMX/Setup/Audio Mixer; 11 tests
- G8 fix (D28): MainScreenLayoutBuilder (MainScreen.prefab in the Milanote layout: top bar Profile · Lives + timer · Coins · Settings, Store, big PLAY + LEVEL n) + BMX/Setup/Rebuild Menu Scene (Milanote Main Screen): old Menu.unity, MenuScreen / MainScreenScreen / LevelEntry prefabs and MenuView / IMenuView / LevelEntryView / MenuPresenter (+ tests) go to the trash; Create Boot + Menu uses the new layout
- G8 Main Screen (D27): MainScreenView + MainScreenPresenter (PLAY furthest unlocked level, off at 0 lives; coins via IWallet; lives + m:ss timer via ILives; Settings via PopupStack; Profile / Store disabled), MenuBackdrop (3D bike, own camera); MenuContext + Wallet / Lives; Garage state removed; builder makes the new Menu; 7 tests
- G7 Splash + Loading: SplashSettings SO, SplashView + SplashPresenter (min seconds + GameRoot.IsReady → Menu, ticked by GameRoot); LoadingScreenView restyle (art, unscaled tire spin only while visible, "Loading… n%" zero-GC, UITheme); 3 tests
- 44b Lives (D25): LivesSettings SO, ILives / Lives (UTC refill via ITimeSource.UtcNow, ticked 1 / s from GameRoot, clock-back safe); SaveData v2 (lives, lastRefillUtc) + SaveMigrationV1Lives; GameRoot.Lives; 10 tests
- 41 Wallet: IWallet / Wallet (Meta/Economy, SaveData.Coins, saved on every change); GameRoot.Wallet → RaceServices.Wallet (standalone = in-memory); RaceSession.Bank adds to the wallet on finish only (D8); Wallet + session + services tests
- G1 UI foundations: PopupStack (+ PopupStackHost back key, PopupView fade), UITheme SO; IAdsService / IIapService / IHaptics (Core/Services); EditorFakeAds (GameRoot fail toggle), EditorFakeIap (SaveData.AdsRemoved), MobileHaptics; GameRoot exposes Ads / Iap / Haptics; PopupStack tests
- G0 Decisions: D23–D27 Accepted — 4 racers (player + 3 AI), time limit per level (0 = off), lives 3 / 15 min, branches Tires / Body / Nitro; ARCHITECTURE §4.9, §4.11, §4.12, §5 updated
- 40 Rewards: RaceRewards + RewardCalculator (finish reward by position from LevelDefinition, clean-stunt bonus, knockout coins, collected); session banks run coins + bonus only on finish (D8); Results ShowRewards breakdown; tests
- 39 AI recovery: AIRecoveryTracker (stuck below speed for time, or off course; last safe distance), AIRecoveryController respawns at the lane on the last safe point only when bike + point are off screen (CameraFrustumVisibility on the ride brain camera); RaceSettings AI recovery fields; tests
- 38 AI ramps + boost: TrackMarkers (obstacles, ramps, boost pads; anchored, sorted, built once per race); AI lines up on ramps its lane reaches (RampConsistency roll per ramp), steers onto nearby pads, corner slow-down kept; tests
- 37 AI avoidance: TrackObstacleIndex (anchored obstacles sorted by distance, built once per race); AIRiderInput looks ahead speed × AIProfile.AvoidanceReaction, shifts lane round the first blocking obstacle, coasts when a minor one cannot be passed; tests
- 36c Scenes: BMX/Setup/Create Boot + Menu Scenes (Boot: GameRoot + loading screen; Menu: UI camera, EventSystem, MenuScreen, MenuBinder; LevelCatalog, AppSceneSettings, LevelEntry prefab), Build Profile Boot→Menu→Race, Validate Scene Split
- 36b UI tooling (D22): SafeArea, Auto-Bind (fallback ViewInspector + context menu, Create Missing), BMX → UI → Create Screen…, Collect Views on RaceInstaller/MenuBinder; name-rule tests
- 36 Menu: MenuView/Presenter/Binder + LevelEntryView, LevelCatalog, LevelProgress (finish unlocks next, best position); Results Next/Menu via IAppNavigator
- 35 App flow: GameRoot (only singleton), GameStateMachine Menu/Garage/Race/Results, SceneLoader + loading screen + IPrewarmable hook, RaceServices → RaceInstaller.Configure, SelectedLevel (D18)
- 34 Save (M0 gap): versioned SaveData, JsonSaveService (temp-file atomic write + .bak fallback), ISaveMigration hook; 11 EditMode tests
- C1 cleanup: RaceInstaller loads only from the Test Level's LevelRoot; RideTest.unity + TrackRoad mesh deleted; Ride Test menu → Race.unity
- S1 slow motion (D21): SlowMotionProfile/Curve/Controller, ITimeScaleTarget, SlowMo_Flip; BikeSteeringTests fixed (wide test track); EditMode suite green
- Track builder (D19/D20): TrackProfile, TrackMeshGenerator, TrackBuilder (live rebuild, bake, width, banking), TrackAnchor, validation window, ground snap/conform
- Levels (D18): Race.unity + Level_RideTest prefab/asset, LevelRoot, LevelLoader, environment None/Prefab/AdditiveScene, ThemeDefinition
- Bike model swap (D17): Bike_Base + BikeModel_Greybox, optional BikeDefinition model
- Handling (D16): front suspension + steering feel via BikeHandlingSettings
- Day 3: intro + controls (D12), HUD position (D13), stunts + landing, per-stunt camera (D14), airtime cue, magnet, ×2, boundaries, nitro on pads (D15)
- Days 1–2: ride, ramps, obstacles, pickups, HUD, race states, positions, 3 AI, knockout, results/fail, finish camera

## Next up
1. Day 5 Menus: V1, G0 decisions, G1 UI foundations, 41 Wallet, 44b Lives, G7 Splash + Loading, G8 Main Screen, G9 Settings
2. Day 6 Race screens: R1 timer, R2 revive, G2 HUD, G3 Level Complete, G4 Level Fail, G5 Pause
3. Day 7: 42–43 upgrades, G6 Upgrades screen, 46 economy + smoke tests · Day 8 content · Day 9 polish

## Later list
- TrackBuilder inspector (T4), slope-based speed, crest lift-off, closed-loop tracks

## Known gaps
- 33e: realistic suspension baseline not confirmed as asset defaults
- Run BMX/Setup/Create Boot + Menu Scenes once; Results Next/Menu buttons + reward labels inside ResultsPanel → Day 6 G3; Garage replaced by Upgrades screen (D27); upgrades not wired; nothing consumes lives yet (G4); Boot splash + loading art set up by hand (builder unchanged, D17); run BMX/Setup/Rebuild Menu Scene (Milanote Main Screen) once (Main Screen + Settings popup + audio wiring, all automatic); fill the Privacy / Contact URLs in Data/UI/AppLinks; Boot splash / loading and race screens not yet on a D29 builder (Day 6 U1) → Days 5–7; app-flow states have no tests → Day 7 smoke tests
- Designer still to confirm D6–D7, AI stunts, launch level count, Boss offer, Store/Profile designs

## Notes for Claude
- D29: every new UI ships with an Editor `XLayoutBuilder` (UiLayoutKit, Milanote layout) registered in its scene entry point (Rebuild Menu Scene / Apply Race UI / Apply All UI) — no manual Inspector wiring; entry points idempotent, fill empty refs only, never break the loop
- D28: Menu.unity + MainScreen.prefab are rebuilt from code (MainScreenLayoutBuilder); legacy level select is gone — never reintroduce MenuView / LevelEntryView
- D27: GUI follows the Milanote board + wireframes; Main Screen is home, Garage state retired; every step ends with the loop check Boot → Main → Race → Complete/Fail → Main
- D22: UI tools are Editor-only and create-only; runtime Views keep explicit [SerializeField] refs (no runtime Find)
- D21: anything touching Time.timeScale must restore it (1, base fixedDeltaTime) on every exit path; UI tweens use unscaled time
- D19: track meshes are baked per level (Level_<Name>_Road_*); shared Art/Greybox TrackRoad mesh deleted in C1 (only RideTest.unity used it); TrackPath keeps the _halfWidth fallback
- D18: levels load only through RaceInstaller._testLevel (required, needs a level prefab) → LevelRoot; RideTest.unity + legacy scene-reference path removed (C1); "Create Ride Test Scene" builds Race.unity + Level_RideTest; never rename existing serialized fields
- D17: never write to `Art/`, `Prefabs/Bikes/` (except `BikeModel_Greybox`) or existing tuning assets; builders create only what is missing
- Existing classes not to rewrite: Bike, RaceInstaller, RaceController, PickupSpawner — change members only
- Deviations from ARCHITECTURE.md: input settings SO is `TouchInputSettings`; extra `KeyboardRiderInput` + `CombinedRiderInput` for Editor

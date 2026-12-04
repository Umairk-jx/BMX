# STATUS.md — BMX Stunt

Keep under 30 lines. Claude reads this at the start of each chat.

## Current
- **Milestone:** Sprint 2 — Day 5 (Menus GUI from the Milanote board)
- **Active task:** Day 5 step V1 — verify the current loop, then G0 decisions D23–D27
- **Unity version:** 6000.3 (URP 17.3)
- **Last updated:** 2026-12-03

## Done (latest first, 1 line each)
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
2. Day 6 Race screens: 40 rewards, R1 timer, R2 revive, G2 HUD, G3 Level Complete, G4 Level Fail, G5 Pause
3. Day 7: 42–43 upgrades, G6 Upgrades screen, AI 37–39, 46 economy + smoke test · Days 8–9: content, polish

## Later list (feature freeze until Day 4 done)
- TrackBuilder inspector (T4), slope-based speed, crest lift-off, closed-loop tracks

## Known gaps
- 33e: realistic suspension baseline not confirmed as asset defaults
- Run BMX/Setup/Create Boot + Menu Scenes once; Race Results still need Next/Menu buttons inside ResultsPanel; no Garage scene; Meta (wallet, upgrades) not wired; app-flow states have no tests (need scenes)
- Designer still to confirm D6–D7, AI count (HUD shows /20), AI stunts, D24 time limit, D25 lives, D26 upgrade branches, Boss offer, Store/Profile designs

## Notes for Claude
- D27: GUI follows the Milanote board + wireframes; Main Screen is home, Garage state retired; every step ends with the loop check Boot → Main → Race → Complete/Fail → Main
- D22: UI tools are Editor-only and create-only; runtime Views keep explicit [SerializeField] refs (no runtime Find)
- D21: anything touching Time.timeScale must restore it (1, base fixedDeltaTime) on every exit path; UI tweens use unscaled time
- D19: track meshes are baked per level (Level_<Name>_Road_*); shared Art/Greybox TrackRoad mesh deleted in C1 (only RideTest.unity used it); TrackPath keeps the _halfWidth fallback
- D18: levels load only through RaceInstaller._testLevel (required, needs a level prefab) → LevelRoot; RideTest.unity + legacy scene-reference path removed (C1); "Create Ride Test Scene" builds Race.unity + Level_RideTest; never rename existing serialized fields
- D17: never write to `Art/`, `Prefabs/Bikes/` (except `BikeModel_Greybox`) or existing tuning assets; builders create only what is missing
- Existing classes not to rewrite: Bike, RaceInstaller, RaceController, PickupSpawner — change members only
- Deviations from ARCHITECTURE.md: input settings SO is `TouchInputSettings`; extra `KeyboardRiderInput` + `CombinedRiderInput` for Editor

# ROADMAP.md — BMX Stunt

Tick tasks as they finish. Each milestone ends **playable on device**. Details: `ARCHITECTURE.md` §6.

## M0 — Setup
- [ ] Unity 6 LTS URP project, portrait, Android/iOS settings, IL2CPP
- [x] Packages: Input System, Splines, Cinemachine 3, TMP, Test Framework
- [x] Folders + asmdefs (Core, Meta, Gameplay, UI, App, Tests)
- [x] Core: `IState`, `StateMachine<T>`, `PoolService`, `IPoolable`, `ITimeSource`
- [x] Save: `ISaveService`, `JsonSaveService`, versioned `SaveData` + round-trip test
- [x] Boot scene, `GameRoot`, `GameStateMachine`, `SceneLoader`
- **Done:** builds to device; save test green

## M1 — Ride
- [x] `TrackPath` (spline evaluate, length, half-width)
- [x] `BikeDefinition`, `BikeStats`, `BikeMotor`, `BikeSteering` + tests
- [x] `InputSettings`, `GestureDetector`, `IRiderInput`, `TouchRiderInput`
- [x] `Bike` + `GroundedState`, `Boundary`
- [x] `CameraProfile`, `RiderCameraController` (ride cam)
- [x] Handling feel (D16): `BikeHandlingSettings`, `SpringDamper`, `SuspensionModel` (front suspension), steering curves + inertia, `BikeLean` (yaw, lean, counter-steer)
- [x] Bike model swap (D17): `Bike_Base` + `BikeVisualRig`, greybox fallback model, builders create-only-if-missing
- [x] Track builder (D19): `TrackProfile`, `TrackMeshGenerator` + tests, `TrackBuilder` (live rebuild, bake, chunks, width, banking), `TrackAnchor`, validation
- [x] Greybox track
- **Done:** hold/coast/steer feels right at 60 fps on device

## M2 — Ramps & stunts
- [x] `Ramp`, `RampFlightPath`, `AirborneState`, `LandingState`
- [x] `StuntDefinition` (Barspin, Flip), `StuntController`
- [x] `LandingEvaluator` + tests (Clean / Rough / Failed)
- [x] Airtime cue widget, stunt camera
- **Done:** one stunt per jump; landing rules match GDD

## M3 — Track elements
- [x] `Obstacle` (minor/major), `BoostPad`
- [x] `NitroSettings`, `NitroTank` + tests, `BoostPadNitroTrigger` (D15, replaced SwipeNitroTrigger), HUD nitro bar
- [x] `Pickup` (pooled), effects: Coin, Nitro, Magnet, ×2; `ActiveEffects` + HUD timers
- [x] Pools prewarmed per level
- **Done:** all GDD elements work; 0 GC in race

## M4 — Race loop
- [x] `RaceEvents`, `RaceController`, `RaceStateMachine` (Intro/Racing/Finished/Failed — D12)
- [x] Intro: `CM_Intro` 360° orbit + controls panel + Start (D12); HUD race position (D13)
- [x] `RaceSession` (run coins banked on finish), `FinishLine`, `PositionTracker`
- [x] HUD position, Results + Fail screens (View/Presenter)
- [x] `RaceInstaller`
- [x] Levels (D18): `LevelRoot`, `LevelLoader` (environment None / Prefab / Additive Scene), `ThemeDefinition`, `Race.unity` + `Level_RideTest`
- **Done:** full race start → finish/fail → results

## M5 — AI
- [x] `AIProfile`, `AIRoute`, `AIRiderInput` lanes, `RacerFactory`, `LevelDefinition`
- [x] AI avoidance, ramps, corners, boost (`TrackObstacleIndex`, `TrackMarkers`)
- [x] Off-screen respawn / recovery (`AIRecoveryTracker`, `AIRecoveryController`)
- **Done:** 5 AI finish without getting stuck; no rubber-banding

## M6 — Knockout
- [x] `KnockoutSettings`, `KnockoutResolver` + tests, `KnockedState`
- [x] Pooled "KNOCKOUT! +coins" popup, SFX, camera impulse
- **Done:** strong hits knock AI out; weak hits slow the player

## M7 — Meta + GUI (Days 5–7, Milanote board, D23–D27)
- [x] `LevelProgress`, Menu (level select — replaced by Main Screen, D27)
- [ ] Decisions D23–D27; UI foundations: `PopupStack`, `UITheme`, `IAdsService` / `IIapService` / `IHaptics` + Editor fakes
- [ ] `Wallet`, `Lives` + tests
- [ ] Splash, Loading, Main Screen, Settings popup (Day 5)
- [x] Rewards: `RaceRewards`, `RewardCalculator` (Day 4 step 40)
- [x] UI build pipeline (D28/D29): layout builders, Rebuild Menu Scene (Main Screen + Settings popup + audio wiring)
- [ ] Apply Race UI + Apply All UI entry points (D29, Day 6 U1)
- [ ] Race timer / Out of time (D24), Revive; HUD, Level Complete, Level Fail, Pause (Day 6)
- [ ] `UpgradeBranchDefinition`, `UpgradeService`, `BikeStatsCalculator` + tests, Upgrades screen (Day 7)
- [ ] Store, Profile, Boss offer (waiting for designs)
- **Done:** Boot → Splash → Main → Race → Complete/Fail → Main; coins, lives, upgrades and settings persist; no paywalled level

## M8 — Content
- [ ] Modular track kit, themes Snow / Forest / Desert, weather FX
- [ ] 3–6 tracks, rider + 3 NPC outfits, props
- **Done:** each theme playable; weather never hides hazards

## M9 — Polish & performance
- [ ] Camera/feel tuning, audio, VFX, LODs, batching, atlases
- [ ] Device profiling vs budgets in `CODING_STANDARDS.md` §7
- [ ] Economy pass (all values in SOs)
- **Done:** stable 60 fps mid-range; release candidate

# ROADMAP.md — BMX Stunt

Tick tasks as they finish. Each milestone ends **playable on device**. Details: `ARCHITECTURE.md` §6.

## M0 — Setup
- [ ] Unity 6 LTS URP project, portrait, Android/iOS settings, IL2CPP
- [ ] Packages: Input System, Splines, Cinemachine 3, TMP, Test Framework
- [ ] Folders + asmdefs (Core, Meta, Gameplay, UI, App, Tests)
- [ ] Core: `IState`, `StateMachine<T>`, `PoolService`, `IPoolable`, `ITimeSource`
- [ ] Save: `ISaveService`, `JsonSaveService`, versioned `SaveData` + round-trip test
- [ ] Boot scene, `GameRoot`, `GameStateMachine`, `SceneLoader`
- **Done:** builds to device; save test green

## M1 — Ride
- [ ] `TrackPath` (spline evaluate, length, half-width)
- [ ] `BikeDefinition`, `BikeStats`, `BikeMotor`, `BikeSteering` + tests
- [ ] `InputSettings`, `GestureDetector`, `IRiderInput`, `TouchRiderInput`
- [ ] `Bike` + `GroundedState`, `Boundary`
- [ ] `CameraProfile`, `RiderCameraController` (ride cam)
- [ ] Greybox track
- **Done:** hold/coast/steer feels right at 60 fps on device

## M2 — Ramps & stunts
- [ ] `Ramp`, `RampFlightPath`, `AirborneState`, `LandingState`
- [ ] `StuntDefinition` (Barspin, Flip), `StuntController`
- [ ] `LandingEvaluator` + tests (Clean / Rough / Failed)
- [ ] Airtime cue widget, stunt camera
- **Done:** one stunt per jump; landing rules match GDD

## M3 — Track elements
- [ ] `Obstacle` (minor/major), `BoostPad`
- [ ] `NitroSettings`, `NitroTank` + tests, `SwipeNitroTrigger`, HUD nitro bar
- [ ] `Pickup` (pooled), effects: Coin, Nitro, Magnet, ×2; `ActiveEffects` + HUD timers
- [ ] Pools prewarmed per level
- **Done:** all GDD elements work; 0 GC in race

## M4 — Race loop
- [ ] `RaceEvents`, `RaceController`, `RaceStateMachine` (Countdown/Racing/Finished/Failed)
- [ ] `RaceSession` (run coins banked on finish), `FinishLine`, `PositionTracker`
- [ ] HUD position, Results + Fail screens (View/Presenter)
- [ ] `RaceInstaller`
- **Done:** full race start → finish/fail → results

## M5 — AI
- [ ] `AIProfile` ×3, `AIRoute`, `AIRiderInput` (steer, avoid, corner, boost)
- [ ] `RacerFactory`, `LevelDefinition`, off-screen respawn
- **Done:** 5 AI finish without getting stuck; no rubber-banding

## M6 — Knockout
- [ ] `KnockoutSettings`, `KnockoutResolver` + tests, `KnockedState`
- [ ] Pooled "KNOCKOUT! +coins" popup, SFX, camera impulse
- **Done:** strong hits knock AI out; weak hits slow the player

## M7 — Meta
- [ ] `Wallet`, `UpgradeBranchDefinition`, `UpgradeService`, `BikeStatsCalculator` + tests
- [ ] `LevelProgress`, Menu (level select), Garage (3 branches + preview)
- **Done:** upgrades persist and change stats; no paywalled level

## M8 — Content
- [ ] Modular track kit, themes Snow / Forest / Desert, weather FX
- [ ] 3–6 tracks, rider + 3 NPC outfits, props
- **Done:** each theme playable; weather never hides hazards

## M9 — Polish & performance
- [ ] Camera/feel tuning, audio, VFX, LODs, batching, atlases
- [ ] Device profiling vs budgets in `CODING_STANDARDS.md` §7
- [ ] Economy pass (all values in SOs)
- **Done:** stable 60 fps mid-range; release candidate

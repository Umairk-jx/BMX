# SPRINT_3DAY.md — BMX Stunt prototype

Goal: a playable greybox prototype in 3 days (about 10 h/day). One track, a race against 3 AI, stunts, knockout, results. The full plan stays in `ROADMAP.md`.

## Assumptions (change later in DECISIONS.md)
- Nitro = swipe up on ground (D5) · knockouts player-only (D6) · chase cam (D7) · 3 AI per race.

## Day 1 — Setup + ride
- [ ] 1 h — Step 0: add Splines + Cinemachine 3; remove AI Assistant/Inference, Visual Scripting, Multiplayer Center, XR/VR, Cloth, Vehicles (Collab unless used); move `Claude outputs/`, `TutorialInfo/`, `Readme.asset` out of `Assets/`; portrait, IL2CPP ARM64, Input System only, Incremental GC; mobile URP asset on all quality levels; Git (`.gitignore`, Force Text, Visible Meta)
- [ ] 2 h — M0: `_Project` folders, asmdefs, `StateMachine<T>`, `PoolService`, `GameRoot`, Boot scene (save = interface stub)
- [ ] 4 h — M1: `TrackPath`, `BikeMotor`, `BikeSteering`, `GestureDetector`, `TouchRiderInput`, `Bike` + `GroundedState`
- [ ] 2 h — Greybox spline track (~600 m), Cinemachine ride camera
- [ ] 1 h — Device build, tune hold / coast / steer
- **Done:** ride a capsule along the track on a phone

## Day 2 — Ramps, stunts, track elements
- [ ] 4 h — M2: `Ramp`, `RampFlightPath`, `AirborneState`, `LandingState`, `StuntController`, `LandingEvaluator` + tests
- [ ] 1 h — 2 placeholder stunt animations (Barspin, Flip)
- [ ] 3 h — M3 lite: `Obstacle`, `BoostPad`, pooled coin + nitro pickups, `NitroTank` + `SwipeNitroTrigger`
- [ ] 1 h — HUD: coins + nitro bar
- [ ] 1 h — Device build, Profiler GC check
- **Done:** jumps, stunts, crashes, coins and nitro work

## Day 3 — Race + AI + knockout
- [ ] 3 h — M4: `RaceEvents`, `RaceController` (Countdown/Racing/Finished/Failed), `RaceSession`, `PositionTracker`, `FinishLine`, `RaceInstaller`
- [ ] 3 h — M5 lite: 3 AI on lanes at profile speed (no avoidance yet), `RacerFactory`
- [ ] 2 h — M6: `KnockoutResolver` + tests, `KnockedState`, pooled "KNOCKOUT!" popup
- [ ] 1 h — Results + Fail screens, restart
- [ ] 1 h — Final device build, bug pass
- **Done:** full race vs 3 AI with stunts, knockouts and results

## Deferred to ROADMAP
Save/garage/upgrades (M7) · themes, weather, art (M8) · magnet + ×2 pickups, AI avoidance + ramp use, stunt camera · polish/perf (M9)

# SPRINT_DAY1.md — Setup, ride, ramps, stunts, track elements (~13.5 h)

**Done when:** ride, jump, stunt, crash, collect coins and use nitro on a phone.
Assumptions: nitro = swipe up on ground (D5) · knockouts player-only (D6) · chase cam (D7) · 3 AI.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 1, step <#>. Plan: Docs/Sprint/SPRINT_DAY1.md. Use D5–D7 as proposed.
Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```
New chat every 2–3 steps.

---

### [ ] 1. Step 0 clean-up — 0.5 h
```
Do Step 0 from SPRINT_DAY1.md. Edit Packages/manifest.json: add Splines + Cinemachine 3; remove AI Assistant/Inference, Visual Scripting, Multiplayer Center, XR/VR, Cloth, Vehicles.
Then give the Editor checklist (Player Settings, URP, Git) in ≤10 bullets + a Unity .gitignore.
```
Manual: move `Claude outputs/`, `TutorialInfo/`, `Readme.asset` out of `Assets/`.

### [ ] 2. Folders + asmdefs — 0.25 h
```
M0: create Assets/_Project folder tree and asmdefs per ARCHITECTURE.md §3 (Core, Meta, Gameplay, UI, App, Tests.EditMode, Tests.PlayMode). References downward only.
```

### [ ] 3. Core — 0.5 h
```
M0 Core: IState, StateMachine<TState>, IPoolable, PoolService (ObjectPool<T> + prewarm), ITimeSource + UnityTimeSource, ISaveService (interface only). EditMode tests for StateMachine.
```

### [ ] 4. App boot — 0.25 h
```
M0 App: GameRoot (only singleton), GameStateMachine (Boot → Race for now), SceneLoader. Boot scene setup in ≤5 bullets.
```

### [ ] 5. Track — 0.75 h
```
M1: TrackPath per ARCHITECTURE.md §4.2 — wraps SplineContainer; Evaluate(distance, lateral) → Pose, Length, HalfWidthAt. Zero GC.
```

### [ ] 6. Bike logic — 0.75 h
```
M1: BikeDefinition SO, BikeStats struct, BikeMotor, BikeSteering per §4.3 (plain C#). EditMode tests for BikeMotor.
```

### [ ] 7. Input — 0.75 h
```
M1: InputSettings SO, IRiderInput, GestureDetector (EnhancedTouch + mouse in Editor), TouchRiderInput per §4.1. Swipe up = stunt in air, nitro on ground.
```

### [ ] 8. Bike + grounded state — 0.75 h
```
M1: Bike MonoBehaviour, BikeStateMachine, GroundedState, Boundary clamp. Minimal RaceInstaller that spawns one player bike on the TrackPath.
```

### [ ] 9. Camera + greybox track — 1 h
```
M1: CameraProfile SO + RiderCameraController (Cinemachine 3, speed-based damping/FOV) per §4.10, ride cam only.
Give greybox track setup (~400 m, 2 ramps) in ≤5 bullets.
```

### [ ] 10. Ramps + air states — 1.5 h
```
M2: Ramp, RampFlightPath, AirborneState, LandingState per §4.3–4.4. Steering off in air.
```

### [ ] 11. Stunts + landing — 2 h
```
M2: StuntDefinition SO, StuntController, LandingEvaluator + EditMode tests (Clean/Rough/Failed), code-driven Barspin/Flip mesh rotation.
```

### [ ] 12. Obstacles + boost pad — 0.5 h
```
M3: Obstacle (Minor = wobble + speed loss, Major = crash → CrashedState), BoostPad (no nitro use).
```

### [ ] 13. Nitro — 0.75 h
```
M3: NitroSettings SO, NitroTank + EditMode tests, INitroTrigger, SwipeNitroTrigger per §4.5. Never exceeds cap.
```

### [ ] 14. Pickups — 0.75 h
```
M3: pooled Pickup, IPickupEffect, CoinEffect, NitroEffect per §4.6. Once per run, reset on restart, prewarmed.
```

### [ ] 15. HUD — 0.5 h
```
HUD (MVP-lite): HudView + HudPresenter for run coins and nitro bar. Event-driven, TMP SetText, no per-frame updates.
```

### [ ] 15b. Pickup collect animation — 1 h
```
Pickup feedback (D11): PickupFeedbackSettings SO; idle spin/bob for all pickups from one PickupAnimator (single Update, no per-pickup scripts);
on collect: pooled particle burst + pooled coin icon flying to the HUD coin counter, HUD count pops on arrival. Event-driven from CoinCollected, zero GC.
```

### [ ] 16. Device check — 1 h
```
Device build results: <fps, ms, GC alloc, top 3 Profiler markers>. Feel issues: <steer/coast notes>.
Suggest the top 3 fixes and tuning values.
```

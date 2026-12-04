# SPRINT_DAY3.md — Intro, position HUD, stunts + missing gameplay (~13.5 h)

**Done when:** swipe up/down in the air does Barspin/Flip; Clean/Rough/Failed landings follow the GDD; magnet and ×2 work with HUD timers; stunt camera on high jumps.
Assumptions: D5–D7 as proposed · AI do not do stunts (visual-only later if wanted).

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 3, step <#>. Plan: Docs/Sprint/SPRINT_DAY3.md. Use D5–D7 as proposed.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

---

### [ ] 25a. Intro state + 360° camera (D12) — 1.5 h
```
D12: replace RaceCountdownState with RaceIntroState (all racers in HeldState until RaceController.RequestStart()).
RaceEvents: add IntroStarted, remove CountdownTick. IntroCameraProfile SO + IntroCameraController: CM_Intro Cinemachine 3 camera
orbiting 360° around the player during Intro, blend to CM_Ride on RaceStarted. Read RaceController, RaceStateMachine, RaceEvents, RaceSettings,
RiderCameraController. Changed members only; list Countdown files to delete.
```

### [ ] 25b. Controls panel + Start (D12) — 1 h
```
D12: IntroView + IntroPresenter (MVP-lite): controls panel (hold = accelerate, drag = steer, swipe up/down in air = stunts,
swipe up on ground = nitro), Start button + tap anywhere → RaceController.RequestStart(), fade out, HUD hidden until RaceStarted.
Update RaceInstaller wiring and the greybox HUD/Results builder to remove the countdown UI.
```

### [ ] 25c. HUD race position (D13) — 0.5 h
```
D13: HudView/HudPresenter show "position/total" (e.g. 2/4) from PositionTracker's change event; TMP SetText with number args,
small pop on change (D10 tween), hidden during Intro. Changed members only.
```

### [ ] 26. Stunt data + landing rules — 1.5 h
```
M2 gap: StuntId, StuntDefinition SO (implements IStunt), LandingResult enum, LandingEvaluator (pure) + EditMode tests per ARCHITECTURE.md §4.4,
including body-upgrade landing tolerance as an input parameter. D14: StuntCameraMode enum (None / Impulse / StuntCamera),
StuntCameraSettings SO, and cameraMode + optional cameraSettings fields on StuntDefinition (data only, camera logic comes in step 30).
```

### [ ] 27. StuntController + bike wiring — 2 h
```
M2 gap: StuntController (one stunt per jump, tracks elapsed). Wire into AirborneState / LandingState / Bike.cs:
read IRiderInput.ConsumeStunt only while airborne; on touchdown Clean → continue, Rough → BikeWobble + speed loss, Failed → CrashedState.
Raise RaceEvents.StuntStarted(IStunt, RampJump) and StuntLanded(result, score). Changed members only for existing files.
```

### [ ] 28. Stunt visuals + score — 1.5 h
```
Barspin/Flip rotation in BikeVisuals driven by StuntController progress (code-driven, Animator later).
RaceSession adds stunt score/coins on Clean only (×2 multiplier hook). Pooled stunt-score popup (reuse KnockoutPopupView pattern).
```

### [ ] 29. Airtime / risk cue — 1 h
```
GDD airtime cue: RaceEvents.AirtimeUpdated(remaining, stuntProgress); small AirtimeCueView + Presenter near the rider, hidden on ground,
turns red when the stunt cannot finish before touchdown. Zero GC.
```

### [ ] 30. Stunt camera — 1 h
```
§4.10 + D14: StuntCameraDirector (plain C#) owned by RiderCameraController, listening to RaceEvents.StuntStarted.
Per stunt cameraMode: None → stay on CM_Ride; Impulse → CinemachineImpulseSource on start + landing; StuntCamera → switch to CM_Stunt
if RampJump apex ≥ threshold (StuntCameraSettings override, else CameraProfile) and rider visible (RaycastNonAlloc), return at landing − returnLeadTime.
Jumps without a stunt use CameraProfile.plainJumpMode. EditMode tests for the director's decision logic.
```

### [ ] 31. Magnet + ×2 + ActiveEffects — 2 h
```
§4.6: ActiveEffects (timed effects, no allocations), MagnetEffect (pulls coin pickups within radius via OverlapSphereNonAlloc),
ScoreMultiplierEffect (×2 stunt score, not coins). Builder update for greybox pickups. EditMode tests for ActiveEffects.
```

### [ ] 32. HUD effect timers + impact camera — 1 h
```
HUD: active-effect icons with remaining-duration fill (event-driven start/end, fill updated by one HUD tick).
Cinemachine impulse on minor obstacle hit and knockout (CinemachineImpulseSource, settings in CameraProfile).
```

### [ ] 33. Boundaries + device check — 1 h
```
§4.2 Boundary: lateral clamp + fail zones (off-course → RaceFailReason.OffTrack or return-to-track per LevelDefinition flag).
Then device build results: <fps, ms, GC, top 3 markers>. Top 3 fixes.
```

### [ ] 33b. Nitro on boost pads (D15) — 1 h
```
D15: nitro fires automatically when a bike crosses a BoostPad, no swipe. Add BoostPadNitroTrigger : INitroTrigger, remove SwipeNitroTrigger.
BoostPad on contact: if NitroTank.TryActivate() → nitro boost (speed + upgraded duration, nitro VFX/camera), else NitroSettings.padFallbackBoost.
Remove ConsumeNitro from IRiderInput and all implementations (Touch, Keyboard, Combined, AI); ground swipes ignored. Same rule for AI.
Update IntroView controls text ("ride over boost pads = nitro") and NitroTank tests. Read BoostPad, Bike, NitroTank, NitroSettings, INitroTrigger,
SwipeNitroTrigger, IRiderInput + implementations. Changed members only; list files to delete.
```

### [ ] 33c. Front suspension (D16) — 1.5 h
```
D16 suspension (option A, visual only): BikeHandlingSettings SO (suspension section), SpringDamper (pure, semi-implicit, travel clamp),
SuspensionModel (impulses: landing per LandingResult, Bike.Bumped, obstacle hit, track ripple; nitro/boost lift, hard-decel dip →
Compression 0..1 + FramePitch) + EditMode tests for both. BikeVisuals: new _suspensionPivot (fork lower + front wheel) moved along the fork
axis + frame pitch on the lean pivot. Greybox bike builder adds the pivot. Same for AI. Read Bike, BikeVisuals, BikeDefinition, BikeStats,
RideTestSceneBuilder. Changed members only.
```

### [ ] 33d. Steering feel (D16) — 1.5 h
```
D16 steering: BikeHandlingSettings steering section (steerInputCurve, steerBySpeed curve, lateral build-up/release rates, max visual yaw,
lean gain + lag, counter-steer angle + time). BikeSteering uses the curves + lateral inertia (tire grip scales response); BikeLean (pure):
visual yaw toward travel, lean from cornering force with lag, counter-steer flick on turn-in. BikeVisuals applies yaw × pitch × roll on the
lean pivot and counter-steer on the steer pivot; root pose, colliders and camera target unchanged. EditMode tests for BikeSteering and BikeLean.
Read BikeSteering, BikeVisuals, BikeStats, BikeDefinition, Bike, AIRiderInput. Changed members only.
```

### [ ] 33e. Realistic suspension values as defaults (D16) — 0.5 h
```
D16: apply the realistic suspension baseline from ARCHITECTURE.md §7 everywhere so it survives rebuilds:
(1) BikeHandlingSettings field initializers, (2) Data/Bikes/BikeHandlingSettings_Default.asset values, (3) BikeVisuals defaults
(fork axis (0, 0.96, -0.27), wheelbase 0.97) and the greybox bike builder (suspension pivot = lower fork + front wheel only, same fork axis + wheelbase).
Add live tuning in the Editor: rebuild SuspensionModel when BikeHandlingSettings changes in Play mode (OnValidate-driven change event or
version counter, Editor-only, no per-frame cost in builds). Read BikeHandlingSettings, BikeVisuals, RideTestSceneBuilder. Changed members only.
```

### [ ] 33f. Swappable bike model + greybox fallback (D17) — 1 h
```
D17: BikeVisualRig component (lean/steer/suspension pivots, wheel spin pivots, rider renderers, wheel radius, wheelbase, fork axis).
Split the greybox bike into Prefabs/Bikes/Bike_Base.prefab (Bike, kinematic Rigidbody, trigger, BikeVisuals, empty ModelRoot) and
Prefabs/Bikes/BikeModel_Greybox.prefab (current greybox mesh + BikeVisualRig with the ARCHITECTURE §7 fork axis/wheelbase).
BikeDefinition gets optional modelPrefab (BikeVisualRig); RacerFactory instantiates it under ModelRoot at race load, else BikeModel_Greybox;
BikeVisuals binds to the rig at runtime (no hard-wired pivots). Builders: create only if missing, may regenerate BikeModel_Greybox only,
never write to Art/, other Prefabs/Bikes/ prefabs or existing tuning assets. Read Bike, BikeVisuals, BikeDefinition, RacerFactory,
RaceInstaller, RideTestSceneBuilder, EditorAssetUtility. Changed members only; setup steps for an FBX model in ≤5 bullets.
```

### [ ] T1. Track builder — profile + mesh generator (D19) — 1.5 h
```
D19 part 1 (additive only, nothing existing changes): TrackProfile SO (cross-section segments: from/to across, height, material index,
UV width; edge props: prefab, spacing, side, offset; max sample step, max angle per step, chunk length, collider flag) and
TrackMeshGenerator (plain C#): sweep the profile along a SplineContainer with curvature/slope-adaptive sampling, banking from the spline up
vector, per-distance half-width provider, metre-based V UVs, ~50 m chunks with own bounds, submeshes per material. Reuse buffers (no
per-call LINQ). EditMode tests: straight, tight curve, hill crest, bank, width change, chunk split, UV continuity. Read TrackPath,
GreyboxTrackBuilder (for the current road layout only). New files only.
```

### [ ] T2. Track builder — TrackBuilder component + width/banking (D19) — 1.5 h
```
D19 part 2: TrackBuilder MonoBehaviour (profile, chunk parent, auto-bank toggle + factor + max angle, collider toggle) + Editor
TrackBuilderEditor: debounced live rebuild on Spline.Changed (Editor only), Bake button → Level_<Name>_Road_<n>.asset next to the level
prefab (never overwrite TrackRoad or other levels' meshes), edge-prop refresh. Width: SplineData<float> on TrackBuilder with Scene handles;
TrackPath.HalfWidthAt uses it when present, else the existing _halfWidth curve (no serialized field renamed). Read TrackPath,
TrackMeshGenerator, TrackProfile, EditorAssetUtility. Changed members only. End with a "RideTest still plays unchanged" checklist.
```

### [ ] T3. Track builder — TrackAnchor + validation + greybox migration (D19) — 1.5 h
```
D19 part 3: TrackAnchor (distance, lateral, height/yaw offsets; Editor re-snap on spline change: position, slope, bank) on Ramp, BoostPad,
Obstacle, FinishLine and pickup groups; validation (Scene colours + warning list: inner-edge fold, max slope, crest/dip curvature,
max bank, ramp landing corridor vs corners/obstacles/end, missing finish/start). Switch GreyboxTrackBuilder to TrackBuilder + a
Profile_Greybox asset + anchors for new builds only (create if missing, D17); RideTest.unity and the existing TrackRoad mesh stay untouched.
Read GreyboxTrackBuilder, GreyboxRampBuilder, Greybox*Builder, Ramp, BoostPad, Obstacle, FinishLine, TrackBuilder. Changed members only.
End with how to build a new curved/hilly track (≤6 bullets) and a regression checklist.
```

### [ ] T3b. Track ground tools — snap + conform (D20) — 1 h
```
D20 (Editor-only, Undo, no runtime change): TrackBuilder gets ground settings (groundMask, heightOffset, alignToNormal, conformStep,
smoothPasses, maxSlope). TrackGroundTools (Editor/Track): (A) Snap Knots to Ground — RaycastNonAlloc down from above each knot onto
groundMask, set height + offset, optional knot tilt to the hit normal; (B) Conform to Ground — sample every conformStep m, add/adjust knots
so the road follows the ground, smooth heights, clamp slope to maxSlope, keep existing knot XZ and tangents mode. Both: report skipped
samples (no hit), then rebuild + run validation. Buttons in TrackBuilderEditor. EditMode tests for the pure height smoothing / slope clamp.
Read TrackBuilder, TrackBuilderEditor, TrackBuilderTools, TrackPath. Changed members only. End with usage (≤5 bullets) incl. opening the
additive environment scene before snapping, and a "RideTest still plays unchanged" check.
```

### [ ] S1. Stunt slow motion (D21) — 1 h
```
D21: SlowMotionProfile SO (timeScale, easeIn, hold, easeOut in real seconds, easeCurve, endBeforeLanding in game seconds, minApexHeight,
cameraIgnoresSlowMo, audioPitch; [Min]/[Range] + tooltips) and an optional slowMotion field on StuntDefinition (null = off, existing assets
unchanged). SlowMotionCurve (pure: scale at real time t; EditMode tests for ease in/hold/ease out/early end). SlowMotionController (plain C#,
ticked with Time.unscaledDeltaTime from the race scene): on RaceEvents.StuntStarted starts the curve when the jump apex ≥ minApexHeight;
sets Time.timeScale and Time.fixedDeltaTime = base × scale; ends early when the bike's airtime remaining ≤ endBeforeLanding; optional
CinemachineBrain.IgnoreTimeScale + audio pitch while active; ALWAYS restores timeScale 1, base fixedDeltaTime, brain and pitch on landing,
crash, finish, fail, restart, pause and OnDestroy. RaceInstaller creates/ticks/disposes it. Check the D10 UI tween + popups use unscaled
time. Read StuntDefinition, RaceEvents, RaceInstaller, Bike, RiderCameraController, KnockoutPopupView. Changed members only.
Create SlowMo_Flip asset (0.35 scale) for Stunt_Flip as the example; leave Barspin empty. End with a regression checklist.
```

### [ ] 33g. Level loading — additive, nothing removed (D18) — 2 h
```
D18 part 1 (must not break RideTest): new Levels/ feature: EnvironmentMode enum (None/Prefab/AdditiveScene), ThemeDefinition SO (skybox,
ambient colour/mode, fog), LevelRoot MonoBehaviour (TrackPath, AIRoute, FinishLine, Boundary, PickupSpawner refs + Editor "Collect" button +
OnValidate warnings), LevelLoader (environment first: None / instantiate prefab + apply theme / LoadSceneAsync additive + SetActiveScene;
then instantiate level prefab; unload/destroy on leave; completion callback, no coroutine allocations per frame).
LevelDefinition: ADD id, displayName, unlockOrder, levelPrefab, environmentMode, environmentPrefab, environmentScene (SceneAsset in Editor →
scene name string at runtime, warn if not in Build Profiles), theme — keep every existing field name/serialization unchanged.
RaceInstaller: add optional Test Level field + Init(level, levelRoot) path that takes track/AI route/finish/boundary/pickups from LevelRoot;
if the level has no levelPrefab, keep the current serialized scene references (legacy path) so RideTest.unity plays exactly as before.
EditMode tests: LevelDefinition validation + environment-mode selection. Read LevelDefinition, RaceInstaller, RacerFactory, PickupSpawner,
AIRoute, Boundary, FinishLine, TrackPath. Changed members only. End with: compile check list + "RideTest still plays" checklist.
```

### [ ] 33h. Migrate RideTest → Race.unity + Level_RideTest (D18) — 1.5 h
```
D18 part 2: Editor builder (create only if missing, D17): Scenes/Race.unity (systems only: cameras, UI, RaceInstaller, LevelLoader, pools,
light) and Prefabs/Levels/Level_RideTest.prefab (greybox track via TrackBuilder + TrackAnchors (D19), ramps, hazards, pads, pickups, finish, AI route, boundary + LevelRoot, art
inside → environmentMode None); set Level_RideTest.asset levelPrefab + Race.unity Test Level; add Race.unity to Build Profiles.
Do NOT delete or modify RideTest.unity (it stays as fallback until I confirm). Read RideTestSceneBuilder, Greybox*Builder, EditorAssetUtility,
RaceInstaller, LevelRoot. Changed members only. End with a ≤8-item verification checklist (Race.unity plays Level_RideTest: intro, ride,
stunts, pickups, AI, knockout, finish, restart) and how to make a Prefab / Additive Scene environment (≤5 bullets).
```

---

## Wrap-up (before Day 4)

### [ ] V1. Verify — 1–2 h (mostly you)
Manual: Race.unity → intro, ride, Barspin + Flip (slow motion, stunt camera), pickups, nitro pads, AI, knockout, finish, restart,
crash mid-stunt (time returns to normal). All EditMode tests. Device build + Profiler (fps, ms, GC, draw calls). Then:
```
V1 results: <bugs, one line each> · Profiler: <fps, ms, GC alloc, draw calls, top 3 markers> · Flip feel: <notes>.
Minimal fixes only, changed members only. Tune Stunt_Flip / ramp flights so a Flip lands Clean at cruise speed and the stunt camera +
slow motion are visible (values only if possible). End with STATUS.md update.
```

### [ ] C1. Cleanup legacy (after V1 passes) — 1 h
```
C1 (D18/D19 cleanup, I confirmed Race.unity works): remove the RaceInstaller legacy scene-reference path (track/AI route/finish/boundary/
pickups now only from LevelRoot) and those serialized fields; make Test Level required in the
Editor; delete RideTest.unity from Build Profiles and the project; point the "Create Ride Test Scene" menu to build Race.unity +
Level_RideTest only; delete the old shared Art/Greybox TrackRoad mesh only if nothing references it (check with AssetDatabase dependencies,
report instead of deleting otherwise). Update the D18 Notes in STATUS.md. Read RaceInstaller, RaceInstallerInspector, RideTestSceneBuilder,
RaceSceneBuilder, LevelRoot, LevelLoader. Changed members only; list deleted files. End with a regression checklist.
```


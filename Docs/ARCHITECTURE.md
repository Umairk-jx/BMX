# BMX Stunt — Unity Architecture & Implementation Plan

Source: `BMX GDD.docx` (11/8/2026). Goal: a small, SOLID, pattern-based architecture that is easy to grow, with no heavy framework.

**Project settings:** root namespace `BMX` · portrait mobile (Android/iOS) · target 60 fps on mid-range devices.

---

## 0. GDD conflicts to resolve first

| # | Conflict in GDD | Plan default (changeable in one place) |
|---|---|---|
| 1 | Overview: "nitro activates automatically when collected". Race rules: "no ground nitro input". Nitro rules: "ground swipe up activates a short boost". | **Nitro fires automatically on a ground boost pad** (D15, supersedes D5): uses charge if enough, otherwise the pad gives its normal small boost. No swipe for nitro. Nitro cells refill charge. Activation stays behind `INitroTrigger`. |
| 2 | Knockout: player hits AI. AI section: AI never knocks player. | Knockouts are **player-initiated only**. AI-on-player contact = minor slowdown for both. |
| 3 | Default riding camera "pending". | Ship with a configurable chase cam (`CameraProfile` asset); first-person/low-angle is a second profile. |
| 4 | Coin economy, upgrade values, stunt timings "set later". | All are ScriptableObject fields; placeholder values in section 7. |

---

## 1. Tech stack

- **Unity 6.3 LTS (6000.3, URP 17.3)**, URP (mobile renderer), portrait, target 60 fps on mid-range Android/iOS.
- Packages: **Input System** (EnhancedTouch), **Splines**, **Cinemachine 3**, **TextMeshPro**, **Addressables** (later, for themes), **Test Framework**.
- No DI framework. One **composition root per scene** wires dependencies by constructor/`Init()` calls. This keeps DIP without Zenject/VContainer overhead.

---

## 2. Key architectural decisions

1. **Spline-rail movement, not free physics.** Every rider is at `distanceAlongTrack` + `lateralOffset` on a track spline. This makes steering readable, ramps use authored flight paths (as the GDD requires), AI is trivial to route, and race position = distance. Rigidbodies are kinematic; triggers handle pickups/obstacles/ramps.
2. **One `Bike` for player and AI.** A bike reads an `IRiderInput` (Strategy). `TouchRiderInput` for the player, `AIRiderInput` for opponents. Same motor, same ramps, same crashes — no duplicated logic.
3. **State machines** for the bike (`Grounded / Airborne / Crashed / Knocked / Finished`) and the race (`Intro / Racing / Finished / Failed`, D12).
4. **ScriptableObjects for all data/tuning** (bike stats, stunts, AI profiles, upgrades, levels, camera). Designers tune without code.
5. **Plain C# events for communication** (Observer). Gameplay raises events on a `RaceEvents` object owned by the race scene; UI/audio/camera subscribe. No global static event bus.
6. **Services are plain C# classes behind interfaces** (`ISaveService`, `IWallet`, `ILives`, `IUpgradeService`, `IAdsService`, `IIapService`, `IHaptics`), created once in a persistent `GameRoot`.
7. **GUI follows the Milanote board (D27):** Main Screen is home; race screens (HUD, Level Complete, Level Fail, Pause) live in `Race.unity`; Upgrades and Settings live in `Menu.unity`. Wireframes: *BMX GUI – Roadmap & Screen Wireframes* artifact.

### Patterns used (and only these)
| Pattern | Where |
|---|---|
| Strategy | `IRiderInput`, `INitroTrigger`, `IStunt`, `IPickupEffect` |
| State | `BikeStateMachine`, `RaceStateMachine`, `GameStateMachine` (Menu/Race/Results; Garage retired, D27) |
| Observer | `RaceEvents`, `IWallet.Changed`, `ILives.Changed`, `IUpgradeService.Changed`, nitro/HUD updates |
| Factory | `RacerFactory` (spawns player + AI bikes from `LevelDefinition`) |
| Object Pool | coins, FX, popups, confetti (`UnityEngine.Pool.ObjectPool<T>`) |
| Composition Root | `GameRoot` (persistent), `RaceInstaller` (per race scene) |
| MVP-lite | UI: `View` (MonoBehaviour, dumb) + `Presenter` (plain C#, subscribes to events) |

---

## 3. Project structure & assemblies

```
Assets/_Project/
  Scripts/
    Core/            BMX.Core.asmdef        (no game references)
      States/        IState, StateMachine<TState>
      Pooling/       PoolService, ComponentPool, IPoolable
      Save/          ISaveService, JsonSaveService, SaveData
      Timing/        ITimeSource, UnityTimeSource
      Audio/         ISfxPlayer, SfxPlayer (pooled one-shots)
      Services/      IAdsService, IIapService, IHaptics (D23; implementations in App)
    Meta/            BMX.Meta.asmdef        -> Core
      Economy/       IWallet, Wallet
      Upgrades/      IUpgradeService, UpgradeService, BikeStatsCalculator
      Progress/      ILevelProgress, LevelProgress
      Lives/         ILives, Lives, LivesSettings (D25)
    Gameplay/        BMX.Gameplay.asmdef    -> Core, Meta
      Track/         TrackPath, Ramp, RampFlightPath, Obstacle, BoostPad, Boundary, FinishLine,
                     TrackProfile, TrackMeshGenerator, TrackBuilder, TrackAnchor (D19; Editor UI in Editor/Track/)
      Bikes/         Bike, BikeMotor, BikeSteering, BikeStateMachine, states, BikeStats, BikeVisuals, BikeWobble,
                     BikeHandlingSettings, SpringDamper, SuspensionModel, BikeLean (D16)
      Input/         IRiderInput, TouchRiderInput, GestureDetector, KeyboardRiderInput + CombinedRiderInput (Editor)
      AI/            AIRiderInput, AIRoute, AIProfile
      Stunts/        IStunt, StuntController, LandingEvaluator, SlowMotionProfile, SlowMotionCurve, SlowMotionController (D21)
      Nitro/         NitroTank, INitroTrigger, BoostPadNitroTrigger
      Pickups/       Pickup, IPickupEffect, CoinEffect, NitroEffect, MagnetEffect, ScoreMultiplierEffect, ActiveEffects
      Knockout/      KnockoutResolver
      Race/          RaceController, RaceStateMachine, RaceSession, PositionTracker, RaceEvents, RacerFactory, RaceInstaller
      Levels/        LevelRoot, LevelLoader, EnvironmentMode, ThemeDefinition (D18)
      Cameras/       RiderCameraController, CameraProfile, IntroCameraController, IntroCameraProfile, FinishCameraController, FinishCameraProfile
    UI/              BMX.UI.asmdef          -> Core, Meta, Gameplay
      Intro/ Hud/ Popups/ Results/ Menu/ (Main Screen) Upgrades/ Settings/ Pause/ Splash/ Loading/ Layout/ Theme/ (PopupStack, UITheme)
    Editor/          BMX.Editor.asmdef      (Editor only: inspectors, greybox scene builders, UI tooling: CreateScreenWindow, ViewAutoBinder — D22)
    App/             BMX.App.asmdef         -> all  (GameRoot, GameStateMachine, SceneLoader; Services/: EditorFakeAds, EditorFakeIap, MobileHaptics — D23)
  Data/              ScriptableObject assets (Bikes, Stunts, AI, Upgrades, Levels, Camera)
  Art/  Prefabs/  Scenes/ (Boot, Menu, Race; environments Env_<Name>)
    Art/Bikes/, Prefabs/Bikes/BikeModel_<Name>.prefab   user-owned art (D17) — builders never write here
    Prefabs/Bikes/Bike_Base.prefab, BikeModel_Greybox.prefab   code-owned; greybox = fallback model
    Prefabs/Levels/Level_<Name>.prefab, Scenes/Env_<Name>.unity, Prefabs/Environments/Env_<Name>.prefab   user-owned (D17/D18)
    Scenes/Race.unity   the only race scene (systems only, no track)
  Tests/ EditMode/ PlayMode/
```
Dependency direction is strictly downward: `App → UI → Gameplay → Meta → Core`. Gameplay never references UI.

---

## 4. Core systems (responsibilities & contracts)

### 4.1 Input
```csharp
public interface IRiderInput
{
    bool Throttle { get; }          // hold
    float Steer { get; }            // -1..1, from horizontal drag delta
    StuntRequest ConsumeStunt();    // None / Barspin (swipe up) / Flip (swipe down) — only read while airborne
}
```
- `GestureDetector` (EnhancedTouch): single-finger; hold = throttle; horizontal delta → steer (sensitivity + dead-zone from `InputSettings` SO); vertical swipe = velocity > threshold within max time.
- `TouchRiderInput`: vertical swipes are read only as stunts while airborne; swipes on the ground are ignored (no nitro input, D15).
- `AIRiderInput` produces the same signals from `AIProfile` + route.

### 4.2 Track
- `TrackPath`: wraps a `SplineContainer`. API: `Evaluate(distance, lateral) → Pose`, `Length`, `HalfWidthAt(distance)`.
- `Ramp`: trigger at the take-off; holds `RampFlightPath` (AnimationCurve height over distance, `minSpeed`, `landingDistance`). Airtime scales with approach speed (clamped). Marks itself as stunt-enabled.
- `Obstacle`: `ImpactSeverity` (Minor → wobble + speed loss, Major → crash).
- `BoostPad` (D15): on contact asks the bike's `INitroTrigger`; if `NitroTank.TryActivate()` succeeds → nitro boost (speed + duration from nitro upgrade, nitro VFX/camera); else → normal pad boost. Works the same for AI.
- `Boundary`: lateral clamp + fail zones.
- `FinishLine`: distance marker.
- Track builder (D19, Editor-time; nothing generated at runtime):
  - Authoring with Unity Spline tools: knots/tangents for curves and hills; knot rotation = banking; optional auto-bank (curvature × factor, clamped, off by default); width per distance (`SplineData<float>` with Scene handles) — `TrackPath.HalfWidthAt` reads it, falling back to the existing `_halfWidth` curve.
  - `TrackProfile` SO: 2D cross-section segments (road, curbs, shoulders, walls, skirt) with material index + UV width; edge props (prefab, spacing, side, offset).
  - `TrackMeshGenerator` (plain C#, EditMode-tested): sweeps the profile along the spline with curvature/slope-adaptive steps (max step, max angle per step), metre-based V UVs, ~50 m chunks (bounds per chunk), optional MeshCollider per chunk (off by default).
  - `TrackBuilder` (on the level's track object): Editor live rebuild on spline change (debounced), **Bake** → `Level_<Name>_Road_<n>.asset` next to the level prefab; edge props refreshed with the spline.
  - `TrackAnchor`: any element (ramp, pad, obstacle, pickup group, finish) stores distance + lateral (+ offsets) and re-snaps position, slope and bank when the spline changes.
  - Validation (Scene colours + warning list): inner-edge fold (radius < half-width), max slope, max crest/dip curvature, max bank, ramp landing corridor vs corners/obstacles/track end, missing finish/start.
  - Ground tools (D20, Editor-only, Undo): **Snap Knots to Ground** (raycast down on `groundMask`, `heightOffset`, optional tilt to normal), **Conform to Ground** (sample every `conformStep` m, add/adjust knots, smooth `smoothPasses`, clamp `maxSlope`), later **Fit Terrain to Track** (flatten Unity Terrain heights under the road + `falloff` blend). Settings live on `TrackBuilder`; rebuild + validation run after each tool.
  - Limits: single path (D1), open tracks first (loops later).

### 4.3 Bike
- `Bike` (MonoBehaviour): owns `BikeMotor`, `BikeSteering`, `BikeStateMachine`, `NitroTank`, `StuntController`. Exposes `Distance`, `Lateral`, `Speed`, `State`, `RacerId`.
- `BikeMotor` (plain C#): accel while throttle, coast deceleration on release, cap = `cruiseSpeed` (+ nitro / boost bonus). No brake/reverse.
- `BikeSteering` (plain C#, D16): steer input → `steerInputCurve` (fine control near centre) × `steerBySpeed` curve (sharp at low speed, calmer at high speed/nitro) × tire grip → target lateral velocity; lateral inertia (separate build-up / release rates) instead of instant changes; clamp to track half-width.
- Handling feel (D16, visual only — root pose, colliders and camera target stay on the rail):
  - `SuspensionModel` (plain C#) wraps a `SpringDamper` (stiffness, damping, travel clamp). Impulses: landing per `LandingResult`, `Bumped`, obstacle hits, small track ripple; nitro/boost lifts the front, hard deceleration dips it. Outputs `Compression` (0..1) and `FramePitch`.
  - `BikeLean` (plain C#): yaw toward travel = `atan(lateralVelocity / forwardSpeed)` (clamped), lean from cornering force (speed × lateral accel) with lag, short counter-steer flick of the handlebar on turn-in.
  - `BikeVisuals` applies them: `_suspensionPivot` (fork lower + front wheel) slides along the fork axis, lean pivot gets yaw × pitch × roll; stunts and wobble still layer on top.
  - Upgrades: Body scales suspension stiffness/damping (bump stability), Tires scales grip and steer response.
- Bike model (D17): `Bike_Base.prefab` = logic only (`Bike`, kinematic `Rigidbody`, trigger, `BikeVisuals`) + empty `ModelRoot`. A model prefab carries a `BikeVisualRig` (lean / steer / suspension pivots, wheel spin pivots, rider renderers, wheel radius, wheelbase, fork axis). `RacerFactory` instantiates `BikeDefinition.modelPrefab` under `ModelRoot` at race load, or `BikeModel_Greybox` when none is assigned (or for AI without an outfit model); `BikeVisuals` binds to the rig at runtime, so a new FBX needs no code. Missing pivots are added as empty children inside the model prefab.
- `BikeStats` (struct): final values = base `BikeDefinition` + upgrades (computed by `BikeStatsCalculator` in Meta). AI uses `AIProfile` stats.
- States:
  - `GroundedState`: motor + steering + nitro.
  - `AirborneState`: follows ramp flight path; steering disabled; accepts one stunt.
  - `LandingState` (instant): asks `LandingEvaluator` → Clean / Rough / Failed.
  - `CrashedState`: player → race fail; AI → respawn.
  - `KnockedState` (AI only): ragdoll/tumble anim, then respawn at safe route point behind the camera.
  - `FinishedState`: auto-ride/coast.

### 4.4 Stunts & landing
```csharp
public interface IStunt { StuntId Id { get; } float Duration { get; } float Recovery { get; } int Score { get; } int Coins { get; } }
```
- Data-driven: `StuntDefinition` SO implements `IStunt` (Barspin, Flip). Animation via Animator trigger named by `StuntId`.
- Camera per stunt (D14): `StuntDefinition.cameraMode` = `None` (stay on ride cam) / `Impulse` (small shake on start + landing) / `StuntCamera` (switch to `CM_Stunt`); optional `StuntCameraSettings` reference overrides the `CameraProfile` defaults. `StuntController` raises `RaceEvents.StuntStarted(IStunt, RampJump)`.
- `StuntController`: accepts only the first request per jump; tracks `elapsed`.
- Slow motion per stunt (D21): optional `StuntDefinition.slowMotion` (`SlowMotionProfile`). On `StuntStarted`, `SlowMotionController` (plain C# ticked on unscaled time by the race scene) runs `SlowMotionCurve` (ease in → hold → ease out, real seconds) and sets `Time.timeScale` + `fixedDeltaTime` (base × scale); it ends early at airtime remaining ≤ `endBeforeLanding` (game time) and skips jumps below `minApexHeight`. Restores 1 / base fixed step on landing, crash, finish, restart, pause and destroy. Stunt elapsed, airtime and landing use game time, so Clean/Rough/Failed rules are unchanged. UI tweens/popups use unscaled time.
- `LandingEvaluator` (pure, unit-tested):
  - no stunt → Clean
  - `elapsed ≥ Duration + Recovery` → **Clean** → score + coins
  - `elapsed ≥ Duration` (in recovery) → **Rough**, unless body upgrade tolerance covers it → Clean; Rough = wobble + speed loss, no reward
  - `elapsed < Duration` → **Failed** → crash
- Airtime/risk cue: `RaceEvents.AirtimeUpdated(remaining, stuntProgress)` → small contextual widget near the rider, hidden on ground.

### 4.5 Nitro
- `NitroTank`: `Charge`, `Max`, starts full, recharges at `rechargeRate`, `TryActivate()` costs `activationCost`, boost lasts `duration` (nitro upgrade), `Add(amount)` clamps to max. Raises `Changed`.
- `INitroTrigger` decides activation: `BoostPadNitroTrigger` (D15) fires when the bike crosses a `BoostPad`; `SwipeNitroTrigger` removed.

### 4.6 Pickups
- `Pickup` (pooled MonoBehaviour) holds an `IPickupEffect` reference (SO). One collection per run; disabled until restart.
- Effects: `CoinEffect` (run coins), `NitroEffect` (tank add), `MagnetEffect` (timed), `ScoreMultiplierEffect` (×2 stunt score, timed).
- `ActiveEffects` on the bike: list of timed effects with remaining time → HUD duration cue.

### 4.7 Knockout
- `KnockoutResolver` (plain C#, unit-tested), called when player and AI colliders overlap:
  - `impact = relativeSpeed × angleFactor` (angle from lateral approach).
  - `impact ≥ knockoutThreshold` → AI → `KnockedState`, player +coins, event `Knockout`.
  - else → player wobble/speed loss; AI slowed.
- Cooldown per AI to prevent double-triggers.

### 4.8 AI
- `AIRoute`: lane offsets along distance (authored per track; default = centre with variations).
- `AIRiderInput`: steer toward target lateral (lookahead), avoid obstacles by checking `TrackObstacleIndex` ahead and shifting lane, throttle release in corners (curvature > threshold), uses boost opportunities.
- `AIProfile` SO: base speed, acceleration, cornering accuracy, avoidance reaction, ramp consistency, stunt chance. **No rubber-banding.**
- Stuck/off-track: respawn at last safe route point only when off-screen.

### 4.9 Race
- `RaceController`: owns `RaceStateMachine`: `Intro → Racing → Finished | Failed` (D12). `RaceIntroState` holds all racers (`HeldState`) until `RequestStart()`; replaces `RaceCountdownState`.
- `RaceSession` (plain C#): run coins, stunt score, knockouts, multiplier. Coins are **banked only on Finished**.
- `PositionTracker`: sorts racers by `Distance` every N frames → `PositionChanged`.
- `RaceEvents`: `IntroStarted, RaceStarted, CoinCollected, StuntStarted(stunt, jump), StuntLanded(result, score), Knockout, NitroChanged, PositionChanged, TimeChanged(secondsLeft), RaceFinished(result), RaceFailed(reason), Revived`.
- Time limit (D24): `LevelDefinition.timeLimit`, set per level (0 = off); `RaceSession` counts race time in `Racing` only (game time); at the limit `RaceController` fails with `RaceFailReason.OutOfTime`. `TimeChanged` fires once per whole second.
- Revive (D27): `RaceController.Revive()` moves `Failed → Racing` once per race (after a rewarded ad); the player respawns at the last safe track point (centre lane, behind the crash) with full nitro and a short grace period; AI keep their positions; slow motion is restored (D21).
- Rewards (step 40): `RaceRewards` + `RewardCalculator` (finish reward by position, clean-stunt bonus, knockout coins, collected); Level Complete shows placement, clean stunts, knockouts and this breakdown (D27).
- `RacerFactory`: instantiates player + AI from `LevelDefinition` (4 racers: player + 3 AI, D24), injects input strategies and stats.
- `RaceInstaller` (composition root of the race scene): builds everything in order and hands references to presenters.
- Levels (D18): `Race.unity` holds only systems. `LevelRoot` (on the level prefab root) exposes the level's `TrackPath`, `AIRoute`, `FinishLine`, `Boundary`, `PickupSpawner` (Editor "Collect" button fills them; `OnValidate` warns). `LevelLoader` (in the race scene): environment first — **None** (art inside the level prefab), **Prefab** (instantiate + apply `ThemeDefinition`), **Additive Scene** (`LoadSceneAsync` additive, set active so its lighting/skybox/fog apply) — then instantiates the level prefab and calls `RaceInstaller.Init(level, levelRoot)`. Unloads/destroys on leaving the race. Level source: `GameRoot` selected level, else `RaceInstaller` **Test Level** (Editor, required). The legacy scene-reference path and `RideTest.unity` were removed in C1; every level needs a level prefab.

### 4.10 Camera
- Cinemachine: `CM_Ride` (follow with damping) and `CM_Stunt` (third-person). `RiderCameraController` blends damping/FOV from `CameraProfile` curves by speed/nitro; impact = Cinemachine impulse; switches to `CM_Stunt` when ramp apex height > threshold and back before landing − `returnLeadTime`; stays on `CM_Ride` if a raycast to the rider is blocked.
- Stunt camera rule (D14): on `StuntStarted`, `StuntCameraDirector` (plain C#, owned by `RiderCameraController`) reads the stunt's `cameraMode`; `StuntCamera` switches only if apex height ≥ threshold (stunt override or `CameraProfile`) and the rider is visible (RaycastNonAlloc), returns at landing − `returnLeadTime`. Jumps without a stunt use `CameraProfile.plainJumpMode`.
- Slow motion (D21): when the active `SlowMotionProfile.cameraIgnoresSlowMo` is on, the `CinemachineBrain` ignores time scale for that stunt (restored afterwards), so the camera moves at normal speed while the world slows.
- `CM_Intro` (D12): during `Intro` a Cinemachine 3 camera orbits 360° around the player (`IntroCameraProfile`: radius, height, orbit speed, blend to `CM_Ride`); blends to `CM_Ride` on `RaceStarted`.
- `CM_Finish` (D11): on `RaceFinished` switch to an orbit / spline-dolly camera around the player (`FinishCameraProfile`); the race scene keeps running, Results open after `resultsDelay`.

### 4.11 Meta (persistent)
- `Wallet : IWallet` — `Coins`, `Add`, `TrySpend`, `Changed`.
- `UpgradeService : IUpgradeService` — branches `Tires / Body / Nitro` (D26: Tires = cruise speed + grip, Body = bump stability + landing tolerance, Nitro = boost duration), `GetLevel`, `GetNextCost`, `TryBuy` (via `IWallet`), `PreviewStats(branch)` for the Upgrades screen, `Changed`.
- `Lives : ILives` (D25: max 3, one life refills every 15 min) — `Current`, `Max`, `NextRefillAt` (saved UTC timestamp, refilled via `ITimeSource`), `Consume`, `Changed`. A life is lost only on Level Fail → No thanks; Play is disabled at 0.
- `LevelProgress` — unlocked levels, best position, next level to play (Main Screen Play button).
- Platform services (D23): `IAdsService` (rewarded: 2x coins, revive), `IIapService` (remove ads, restore), `IHaptics`; Editor fakes until SDKs are chosen.
- `JsonSaveService : ISaveService` — `SaveData` (versioned) to `Application.persistentDataPath`; holds coins, lives + refill timestamp, upgrade levels, progress, settings (music, SFX, haptics), ads removed; save on purchase, race end, settings change, app pause.

### 4.12 UI (MVP-lite)
- Screens (D27, wireframes from the Milanote board):
  - **Splash** (Boot): art + logo, advances when `GameRoot` is ready. **Loading**: boy + BMX art, spinning tire, loading text with `SceneLoader` progress.
  - **Main Screen** (Menu.unity, home): live 3D background (menu bike + rider), Profile, Lives + refill timer, coins, Settings, Store, Boss offer, Tires / Body / Nitro shortcuts → Upgrades (D26), PLAY (next level, disabled at 0 lives). Replaces the level-select layout; `LevelCatalog` stays.
  - **Upgrades** ("Gear Up", Menu.unity): Back, coins, bike preview, branch tabs, level + stat bar with next-level gain, Upgrade button with cost.
  - **Settings** popup: Music / SFX / Haptics toggles, Remove Ads, Restore Purchase, Privacy Policy, Contact Us, Close.
  - **HUD** (Race): level progress bar, position n/4 (D13, D24), race timer (D24, only when the level has a limit), Pause, tutorial hint panel, nitro bar, effect timers, airtime cue.
  - **Level Complete**: Well Done header, confetti, coin stack, Placement / Stunts / Knocks, Store, 2x Coins (rewarded), No thanks after 3 s → Next level, Home.
  - **Level Fail**: header + icon by fail reason (Crashed / Out of time), Revive (rewarded, once), No thanks → lose a life (broken heart) → Retry / Home, Store.
  - **Pause** popup: Resume, Restart, Home.
  - Store, Profile and the Boss offer wait for designs.
- `PopupStack`: one popup at a time, device back closes the top one. `UITheme` SO: colours, fonts, button sprites shared by all screens.
- Each screen = `XView` (serialized refs, `Show(...)`) + `XPresenter` (subscribes to events/services). Popups ("KNOCKOUT! +Coins", stunt score) pooled.
- Intro (D12): `IntroView` + `IntroPresenter` on `IntroStarted`: controls panel (hold = accelerate, drag = steer, swipe up/down in air = stunts, ride over boost pads = nitro) + Start button / tap anywhere → `RaceController.RequestStart()`; HUD hidden until `RaceStarted`. Countdown UI removed.
- HUD position (D13): `position / total` from `PositionTracker` change event, TMP `SetText` with number args, small pop on change.
- Finish banner (D11): "FINISH / position" animation on `RaceFinished`, then Results.
- Pickup feedback (D11): one `PickupAnimator` drives idle spin/bob for all pickups; on collect a pooled particle burst + pooled coin icon flies to the HUD counter, which pops on arrival.
- Animations: Animator or small in-house tween, no third-party tween library (D10).
- **UI build pipeline (D29, Editor-only):** every screen / popup = runtime `XView` + `XPresenter` (D22) **plus** an Editor `XLayoutBuilder` (Milanote layout, prefab saved in place, all View fields wired) registered in its scene entry point: `Rebuild Menu Scene (Milanote Main Screen)` (Main Screen, Settings popup, later Upgrades), `Apply Race UI` (HUD, Level Complete, Level Fail, Pause; Day 6 U1), `Apply All UI` (both + `ProjectAudioWiring`). Entry points add missing instances and fill empty references only (D17), never delete gameplay objects. No feature needs a manual Inspector step except designer data (e.g. AppLinks URLs).
- Menu rebuild (D28, Editor-only): `MainScreenLayoutBuilder` builds `MainScreen.prefab` in the wireframe layout; **BMX/Setup/Rebuild Menu Scene (Milanote Main Screen)** replaces the pre-D27 Menu.unity (old scene, prefabs and level-select code to the trash).
- UI tooling (D22, Editor-only): **Create Screen…** window → `Prefabs/UI/Screens/<Name>.prefab` (Canvas overlay, CanvasScaler 1080×1920 match 0.5, GraphicRaycaster, `SafeArea` panel, title, View) + auto-created/bound elements; **Auto-Bind** / **Create Missing** on any View (field `_xyz` ↔ child `Xyz`, type-checked); **Collect Views** on installers/binders. `SafeArea` (runtime, UI assembly) applies `Screen.safeArea` only when it changes.

### 4.13 App flow
`Boot` scene (Splash) → `GameRoot` (DontDestroyOnLoad, creates services) → `GameStateMachine`: `Menu` (Main Screen; Upgrades and Settings are screens/popups inside it) `→ Race → Results → Menu` or `→ next Race` (D27; Garage state retired). `SceneLoader` loads additively/single with a loading screen. Race = load `Race.unity` with the selected `LevelDefinition`; `LevelLoader` adds environment + level prefab (D18).

---

## 5. Data assets (ScriptableObjects)

| Asset | Fields |
|---|---|
| `BikeDefinition` | cruiseSpeed, accel, coastDecel, steerSpeed, steerDamping, bumpStability, landingTolerance, nitroDuration, modelPrefab (optional `BikeVisualRig`, D17; empty = greybox) |
| `UpgradeBranchDefinition` | branch (D26: Tires / Body / Nitro), steps[] {cost, statDelta, partVisual} |
| `LivesSettings` | max lives (3), refill seconds per life (900) (D25) |
| `UITheme` | colours, fonts, button sprites, popup timings (D27) |
| `AppLinks` | privacy policy URL, contact URL (Settings) |
| `SplashSettings` | minimum splash seconds, logo/art refs |
| `StuntDefinition` | id, duration, recovery, score, coins, animTrigger, cameraMode, cameraSettings (optional), slowMotion (optional `SlowMotionProfile`, D21) |
| `SlowMotionProfile` | timeScale, easeIn, hold, easeOut (real s), easeCurve, endBeforeLanding (game s), minApexHeight, cameraIgnoresSlowMo, audioPitch (D21) |
| `StuntCameraSettings` | heightThreshold, blendIn, returnLeadTime, follow offset, FOV, impulse strength (D14) |
| `NitroSettings` | max, rechargeRate, activationCost, boostSpeed, padFallbackBoost (used when charge is too low) |
| `PickupEffect` (subclasses) | amount / duration / radius |
| `AIProfile` | see 4.8 |
| `KnockoutSettings` | threshold, angleCurve, coins, cooldown, respawnDelay |
| `CameraProfile` | damping curves, FOV curve, default stunt height threshold, return lead, plainJumpMode, default StuntCameraSettings |
| `BikeHandlingSettings` | suspension: stiffness, damping, travel, landing impulses (Clean/Rough/Failed), bump/obstacle impulse, ripple, nitro lift, decel dip, pitch per compression · steering: steerInputCurve, steerBySpeed curve, lateral build-up/release rates, max visual yaw, lean gain + lag, counter-steer angle + time (D16) |
| `TrackProfile` | cross-section segments {from, to (m across), height, material index, UV width}, edge props {prefab, spacing, side, offset}, max sample step, max angle per step, chunk length, collider on/off (D19) |
| `InputSettings` | steer sensitivity, dead-zone, swipe min velocity, swipe max time |
| `LevelDefinition` | id, display name, unlock order, levelPrefab (`LevelRoot`), environmentMode (None/Prefab/AdditiveScene), environmentPrefab, environmentScene (scene asset in Editor → name at runtime), theme (optional), AI list (3 AI, D24), start grid, returnToTrack, finish reward by position (D18), clean-stunt bonus, timeLimit (D24, per level, 0 = off), isTutorial (HUD hints) |
| `PickupFeedbackSettings` | spin speed, bob height/speed, burst prefab, fly-to-HUD time, pop scale |
| `IntroCameraProfile` | orbit radius, height, look-at offset, orbit speed (deg/s), blend time to ride cam |
| `FinishCameraProfile` | orbit radius, height, orbit speed, blend time, resultsDelay |
| `ThemeDefinition` | skybox, ambient, fog (D18, used in Prefab mode); later: material slots (terrain, rocks, props), weather (Day 8) |
| `WeatherSettings` | particle prefab, density cap, wind strength |
| `OutfitDefinition` | NPC rider materials / meshes |
| `AudioSettings` | loop clips + speed curves, one-shot clips, mixer groups |

---

## 6. Milestones (each ends playable, with acceptance criteria)

| # | Milestone | Deliverables | Done when |
|---|---|---|---|
| M0 | Setup (2 days) | Unity 6 project, URP mobile, packages, folders, asmdefs, Boot scene, GameRoot, save service | Builds to device; save/load round-trip test passes |
| M1 | Ride (1 wk) | TrackPath, BikeMotor/Steering, GestureDetector, TouchRiderInput, ride camera, greybox track | Hold to accelerate, release coasts, drag steers within bounds at 60 fps on device |
| M2 | Ramps & stunts (1 wk) | Ramp + flight path, Airborne/Landing states, StuntController, LandingEvaluator, 2 placeholder anims, airtime cue, stunt camera | Swipe up/down in air triggers one stunt; Clean/Rough/Failed match rules; EditMode tests for LandingEvaluator |
| M3 | Track elements (1 wk) | Obstacles, boundaries, boost pads, pickups (coin, nitro, magnet, ×2), NitroTank + HUD bar, pooling | All GDD elements work; pickups once per run; nitro never exceeds cap |
| M4 | Race (1 wk) | RaceController states, RaceSession, finish/fail, PositionTracker, Results/Fail screens | Full race loop; coins banked only on finish |
| M5 | AI (1.5 wk) | AIRiderInput, AIRoute, AIProfile ×3 difficulties, RacerFactory, respawn | 5 AI finish a lap without getting stuck; avoid obstacles; use ramps |
| M6 | Knockout (3 days) | KnockoutResolver, KnockedState, popup + SFX | Strong hits knock out AI (+coins), weak hits slow the player; tests pass |
| M7 | Meta + GUI (1.5 wk) | Wallet, Lives, UpgradeService, level unlocks; GUI from the Milanote board: Splash, Loading, Main Screen, Upgrades, Settings, HUD, Level Complete, Level Fail, Pause; race timer + revive | Boot → Splash → Main → Race → Complete/Fail → Main works; coins, lives, upgrades and settings persist; no level requires a purchase |
| M8 | Content (2–3 wk, parallel art) | Modular kit, 3 themes (Snow/Forest/Desert) via material/lighting swaps, weather FX, first 3–6 tracks | Each theme playable; weather never hides ramps/obstacles |
| M9 | Polish & perf (1 wk) | Camera tuning, audio, VFX, LODs, batching, device profiling, economy pass | Stable 60 fps mid-range; tuning values set in SOs |

Art/character/BMX models (rider + 3 NPC outfits, props from the GDD list) run in parallel from M1 using placeholders.

---

## 7. Placeholder tuning values (start here, tune in M9)

Cruise 18 m/s, max 24 m/s, nitro +8 m/s for 2 s, nitro cost 35 of 100, recharge 8/s · Coast decel 6 m/s² · Barspin 0.45 s + 0.2 s recovery, Flip 0.7 s + 0.25 s recovery · Knockout threshold 6 m/s relative, 25 coins · Boost pad +5 m/s for 1 s · Magnet 6 s / 4 m · ×2 for 8 s.

**Front suspension — realistic baseline (D16, keep these as code defaults, builder values and `BikeHandlingSettings_Default`):** stiffness 190 · damping 11 (≈ 0.4 damping ratio, one small rebound) · rest compression 0.25 · air compression 0 · travel 0.10 m · landing impulses Clean 8 / Rough 11 / Failed 14 · bump 2.5 · obstacle 5 · ripple strength 8, wavelength 5 m, full speed 15 m/s · accel lift gain 2 · decel dip threshold 6 / gain 4 · ground blend 10 · Body upgrade: impulse reduction 0.35, damping boost 1.4. `BikeVisuals`: fork axis (0, 0.96, −0.27) ≈ 15° head angle, wheelbase 0.97 m, suspension pivot = lower fork + front wheel only.

---

## 8. Coding standards

See `CODING_STANDARDS.md`. Key points: one responsibility per class; thin MonoBehaviours; interfaces across assemblies; no `FindObjectOfType` or singletons except `GameRoot`; events unsubscribed in `OnDisable`/`Dispose`; zero allocations in `Update`; EditMode tests for LandingEvaluator, KnockoutResolver, NitroTank, Wallet, Lives, PopupStack, reward calculation, revive rule, UpgradeService, BikeMotor, BikeSteering, SpringDamper, SuspensionModel, BikeLean; PlayMode smoke test for the full GUI loop (win and fail paths). New UI ships with its layout builder + entry-point registration (D29).

---

## 9. Open questions for the designer
1. Final default riding camera.
2. Number of AI per race and number of launch levels.
3. Do AI riders perform stunts (visual only)? Default: no.
4. Upgrade branches: Body / Tire / Handle (board) or Tires / Body / Nitro (GDD)? (D26)
5. Lives: max and refill time (D25). Race time limit per level (D24). HUD shows position out of 20: final racer count?
6. Boss offer behaviour; Store and Profile designs; ads and IAP SDKs (D23).

Resolved: nitro fires on boost pads (D15). A failed landing crashes and fails the race (GDD §Ramps, Stunts & Landing).

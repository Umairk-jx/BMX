# SPRINT_DAY6.md — Race screens: UI entry point, timer, revive, HUD, Level Complete, Level Fail, Pause (~10 h)

**Done when:** the race HUD, Level Complete, Level Fail and Pause match the wireframes; 2x Coins and Revive work through the ads interface; "Out of time" fails the race; No thanks on Fail costs a life; Next goes to the next level and Home to Main Screen.
Source: Milanote board + wireframes. Decisions D23–D27 (accepted on Day 5). Rewards breakdown already exists (Day 4 step 40: RaceRewards, RewardCalculator).

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 6, step <#>. Plan: Docs/Sprint/SPRINT_DAY6.md. Use D5–D7 as proposed, D23–D27 as accepted.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

**UI rule (D29):** every screen step below also adds / extends its `XLayoutBuilder` (Milanote layout, `UiLayoutKit`) and registers it in **Apply Race UI**, so running that command produces the working screen with zero Inspector steps. Prompt suffix for G2–G5: `D29: build the layout in <Screen>LayoutBuilder and register it in RaceUiApplier; no manual wiring.`

**Loop check (end of every step, 2 min):** Main → Play → Race → finish → Level Complete → Next / Home; crash → Level Fail → Revive / No thanks → Main.

---

### [ ] U1. Apply Race UI entry point (D29) — 1 h
```
D29: RaceUiApplier (Editor/Setup) + menu BMX/Setup/Apply Race UI: opens Race.unity; for each registered race screen builds its prefab with its
<Screen>LayoutBuilder (UiLayoutKit, Milanote layout, saved in place) and adds the instance if missing (reuse existing Greybox HUD / Results /
Fail / Intro objects when present, never duplicate, never delete, never touch gameplay objects); adds a PopupStackHost if missing; fills empty
fields on RaceInstaller / HudBinder / ResultsBinder / IntroBinder; saves. Add BMX/Setup/Apply All UI = Rebuild Menu Scene + Apply Race UI +
ProjectAudioWiring (one confirm dialog). Idempotent: a second run changes nothing. Read RaceSceneBuilder, GreyboxHudBuilder, GreyboxResultsBuilder,
GreyboxIntroBuilder, HudBinder, ResultsBinder, IntroBinder, RaceInstaller, UiLayoutKit, MenuSceneRebuilder, ProjectAudioWiring.
New files full, changed members only. End with the loop check.
```

### [ ] R1. Race timer + Out of time (D24) — 1 h
```
D24: LevelDefinition.timeLimit (seconds, 0 = off; keep every existing field). RaceSession counts race time in Racing only (game time);
RaceController fails with RaceFailReason.OutOfTime at the limit; RaceEvents.TimeChanged(secondsLeft) once per whole second, no per-frame event.
EditMode tests (limit 0 never fails, expiry fails once, Intro/Finished don't count). Read RaceController, RaceSession, RaceEvents,
RaceFailReason, RaceRunningState, LevelDefinition. Changed members only. End with the loop check.
```

### [ ] R2. Revive flow (D27) — 1.5 h
```
D27 revive: RaceController.Revive() moves Failed → Racing once per race (CanRevive flag). Player Bike respawns at the last safe track point
(distance a few metres behind the crash, centre lane, ground state), full NitroTank, short grace period with no obstacle crashes; AI keep
their positions (AIRecoveryController must not respawn AI in view); SlowMotionController restored (D21); RaceEvents.Revived. Fail reasons Crashed, OffTrack, OutOfTime all revivable
(OutOfTime adds 15 s, value in RaceSettings). EditMode tests for the once-per-race rule. Read RaceController, RaceStateMachine,
RaceFailedState, RaceSettings, Bike, CrashedState, NitroTank, Boundary, SlowMotionController, AIRecoveryController. Changed members only. End with the loop check.
```

### [ ] G2. Gameplay HUD rework — 1.5 h
```
Wireframe Gameplay HUD: level progress bar (player distance / track length, one HUD tick), position badge n/total (keep D13), race timer
from R1 (hidden when timeLimit is 0), Pause button (opens G5), tutorial hint panel (LevelDefinition.isTutorial, shown during the first
seconds of Racing). Nitro bar, effect timers and airtime cue stay. Event-driven, zero GC, UITheme. Read HudView, HudPresenter, HudBinder,
RaceEvents, LevelDefinition, GreyboxHudBuilder. Changed members only. End with the loop check.
```

### [ ] G3. Level Complete rework — 2 h
```
Wireframe Level Complete: WELL DONE header, pooled confetti burst, coin stack bounce + shine (D10 tween, unscaled time), Placement / Stunts /
Knocks tiles from RaceRewards / RaceResult (step 40), coin breakdown labels (closes the STATUS gap), Store button (disabled until designed), 2x Coins → IAdsService.ShowRewarded → adds the run coins to IWallet
once more (button hides after use), No thanks appears after 3 s (unscaled) → Next level; Home → Main via IAppNavigator; all inside
ResultsPanel (closes the STATUS gap). Finish banner (D11) still plays first. Read ResultsView, ResultsPresenter, ResultsBinder, RaceResult,
RaceRewards, RewardCalculator, IWallet, IAdsService, IAppNavigator, GreyboxResultsBuilder. Changed members only. End with the loop check.
```

### [ ] G4. Level Fail rework — 1.5 h
```
Wireframe Level Fail: header + icon by RaceFailReason (Crashed; OffTrack shows Crashed; OutOfTime), Revive → IAdsService.ShowRewarded →
RaceController.Revive (hidden when CanRevive is false), No thanks → ILives.Consume with broken-heart animation → Retry (if lives left)
or Home, Store button (disabled until designed). Read FailView, FailPresenter, RaceController, RaceFailReason, ILives, IAdsService,
IAppNavigator. Changed members only. End with the loop check.
```

### [ ] G5. Pause popup — 1 h
```
PauseView + PausePresenter via PopupStack (Race.unity): Resume, Restart, Home. Pause sets Time.timeScale 0 and restores per D21
(SlowMotionController restores on resume / restart / leave); pause also on app focus loss during Racing. Not on the board yet: simple layout
with UITheme. Read RaceController, SlowMotionController, IAppNavigator, HudPresenter, PopupStack. New files full, changed members only.
End with the loop check.
```

### [ ] L6. Day 6 wrap-up — 0.5 h (you)
Device build: win → 2x Coins → Next; crash → Revive → finish; crash → No thanks → life lost → Main; timer expiry → Out of time. Then:
```
Day 6 results: <bugs, one line each> · Profiler GC in race: <bytes>. Minimal fixes only, then STATUS.md + ROADMAP ticks.
```

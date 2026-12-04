# SPRINT_DAY5.md — Menus: GUI foundations, coins, lives, Splash, Main Screen, Settings (~11 h)

**Done when:** Boot → Splash → Main Screen → Play → Loading → Race → Results → Main Screen works; coins and lives show on Main Screen and survive a restart; Settings toggles persist; the old level-select layout is gone.
Source: Milanote board "BMX GUI" + wireframes (artifact *BMX GUI – Roadmap & Screen Wireframes*). Decisions D23–D27.
Assumptions: D5–D7 as proposed · Upgrade shortcuts on Main Screen arrive on Day 7 (G6) · Store, Profile, Boss offer wait for designs.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 5, step <#>. Plan: Docs/Sprint/SPRINT_DAY5.md. Use D5–D7 as proposed, D23–D27 as accepted.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

**Loop check (end of every step, 2 min):** Boot → Splash → Main → Play → Race → finish → Results → Main, and a crash → Fail → Main.

---

### [ ] V1. Verify the current loop (from Day 3) — 1.5 h (mostly you)
Manual: Race.unity → intro, ride, Barspin + Flip (slow motion, stunt camera), pickups, nitro pads, AI, knockout, finish, restart,
crash mid-stunt (time returns to normal); Boot → Menu → Race → Results → Menu. All EditMode tests. Device build + Profiler. Then:
```
V1 results: <bugs, one line each> · Profiler: <fps, ms, GC alloc, draw calls, top 3 markers> · Flip feel: <notes>.
Minimal fixes only, changed members only. Tune Stunt_Flip / ramp flights so a Flip lands Clean at cruise speed and the stunt camera +
slow motion are visible (values only if possible). End with STATUS.md update.
```

### [x] G0. GUI decisions D23–D27 — 0.5 h
Answer first: racer count, D24 time limit, D25 lives (max / refill), D26 upgrade branches.
```
Update DECISIONS.md D23–D27 from Proposed to Accepted with my answers: <racer count, time limit, lives max/refill, branches>.
Update ARCHITECTURE.md §4.9, §4.11, §4.12, §4.13 and §5 lines only where the answers change them. No code.
```

### [x] G1. UI foundations — PopupStack, UITheme, platform services (D23) — 1.5 h
```
D23/D27 UI foundations: PopupStack (UI assembly; one popup at a time, Android back closes the top one, raises Opened/Closed), UITheme SO
(colours, fonts, button sprites, popup fade time), IAdsService (ShowRewarded(placement, onResult)), IIapService (RemoveAds, Restore,
AdsRemoved, Changed), IHaptics (Light, Medium, Enabled) in Core/Services; EditorFakeAds (instant success, Editor toggle for fail),
EditorFakeIap, MobileHaptics in App/Services; GameRoot creates them and exposes them like the other services. EditMode tests for PopupStack.
Read GameRoot, AppSceneSettings, MenuBinder, SafeArea, CreateScreenWindow. New files full, changed members only. End with the loop check.
```

### [x] 41. Wallet — 1 h (moved from old Day 5)
```
M7 §4.11: IWallet, Wallet (Coins, Add, TrySpend, Changed), saved via ISaveService (SaveData.coins exists), created in GameRoot and passed
through RaceServices. RaceSession banks run coins into the Wallet on finish only (D8); Editor standalone race uses an in-memory wallet.
EditMode tests. Read SaveData, GameRoot, RaceServices, RaceSession, RaceInstaller. Changed members only. End with the loop check.
```

### [x] 44b. Lives (D25) — 1.5 h
```
D25: LivesSettings SO (max, refillSeconds), ILives, Lives (Current, Max, SecondsToNextLife, Consume() → bool, Changed), refill computed
from a saved UTC timestamp through ITimeSource (works after app restart, no per-frame cost: Tick from GameRoot once per second);
SaveData gets lives + lastRefillUtc (bump SaveData version + ISaveMigration). Created in GameRoot. Nothing consumes lives yet (Day 6 G4).
EditMode tests: refill across restart, cap at max, consume at 0. Read SaveData, ISaveMigration, JsonSaveService, GameRoot, ITimeSource.
New files full, changed members only. End with the loop check.
```

### [x] G7. Splash + Loading — 1 h
```
Wireframes Splash + Loading: SplashSettings SO (min seconds, art, logo); SplashView + SplashPresenter in Boot.unity (shows until GameRoot
services are ready and min seconds passed, then GameStateMachine → Menu). LoadingScreenView restyle: boy + BMX art, spinning tire (unscaled
rotation, only while visible), "Loading…" text with SceneLoader progress. Use UITheme. Read LoadingScreenView, GameRoot, SceneLoader,
GameStateMachine, BootMenuSceneBuilder. New files full, changed members only; Boot scene setup ≤5 bullets. End with the loop check.
```

### [x] G8. Main Screen (new home, D27) — 2.5 h
```
Wireframe Main Screen (D27): MainScreenView + MainScreenPresenter in Menu.unity replace the level-select layout (MenuView, LevelEntryView
stay in the project until I confirm, MenuBinder binds the new pair). Elements: live 3D background (menu bike prefab + greybox rider idle,
own camera, no Cinemachine), Profile button (disabled until designed), Lives + refill timer (ILives.Changed + 1 s tick), coins (IWallet.Changed),
Settings button (opens G9 via PopupStack), Store button (disabled until designed), PLAY with the next unlocked level number from
LevelProgress → GameStateMachine Race; Play disabled at 0 lives. Results "Menu" returns here. LevelCatalog unchanged.
Remove the Garage state from GameStateMachine if nothing uses it. Use D22 Create Screen + Auto-Bind. Read MenuView, MenuPresenter,
MenuBinder, MenuContext, LevelProgress, GameStateMachine, IWallet, ILives, PopupStack. New files full, changed members only. End with the loop check.
```

### [x] G8b. Rebuild Menu scene in the Milanote layout (D28) — 0.5 h
Fixes "MenuBinder: '_mainScreen' is not assigned" (Menu.unity from step 36c had no Main Screen). Run once in Unity:
**BMX → Setup → Rebuild Menu Scene (Milanote Main Screen)** → Rebuild. Then play from Boot.unity: Splash → Main → PLAY → Race → Results → Main.
Old Menu.unity, MenuScreen / MainScreenScreen / LevelEntry prefabs and MenuView / IMenuView / LevelEntryView / MenuPresenter (+ tests) go to the trash.

### [ ] G9. Settings popup — 1.5 h
```
Wireframe Settings: SettingsView + SettingsPresenter as a PopupStack popup over Main Screen: Music / SFX / Haptics toggles saved in SaveData.settings
(bump version + migration) and applied to an AudioMixer (create Music + SFX groups and exposed volume params if missing; SfxPlayer routes to SFX)
and IHaptics.Enabled; Remove Ads (IIapService.RemoveAds, hidden once removed) and Restore Purchase; Privacy Policy + Contact Us via
Application.OpenURL from an AppLinks SO; Close (X). Read SaveData, MainScreenPresenter, PopupStack, IIapService, IHaptics, SfxPlayer.
New files full, changed members only. End with the loop check.
```

### [ ] L5. Day 5 wrap-up — 0.5 h (you)
Device build: Boot → Splash → Main → Play → Race → Results → Main; kill the app, reopen: coins, lives, settings kept. Then:
```
Day 5 results: <bugs, one line each>. Minimal fixes only, then STATUS.md + ROADMAP ticks.
```

# SPRINT_DAY4.md — App flow, save, menu, UI tooling (~8 h)

**Done when:** game starts from Boot → Menu → Race → Results → Menu; data saves between launches.

> Plan change (D27): steps 37–39 (smarter AI) moved to Day 7 and step 40 (rewards) to Day 6, so the Milanote GUI comes first (Days 5–6).

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 4, step <#>. Plan: Docs/Sprint/SPRINT_DAY4.md. Use D5–D7 as proposed.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

---

### [x] 34. Save service — 1.5 h
```
M0 gap: versioned SaveData (coins, upgrade levels, unlocked levels, best positions), JsonSaveService : ISaveService to persistentDataPath
(atomic write via temp file), migration hook. EditMode round-trip + version tests.
```

### [x] 35. GameRoot + app flow — 2 h
```
M0 gap §4.13: GameRoot (only singleton, DontDestroyOnLoad, creates services), GameStateMachine (Menu / Garage / Race / Results),
SceneLoader with loading screen + pool prewarm hook. RaceInstaller gets services from GameRoot but still runs standalone in Editor with defaults.
D18: GameRoot.SelectedLevel (LevelDefinition) → Race.unity's LevelLoader uses it; Editor falls back to RaceInstaller Test Level.
Boot scene setup ≤5 bullets.
```

### [x] 36. Menu + level select — 1.5 h
```
UI/Menu (MVP-lite): MenuView + MenuPresenter: Play, Garage, level list from LevelDefinition[] (locked/unlocked, best position).
Results "Next" and "Menu" buttons route through GameStateMachine.
```

### [x] 36b. UI tooling — Create Screen + Auto-Bind (D22) — 2 h
```
D22 UI tooling (Editor-only, Undo, create-only per D17; no runtime behaviour change):
(1) SafeArea MonoBehaviour (UI assembly) applying Screen.safeArea to its RectTransform on change only (no per-frame work when unchanged).
(2) ViewAutoBinder (Editor): for any MonoBehaviour View, match [SerializeField] fields of UI types (Button, TMP_Text, Image, Slider,
Toggle, RectTransform, CanvasGroup, View subclasses) to children by name convention (_playButton ↔ "PlayButton", case-insensitive),
assign matches, report missing; "Create Missing" adds default TMP/UGUI elements under a "Generated" child. Exposed as a reusable
Editor base inspector + context menu "Auto-Bind" so existing View inspectors keep working.
(3) CreateScreenWindow (BMX → UI → Create Screen…): pick View type (TypeCache, types in BMX.UI ending with "View"), name → prefab in
Prefabs/UI/Screens/ with Canvas (ScreenSpace-Overlay), CanvasScaler 1080×1920 match 0.5, GraphicRaycaster, SafeArea panel, title TMP,
View component, then Auto-Bind + Create Missing. Never overwrite an existing prefab.
(4) "Collect Views" button on RaceInstaller and MenuBinder inspectors: fill View fields from the scene hierarchy by type.
EditMode tests for the name-matching rule. Read MenuView, MenuPresenter, MenuBinder, LevelEntryView, RaceInstallerInspector,
EditorAssetUtility, HudView. Changed members only. End with usage (≤5 bullets) incl. building the Menu screen for Menu.unity.
```

### [x] 36c. Separate Boot + Menu scenes — 1 h
```
§4.13: Menu must be its own scene, never inside Race.unity (code already loads scenes Single via SceneLoader; only the scene files are missing).
Editor builder "BMX/Setup/Create Boot + Menu Scenes" (create-only per D17, Undo, never overwrite existing scenes/assets):
(1) Scenes/Boot.unity: GameRoot (+ loading screen) with AppSceneSettings asset (create Data/App/AppSceneSettings if missing; Levels = existing
LevelCatalog, default level = Level_RideTest). No camera/UI besides the loading screen.
(2) Scenes/Menu.unity: own Camera (UI only, no Cinemachine), EventSystem (InputSystemUIInputModule), Menu screen prefab via the D22 Create Screen
code path (MenuView, Auto-Bind + Create Missing), MenuBinder with view + standalone catalog. No RaceInstaller, bike, track, level or race systems.
(3) Build Profile order: Boot (0), Menu, Race; Garage only if the scene exists. Race.unity unchanged.
Validation: log an error if Menu.unity contains RaceInstaller/LevelLoader or Race.unity contains MenuBinder/GameRoot.
Read GameRoot, AppSceneSettings, SceneLoader, MenuBinder, MenuView, CreateScreenWindow, ViewAutoBinder, EditorAssetUtility, RaceSceneBuilder.
New files full, changed members only. End with play steps (≤5 bullets): Boot → Menu → Play → Race → Results → Menu.
```

### [ ] 37. AI obstacle avoidance — 2 h → moved to Day 7
```
§4.8: TrackObstacleIndex (obstacles sorted by distance, built once per race); AIRiderInput looks ahead by AIProfile.avoidanceReaction
and shifts lane; minor hits slow down. Changed members only for AIRiderInput / AIDriving.
```

### [ ] 38. AI ramps + corners + boost — 1.5 h → moved to Day 7
```
§4.8: AI takes marked ramps with valid approach (AIRoute lane aligned with ramp), rampConsistency chance to line up,
slows when curvature > threshold, steers onto BoostPads when nearby. No rubber-banding.
```

### [ ] 39. AI recovery — 1 h → moved to Day 7
```
§4.8: stuck / off-track detection for AI; respawn at last safe route point only when off-screen (camera frustum test, no Camera.main).
```

### [ ] 40. Position + rewards — 1.5 h → moved to Day 6
```
RaceResult: finish reward by position from LevelDefinition, clean-stunt bonus, knockout coins; coins banked only on finish (D8).
Results screen shows the breakdown. EditMode tests for the reward calculation.
```

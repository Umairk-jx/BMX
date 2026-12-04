# SPRINT_DAY7.md — Upgrades screen + smarter AI + economy (~11 h)

**Done when:** upgrades can be bought on the Upgrades screen (and from the Main Screen shortcuts), change bike stats in the race and survive a restart; AI avoid obstacles, use ramps and recover when stuck; 3 levels are beatable without buying; the PlayMode smoke test covers the whole GUI loop.
Decisions: D26 branches (accepted on Day 5), D9 no rubber-banding.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 7, step <#>. Plan: Docs/Sprint/SPRINT_DAY7.md. Use D5–D7 as proposed, D23–D27 as accepted.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

**Loop check (end of every step, 2 min):** Main → Upgrades → buy → Back → Play → Race → Complete/Fail → Main.

---

### [ ] 42. Upgrade data + service — 2 h (from old Day 5)
```
M7 (D26): UpgradeBranch enum (<D26 branches>), UpgradeBranchDefinition SO (steps: cost, statDelta, partVisual), IUpgradeService,
UpgradeService (GetLevel, GetNextCost, IsMaxed, TryBuy via IWallet, PreviewStats, Changed), levels saved in SaveData (UpgradeLevelRecord exists),
created in GameRoot. EditMode tests. Read SaveData, UpgradeLevelRecord, IWallet, GameRoot, BikeStats. New files full, changed members only.
```

### [ ] 43. Bike stats from upgrades — 1.5 h (from old Day 5)
```
M7 (D26): BikeStatsCalculator (BikeDefinition + upgrade levels → BikeStats): Body = suspension stiffness/damping + landing tolerance (D16),
Tire = grip + cruise speed, third branch per D26 (Handle = steering response, or Nitro = boost duration). RacerFactory uses it for the player
only. EditMode tests. Read BikeStats, BikeDefinition, BikeHandlingSettings, RacerFactory, RaceServices. Changed members only. End with the loop check.
```

### [ ] G6. Upgrades screen ("Gear Up") + Main Screen shortcuts — 2.5 h (replaces old step 45 Garage)
```
Wireframe Upgrades (D27): UpgradesView + UpgradesPresenter in Menu.unity: Back, coins, bike preview (render-texture camera on the menu bike,
selected part highlighted), branch tabs, level + stat bar with next-level gain from PreviewStats, Upgrade button with cost, disabled when
unaffordable or maxed; OpenOn(branch). Add the three branch shortcuts to MainScreenView (level shown per branch) that open Upgrades on that
branch. Read UpgradeService, BikeStatsCalculator, IWallet, MainScreenView, MainScreenPresenter, MenuBinder, CreateScreenWindow.
New files full, changed members only. End with the loop check.
```

### [ ] 37. AI obstacle avoidance — 2 h (from Day 4)
```
§4.8: TrackObstacleIndex (obstacles sorted by distance, built once per race); AIRiderInput looks ahead by AIProfile.avoidanceReaction
and shifts lane; minor hits slow down. Changed members only for AIRiderInput / AIDriving.
```

### [ ] 38. AI ramps + corners + boost — 1.5 h (from Day 4)
```
§4.8: AI takes marked ramps with valid approach (AIRoute lane aligned with ramp), rampConsistency chance to line up,
slows when curvature > threshold, steers onto BoostPads when nearby. No rubber-banding.
```

### [ ] 39. AI recovery — 1 h (from Day 4)
```
§4.8: stuck / off-track detection for AI; respawn at last safe route point only when off-screen (camera frustum test, no Camera.main).
Check AI behaviour after a player Revive (R2): no AI teleports in view.
```

### [ ] 46. Economy pass + PlayMode smoke test — 1.5 h (from old Day 5)
```
Placeholder economy in SOs (race rewards by position, clean-stunt bonus, knockout coins, upgrade costs, lives refill) so 3 levels are beatable
without buying. PlayMode smoke tests with a scripted IRiderInput and EditorFakeAds: (1) Boot → Main → Race → finish → Level Complete →
coins banked → Main; (2) crash → Level Fail → No thanks → one life lost → Main; (3) crash → Revive → finish.
```

## Waiting for designs (not scheduled)
- **G10. Store, Profile, Boss offer** — screens and Boss behaviour not on the Milanote board yet; buttons stay disabled until then.

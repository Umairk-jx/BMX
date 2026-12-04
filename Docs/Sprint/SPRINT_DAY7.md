# SPRINT_DAY7.md — Upgrades screen + economy + smoke tests (~7.5 h)

**Done when:** upgrades can be bought on the Upgrades screen (and from the Main Screen shortcuts), change bike stats in the race and survive a restart; 3 levels are beatable without buying; the PlayMode smoke test covers the whole GUI loop.
Decisions: D26 branches (accepted on Day 5). Smarter AI (37–39) was finished on Day 4.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 7, step <#>. Plan: Docs/Sprint/SPRINT_DAY7.md. Use D5–D7 as proposed, D23–D27 as accepted.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

**UI rule (D29):** G6 adds `UpgradesLayoutBuilder` (Milanote "Gear Up" layout) and the Main Screen shortcuts to `MainScreenLayoutBuilder`, both registered in **Rebuild Menu Scene**, wired with zero Inspector steps.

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

### [ ] 46. Economy pass + PlayMode smoke test — 1.5 h (from old Day 5)
```
Placeholder economy in SOs (race rewards by position, clean-stunt bonus, knockout coins, upgrade costs, lives refill) so 3 levels are beatable
without buying. Use the Day 4 RewardCalculator values. PlayMode smoke tests with a scripted IRiderInput and EditorFakeAds: (1) Boot → Main → Race → finish → Level Complete →
coins banked → Main; (2) crash → Level Fail → No thanks → one life lost → Main; (3) crash → Revive → finish.
```

## Waiting for designs (not scheduled)
- **G10. Store, Profile, Boss offer** — screens and Boss behaviour not on the Milanote board yet; buttons stay disabled until then.

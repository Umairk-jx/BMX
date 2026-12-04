# SPRINT_DAY2.md — Race, AI, knockout (~12 h)

**Done when:** full race vs 3 AI with stunts, knockouts and a results screen on a phone.
Assumptions: nitro = swipe up on ground (D5) · knockouts player-only (D6) · chase cam (D7) · 3 AI.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 2, step <#>. Plan: Docs/Sprint/SPRINT_DAY2.md. Use D5–D7 as proposed.
Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```
New chat every 2–3 steps.

---

### [ ] 17. Race state — 1.5 h
```
M4: RaceEvents, RaceStateMachine (Countdown/Racing/Finished/Failed), RaceController per ARCHITECTURE.md §4.9.
```

### [ ] 17b. Countdown UI — 0.5 h
```
Countdown UI (D11): CountdownView + CountdownPresenter listening to RaceEvents.CountdownTick / RaceStarted.
Show 3-2-1-GO with scale+fade (Animator or small in-house tween, D10), input locked until GO.
```

### [ ] 18. Session + position — 1 h
```
M4: RaceSession (coins banked only on finish), FinishLine, PositionTracker (sorts every N frames) + EditMode tests for RaceSession.
```

### [ ] 19. Full installer — 0.5 h
```
M4: complete RaceInstaller wiring everything built so far. Scene setup in ≤5 bullets.
```

### [ ] 20. AI — 2 h
```
M5 lite: AIProfile SO, AIRoute (lane offsets), AIRiderInput (follow lane, slow in corners, no avoidance). No rubber-banding.
```

### [ ] 21. Spawning — 1 h
```
M5: LevelDefinition SO (lite) + RacerFactory spawning player + 3 AI with different AIProfiles.
```

### [ ] 22. Knockout — 1.5 h
```
M6: KnockoutSettings SO, KnockoutResolver + EditMode tests, KnockedState (AI respawns after delay) per §4.7.
```

### [ ] 23. Knockout feedback — 0.5 h
```
M6: pooled "KNOCKOUT! +coins" popup (View/Presenter) + one-shot SFX via pool.
```

### [ ] 24. Results + fail — 1 h
```
M4: Results and Fail screens (View/Presenter): position, coins, stunts, knockouts, Restart button.
```

### [ ] 24b. Finish camera + finish UI — 1.5 h
```
Finish sequence (D11): on RaceFinished switch to a CM_Finish Cinemachine 3 camera (orbit or spline dolly around the player, FinishCameraProfile SO),
show a "FINISH / position" banner animation, then open Results after resultsDelay. Race scene keeps running; no scene load.
```

### [ ] 25. Final pass — 1 h
```
Final device build. Bugs: <list, one line each>. Minimal fixes only, then STATUS.md + ROADMAP ticks.
```

---

**Deferred to ROADMAP:** save/garage/upgrades (M7) · themes, weather, art (M8) · Animator stunts, magnet + ×2, AI avoidance + ramp use, stunt camera · polish/perf (M9).

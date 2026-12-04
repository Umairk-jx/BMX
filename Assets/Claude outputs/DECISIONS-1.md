# DECISIONS.md — BMX Stunt

Log every design or tech decision that changes the GDD or the architecture. Newest at the bottom. Status: **Accepted**, **Proposed** (waiting for the designer), **Superseded**.

| # | Date | Decision | Why | Status |
|---|---|---|---|---|
| D1 | 2026-12-01 | Movement is **spline-rail** (distance + lateral offset), with kinematic bodies | Readable steering, authored ramp flights, easy AI and position tracking | Accepted |
| D2 | 2026-12-01 | One `Bike` for player and AI, driven by `IRiderInput` | No duplicated logic; AI uses same rules | Accepted |
| D3 | 2026-12-01 | No DI framework; composition roots `GameRoot` + `RaceInstaller` | Keeps DIP with zero framework overhead | Accepted |
| D4 | 2026-12-01 | Plain C# events on `RaceEvents` (no global static bus) | Clear ownership, scene-scoped, easy to unsubscribe | Accepted |
| D5 | 2026-12-01 | **Nitro = swipe up on ground**; pickups only refill. Behind `INitroTrigger` | GDD conflict (auto vs swipe) | Proposed — confirm with designer |
| D6 | 2026-12-01 | Knockouts are **player-initiated only**; AI→player contact = slowdown for both | GDD conflict | Proposed — confirm |
| D7 | 2026-12-01 | Default camera = chase cam (`CameraProfile`); low-angle as second profile | GDD camera "pending" | Proposed — confirm |
| D8 | 2026-12-01 | Run coins are banked **only on finish** | Matches GDD race rules | Accepted |
| D9 | 2026-12-01 | AI has **no rubber-banding** | GDD fairness requirement | Accepted |

## Open questions (move to the table once answered)
1. Number of AI per race and number of launch levels.
2. Do AI riders perform stunts (visual only)?
3. Failed landing: end the race, or restart from a checkpoint?

## Template
```
| D# | YYYY-MM-DD | <decision> | <reason> | Accepted/Proposed |
```

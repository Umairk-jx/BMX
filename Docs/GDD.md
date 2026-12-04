# GDD.md — BMX Stunt (Markdown copy)

Source: `BMX GDD.docx` (Joynix, 11/8/2026). Text copy for Claude and devs. **`DECISIONS.md` overrides this file** (see D5–D13).
Images, art references and the GUI board stay in the .docx / [Milanote](https://app.milanote.com/1Xv7q91qzmds0K?p=gyLkh9JktwA).

## 1. Overview
Portrait mobile BMX racing game. Race AI cyclists, avoid obstacles, collect track coins, use ramps for stunts.
Hold to accelerate, drag to steer; nitro activates automatically *(changed: D15 — fires on boost pads)*.
- **Player goal:** finish the course, compete for race position, earn coins to improve one bicycle.
- **Pillars:** fast, readable racing · skillful obstacle and ramp choices · coin-funded upgrades.

## 2. Core loop & controls
Each completed run gives rewards and progress for the next race.

| State | Gesture | Action |
|---|---|---|
| Ground | Press and hold | Accelerate |
| Ground | Horizontal drag while holding | Steer left / right |
| Air, from ramp | Swipe up | Barspin |
| Air, from ramp | Swipe down | Flip |

Releasing coasts and loses speed. No brake, reverse or nitro input; nitro fires on boost pads *(D15)*. Steering sensitivity and release deceleration are tuning values.

## 3. Ramps, stunts & landing
- Marked ramps launch the bike; height and airtime from ramp setup + approach speed. Each stunt ramp has a landing corridor; jumping without a stunt is allowed.
- No air steering (v1); each ramp uses its prepared flight path.
- One stunt per jump; animation + recovery must finish before touchdown; unsafe choices are allowed.

| Landing | Result |
|---|---|
| Clean | Continue; stunt score + coin reward |
| Rough | Wobble + speed loss; no reward |
| Failed | Crash, race failed (unfinished trick, invalid contact, fall) |

Small contextual airtime/risk cue while airborne, outside the normal HUD.

## 4. Knockout
- Hitting an AI rider with enough impact knocks them off; rider falls, bike tumbles.
- Each knockout gives bonus coins; AI respawns after a short delay.
- Weak or badly angled hits slow / destabilise the player instead.
- Feedback: "KNOCKOUT! +Coins" + short SFX.

## 5. Camera
Stable route-focused camera, default view pending *(see D7)*. Damping by speed and movement.

| Situation | Response |
|---|---|
| Cruise | Stable follow, gentle smoothing |
| High speed / nitro | More responsive, controlled sense of speed |
| Steering | Damped lateral move/rotation, no swinging |
| Speed change | Smooth, no snapping |
| Minor impact | Short reaction, settle back |

High jumps only: brief third-person stunt view above a height threshold, return before steering is needed; keep normal view if blocked. Race start/finish cameras: D11, D12.

## 6. AI opponents
Authored route + speed profile; race like racers, no deliberate blocking.

| System | Behaviour |
|---|---|
| Navigation | Follow waypoints/route, lane variations, corners |
| Obstacles | Change line or speed; minor hits slow down |
| Ramps | Use marked ramps with valid approach and landing |
| Pace | Accelerate in open sections, slow for corners, use boosts |
| Difficulty | Base speed, accel, cornering, avoidance, ramp consistency |
| Recovery | Recover after impacts; reset to safe point only if stuck/off-track, no visible pop-in |
| Position | Ranked by track progress; AI keeps racing if player falls behind |

Fixed tunable profiles, no aggressive rubber-banding. AI never knocks the player off *(see D6)*.

## 7. Obstacles & track elements
| Element | Rule |
|---|---|
| Obstacles | Need steering or slowing; minor = slow/wobble, major = crash |
| Ramps & gaps | Only marked ramps enable stunt input |
| Boundaries | Valid course + failure / return zones |
| Boost pads | Short speed boost, no nitro use |
| Track coins | Add to run coins |
| Nitro cells | Add nitro charge immediately |

Solid obstacles, jump surfaces and decoration must read differently. No dodge hop / manual jump.

## 8. Nitro & pickups
- Nitro starts full; activation gives a short boost and costs charge *(trigger: boost pad, D15)*; recharges over time to max; pickups refill, never above cap.
- Recharge rate, cost, duration, max speed are tuning values. HUD shows charge and recharge.

| Pickup | Effect |
|---|---|
| Track coin | Adds to run coins; saved on finish |
| Coin magnet | Temporarily collects nearby coins |
| Score ×2 | Temporarily doubles stunt score (not coins) |
| Boost pad | Brief speed boost, no nitro use |

Failed runs don't bank coins. Pickups once per run. Expiring effects show remaining time.

## 9. Rewards & upgrades
One bicycle, three coin-funded branches; values and economy set later.

| Component | Improves |
|---|---|
| Tires | Cruise speed, grip / steering stability |
| Body | Bump stability, landing-angle tolerance |
| Nitro | Nitro boost duration |

Upgrade steps with garage preview of part + stat change. Purchases persist. No level requires a purchase. Finishing unlocks the next race; position and clean stunts give bonus rewards.

## 10. Environment
Hand-built tracks from modular landscape/prop assets; themes change materials, vegetation, lighting, landmarks.

| Theme | Direction |
|---|---|
| Snow | Snowfields, alpine slopes, icy rocks |
| Forest | Green hills, woodland, dense vegetation |
| Desert | Dunes, sandy canyons, dry rocks |

- 8 reusable terrain shapes; 8 rock shapes (rounded/angular boulder, pillar, cliff wall, ledge…) with per-theme materials.
- Shared kit: trees, bushes, ramp and track modules, signs, supports, landmarks.
- Weather: snow, rain splashes, wind on foliage/dust; never hides ramps/obstacles; no force on the bike.

## 11. Art lists (to be filled in the .docx)
- **Plants:** 10 slots (one snow variant).
- **Props:** hollow log, wood house, hollow tree (enterable), dragon skeleton, cow skull, pond (snow/desert/forest), train, waterfall, rocks.
- **Characters:** main rider; NPCs with 3 outfits; BMX model.
- **GUI:** Milanote board (link above).

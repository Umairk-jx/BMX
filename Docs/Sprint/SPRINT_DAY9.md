# SPRINT_DAY9.md — Polish & performance (~10 h)

> Was Day 7; moved after the GUI days (D27). Steps unchanged except audio routing.

**Done when:** steady 60 fps on a mid-range phone, 0 B GC in a race, ≤150 draw calls, ≤200k tris; tuning values set in SOs; release candidate build.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 9, step <#>. Plan: Docs/Sprint/SPRINT_DAY9.md. Use D5–D7 as proposed.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

---

### [ ] 52. Animator stunts — 1.5 h
```
Replace code-driven Barspin/Flip with Animator states on RiderVisual (trigger by StuntId hash); StuntController timing stays the source of truth.
```

### [ ] 53. Audio — 1.5 h
```
Audio: pedal/wheel loop by speed, wind loop by speed/air, nitro, landing (clean/rough), crash, coin, countdown, finish.
AudioSettings SO; loops on fixed sources, one-shots via SfxPlayer pool; music on the Music mixer group and everything else on SFX (Settings toggles from Day 5 G9); UI button clicks + haptics. Mixer groups + mobile compression settings ≤5 bullets.
```

### [ ] 54. VFX — 1 h
```
Pooled VFX: nitro trail, boost pad burst, landing dust, crash debris, speed lines at high speed. Prewarm per LevelDefinition.
```

### [ ] 55. Rendering budget — 2 h
```
Rendering pass checklist + code: LOD groups, static batching for track, GPU instancing for props, texture atlases, baked lighting per theme,
URP mobile asset settings. Give the steps as ≤10 bullets.
```

### [ ] 56. Profiling — 2 h
```
Device Profiler: <fps, ms, GC, draw calls, tris, top 3 markers per scene>. Top 3 fixes with code.
```

### [ ] 57. Feel + economy tuning — 1 h
```
Playtest notes: <steering, coast, camera, ramp, stunt timing, AI difficulty, coin flow>. Suggest new SO values only.
```

### [ ] 58. Release candidate — 1 h
```
Release build checklist (Android/iOS: IL2CPP, ARM64, stripping, icons, splash, versioning) + final STATUS.md + ROADMAP ticks.
```

---

**Still open for the designer:** D6 knockout direction, D7 camera, AI count, AI stunts, Store / Profile / Boss designs.

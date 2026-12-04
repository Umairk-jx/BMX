# BMX Stunt — Project README

Mobile (portrait) BMX racing + stunt game built in **Unity 6 LTS + URP**. One-finger controls: hold to ride, drag to steer, swipe for stunts and nitro.

## Docs index

| File | Purpose | Who reads it |
|---|---|---|
| `README.md` | Entry point, setup, doc map | Everyone |
| `CLAUDE.md` | Game-neutral rules for Claude (paste into Project Instructions) | Claude, on every message |
| `ARCHITECTURE.md` | Modules, classes, patterns, data assets, milestones | Claude + devs, per module |
| `CODING_STANDARDS.md` | Code style, SOLID rules, pooling, performance | Claude + devs, when writing code |
| `ROADMAP.md` | Milestone task checklist (M0–M9) | You, to track work |
| `DECISIONS.md` | Decision log (GDD conflicts, tech choices) | Everyone, before changing design |
| `STATUS.md` | Current state, what's done, next task | Claude at the start of each new chat |
| `PROMPTS.md` | Copy-paste prompt templates | You |
| `GDD.md` | Markdown copy of `BMX GDD.docx` (DECISIONS.md overrides it) | Claude + devs |
| `Sprint/SPRINT_DAY*.md` | Day-by-day sprint checklists with ready prompts | You + Claude |

Source of design truth: `BMX GDD.docx` + `GDD.md` text copy; `DECISIONS.md` overrides both.

## Setup
1. Unity **6000.0.x LTS**, template **Universal 3D (URP)**, build target Android/iOS, portrait.
2. Packages: Input System, Splines, Cinemachine 3, TextMeshPro, Test Framework (Addressables later).
3. Player Settings: Active Input Handling = *Input System Package*, IL2CPP, ARM64, Incremental GC on.
4. Open `Assets/_Project/Scenes/Boot.unity` → Play. Boot always loads first (GameRoot creates services).

## Folder map
```
Assets/_Project/
  Scripts/  Core · Meta · Gameplay · UI · App   (one asmdef each)
  Data/     ScriptableObject assets
  Prefabs/  Scenes/  Art/  Audio/  Settings/
  Tests/    EditMode · PlayMode
```
Dependencies point one way only: `App → UI → Gameplay → Meta → Core`.

## Workflow
- One milestone at a time (`ROADMAP.md`). One Claude chat per module.
- When a task is done: tick it in `ROADMAP.md`, update `STATUS.md`, log any design change in `DECISIONS.md`.
- Every milestone ends playable on device at 60 fps.

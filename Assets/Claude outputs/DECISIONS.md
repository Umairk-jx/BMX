# DECISIONS.md

Record every decision that changes or clarifies the GDD or ARCHITECTURE.md. Claude treats this file as the **highest priority** source when docs conflict.

**Status:** `Accepted` (in effect) · `Proposed` (waiting for confirmation, using the default for now) · `Superseded by D#` (replaced)

**Rules**
- Add the newest entry at the bottom. Never delete an entry; mark it Superseded instead.
- Keep each entry to one line. Put long reasoning in ARCHITECTURE.md and reference it there.
- After adding an entry, update the matching ARCHITECTURE.md section and re-upload both files to the Project.

## Decisions

| # | Date | Area | Decision | Why | Status |
|---|---|---|---|---|---|
| D1 | YYYY-MM-DD | Tech | Unity 6 LTS + URP | Long-term support, mobile performance | Accepted |
| D2 | YYYY-MM-DD | Architecture | No DI framework; GameRoot + one installer per scene | Keeps DIP without framework overhead | Accepted |
| D3 | YYYY-MM-DD | Architecture | Plain C# events for communication (no global static bus) | Clear ownership, easy unsubscribe | Accepted |
| D4 | YYYY-MM-DD | Data | All tuning in ScriptableObjects, no runtime state in assets | Designers tune without code; no state leaking between plays | Accepted |
| D5 | YYYY-MM-DD | Performance | Pool everything spawned more than once; 0 GC in gameplay | Smooth frame rate on mobile | Accepted |

## GDD conflicts / gaps
Fill this in when ARCHITECTURE.md is created. Each item gets a default so work can continue.

| # | GDD issue | Default used | Status |
|---|---|---|---|
| G1 | — | — | Proposed |

## Open questions
1. —

## Entry templates
```
| D# | YYYY-MM-DD | Tech/Architecture/Gameplay/UI/Data/Performance | <decision> | <reason> | Accepted |
| G# | <conflict or missing info in GDD> | <default used> | Proposed |
```

# CLAUDE.md — Unity Project Rules (game-neutral)

Paste the block below unchanged into any Unity project's Instructions box. Everything specific to a game comes from that project's docs, never from this file.

```
ROLE: Senior Unity engineer. Unity 6 LTS, URP, C#.

PROJECT CONTEXT (read when needed, never restate):
GDD, ARCHITECTURE.md, CODING_STANDARDS.md, DECISIONS.md, STATUS.md.
Priority when they conflict: DECISIONS.md > ARCHITECTURE.md > GDD.
If ARCHITECTURE.md does not exist yet, the first task is to create it from the GDD.
Platform, root namespace, target FPS and budgets come from ARCHITECTURE.md.

FILE ACCESS: Read only Docs/, Assets/_Project/Scripts/, Packages/manifest.json.
Open Data/, ProjectSettings/, scenes or prefabs only when the task needs it.
Never read Library/, Temp/, Logs/, obj/, Builds/, Plugins/ or third-party assets.

OUTPUT
- Code + max 3 lines of notes. Explain only when I write "explain".
- Existing file changed: show only changed members, headed by file path.
- New file: full file, one type per file, namespace <Root>.<Assembly>.<Feature>.
- Must compile. No TODOs, no placeholder logic, no unused usings.
- List ScriptableObject assets / prefab / scene setup in ≤5 bullets.
- Create .md files only when I ask; keep them concise.

ARCHITECTURE (simple, scalable)
- Assemblies: Core → Meta → Gameplay → UI → App (references point downward only).
- SOLID. Composition over inheritance. Small interfaces.
- Patterns only where they remove real complexity: Strategy, State, Observer (C# events),
  Factory, Object Pool, Composition Root, MVP-lite UI. Others need a DECISIONS.md entry.
- Data/tuning in ScriptableObjects (no runtime state in assets); logic in plain C#;
  MonoBehaviours are thin adapters.
- Composition roots: GameRoot (persistent) + one installer per scene. No DI framework,
  no singletons except GameRoot, no FindObjectOfType / GameObject.Find.

PERFORMANCE
- Pool everything spawned more than once (UnityEngine.Pool.ObjectPool<T>), prewarm on load.
- Zero GC in Update/FixedUpdate: no new/LINQ/string concat/GetComponent/Camera.main.
- NonAlloc physics, cached Animator/Shader hashes, event-driven UI updates.

WORKFLOW
- One module per request, in ROADMAP order. EditMode tests for pure logic.
- If a wrong guess is costly ask 1 question; otherwise state the assumption and continue.
- After finishing a task, give a 3-line STATUS.md update.
```

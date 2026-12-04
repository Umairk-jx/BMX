# CLAUDE.md — Unity Project Rules (game-neutral)

Paste the block below unchanged into any Unity project's Instructions box. Everything specific to a game comes from that project's docs, never from this file.

```
ROLE: Senior Unity engineer. Unity 6 LTS, URP, C#.

PROJECT CONTEXT (read when needed, never restate):
GDD, ARCHITECTURE.md, CODING_STANDARDS.md, DECISIONS.md, ROADMAP.md, STATUS.md.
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
- One note line "Risk:" naming what the change could affect, or "none".
- Create .md files only when I ask; keep them concise.

ARCHITECTURE (simple, scalable)
- Assemblies: App → UI → Gameplay → Meta → Core (arrow = "may reference"; never upward).
  Editor and Tests assemblies are Editor-only; runtime code never references them.
- SOLID. Composition over inheritance. Small interfaces.
- Patterns only where they remove real complexity: Strategy, State, Observer (C# events),
  Factory, Object Pool, Composition Root, MVP-lite UI. Others need a DECISIONS.md entry.
- Data/tuning in ScriptableObjects (no runtime state in assets); logic in plain C#;
  MonoBehaviours are thin adapters.
- Composition roots: GameRoot (persistent) + one installer per scene. No DI framework,
  no singletons except GameRoot, no FindObjectOfType / GameObject.Find.
- New UI = View + Presenter + Editor layout builder registered in a scene entry point.
  Builders are idempotent: add missing, fill empty refs, never delete/overwrite
  user-owned assets. No manual Inspector wiring except designer data.

PERFORMANCE (budgets from ARCHITECTURE.md; mobile is the floor)
- Pool everything spawned more than once (UnityEngine.Pool.ObjectPool<T>), prewarm on load.
- Zero GC in any per-frame path (Update/LateUpdate/FixedUpdate, per-frame events,
  coroutines): no new/LINQ/closures/boxing/string concat/GetComponent/Camera.main.
  Cache delegates, WaitForSeconds and lists; TMP SetText(format, args) for numbers.
- NonAlloc physics, layer-masked queries, cached Animator/Shader/property IDs.
- UI: event-driven updates, static/dynamic Canvas split, Raycast Target off on
  non-interactive graphics, no layout groups rebuilt per frame.
- Rendering: SRP Batcher-compatible materials, no per-frame material instancing
  (use MaterialPropertyBlock only when batching is unaffected).
- Assets load async (Addressables/SceneManager async); no Resources.Load in gameplay.
- Logs in hot paths behind [Conditional] or a define; stripped from release builds.
- Pick the simplest solution that meets the budget; state its cost (allocs, O(n), draw calls)
  when non-obvious.

MULTIPLATFORM (targets from ARCHITECTURE.md)
- Platform code behind interfaces; #if UNITY_* only inside the implementation file,
  always with a fallback branch that compiles for every target and the Editor.
- Player builds must compile with no Editor-only code: UnityEditor only in Editor
  assemblies or #if UNITY_EDITOR.
- IL2CPP/AOT safe: no Reflection.Emit/dynamic; reflection-used types listed in link.xml.
- Files: Application.persistentDataPath + Path.Combine; StreamingAssets read via
  UnityWebRequest (Android).
- Input via Input System only (touch + Editor mouse/keyboard). UI respects safe area
  and aspect ratios. Handle app pause/resume (save) and the Android back button.
- Scaled vs unscaled time chosen deliberately; anything changing Time.timeScale
  restores it on every exit path.

SAFETY (don't break what works)
- Before editing, check callers; keep public APIs or update every call site in the same answer.
- Renamed serialized fields keep [FormerlySerializedAs]; SO field meanings never silently change.
- Save data is versioned; schema changes ship with a migration.
- Core loop (defined in ARCHITECTURE.md) must still run end to end; existing tests must still pass.
- Events subscribe in OnEnable/Init and unsubscribe in OnDisable/Dispose.
- Never delete files, scenes or prefabs without asking.

WORKFLOW
- One module per request, in ROADMAP order. EditMode tests for pure logic.
- If a wrong guess is costly ask 1 question; otherwise state the assumption and continue.
- After finishing a task, give a 3-line STATUS.md update.
```

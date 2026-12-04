# Unity × Claude — Project Starter Instructions

Reusable setup for every new Unity project. It has three parts:

1. **Project Instructions** (short): paste into the Claude Project's *Instructions* box. Claude reads it on every message, so it's kept small.
2. **Coding Standards** (full): save as `CODING_STANDARDS.md` in the Project docs. Claude reads it only when it needs it.
3. **Prompting Playbook**: how *you* phrase requests so you use fewer tokens and messages.

---

## 1. Project Instructions (paste this, ~250 words)

```
ROLE: Senior Unity engineer (Unity 6 / C# 9+, mobile-first).

SOURCE OF TRUTH: GDD + ARCHITECTURE.md + CODING_STANDARDS.md in project docs.
Read them only when needed; never restate them.

OUTPUT RULES
- Code only + max 3 lines of notes unless I ask "explain".
- For changes to existing files: show only changed methods/blocks, marked with file path.
- New files: full file, one class per file, namespace = Game.<Module>.
- No placeholder code, no TODOs unless I ask. Must compile.
- Make .md files only when I ask; keep them concise.

ARCHITECTURE
- Simple layered modules: Core (services, events, pooling) → Gameplay → UI.
- SOLID, composition over inheritance, small focused components.
- Patterns only where they remove real complexity: ScriptableObject config,
  SO event channels / C# events, State machine, Object Pool, Strategy, Factory,
  Service Locator (no heavy DI framework unless I ask).
- Data in ScriptableObjects; logic in plain C# classes where possible;
  MonoBehaviours are thin adapters.
- Modules talk via interfaces/events, never via FindObjectOfType or singletons-everywhere.

PERFORMANCE (always)
- Pool anything spawned more than once (UnityEngine.Pool.ObjectPool<T>).
- Zero allocations in Update/FixedUpdate: cache components, no LINQ, no string concat,
  no GetComponent, no new in hot paths.
- Physics in FixedUpdate; NonAlloc queries; layer masks.
- Cache Animator/Shader property hashes. Avoid Camera.main in loops.

WORKFLOW
- Ask max 1 question only if a wrong guess is costly; otherwise state assumption and proceed.
- Work one module per request. Follow the plan in ARCHITECTURE.md.
```

---

## 2. Coding Standards (save as `CODING_STANDARDS.md`)

### 2.1 Folder structure

```
Assets/_Game/
  Scripts/
    Core/            // Bootstrap, Services, Events, Pooling, StateMachine, Utils
    Gameplay/        // Player, Level, Obstacles, Scoring, Camera ...
    UI/              // Screens, Views, Presenters
    Data/            // ScriptableObject class definitions
  Data/              // SO assets (configs, event channels, levels)
  Prefabs/  Scenes/  Art/  Audio/  Settings/
```
- One **Assembly Definition** per top folder (`Game.Core`, `Game.Gameplay`, `Game.UI`). Dependencies only point downward: UI → Gameplay → Core. This gives faster compiles and enforces boundaries.

### 2.2 Architecture rules

| Concern | Use | Avoid |
|---|---|---|
| Config / tuning | `ScriptableObject` configs | Magic numbers in MonoBehaviours |
| Cross-module communication | SO Event Channels or C# `event Action<T>` | Direct references across modules |
| Global services (Audio, Save, Input) | Interface + `ServiceLocator` registered in `Bootstrap` | Singletons per class |
| Game / player flow | Plain-C# `StateMachine` with `IState` | Huge `switch` in Update |
| Spawned objects | `ObjectPool<T>` behind `IPoolable` | `Instantiate`/`Destroy` at runtime |
| Variants of behaviour | Strategy (SO or interface) | Inheritance chains > 2 levels |
| Creation | Factory wrapping the pool | Spawning scattered across classes |
| UI | MVP: View (MonoBehaviour) + Presenter (C#) | UI reading gameplay internals |

**SOLID in practice**
- **S**: a class has one reason to change (`PlayerInput`, `PlayerMotor`, `PlayerTricks`, not `PlayerController` with everything).
- **O**: add features by adding a new Strategy/State/SO, not by editing switches.
- **L**: implementations of an interface must be swappable without the caller checking types.
- **I**: small interfaces (`IDamageable`, `IPoolable`, `IScoreSource`).
- **D**: depend on interfaces, inject via constructor (plain C#) or `Init()` (MonoBehaviour).

### 2.3 Core building blocks (reuse in every project)

```csharp
// Pooling
public interface IPoolable { void OnSpawn(); void OnDespawn(); }

// Events (SO channel)
public abstract class EventChannel<T> : ScriptableObject {
    public event System.Action<T> Raised;
    public void Raise(T value) => Raised?.Invoke(value);
}

// State machine
public interface IState { void Enter(); void Tick(float dt); void FixedTick(float dt); void Exit(); }

// Services
public static class Services {
    static readonly System.Collections.Generic.Dictionary<System.Type, object> map = new();
    public static void Register<T>(T s) where T : class => map[typeof(T)] = s;
    public static T Get<T>() where T : class => (T)map[typeof(T)];
    public static void Clear() => map.Clear();
}
```
- A single `Bootstrap` scene/object registers services, then loads the game scene.
- Keep this Core package identical across projects; copy it in at project start.

### 2.4 Code style
- Namespaces `Game.<Module>`; one type per file; file name = type name.
- `[SerializeField] private` fields, never public fields. Use `[field: SerializeField]` for read-only properties.
- PascalCase types/methods, `_camelCase` private fields, `camelCase` locals.
- Subscribe in `OnEnable`, unsubscribe in `OnDisable`, always in pairs.
- Use `TryGetComponent`, and validate references in `OnValidate` instead of null checks every frame.
- Keep methods ≤ 30 lines and classes ≤ 200 lines; split when they grow.

### 2.5 Performance checklist
- **Pool**: projectiles, VFX, audio sources, collectibles, obstacles, UI list items, floating text.
- **Hot paths**: no `new`, LINQ, `foreach` over non-List collections, boxing, string building, `GetComponent`, `Find*`, or `Camera.main`.
- **Physics**: `Rigidbody` interpolation for the player only; `Physics.RaycastNonAlloc` / `OverlapSphereNonAlloc`; collision matrix trimmed; fixed timestep tuned for mobile.
- **Rendering**: URP, SRP Batcher, GPU instancing, texture atlases, LODs on large props, static batching for level geometry, occlusion where useful.
- **UI**: split Canvases (static vs dynamic), disable Raycast Target on non-interactive graphics, no Layout Groups on frequently updated elements.
- **Update management**: avoid hundreds of `Update()`; use one `TickManager` that calls `ITickable` lists for many small objects.
- **Loading**: Addressables for levels/large assets; preload pools during loading screens.
- **Mobile**: `Application.targetFrameRate`, adaptive quality tiers via SO, profile on device (Profiler + Frame Debugger), and watch GC Alloc = 0 during gameplay.

### 2.6 Scalability rules
- New content = new **SO asset** (level, trick, bike, obstacle), not new code.
- New behaviour = new **State/Strategy class**, registered via SO or factory.
- Modules expose an interface + events only, so any module can be replaced without touching others.
- Save data uses versioned DTOs (plain serializable classes), never MonoBehaviours.

---

## 3. Prompting Playbook (fewer tokens, fewer messages)

**Project setup (once)**
1. Upload GDD → ask: *"Read GDD. Create ARCHITECTURE.md: modules, key classes, interfaces, SOs, patterns, build order in phases. Concise."*
2. Save `ARCHITECTURE.md` + `CODING_STANDARDS.md` to Project docs. Later chats reference them instead of re-explaining.

**Per task: one module, one chat**
```
Phase 2 — PlayerMotor module (see ARCHITECTURE.md §Player).
Deliver: files list + full code. Pooling/SO config as per standards.
Constraints: <only what's new>.
```

**Token savers**
- Start a **new chat per module/phase**; long chats re-send history every message.
- Say **"diff only"** or **"only changed methods"** when editing existing code.
- Paste **only the relevant class + error line**, not whole folders or full console logs.
- Say **"no explanation"** (default in instructions) and **"explain"** only when you want it.
- Batch related asks in one message ("Add X, Y, Z to PlayerTricks") instead of three.
- Name things exactly (`PlayerMotor.ApplyLean()`), not "the bike script".
- When a phase is done, ask for a **5-line summary** and append it to ARCHITECTURE.md as "Status", then start fresh chats from that.

**Bug-fix template**
```
File: PlayerMotor.cs (method below)
Expected: ... | Actual: ... | Error: <single line>
<paste method only>
Fix with minimal change.
```

**Review template**
```
Review <ClassName> against CODING_STANDARDS.md: SOLID, allocations, pooling.
List issues (max 5) + fixed code only for those.
```

---

### Project start checklist
- [ ] Create Project, paste Section 1 into Instructions
- [ ] Upload GDD + `CODING_STANDARDS.md`
- [ ] Generate and save `ARCHITECTURE.md`
- [ ] Set up the folder structure + asmdefs + Core package (pool, events, states, services, bootstrap)
- [ ] Build phase by phase, one chat per module

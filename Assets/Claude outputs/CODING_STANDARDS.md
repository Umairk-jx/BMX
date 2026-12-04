# CODING_STANDARDS.md — Unity (game-neutral)

## 1. Project layout
```
Assets/_Project/
  Scripts/
    Core/      <Game>.Core.asmdef      state machine, pooling, save, services, utils (no game refs)
    Meta/      <Game>.Meta.asmdef      economy, progression, upgrades        -> Core
    Gameplay/  <Game>.Gameplay.asmdef  game rules, actors, level             -> Core, Meta
    UI/        <Game>.UI.asmdef        views + presenters                    -> Core, Meta, Gameplay
    App/       <Game>.App.asmdef       GameRoot, game flow, scene loading    -> all
  Data/     ScriptableObject assets
  Prefabs/  Scenes/  Art/  Audio/  Settings/
  Tests/    EditMode/  PlayMode/
Docs/  (outside Assets) README, CLAUDE, CODING_STANDARDS, ARCHITECTURE, ROADMAP, DECISIONS, STATUS, PROMPTS
```
- References point downward only. Gameplay never references UI.
- Scenes: `Boot` always loads first and creates services, then loads Menu/Game.

## 2. Naming & style
- Namespace `<Game>.<Assembly>.<Feature>`. One type per file; file name = type name.
- `PascalCase` types/methods/properties, `_camelCase` private fields, `camelCase` locals/params, `IName` interfaces.
- ScriptableObjects are named `XDefinition` (content), `XSettings` (tuning) or `XProfile` (variants).
- Member order: constants → serialized fields → private fields → properties → events → Unity callbacks → public → private.
- Methods ≤ 30 lines, classes ≤ 200 lines. Split when they grow.

## 3. Unity rules
- `[SerializeField] private` fields only; expose values through read-only properties.
- MonoBehaviours only forward Unity callbacks and hold scene references. Logic goes in plain C# classes that can be tested.
- Dependencies are passed in by the composition root via constructor or `Init(...)`. Don't use `FindObjectOfType`, `GameObject.Find`, or `static Instance` (except `GameRoot`).
- Subscribe in `OnEnable`/`Init` and unsubscribe in `OnDisable`/`Dispose`, always in pairs.
- `Awake`: cache components. `Start`: cross-object setup. `OnValidate`: check serialized references.
- Physics in `FixedUpdate`, input and visuals in `Update`, camera in `LateUpdate`.

## 4. SOLID checklist
| Principle | Rule |
|---|---|
| Single Responsibility | One reason to change. Prefer `Motor`, `Steering`, `Health` over one `Controller` that does everything. |
| Open/Closed | New content means a new SO asset. New behaviour means a new Strategy/State class. Don't edit `switch` statements to add features. |
| Liskov | Any implementation of an interface works without the caller checking its type. |
| Interface Segregation | Small interfaces (`IDamageable`, `IPoolable`, `ISaveService`). |
| Dependency Inversion | Depend on interfaces across assemblies; concrete types are chosen only in composition roots. |

## 5. Allowed patterns
| Pattern | Typical use |
|---|---|
| Strategy | Input sources (player/AI), abilities, pickup effects |
| State | Actor states, game flow, match/level flow |
| Observer | Scene-scoped event class with C# `event`s; services raise `Changed` |
| Factory | Spawning actors/levels from data (wraps pools) |
| Object Pool | Anything spawned more than once |
| Composition Root | `GameRoot` (persistent) + `<Scene>Installer` |
| MVP-lite | `XView` (MonoBehaviour that only displays) + `XPresenter` (plain C#) |

Any other pattern needs an entry in `DECISIONS.md` first.

## 6. Core building blocks (copy into every project)
```csharp
public interface IState { void Enter(); void Tick(float dt); void Exit(); }

public sealed class StateMachine<TState> where TState : class, IState
{
    public TState Current { get; private set; }
    public void Change(TState next) { Current?.Exit(); Current = next; Current?.Enter(); }
    public void Tick(float dt) => Current?.Tick(dt);
}

public interface IPoolable { void OnSpawn(); void OnDespawn(); }

public interface ISaveService { T Load<T>(string key) where T : new(); void Save<T>(string key, T data); }
```
- `PoolService`: one `ObjectPool<T>` per prefab, prewarmed while the loading screen shows.
- `SaveData`: plain serializable classes with a `version` field. Never save MonoBehaviours.

## 7. ScriptableObjects
- Use them for data and tuning only. Never write runtime state into SO assets.
- Build runtime objects from SOs (e.g. a `Health` object built from `HealthSettings`).
- Add `[CreateAssetMenu(menuName = "<Game>/<Category>/<Name>")]`, and `[Min]`, `[Range]` and `[Tooltip]` on every tuning field.

## 8. Performance
**Zero GC during gameplay.** None of these in hot paths: `new` for reference types, LINQ, `foreach` on non-`List` collections, boxing, string concat/format, capturing lambdas, `GetComponent`, `Find*`, `Camera.main`.
- Pool projectiles, VFX, pickups, popups, audio one-shots and UI list items.
- Cache `Animator.StringToHash` and `Shader.PropertyToID` values.
- Update UI only when a value changes (event-driven), using TMP `SetText` with number arguments.
- If many objects need ticking, use one `TickManager` that loops over `ITickable` lists instead of hundreds of `Update()` methods.
- Physics: trimmed collision matrix, `*NonAlloc` queries, triggers where possible.
- Rendering: URP, SRP Batcher, GPU instancing, static batching, LODs, texture atlases, baked lighting.
- UI: separate static and dynamic canvases, Raycast Target off on graphics that aren't clickable, no layout groups on elements that update often.
- Loading: Addressables for large content; prewarm pools on the loading screen.
- Mobile budgets (adjust per project): 16.6 ms per frame, ≤ 150 draw calls, 0 B GC per frame during gameplay.

## 9. Testing
- EditMode tests for all pure logic (rules, calculators, economy, save round-trip).
- One PlayMode smoke test of the main loop, driven by scripted input.
- Test names follow `Method_Condition_Expected`.

## 10. Git
- Unity `.gitignore`, Force Text serialization, Visible Meta Files, Git LFS for large binaries.
- One branch per task (`m2/<feature>`). Commit messages look like `<Assembly>: <change>`.

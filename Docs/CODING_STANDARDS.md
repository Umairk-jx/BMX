# CODING_STANDARDS.md — BMX Stunt

## 1. Naming & layout
- Namespace = `BMX.<Assembly>.<Feature>` (e.g. `BMX.Gameplay.Bike`).
- One type per file, file name = type name.
- `PascalCase` types/methods/properties, `_camelCase` private fields, `camelCase` locals/params, `IName` interfaces, `NameDefinition`/`NameSettings`/`NameProfile` for ScriptableObjects.
- Order in a class: constants → serialized fields → private fields → properties → events → Unity callbacks → public methods → private methods.
- Methods ≤ 30 lines, classes ≤ 200 lines. Split when they grow.

## 2. Unity rules
- `[SerializeField] private` only; read-only exposure via properties. No public fields.
- MonoBehaviours are thin adapters: they forward Unity callbacks to plain C# classes.
- Dependencies come from the composition root (`Init(...)` / constructor). No `FindObjectOfType`, `GameObject.Find`, or `static Instance` (except `GameRoot`).
- Subscribe in `OnEnable`/`Init`, unsubscribe in `OnDisable`/`Dispose`, always in pairs.
- Validate serialized references in `OnValidate`, not every frame.
- `TryGetComponent` over `GetComponent` + null check; cache in `Awake`.
- Physics in `FixedUpdate`, input + visuals in `Update`, camera in `LateUpdate`.

## 3. SOLID applied
| Principle | In this project |
|---|---|
| Single Responsibility | `BikeMotor`, `BikeSteering`, `NitroTank`, `StuntController` are separate; `Bike` only composes them |
| Open/Closed | New stunt = new `StuntDefinition` asset; new pickup = new `IPickupEffect` SO; new bike state = new `IState` class |
| Liskov | Any `IRiderInput` (touch, AI, replay, test) drives a `Bike` identically |
| Interface Segregation | Small interfaces: `IRiderInput`, `IWallet`, `ISaveService`, `IPoolable`, `INitroTrigger` |
| Dependency Inversion | Gameplay depends on `IWallet`/`ISaveService`, never on concrete services |

## 4. Patterns (use only these)
Strategy · State · Observer (C# events) · Factory · Object Pool · Composition Root · MVP-lite. A new pattern needs an entry in `DECISIONS.md`.

## 5. ScriptableObjects
- Data and tuning only (stats, stunts, AI profiles, upgrades, levels, camera, input). No runtime state written into SO assets.
- Runtime state lives in plain C# objects created from the SO (e.g. `NitroTank` built from `NitroSettings`).
- Use `[CreateAssetMenu(menuName = "BMX/<Category>/<Name>")]`, plus `[Min]`, `[Range]` and tooltips on every tuning field.

## 6. Pooling
- Pool anything spawned more than once: coins, pickups, VFX, stunt/knockout popups, audio one-shots, skid marks.
- Use `UnityEngine.Pool.ObjectPool<T>` wrapped by `PoolService`; pooled objects implement `IPoolable { OnSpawn(); OnDespawn(); }`.
- Prewarm pools during the loading screen (counts per `LevelDefinition`).
- Pickups are never destroyed in a run: disable on collect, reset on restart.

## 7. Performance rules
**Zero GC during a race.** In hot paths, never use `new` for reference types, LINQ, `foreach` on non-`List` collections, boxing, string concat/format, lambdas that capture, `GetComponent`, `Find*`, `Camera.main`.
- Cache `Animator.StringToHash` / `Shader.PropertyToID`.
- HUD text updates only on value change (event-driven), via TMP `SetText` with number args.
- `PositionTracker` sorts every N frames, not every frame.
- Physics: kinematic rigidbodies, trigger colliders, trimmed collision matrix, `*NonAlloc` queries.
- Rendering: URP mobile, SRP Batcher, GPU instancing on props, static batching on track, LODs, atlased textures, baked lighting per theme.
- UI: separate canvases for static/dynamic, Raycast Target off on non-interactive graphics, no layout groups on updating elements.
- Budgets (mid-range device): 16.6 ms frame, ≤ 150 draw calls, ≤ 200k tris, 0 B GC/frame in a race.

## 8. Testing
- EditMode tests for pure logic: `LandingEvaluator`, `KnockoutResolver`, `NitroTank`, `BikeMotor`, `Wallet`, `UpgradeService`, `BikeStatsCalculator`, `SaveData` round-trip.
- PlayMode smoke test: Boot → Race → finish with a scripted `IRiderInput`.
- Test names follow `Method_Condition_Expected`.

## 9. UI build pipeline (D29)
- Every new screen / popup = `XView` + `XPresenter` (runtime) + `XLayoutBuilder` (Editor/Setup, uses `UiLayoutKit`, layout from the Milanote board).
- Register it in its scene entry point (`Rebuild Menu Scene`, `Apply Race UI`; `Apply All UI` runs both): add the instance if missing, fill empty refs on binders / installers / popups, create missing data assets.
- Entry points are idempotent: running twice changes nothing; they never delete or rewire non-empty fields, never touch gameplay objects.
- A UI step is done only when its entry point produces a working screen with zero Inspector steps; layout changes go into the builder.
- End every UI step with the loop check: Boot → Splash → Main → Race → Complete / Fail → Main.

## 10. Git
- `.gitignore` for Unity; Force Text serialization; Visible Meta Files.
- Branch per milestone task (`m2/landing-evaluator`); small commits with messages like `Gameplay: add LandingEvaluator`.

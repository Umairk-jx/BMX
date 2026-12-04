# PROMPTS.md — BMX Stunt

Copy, fill the `< >` parts, send. Start a **new chat per module**: long chats resend history on every message and burn tokens.

## Start of a new chat
```
STATUS: <paste STATUS.md "Current" + "Next up">
Task: <ROADMAP item>. Follow ARCHITECTURE.md §<n>.
```

## Build a module
```
Build <Module> (ARCHITECTURE.md §<n>, ROADMAP M<x>).
Deliver: file list, full code, SO assets to create, scene/prefab setup (≤5 bullets), EditMode tests for pure logic.
Existing APIs to use: <names only>.
```

## Change existing code
```
Change <Class.Method>: <what>. Only changed members.
<paste the method(s) only>
```

## Fix a bug
```
File: <Class.cs>  Method: <Name>
Expected: <...>  Actual: <...>
Error: <one line + top stack frame>
<paste method only>
Minimal fix.
```

## Review
```
Review <Class> against CODING_STANDARDS.md (SOLID, GC, pooling).
Max 5 issues, fixed code only for those.
```

## Performance pass
```
Profiler (device): <ms per frame, GC alloc, top 3 markers>.
Scene: <name>. Suggest top 3 fixes with code.
```

## Add content (no code expected)
```
New <stunt/pickup/AI profile/level>: <values>.
Tell me the SO assets to create + fields. Code only if a new Strategy is needed.
```

## Close a task
```
Done: <task>. Give 3-line STATUS.md update + ROADMAP ticks.
```

## Token savers
- Paste names, not whole files; paste methods, not classes; one error line, not the full console.
- Batch related changes in one message.
- Write "explain" only when you want explanations.
- Update `STATUS.md` instead of continuing a long chat.

# PROMPTS.md — Unity (game-neutral)

Copy a prompt, fill in the `< >` parts and send it. Start a **new chat for each module**, because a long chat resends its whole history with every message.

## After uploading the GDD (once per project)
```
Read the GDD. Create ARCHITECTURE.md following CLAUDE.md and CODING_STANDARDS.md:
GDD conflicts/gaps (with a default for each), tech stack, key decisions, patterns used and where,
folders/asmdefs, systems with interfaces, ScriptableObject list with fields,
milestones with acceptance criteria, placeholder tuning values, open questions. Concise.
```
```
From ARCHITECTURE.md create ROADMAP.md (checkbox tasks per milestone, "Done when" line)
and DECISIONS.md (table of decisions + open questions).
```

## Start a new chat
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
Profiler (device): <ms/frame, GC alloc, top 3 markers>. Scene: <name>.
Top 3 fixes with code.
```

## Add content
```
New <content type>: <values>.
List the SO assets to create + fields. Code only if a new Strategy/State is needed.
```

## Close a task
```
Done: <task>. Give a 3-line STATUS.md update + ROADMAP ticks.
```

## Token savers
- Paste names instead of whole files, methods instead of whole classes, and one error line instead of the full console.
- Put related changes in one message.
- Point to a doc section ("§4.3") instead of explaining the design again.
- Write "explain" only when you want an explanation.
- Once a chat gets long, update `STATUS.md` and start a new chat.

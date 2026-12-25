# Fast work: agents, tests, UI checks

Standing rules (repeated by the owner on 2026-12-25). Put them in every agent brief; agents don't know them otherwise. Asking before many agents: `mem:workflow/working_with_the_owner`.

## Memories

- Write project memories only here, in Serena's memories. Not in Claude Code's own memory folder, not in any global file.

## Tests

- The whole suite stays under one minute on a quiet machine (3593 tests in 57 s). On 2026-12-25 it took 100 s because two agents compiled meanwhile.
- Compile once (`dotnet build DndMcpAICsharpFun.Tests`), then `dotnet test --no-build` with only the affected classes.
- The whole suite runs once, by the coordinator, right before the commit, and nothing else compiles meanwhile.
- Tests cover our logic, never a number. More than about ten new tests need a reason in the report.
- Watch the count and the duration at every full run (3486 at 17:24, 3634 at 23:42 that day) and act before the owner does.

- Order after a change: affected tests, rebuild the app, quick browser check, tell the owner it is live, then the full suite once, commit. The owner does not wait for the suite to try the change.
- Save the full log of a long run, so a failure needs no second run.
- Say "folded" and "deleted" separately when reporting a test cut.

## Agents

- Build in background agents and keep the main session free: no foreground command over about a minute, and start the next agent before writing the report.
- Only one agent changes code in the main folder at a time; parallel builders work in their own worktree.
- The main session orchestrates: it plans, merges, checks and reports in a few lines. Independent steps run side by side.
- At most two agents compile at a time. Agents never run `dotnet format`: over the whole solution it takes minutes and several cores. The coordinator runs it once at the end.
- Worktrees live in `.wt/` and are removed after the merge. `git-crypt` files are encrypted there.

## UI

- Build it, look once at the changed pages (phone and desktop), fix what is visibly broken, ship. No measuring rounds over all pages and sizes: the shared media queries make pages behave the same. The owner tries the real phone.

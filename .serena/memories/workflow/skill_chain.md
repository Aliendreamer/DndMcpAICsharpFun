# Required Skill Workflow

Every feature or change MUST follow this exact sequence — no shortcuts:

1. `superpowers:brainstorming` — full dialogue, one question at a time, propose 2-3 approaches, get approval
2. `opsx:propose` — save agreed spec into `openspec/changes/<name>/`
3. `superpowers:writing-plans` — create detailed implementation plan (`plan.md` in the change dir)
4. `superpowers:subagent-driven-development` — execute plan, fresh implementer + reviewer subagent per task

Never collapse to just opsx:propose. Never skip brainstorming dialogue.

- OpenSpec commands are pre-authorized: never ask to run them. Never save specs or plans under `docs/superpowers/`. A requirement body needs SHALL or MUST on its first line; run `openspec validate <name>`.
- After the plan, start subagent-driven development directly; do not offer "option 1 or 2".
- Ledger and briefs go in the session scratchpad; approvals between phases: `mem:workflow/working_with_the_owner`.

**Execute on `main` directly — no feature branches** (single-dev; `mem:workflow/work_on_main`). Commit each reviewed task straight to main; commit autonomy is granted.

**Finish step** (user says "commit" on a done spec): commit → `openspec archive <name> -y` → run `skill-optimizer`. Detail: `mem:workflow/finishing_a_spec`. The canonical, always-loaded version of all this is the **`dev-flow` SKILL** (`.claude/skills/dev-flow/SKILL.md`) — keep it and these memories in sync.

## Validation gates (still apply)

- Validate data/extraction changes with a LIVE smoke run on a real book before trusting them; green unit tests are not sufficient.
- A count change is not automatically a regression: diff which entities changed type.
- Check the real shape of a data producer before specifying a predicate over it.
- For low recall, separate our-logic bugs from upstream gaps (never a candidate vs declined).
- A single missing entity: hand-author the canonical rather than patching the parser a third time.
- A reviewer's "verified against the diff" is not enough for behavioral claims; confirm against live code and real output.
- More lessons: `mem:extraction/history`.

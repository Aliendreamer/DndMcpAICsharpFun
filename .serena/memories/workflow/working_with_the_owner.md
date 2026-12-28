# Working with the owner

Agents, tests and UI checks: `mem:workflow/fast_work`. The feature chain: `mem:workflow/skill_chain`.

## Approvals

- "ok", "yeah", "fine" agree with the topic; "go", "do it", "implement", "commit" are directives. Spec and implementation each need their own go. Commits inside an approved phase need no question.
- A go approves the goal, not the design decisions made on the way. Before dispatching, show a short table (decision, options, my pick); after implementers report, list their rulings before the closing commit. Reason: the owner wants visible decision points. Mechanical fixes the owner asked for are committed directly.
- At the start of each task ask whether to use many agents, say what they would do and recommend; the answer holds for that task only (token spend is decided per task, a doubled usage limit is not a yes). Models stay cheap: sonnet or haiku, the top model only for one final review (details in the `dev-flow` skill).

## GPU

- The 8 GB card is shared with the owner's games. Before anything that holds a model on it for minutes (full eval, extraction, re-embedding, drawing a map, starting the shared Ollama for such a run) say what it takes (about 5-6 GB for N minutes) and get a yes. Reason: a ~15 min eval once froze a running game. Ollama unloads about 4 minutes after the last request.

## Roadmap and release

- Never add an item to `mem:roadmap_later` unasked: fix a small finding inside the current item, or name it in one line and let the owner decide. The goal is to finish the roadmap, not to grow it. When asked to add a batch (old ideas), check each against the code first and add only what still applies.
- Items have plain numbers (1, 2, 3 ...), never labels like 0w or 9b, and are referred to by number. A new one takes the next number not used in `mem:roadmap_later` or in `openspec/`.
- No 1.0.0 work (version, changelog, tag, production list) and no suggestion of it until the roadmap is finished: 1.0.0 is the release of the finished roadmap. The production list is at the end of the choices in `docs/audits/2026-12-25-audit.md`.

## Other habits

- `.claude/settings.json` (sandbox, permissions): show the exact change, ask, then edit the file directly; do not use the `update-config` skill. Validate the JSON afterwards (`failIfUnavailable` is true, so a broken file can lock the harness) and leave `sandbox.enabled` as set.
- Never create `.superpowers/` in the repo and never run the SDD scripts with their default output paths (`sdd-workspace`, `task-brief`, `review-package`). Ledger, briefs, reports and review diffs go in the session scratchpad. Reason: the folder had to be deleted by hand.
- When the owner names a skill or repo, look in `~/projects` before any web search. The owner's skill store is `~/projects/ai.skills` (the owner may write "a1.skills"); its README says how to install one skill into a project.
- Try and measure in the NORMAL app (`dndmcpaicsharpfun-app-1`, built from the current branch), never in a second copy of the app with its own database (owner, 2026-12-27 and again 2026-12-28: "why you keep making copies just run the normal container"). The database is local: back it up with `pg_dump` to `~/dnd-backups` first, and keep the old image under a tag. What needs a signed-in admin (starting an eval run) is started by the owner; read the results from the database. DON'T ASK AGAIN for this (owner, 2026-12-28, angry at being asked once more): until the Cosmere books are all done, work on branch `cosmere` with the normal app and the normal databases, so back up and go on; adding a book and putting it into the search needs no question. In messages say just "the app": the owner is tired of "the normal app" (2026-12-28, "we are soon going to main"). The same day, to the question after the last Cosmere plan: "yes, stop asking", "just keep building". So on this branch don't end a message with "shall I …?" for a next step that is already agreed: do it and report. What stays the owner's: a new feature, starting an eval, the whole suite, the merge into `main`, a push.
- The owner pushes; do not push unasked.
- Commit tool-made changes such as `.serena/project.yml` with the next commit, do not leave them lying.
- Explain AI/ML terms in plain words.

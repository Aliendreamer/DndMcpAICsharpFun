# Work lands on main, no branches (single developer)

The owner has no time for branches (2026-06-28).

- **Exception (owner, 2026-12-26): all Cosmere work (roadmap 68) lands on the branch `cosmere`, not on `main`.** D&D fixes still land on
  `main` and are then merged into `cosmere`. `cosmere` goes into `main` only when it is stable and D&D is proven to be the same (owner, 2026-12-26), and the owner says when. Check the branch before each commit.
- No other feature branches. Work directly on `main`; delete stray merged branches with `git branch -d`.
- Worktrees are allowed since 2026-12-25 when they are removed afterwards: they live in `.wt/`, git-crypt files are encrypted there, and the work still lands on `main`. See `mem:workflow/fast_work`.
- Commit reviewed work straight to `main` without asking per commit; what needs a go is in `mem:workflow/working_with_the_owner`. The owner pushes.
- Still run the quality chain `mem:workflow/skill_chain`, with per-task tests and reviewers, committing each reviewed task.
- Destructive git stays denied (`git push --force`, `git reset --hard`, `git branch -D`, `rm -rf`).

## Memory storage

Write project memories with Serena, here under `.serena/memories/`, never in Claude Code's own memory folder or a global file.

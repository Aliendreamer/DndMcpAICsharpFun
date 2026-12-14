## Why

The chat-quality eval (`Tools/ModelEval`) is the yardstick for the companion (goal 90%), but it only runs from a
terminal and its history is a pile of JSON files in the repo. The owner wants to start a run from the app and show the
score history ("this will be nice to show"). This is change 3 of the admin split (after remove-legacy-llm-extraction
and admin-area-and-users).

## What Changes

- A **Quality** page (`/quality`, sidebar link, every signed-in user) shows the score history: a line chart of pass
  rate over time per question set (reference, crosscheck, core) against the 90% goal, and a table of runs (date, set,
  model, passed/total, %). Clicking a run shows its failed questions with the failure label.
- An **Admin ▸ Eval** tab (`/admin/eval`, admins only) starts a run: pick a set (reference, crosscheck, core), a clear
  warning (heavy GPU, about 15 minutes per 50 questions), one run at a time, live progress (question n of N), Cancel.
  The run executes in a background service, survives page navigation, and lands in the history when done.
- Runs are stored in Postgres (`EvalRuns`, `EvalCaseResults`). Existing JSON reports are imported from the mounted
  `Tools/ModelEval/reports` folder by an idempotent import (Admin ▸ Eval button, keyed by report file name).
- The full-chain runner core (cases, fact matching, attribution, scoring, report shape) moves from `Tools/ModelEval`
  into the app (`Features/Eval/`) so the app and the console tool share one implementation; the app calls the chat
  turn in-process instead of over HTTP. The console tool keeps working unchanged for its users (same flags, same JSON
  report files).
- Compose mounts `./Tools/ModelEval` read-only into the app container (cases + reports).

## Capabilities

### New Capabilities

- `eval-history`: storing eval runs, importing old reports, the public Quality page.
- `eval-runs-in-app`: starting, tracking and cancelling a run from Admin ▸ Eval.

### Modified Capabilities

- `admin-area`: a fifth tab, Eval.
- `sidebar-navigation`: a Quality link for every signed-in user.

## Impact

- New: `Features/Eval/` (runner core moved from the tool, run service, repository, import), `EvalRun`/`EvalCaseResult`
  entities + migration, `CompanionUI/Pages/Quality.razor`, `CompanionUI/Pages/Admin/AdminEval.razor`.
- Changed: `Tools/ModelEval` uses the moved core; `docker-compose.yml` mount; `AdminTabs`, `AdminUiPaths`, MainLayout
  nav; README/CLAUDE.md; the `model-eval` skill.
- Out of scope: the AI-judged `aieval` set (separate dotnet tool), generated (non-hand-written) questions in the app,
  baseline/regression gating in the app (the tool keeps it).

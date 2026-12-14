## 1. Shared runner

- [x] 1.1 Move the full-chain runner core from `Tools/ModelEval/Full` into `Features/Eval/Runner/`; the tool uses it;
  tool tests green; `run-full.sh` unchanged.

## 2. Storage and import

- [x] 2.1 `EvalRun` / `EvalCaseResult` entities, enums, migration, `EvalRunRepository` (paged history, per-run failed
  cases, latest per set).
- [x] 2.2 `EvalOptions` (CasesDir, ReportsDir), compose mount `./Tools/ModelEval:/app/eval:ro`, `EvalReportImporter`
  (idempotent by file name; runs at startup only when no runs exist).

## 3. Running in the app

- [x] 3.1 `InProcessEvalTurnClient`, `EvalRunService` + `EvalRunWorker`: one at a time, progress snapshot, per-case
  persistence, cancel, interrupted on startup, acting-admin re-check.

## 4. UI

- [x] 4.1 `/admin/eval` tab (start with GPU warning, progress, cancel, import) + `AdminTabs`, `AdminUiPaths`.
- [x] 4.2 `/quality` page (tiles, SVG chart with 90% line, paged run table, failed-questions panel) + sidebar link.

## 5. Docs and live check

- [x] 5.1 README, CLAUDE.md, `model-eval` skill; markdown lint clean.
- [x] 5.2 Rebuild; import reports; Quality page shows the history; start a core run and cancel it after a few questions
  (owner warned first about GPU use); the run is stored as cancelled.

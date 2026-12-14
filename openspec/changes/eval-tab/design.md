## Context

`Tools/ModelEval` (console, references the app project) runs the full-chain eval: it loads hand-written cases
(`cases/reference.json`, `crosscheck.json`, `manual.json`), sends each prompt to `POST /admin/eval/turn` (admin key)
through `IEvalTurnClient`, scores the turn (`FactMatcher`, `Attribution`, `RunScore`/`RunOutcome`) in
`FullChainRunner`, and writes an `EvalReport` JSON (`mode, model, utcTimestamp, seed, books, caseSetHash, cases[],
passedByCategory, totalByCategory, infraErrors`) to `reports/<set>/`. `--mode trend` renders an HTML trend from those
files. `/admin/eval/turn` wraps `DndChatService.RunTurnAsync` (through a seam) as the `eval` service user. The app
container mounts only `./books`; the reports are not visible to it. Owner rules: warn before GPU-heavy runs (8 GB VRAM
shared with games), FusionCache, TimeProvider, no magic strings, pages fit one screen.

## Goals / Non-Goals

**Goals:** start a reference/crosscheck/core run from the app with a GPU warning, live progress and cancel; store every
run; show the history (chart + table + failed questions) to every signed-in user; import the existing reports; one
runner implementation shared by the app and the tool.

**Non-Goals:** the `aieval` AI-judged set; generated questions (`CaseGenerator`, `--count`) in the app; baseline
regression gating in the app; per-run model switching (the run uses the app's configured chat model).

## Decisions

- **Visibility (controller call):** history is readable by every signed-in user (owner: "nice to show"); starting,
  cancelling and importing are admin-only. Alternative (admin-only history) rejected: the point is to show it.
- **Share the runner, don't shell out:** move `EvalCase`, `ManualCases` (case loading), `FactMatcher`, `Attribution`,
  `FullChainRunner`, `EvalReport`/`CaseReport`/`RunDetail`, `RunScore`/`RunOutcome`, `EvalInfraException`, `TurnDto` /
  `ToolCallDto` / `AskedBookDto` and `IEvalTurnClient` into `Features/Eval/Runner/` (namespace
  `DndMcpAICsharpFun.Features.Eval.Runner`), `public` where the tool needs them. The tool keeps `EvalTurnClient` (HTTP),
  `CaseGenerator`, `FullModeRunner`, `BaselineComparer`, Trend and CLI parsing, and uses the moved types. Running the
  console process from the container was rejected (no SDK/tool in the image, admin key handling, no progress).
- **In-process turns:** `InProcessEvalTurnClient : IEvalTurnClient` calls the same seam `/admin/eval/turn` uses, as the
  eval user, with web search off — identical behaviour to the HTTP path.
- **Run service:** `EvalRunService` (singleton) + `EvalRunWorker` (hosted). `StartAsync(set, actingUserId)` refuses when
  a run is active (one at a time) or the acting user is inactive/not admin; it creates an `EvalRun` row (Status
  Running) and hands it to the worker, which loads the set's cases from the mounted cases folder, runs
  `FullChainRunner` (1 run per case, fixed seed as the tool's default) inside its own DI scope, reports progress
  (`case n of N`, current pass count) through an in-memory snapshot + `Changed` event, persists each case result as it
  finishes, and finalises the row (Passed, Total, InfraErrors, Model, FinishedAt, Status Completed / Failed /
  Cancelled). Cancel = a `CancellationTokenSource` per run. On startup any row still `Running` becomes `Interrupted`.
- **Storage:** `EvalRun` (Id, Set enum EvalSet {Reference, Crosscheck, Core}, Source enum {App, Imported}, Status enum
  {Running, Completed, Failed, Cancelled, Interrupted}, Model, StartedAt, FinishedAt, Passed, Total, InfraErrors,
  StartedByUserId (nullable), ReportFileName (nullable, unique, for imports), CaseSetHash, Error (nullable, capped));
  `EvalCaseResult` (Id, RunId FK cascade, CaseId, Category, Tag, Passed, Outcomes as JSON column, Detail JSON column
  capped). Index (Set, StartedAt).
- **Import:** `EvalReportImporter` scans `<EvalOptions.ReportsDir>/{reference,crosscheck}/*.json` and the top-level
  `*.json` (core), skips files already imported (ReportFileName), parses `EvalReport`, and inserts runs with Source
  Imported. Idempotent; returns counts (imported, skipped, unreadable). Admin ▸ Eval button + it runs once at startup
  only if there are no runs at all.
- **Config:** `EvalOptions` section `Eval`: `CasesDir` (default `/app/eval/cases`, dev `Tools/ModelEval/cases`),
  `ReportsDir` (default `/app/eval/reports`, dev `Tools/ModelEval/reports`). Compose mounts `./Tools/ModelEval:/app/eval:ro`.
- **Quality page:** `/quality`, `[Authorize]`, interactive (with `<SignedOutGuard />`). Chart: a hand-rolled inline SVG
  line chart (no JS chart library), one series per set, x = run time, y = pass %, dashed 90% goal line, accessible
  title/desc, colours from the app's existing CSS tokens. Table: newest first, paged in SQL (20 per page). Selecting a
  run shows its failed cases (id, category, outcome labels) in a side panel. Summary tiles: latest % per set.
- **Admin ▸ Eval:** `/admin/eval`, Admin policy, in `AdminTabs` and `AdminUiPaths`; set picker, Start (confirm dialog
  with the GPU warning and estimated time = cases × ~18 s), live progress bar, Cancel, last result, Import reports
  button with counts.
- **Middleware:** `/admin/eval` (exact, GET text/html) joins `AdminUiPaths`; existing `/admin/eval/turn` (POST) stays
  key-protected. `/quality` is not under `/admin`.

## Risks / Trade-offs

- [A run blocks the GPU for 15–60 min] → explicit warning dialog, one run at a time, Cancel.
- [Moving the runner breaks the tool] → the tool's existing tests move/stay green; `run-full.sh` unchanged.
- [Case files missing in the container] → Start refuses with "cases folder not found: <path>".
- [Large detail JSON] → cap stored detail per case.

# Design

## Context

`run-full.sh` publishes `Tools/ModelEval`, copies it into the app container, runs it there (`--mode full`), and copies
the one JSON report it writes back to `Tools/ModelEval/reports/<set>/` (`core` runs go to `reports/` itself). The JSON
report (`EvalReport`) holds per case: id, category, pass count, outcome labels (`pass`, `wrong-tool:<reason>`,
`bind-error`, `wrong-tool-data[:not-found]`, `wrong-answer`, `infra-error`) and, since late November, per-run detail
(called tools, answer text truncated to 600 chars, tool traces). Older reports have no detail. 87 reports exist
(50 reference, 37 cross-check, plus core runs). Baselines are named in `reports/<set>/baseline.txt`.

## Goals / Non-Goals

**Goals:**

- One code path turns a saved JSON report into report-store results, used both after every run and for the backfill.
- The report store is a pure function of the saved JSON reports (delete it and rebuild, same result).

**Non-Goals:**

- Any language-model judge, NLP metric, or cloud call.
- Changing `--mode full` scoring, the JSON format, `BaselineComparer`, or exit codes.
- Publishing the HTML anywhere; it is a local file.

## Decisions

- **D1 Approach (owner, 2026-12-06): C** — new runs are recorded automatically and the saved reports are backfilled once.
  Alternatives: A — record from now on only (history starts empty, needs many 10-min GPU runs to be useful); B — a
  converter run by hand after each run (full history, but a manual step).
- **D2 Where recording runs: on the host, from the saved JSON, after `run-full.sh` copies it out.** The eval runs inside
  the app container in a throwaway `/tmp` folder; recording there would mean copying a whole store out and merging it.
  Recording on the host from the JSON gives the same result through the same code as the backfill. Alternative
  (rejected): record inside the run with `ScenarioRun.EvaluateAsync` — a second code path, and the store would be
  written inside the container.
- **D3 Command:** a new ModelEval mode, `--mode trend --set <core|reference|crosscheck>` with either
  `--report <file.json>` (record one run) or `--rebuild` (delete the set's store, load every `*-full.json` of the set in
  run-date order). `run-full.sh` calls it with the published `ModelEval.dll` on the host after the copy-out, then
  renders the HTML. A recording or render failure prints an error; the script still exits with the run's own code.
- **D4 Layout:** store at `Tools/ModelEval/reports/aieval/<set>/store/`, HTML at
  `Tools/ModelEval/reports/aieval/<set>/report.html`; `Tools/ModelEval/reports/aieval/` is git-ignored.
- **D5 Mapping:** execution name = the JSON file name without `.json` (e.g. `20261205-173458-ministral-3-text_8b-full`);
  scenario name = case id; iteration = run index (`1`..`Runs`); creation time = the report's `UtcTimestamp`. The user
  message is the case prompt when known (looked up by id in the set's case file; omitted for retired ids) and the
  response is the saved answer text.
- **D6 Metrics** (computed from the outcome label, which already orders the layers):
  `Passed` (boolean, = label `pass`), `Outcome` (string, the label), `Tools chosen` (false for `wrong-tool:*` and
  `bind-error`), `Evidence in tool data` (false also for `wrong-tool-data*`), `Answer facts` (false also for
  `wrong-answer`), `Tools called` (string, comma-joined, when detail exists). For `infra-error` the three layer metrics
  are omitted, not false. Interpretation marks `Passed=false` as failed so the HTML colours it.
- **D7 Writing results:** results are written straight to the store (`IEvaluationResultStore.WriteResultsAsync` with a
  built `ScenarioRunResult`), not by running an evaluator, so the creation time can be the report's own run time. If
  the API does not allow that, fall back to custom `IEvaluator`s and order the backfill by date (the first task
  confirms which, before the rest is built).
- **D8 HTML:** `aieval report` from `Microsoft.Extensions.AI.Evaluation.Console`, pinned in a new local tool manifest
  `.config/dotnet-tools.json` (`dotnet tool restore` once); showing every stored execution of the set.
- **D9 Packages:** `Microsoft.Extensions.AI.Evaluation` and `.Reporting` at the newest version compatible with
  `Microsoft.Extensions.AI` 11.0.1, in `Directory.Packages.props`, referenced by `Tools/ModelEval` only.

## Risks / Trade-offs

- [The HTML may cap or summarise many executions (87+ and growing)] → the first task checks with a real backfill; if
  it caps, render with the newest N and say so in the skill.
- [Case prompts changed or ids were retired since an old report] → the prompt is looked up by id in today's case file
  and left out when missing; pass/fail and outcome come only from the report itself.
- [Answer text is truncated at 600 chars] → the report says what the JSON says; no new data is invented.
- [`aieval` tool version drifts from the library version] → both pinned to the same version.

## Migration Plan

Run `--mode trend --rebuild` once per set (reference, crosscheck, core) to backfill; from then on `run-full.sh` records
each run. Rollback: delete `Tools/ModelEval/reports/aieval/`, revert the script step; JSON reports are untouched.

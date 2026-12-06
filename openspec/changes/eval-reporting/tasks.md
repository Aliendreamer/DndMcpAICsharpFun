# Tasks

## 1. Library and store

- [x] 1.1 Add `Microsoft.Extensions.AI.Evaluation` + `.Reporting` (central versions) to `Tools/ModelEval` and the
  `aieval` tool to `.config/dotnet-tools.json`; spike: write one `ScenarioRunResult` with a past creation time and
  render it — confirm D7 (direct write) and whether the HTML caps executions (D8 risk). Verify: build 0 warnings,
  rendered HTML shows the run with its past date.
- [x] 1.2 Mapping from a saved `EvalReport` to report results (D5, D6), with unit tests: each outcome label gives the
  right metrics; `infra-error` omits the layer metrics; report without detail still maps; pass/fail equals the JSON.
  Verify: tests green.

## 2. Command and backfill

- [x] 2.1 `--mode trend --set <set> (--report <file> | --rebuild)`: record one report, or delete the set's store and
  load every saved report in run-date order; repeat rebuild gives no duplicates. Verify: tests for set separation and
  repeatable rebuild.
- [x] 2.2 `.gitignore` `Tools/ModelEval/reports/aieval/`; run the backfill for reference, crosscheck and core. Verify:
  each HTML shows its set's full history (reference 50 runs), `git status` clean of store files.

## 3. Run integration and docs

- [x] 3.1 `run-full.sh`: after the copy-out, record the run and regenerate the HTML on the host; a failure prints an
  error and keeps the run's exit code. Verify: a short `--manual` run (owner OK first: GPU) appears as latest in the
  HTML; a forced recording failure keeps exit 0.
- [x] 3.2 `model-eval` skill: where the HTML is, how to rebuild, what each metric means. Verify: lint clean if any
  markdown under `docs/`/README changes.
- [x] 3.3 Full gates: `dotnet build` 0 warnings, full test suite green, scoped `dotnet format`.

## Workflow follow-up

- Roadmap: Table 2 done (Reporting adopted; Quality judge, NLP and Safety evaluators not adopted); Table 7 next.

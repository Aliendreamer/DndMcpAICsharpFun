# Tasks

## 1. Telemetry

- [x] 1.1 Experiment context on `TraceGrouping`; `TurnTracing` stamps experiment + item attributes (root id = root span
  id) on every span; root input/output/expected helpers on `TurnScope`; verify with `DndMcpAICsharpFun.Tests/Telemetry`
  tests

## 2. Langfuse API

- [x] 2.1 `GetDatasetIdAsync(name)` (SDK, null on missing/failure), cached resolver (FusionCache); `ScoreAsync` optional
  observation id; remove `LinkDatasetRunItemAsync`; verify with `DndMcpAICsharpFun.Tests/Langfuse` tests

## 3. Eval wiring

- [x] 3.1 `DndChatEvalTurnRunner` builds the experiment from the tag (session/set/model/dataset id/case id), sets root
  input/output/expected; root span id flows to `TurnDto`/`RunScore`; worker tag carries expected facts; sink scores on
  the root observation; verify with `DndMcpAICsharpFun.Tests/Eval` tests and the full suite

## 4. Docs and live check

- [x] 4.1 model-eval skill + langfuse `SOURCE.md`: experiments now show (remove the "known gap"); verify by reading back
- [x] 4.2 Live: owner-approved short in-app run and console `--manual` run; `listExperiments` shows both with items
  linked to `dnd-eval-<set>`; in-app items have scores

## Workflow follow-up

- Commit, `openspec archive eval-runs-as-experiments -y`, skill-optimizer, roadmap 39 done.

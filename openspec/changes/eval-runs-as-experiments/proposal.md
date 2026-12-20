# Proposal

## Why

Langfuse v4 (`events_only`) no longer shows dataset runs written through `POST /api/public/dataset-run-items`: it
builds experiments from trace attributes instead. The app's eval runs therefore never appear as Langfuse experiments,
so runs can't be compared side by side or against a baseline there (roadmap 39). The per-case scores and dataset items
already arrive.

## What Changes

- Every span of an eval question's trace carries Langfuse experiment attributes (`langfuse.experiment.id`, `.name`,
  `.dataset.id`, `.item.id`, `.item.root_observation_id`), stamped by the existing trace-grouping processor.
- The experiment comes from the turn's session, so both in-app runs (session `eval-<runId>`) and console runs
  (`eval-console-<time>`) become experiments with no change to the `/admin/eval/turn` contract. Name:
  `<session> · <set> · <model>`.
- The root span carries the question as input and the answer as output (only with the sensitive-data switch on), and
  for in-app runs the case's expected facts.
- The dataset id is looked up by name (`dnd-eval-<set>`) and cached; when the dataset doesn't exist, the name is used.
- In-app scores (`passed`, `outcome`) attach to the item's root observation. The `dataset-run-items` call is removed.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `langfuse-traces`: eval runs are recorded as Langfuse experiments instead of dataset runs.

## Impact

- Code: `Infrastructure/Telemetry/TurnTracing.cs` (+ processor), `Infrastructure/Langfuse/*` (dataset id lookup, score
  observation id, remove dataset-run link), `Features/Admin/EvalAdminEndpoints.cs` (`DndChatEvalTurnRunner`),
  `Features/Eval/*` (worker tag, sink), `Features/Eval/Runner/EvalTurnContract.cs`, `Features/Chat` turn result
  (root span id). Tests in `DndMcpAICsharpFun.Tests/{Telemetry,Langfuse,Eval}`.
- No HTTP contract change, no migration, no new package.
- Console runs get experiments but no scores (the console tool doesn't send scores) — out of scope.

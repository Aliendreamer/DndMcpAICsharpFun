# Eval Runs as Langfuse Experiments Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every eval turn that carries a session lands in a Langfuse v4 experiment (via OTel span attributes); in-app
scores attach to the item's root observation; the dead `dataset-run-items` call is removed.

**Architecture:** Extend `TraceGrouping` with an optional experiment context that `TurnTracing.Stamp` (already run by
`TraceGroupingProcessor.OnStart` on every span) writes as `langfuse.experiment.*` attributes. `DndChatEvalTurnRunner`
builds that context from the eval tag (session, set, case) plus the chat model and a cached dataset-id lookup. The root
span's id flows back in-process so the sink can score the root observation.

**Tech Stack:** .NET 11, System.Diagnostics `Activity`, OpenTelemetry `BaseProcessor<Activity>`, zborek.LangfuseDotnet
0.17.0 (`ILangfuseClient.GetDatasetAsync`, `ScoreCreateRequest.ObservationId`), FusionCache, xunit v3 +
AwesomeAssertions.

**Spec:** `openspec/changes/eval-runs-as-experiments/design.md`, `proposal.md`,
`specs/langfuse-traces/spec.md`.

## Global Constraints

- **Serena only** for C# reads/edits (`find_symbol`, `replace_symbol_body`, `replace_content`, `insert_after_symbol`);
  call `initial_instructions` then `activate_project /home/aliendreamer/projects/DndMcpAICsharpFun` first.
- Attribute keys exactly: `langfuse.experiment.id`, `langfuse.experiment.name`, `langfuse.experiment.dataset.id`,
  `langfuse.experiment.item.id`, `langfuse.experiment.item.root_observation_id`,
  `langfuse.experiment.item.expected_output`, `langfuse.observation.input`, `langfuse.observation.output` — as
  `public const string` in `TurnTracing`, next to the existing keys.
- Experiment id = tag session; name = `$"{session} · {set} · {model}"` (middle dot U+00B7, spaces around).
- Dataset name = `dnd-eval-{set}` (set lower-case) — reuse `LangfuseEvalSink.DatasetName` logic; do not duplicate the
  format string in a second place without a shared helper.
- Input/output text only when `OpenTelemetry:AiSensitiveData` is true; expected output always (authored test data).
- No change to `EvalTurnRequest`/`EvalTurnResponse` JSON, `DndMcpAICsharpFun.http` or the insomnia file. No migration.
- Chat (non-eval) traces must be byte-for-byte unchanged in attributes.
- Warnings are errors; no magic strings in logic; FusionCache for the cache.
- Commit straight to `main`; message ends with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Build/test need the sandbox off: `dotnet build` / `dotnet test` with `dangerouslyDisableSandbox: true`.

## Review Focus

- Turn without a session (`eval-adhoc`, chat) → no `langfuse.experiment.*` attribute on any span (Task 1 test).
- Child spans started inside the turn carry the same experiment + item + root id as the root (Task 1 test).
- Dataset lookup throws / Langfuse disabled → experiment still recorded with dataset id = dataset name, turn not
  slowed beyond one cached call (Task 2 test).
- Sensitive-data switch off → root has no input/output attributes but keeps expected output (Task 3 test).
- A case with no root span id (tracing off) → scores still sent by trace id only, no crash (Task 3 test).

---

### Task 1: Experiment context in `TurnTracing`

**Files:**

- Modify: `Infrastructure/Telemetry/TurnTracing.cs`
- Test: `DndMcpAICsharpFun.Tests/Telemetry/TurnTracingTests.cs`

**Interfaces:**

- Produces:
  - `public sealed record ExperimentContext(string Id, string Name, string DatasetId, string ItemId);`
  - `TraceGrouping` gains a last optional positional parameter `ExperimentContext? Experiment = null` (existing call
    sites unchanged).
  - `TurnTracing.StartTurn` unchanged signature; when `grouping.Experiment` is set it stores the root span id
    (`activity.SpanId.ToHexString()`) with the held grouping, and `Stamp` writes the 5 context keys
    (id, name, dataset.id, item.id, item.root_observation_id) on every span (only if absent, like the others).
  - `TurnScope` gains `public string RootSpanId` (`Activity.SpanId.ToHexString()`),
    `public void SetInput(string text)`, `SetOutput(string text)`, `SetExpectedOutput(string text)` setting the three
    root-only keys on the root activity.

- [ ] **Step 1: Tests** (use an `ActivityListener` on `AiTelemetry.SourceName` as the existing tests do):
  - `Experiment_attributes_on_root_and_children`: start a turn with
    `new TraceGrouping("eval-41","7",["eval"], new ExperimentContext("eval-41","eval-41 · reference · m","ds1","ref.x"))`,
    start a child activity on the same source inside it (via `TraceGroupingProcessor.OnStart` the way current tests
    stamp children); both have `langfuse.experiment.id`=`eval-41`, `.dataset.id`=`ds1`, `.item.id`=`ref.x`,
    `.item.root_observation_id` = root `SpanId.ToHexString()`.
  - `No_experiment_attributes_without_context`: `TurnTracing.Chat(5, now)` turn → root and child have no tag whose key
    starts with `langfuse.experiment`.
  - `Root_io_setters_write_root_only`: `SetInput("q")`, `SetOutput("a")`, `SetExpectedOutput("e")` appear on root;
    a child started before/after doesn't get them.
- [ ] **Step 2:** run `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~TurnTracingTests` → new tests fail.
- [ ] **Step 3:** implement as in Interfaces.
- [ ] **Step 4:** same filter → all pass.
- [ ] **Step 5: Commit** `feat(telemetry): Langfuse experiment attributes on eval turn spans`.

### Task 2: Langfuse API — dataset id lookup, score observation id, drop dataset-run link

**Files:**

- Modify: `Infrastructure/Langfuse/ILangfuseApi.cs`, `LangfuseApi.cs`, `NoOpLangfuseApi.cs`
- Create: `Infrastructure/Langfuse/LangfuseDatasetIds.cs`
- Modify: the Langfuse DI registration (find where `ILangfuseApi` is registered; add the cache + resolver there)
- Test: `DndMcpAICsharpFun.Tests/Langfuse/LangfuseApiTests.cs`, new `LangfuseDatasetIdsTests.cs`;
  update `DndMcpAICsharpFun.Tests/Eval/LangfuseEvalSinkTests.cs` `RecordingApi` to the new interface

**Interfaces:**

- `ILangfuseApi`:
  - `Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null);`
  - `Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null);`
  - `Task<string?> GetDatasetIdAsync(string name, CancellationToken ct);` — SDK `GetDatasetAsync(name)` → its `Id`;
    null when not found (catch the SDK's not-found) — other failures throw (resolver handles).
  - remove `LinkDatasetRunItemAsync`.
- `public sealed class LangfuseDatasetIds(ILangfuseApi api, IFusionCacheProvider caches)` with
  `public const string CacheName = "langfuse-datasets";` and
  `public Task<string> ResolveAsync(string datasetName, CancellationToken ct)` → cached id (1 h); when the API returns
  null or throws, return `datasetName` and cache that for 1 min. Never throws (except cancellation).
- `NoOpLangfuseApi.GetDatasetIdAsync` → `Task.FromResult<string?>(null)`.

- [ ] **Step 1: Tests:** `ResolveAsync` returns the API id; second call hits the cache (API called once);
  API null → returns the name; API throws → returns the name; `LangfuseApi` score with observation id puts it in the
  request (follow the existing `LangfuseApiTests` pattern for SDK calls).
- [ ] **Step 2:** run them → fail. **Step 3:** implement. **Step 4:** `dotnet build` clean + the Langfuse and Eval
  sink tests pass (remove/adjust `Graded_case_links_dataset_run`).
- [ ] **Step 5: Commit** `feat(langfuse): dataset id lookup, scores on an observation; drop dataset-run link`.

### Task 3: Eval wiring

**Files:**

- Modify: `Features/Admin/EvalAdminEndpoints.cs` (`EvalTraceTag`, `DndChatEvalTurnRunner`)
- Modify: `Features/Chat` `ChatTurnResult` (add `string? RootSpanId = null` last), `Features/Eval/Runner/EvalTurnContract.cs`
  (`TurnDto` + `RootSpanId`, `EvalTurnTag` + `string? Expected = null`), `Features/Eval/Runner/Attribution.cs`
  (`RunScore` + `RootSpanId`), `Features/Eval/Runner/FullChainRunner.cs` (copy `RootSpanId` like `TraceId`),
  `Features/Eval/InProcessEvalTurnClient.cs`, `Features/Eval/EvalRunWorker.cs`, `Features/Eval/LangfuseEvalSink.cs`
- Test: `DndMcpAICsharpFun.Tests/Eval/*` (sink, worker, in-process client), a test for the runner's grouping

**Interfaces:**

- Consumes: Task 1 `ExperimentContext`, `TurnScope.SetInput/SetOutput/SetExpectedOutput/RootSpanId`; Task 2
  `LangfuseDatasetIds.ResolveAsync`, `ScoreAsync(..., observationId)`.
- `EvalTraceTag(string Session, string CaseId, string Set, string? Expected = null)`.
- `DndChatEvalTurnRunner` gets `LangfuseDatasetIds` and `IOptions<OllamaOptions>` (model name) injected; with a tag it
  builds `TurnTracing.Eval(...) with { Experiment = new(tag.Session, $"{tag.Session} · {tag.Set} · {model}",
  await datasetIds.ResolveAsync(DatasetName(set), ct), tag.CaseId) }`; after `StartTurn`: `SetInput(prompt)` and,
  after the turn, `SetOutput(turn.Text)` only when `includeText`; `SetExpectedOutput(tag.Expected)` when not null;
  return `turn with { TraceId = ..., RootSpanId = span?.RootSpanId }`.
- `EvalRunWorker` `tagFor`: `Expected = string.Join("\n", c.AnswerFacts.Select(f => f.Variants.FirstOrDefault() ?? ""))`
  — reuse the sink's existing expected-text builder (extract a shared static helper, don't copy).
- `LangfuseEvalSink.CaseGradedAsync(long runId, EvalSet set, EvalCaseResult result, string? rootSpanId, CancellationToken ct)`:
  scores pass `rootSpanId`; no dataset-run link. Worker passes `result.Runs.FirstOrDefault()?.RootSpanId`.
- HTTP `EvalTurnResponse` unchanged; the endpoint ignores `RootSpanId`.

- [ ] **Step 1: Tests:**
  - runner with tag + sensitive on → root has experiment id `= session`, name `"{session} · {set} · {model}"`,
    dataset id from a stub resolver, item id = case id, input/output set; with sensitive off → no input/output, expected
    still set; without tag → no experiment keys.
  - sink: scores carry the root span id; null root id → scores by trace only.
  - worker: tag has expected facts text; `RootSpanId` reaches the sink.
- [ ] **Step 2:** fail. **Step 3:** implement. **Step 4:** full suite
  `dotnet test DndMcpAICsharpFun.Tests` (Docker running) → all pass; `dotnet build` of `Tools/ModelEval` clean.
- [ ] **Step 5: Commit** `feat(eval): eval turns become Langfuse experiments; scores on the item root`.

### Task 4: Docs and live check (coordinator)

- [ ] **Step 1:** model-eval skill + langfuse `SOURCE.md`: experiments show via `listExperiments` /
  `listExperimentItems` (fromStartTime); drop the "known gap" line. `pnpm lint:md` if CLAUDE.md touched.
- [ ] **Step 2:** rebuild the app container (`docker compose -f docker-compose.yml up -d --build app`, check
  `Created` is newer than the last commit).
- [ ] **Step 3 (owner OK first):** in-app run of a few cases is not possible from the UI (whole set only), so run
  console `--manual` with 3 reference cases (~1–2 min), and ask before any full in-app run.
- [ ] **Step 4:** `listExperiments` (fromStartTime = run start) shows the experiment `eval-console-…` with dataset id of
  `dnd-eval-reference`; `listExperimentItems` shows 3 items with item ids = case ids.

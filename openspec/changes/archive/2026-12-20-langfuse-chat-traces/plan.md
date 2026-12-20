# Langfuse Chat Traces Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** One readable Langfuse trace per chat/eval question with full text, grouped and linked from the app, with eval scores/datasets and a 30-day cleanup.

**Architecture:** Keep the existing OTel path (app → devinfra collector → Langfuse). A root span per question plus an `ActivityProcessor` that stamps Langfuse grouping attributes on every span; trace ids are stored on eval case results and assistant chat turns. Langfuse REST calls (scores, datasets, trace delete) go through one small interface backed by `zborek.LangfuseDotnet`'s API client.

**Tech Stack:** .NET 11, OpenTelemetry 1.21, Microsoft.Extensions.AI, EF Core/Npgsql, Blazor Server, xunit v3 + AwesomeAssertions + NSubstitute, zborek.LangfuseDotnet.

**Spec:** `openspec/changes/langfuse-chat-traces/` (proposal.md, design.md, specs/langfuse-traces/spec.md, specs/ai-telemetry/spec.md)

## Global Constraints

- Root span source `DndMcpAICsharpFun.AI` (`AiTelemetry.SourceName`); names `chat turn` / `eval turn`; `langfuse.trace.name` = the question trimmed to 200 chars; `langfuse.observation.type` = `chain`.
- Every span of a question's trace carries `langfuse.session.id`, `langfuse.user.id`, `langfuse.trace.tags`.
- Chat session `chat-{userId}-{yyyy-MM-dd}` (UTC); tags `["chat"]`. Eval session `eval-{runId}` (in-app) or the value the console tool sends; tags `["eval", "case:{caseId}", "set:{set}"]` with set lower-case (`reference`, `crosscheck`, …).
- User id = internal numeric user id as a string. Never email or name.
- Full text only via `OpenTelemetry__AiSensitiveData=true` in `docker-compose.yml`; code and appsettings defaults stay off. Do not read or edit `Config/appsettings*.json` or `.env*`.
- Trace link = `{Langfuse:PublicUrl}/project/{Langfuse:ProjectId}/traces/{traceId}`; admins only (`AuthPolicies.Admin`); hidden when PublicUrl empty or id null.
- Langfuse options section `Langfuse`: `Enabled` (bool), `PublicUrl`, `ApiUrl`, `ProjectId` (default `devinfra`), `PublicKey`, `SecretKey`, `RetentionDays` (default 30). Compose: `Langfuse__PublicUrl=http://langfuse.pcc.localhost`, `Langfuse__ApiUrl=http://langfuse-web:3000`, `Langfuse__PublicKey=${LANGFUSE_PUBLIC_KEY:-}`, `Langfuse__SecretKey=${LANGFUSE_SECRET_KEY:-}`. API features run only when both keys are set.
- Scores: `passed` numeric 1/0, `outcome` categorical (first outcome label). Datasets `dnd-eval-{set}`; dataset run `eval-{runId}`.
- A Langfuse API failure is logged (once per run for eval) and never fails a chat turn or an eval run.
- `zborek.LangfuseDotnet`: register only its API client (`AddLangfuse`), never `AddLangfuseExporter`/`AddLangfuseTracing`. Version goes in `Directory.Packages.props`.
- Endpoint contract change → update `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- Warnings are errors. C# edits with Serena. Commit on main; stage by name; trailer `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Review Focus

- A Blazor chat turn with no ambient HTTP request: the root span must still be the parent of the model and tool spans (test in Task 2).
- Concurrent turns (two circuits) must not leak grouping attributes into each other's spans (AsyncLocal, not a static) (test in Task 2).
- `RunTurnAsync` returning early with the book question (no model call): trace id may be absent → stored null, no link (test in Task 3).
- Langfuse keys missing: no API calls, no exceptions, eval runs normally (test in Task 5).
- Cleanup with more traces than one page: keeps paging until none older than the cutoff (test in Task 6).

---

### Task 1: Langfuse options and API client

**Files:**
- Create: `Infrastructure/Langfuse/LangfuseOptions.cs`, `Infrastructure/Langfuse/ILangfuseApi.cs`, `Infrastructure/Langfuse/LangfuseApi.cs`, `Infrastructure/Langfuse/NoOpLangfuseApi.cs`
- Modify: `Directory.Packages.props`, `DndMcpAICsharpFun.csproj`, `Extensions/ServiceCollectionExtensions.cs` (register), `docker-compose.yml` (Langfuse env)
- Test: `DndMcpAICsharpFun.Tests/Langfuse/LangfuseApiRegistrationTests.cs`, `DndMcpAICsharpFun.Tests/Langfuse/LangfuseApiTests.cs`

**Interfaces:**
- Produces:
  - `public sealed class LangfuseOptions { bool Enabled; string? PublicUrl; string? ApiUrl; string ProjectId = "devinfra"; string? PublicKey; string? SecretKey; int RetentionDays = 30; bool HasApiKeys => !string.IsNullOrWhiteSpace(PublicKey) && !string.IsNullOrWhiteSpace(SecretKey); string? TraceUrl(string? traceId); }` — `TraceUrl` returns null when `PublicUrl` or `traceId` is empty.
  - `public interface ILangfuseApi { Task ScoreAsync(string traceId, string name, double value, CancellationToken ct); Task ScoreAsync(string traceId, string name, string category, CancellationToken ct); Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct); Task LinkDatasetRunItemAsync(string dataset, string runName, string itemId, string traceId, CancellationToken ct); Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct); }`
  - DI: `ILangfuseApi` = `LangfuseApi` when `HasApiKeys`, else `NoOpLangfuseApi`.

- [ ] **Step 1: Check the package.** Add `zborek.LangfuseDotnet` (latest 0.17.x) and inspect its API client (decompile or read the package's public types) for: score create, dataset create, dataset item upsert, dataset run item create, trace list (filter by `toTimestamp`, paged) and trace delete (by ids). Write findings in the task report. For any call it lacks, `LangfuseApi` uses its own `HttpClient` against Langfuse's public API (`/api/public/...`, Basic auth `PublicKey:SecretKey`).
- [ ] **Step 2: Failing tests.** `Resolves_NoOp_when_keys_missing` (empty keys → `NoOpLangfuseApi`); `Resolves_LangfuseApi_when_keys_set`; `TraceUrl_builds_project_link` (`PublicUrl="http://langfuse.pcc.localhost"`, id `"abc"` → `"http://langfuse.pcc.localhost/project/devinfra/traces/abc"`); `TraceUrl_null_when_public_url_empty`; `DeleteTracesOlderThan_pages_until_none_left` (fake handler: page 1 has 2 old traces, page 2 has 1, page 3 empty → returns 3, 2 delete calls or batched equivalent).
- [ ] **Step 3: Implement** the options binding (`Langfuse` section), registration, both implementations, and the compose env lines from Global Constraints. `LangfuseApi` methods throw on HTTP failure; callers handle logging.
- [ ] **Step 4: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~Langfuse"` → PASS; `dotnet build` → 0 warnings.
- [ ] **Step 5: Commit** `feat(langfuse): options and API client (scores, datasets, trace cleanup)`.

### Task 2: One trace per question with grouping on every span

**Files:**
- Create: `Infrastructure/Telemetry/TurnTracing.cs`, `Infrastructure/Telemetry/TraceGroupingProcessor.cs`
- Modify: `Extensions/ServiceCollectionExtensions.cs` (`.AddProcessor<TraceGroupingProcessor>()` in `WithTracing`), `Features/Chat/DndChatService.cs` (`SendAsync`), `Features/Chat/NamedEntityBackstopChatClient.cs` (backstop span), `docker-compose.yml` (`OpenTelemetry__AiSensitiveData=true`)
- Test: `DndMcpAICsharpFun.Tests/Telemetry/TurnTracingTests.cs`

**Interfaces:**
- Produces:
  - `public sealed record TraceGrouping(string SessionId, string UserId, IReadOnlyList<string> Tags);`
  - `public static class TurnTracing { public static Activity? StartTurn(string spanName, string question, TraceGrouping grouping); public static TraceGrouping? Current { get; } public static TraceGrouping Chat(long userId, DateTimeOffset now); public static TraceGrouping Eval(string session, string caseId, string set, long userId); }` — `StartTurn` starts an `ActivityKind.Internal` root on `AiTelemetry`'s source (new root: `parentContext: default`), sets `langfuse.trace.name`, `langfuse.observation.type=chain`, stores grouping in an `AsyncLocal` for the activity's lifetime (cleared on dispose), and stamps grouping attributes on itself.
  - `TraceGroupingProcessor.OnStart(Activity)` copies `TurnTracing.Current` to `langfuse.session.id`, `langfuse.user.id`, `langfuse.trace.tags` (string[]) on any activity that lacks them.
  - The turn's trace id = `activity.TraceId.ToHexString()`.
- [ ] **Step 1: Failing tests** (use an `ActivityListener` on all sources, no exporter): `StartTurn_names_trace_after_question_trimmed_to_200`; `Child_spans_get_grouping_attributes` (start turn, start a child on another source, run processor → child has session/user/tags); `Chat_grouping_is_user_and_utc_day` (`Chat(7, 2026-12-21T23:30Z)` → session `chat-7-2026-12-21`, user `"7"`, tags `["chat"]`); `Eval_grouping_tags_case_and_set` (`Eval("eval-41","ref.spell.fireball","reference",3)` → tags `["eval","case:ref.spell.fireball","set:reference"]`); `Concurrent_turns_do_not_share_grouping` (two tasks with different groupings → each child carries its own); `Grouping_cleared_after_turn` (`Current` null after dispose); `Backstop_addition_is_a_get_entity_span` (drive `NamedEntityBackstopChatClient` with a fake tool as existing backstop tests do → an activity named `get_entity` with `langfuse.observation.type=tool`).
- [ ] **Step 2: Run** → FAIL (types missing).
- [ ] **Step 3: Implement.** In `DndChatService.SendAsync`, wrap the `RunTurnAsync` call in `using var turnSpan = TurnTracing.StartTurn("chat turn", userMessage, TurnTracing.Chat(userId ?? 0, timeProvider-or-UtcNow))` (skip when `userId` is null) and keep `turnSpan?.TraceId` for Task 3. Backstop: around the tool invoke, start a span `get_entity` on the AI source with `langfuse.observation.type=tool`, and `gen_ai.tool.call.arguments`/`gen_ai.tool.call.result` only when sensitive data is on (pass the existing `aiSensitiveData` flag into the backstop's constructor from `ChatExtensions`). Add the compose line.
- [ ] **Step 4: Run** the new tests and `FullyQualifiedName~NamedEntityBackstop|FullyQualifiedName~DndChatService` → PASS.
- [ ] **Step 5: Commit** `feat(telemetry): one Langfuse trace per chat question with grouping on every span`.

### Task 3: Trace ids stored; eval turn contract

**Files:**
- Modify: `Domain/ChatTurn.cs` (+`string? TraceId`), `Features/Eval/EvalRun.cs` (`EvalCaseResult` +`string? TraceId`), `Infrastructure/Persistence/AppDbContext.cs` (max length 32), new migration `AddTraceIds`, `Features/Chat/DndChatService.cs` (`PersistAsync` takes traceId for the assistant turn; `ChatMessage.AdditionalProperties["traceId"]` on the live assistant message), `Features/Chat/ChatTurnTrace.cs` (`ChatTurnResult` +`string? TraceId = null`), `Features/Admin/EvalAdminEndpoints.cs` (`EvalTurnRequest` +`string? Session = null, string? CaseId = null, string? Set = null`; `EvalTurnResponse` +`string? TraceId`), `Features/Eval/Runner/EvalTurnContract.cs` (`TurnDto` +`string? TraceId = null`; `IEvalTurnClient.RunAsync(..., EvalTurnTag? tag = null)` with `internal sealed record EvalTurnTag(string Session, string CaseId, string Set)`), `Features/Eval/Runner/FullChainRunner.cs` (optional `Func<EvalCase, EvalTurnTag>? tagFor` → passed to the client; `RunDetail`/`RunScore` carries the run's trace id), `Features/Eval/InProcessEvalTurnClient.cs`, `Tools/ModelEval/Full/EvalTurnClient.cs` (send session/caseId/set; session `eval-console-{yyyyMMdd-HHmmss}` chosen once per process), `Features/Eval/EvalRunWorker.cs` (store `TraceId` from the case's first run), the eval-turn runner (start the `eval turn` root span with `TurnTracing.Eval(...)` when a tag is present; without a tag use session `eval-adhoc`, tags `["eval"]`), `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: extend `EvalAdminEndpoints` tests, `FullChainRunner` tests, `EvalRunWorker` tests, `DndChatService` persistence tests

**Interfaces:**
- Consumes: `TurnTracing.StartTurn`, `TurnTracing.Eval`, `TurnTracing.Chat` (Task 2).
- Produces: `EvalCaseResult.TraceId`, `ChatTurn.TraceId`, `ChatMessage.AdditionalProperties["traceId"]` (const `ChatTraceLink.Key = "traceId"` in `Features/Chat/ChatTraceLink.cs`), `EvalTurnTag`.

- [ ] **Step 1: Failing tests:** `Eval_turn_returns_trace_id` (POST with `caseId`/`session`/`set` → response `traceId` is 32 hex); `Eval_turn_without_tag_still_traced` (no tag → traceId present); `Worker_stores_case_trace_id`; `Assistant_turn_persists_trace_id` (user turn row has null); `Book_question_turn_has_null_trace_id` (early return path → stored null, no exception); `FullChainRunner_passes_tag_to_client`.
- [ ] **Step 2: Run** → FAIL.
- [ ] **Step 3: Implement** the changes listed; the migration adds two nullable `varchar(32)` columns (RLS policies on `ChatTurns` are row-based, unaffected).
- [ ] **Step 4: Run** the touched test classes → PASS; `dotnet build` → 0 warnings.
- [ ] **Step 5: Commit** `feat(eval,chat): store trace ids; eval turn takes run/case and returns its trace id` (with `.http` + insomnia).

### Task 4: Trace links for admins

**Files:**
- Modify: `CompanionUI/Components/EvalHistoryPanel.razor` (per case result: "Open trace" link when `TraceUrl` non-null), `CompanionUI/Pages/Chat.razor` (under an assistant message with `traceId`: small "trace" link, only inside `<AuthorizeView Policy="@AuthPolicies.Admin">`), the history reload path that rebuilds assistant messages from `ChatTurn` rows (copy `TraceId` into `AdditionalProperties`)
- Test: bUnit-style or component tests in the existing style for these components (find the existing `EvalHistoryPanel`/`Chat` tests and extend them)

**Interfaces:**
- Consumes: `LangfuseOptions.TraceUrl` (Task 1), `ChatTraceLink.Key`, `EvalCaseResult.TraceId`, `ChatTurn.TraceId` (Task 3).

- [ ] **Step 1: Failing tests:** `Eval_case_with_trace_shows_open_trace_link` (href = `http://langfuse.pcc.localhost/project/devinfra/traces/abc`, `target="_blank"`, `rel="noopener"`); `Eval_case_without_trace_shows_no_link`; `Chat_trace_link_for_admin_only` (admin sees link; player does not); `No_link_when_public_url_empty`; `Reloaded_history_keeps_trace_link`.
- [ ] **Step 2: Run** → FAIL. **Step 3: Implement.** Link text exactly `Open trace` (eval) and `trace` (chat). Respect the no-page-scroll layout (no new rows that push height; inline in existing rows).
- [ ] **Step 4: Run** → PASS. **Step 5: Commit** `feat(ui): admin trace links on Admin ▸ Eval and chat answers`.

### Task 5: Eval scores and datasets in Langfuse

**Files:**
- Create: `Features/Eval/LangfuseEvalSink.cs`
- Modify: `Features/Eval/EvalRunWorker.cs` (call the sink at run start and per graded case), DI registration
- Test: `DndMcpAICsharpFun.Tests/Eval/LangfuseEvalSinkTests.cs`, extend `EvalRunWorker` tests

**Interfaces:**
- Consumes: `ILangfuseApi` (Task 1), `EvalCaseResult.TraceId` (Task 3).
- Produces: `internal sealed class LangfuseEvalSink(ILangfuseApi api, ILogger<LangfuseEvalSink> log) { Task StartRunAsync(long runId, EvalSet set, IReadOnlyList<EvalCase> cases, CancellationToken ct); Task CaseGradedAsync(long runId, EvalSet set, EvalCaseResult result, CancellationToken ct); }` — never throws; after the first failure in a run it logs one warning and skips further calls for that run.

- [ ] **Step 1: Failing tests:** `Start_upserts_one_item_per_case_into_set_dataset` (dataset `dnd-eval-reference`, item id = case id, input = prompt, expected = the case's expected facts joined by newline); `Graded_case_sends_passed_and_outcome_scores` (`passed`=1, `outcome`=`"pass"` label); `Graded_case_links_dataset_run` (`eval-41`, item `ref.spell.fireball`, its trace id); `Case_without_trace_id_sends_nothing`; `Langfuse_down_logs_once_and_run_completes` (api throws → worker run status Completed, one warning); `NoOp_api_when_keys_missing_makes_no_calls`.
- [ ] **Step 2: Run** → FAIL. **Step 3: Implement.** **Step 4: Run** → PASS.
- [ ] **Step 5: Commit** `feat(eval): send eval scores, datasets and dataset runs to Langfuse`.

### Task 6: Daily trace cleanup

**Files:**
- Create: `Features/Langfuse/LangfuseCleanupWorker.cs` (BackgroundService, `TimeProvider`, first run 10 minutes after start, then every 24 h)
- Modify: DI registration (only when `Langfuse:Enabled` and `HasApiKeys`)
- Test: `DndMcpAICsharpFun.Tests/Langfuse/LangfuseCleanupWorkerTests.cs` (FakeTimeProvider, bounded condition polling — no fixed real-time sleeps)

**Interfaces:**
- Consumes: `ILangfuseApi.DeleteTracesOlderThanAsync`, `LangfuseOptions.RetentionDays`.

- [ ] **Step 1: Failing tests:** `Deletes_with_cutoff_now_minus_retention` (now 2026-12-21T00:00Z, 30 days → cutoff 2026-11-21T00:00Z); `Runs_again_after_24_hours`; `Failure_is_logged_and_next_run_still_happens`; `Not_registered_without_keys`.
- [ ] **Step 2: Run** → FAIL. **Step 3: Implement.** Log the deleted count at Information. **Step 4: Run** → PASS.
- [ ] **Step 5: Commit** `feat(langfuse): daily cleanup of traces older than RetentionDays`.

### Task 7: Docs, full suite, live check (controller)

- [ ] CLAUDE.md Observability table: row `Langfuse | <http://langfuse.pcc.localhost> | Chat and eval traces (needs devinfra obs + llmtrace); admins get "Open trace" links`; `pnpm lint:md` → 0 errors.
- [ ] Full suite `dotnet test --project DndMcpAICsharpFun.Tests` → all pass.
- [ ] With the owner's devinfra `obs` + `llmtrace` up and `LANGFUSE_*` keys in `.env`: rebuild app; ask one chat question; confirm one trace named after it in Langfuse with model, tool and backstop spans, full text, session `chat-<id>-<day>`; run 2–3 eval cases from Admin ▸ Eval (ask owner first — GPU); confirm scores, dataset run, and the "Open trace" link.
- [ ] Tick `tasks.md`, commit.

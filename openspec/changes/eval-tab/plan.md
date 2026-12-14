# eval-tab Implementation Plan

**Goal:** Let an admin start a chat-quality eval run (reference, crosscheck or core) from Admin > Eval, with a GPU
warning, live progress and Cancel; store every run in Postgres; show the history (chart, table, failed questions) to
every signed-in user on `/quality`; import the existing JSON reports once.

**Architecture:** The full-chain runner core moves from `Tools/ModelEval/Full` into `Features/Eval/Runner/` so the
app and the console tool share one implementation. In the app a singleton `EvalRunService` (gate, progress snapshot,
`Changed` event, cancel) queues a run to the hosted `EvalRunWorker`, which runs `FullChainRunner` in its own DI scope
through `InProcessEvalTurnClient` (the same `IEvalTurnRunner` seam `/admin/eval/turn` uses, as the `eval` user, web
search off), persisting each case as it finishes. History is read through `EvalRunRepository`; `EvalReportImporter`
loads old JSON reports. The Quality chart is a hand-rolled inline SVG driven by a plain model class.

**Tech Stack:** .NET 11, ASP.NET Core Blazor Server, EF Core + Npgsql (PostgreSQL), xUnit v3, AwesomeAssertions,
NSubstitute, Testcontainers (`postgres:18-alpine`), `FakeTimeProvider`.

**Spec:** `openspec/changes/eval-tab/` (`proposal.md`, `design.md`, `tasks.md`, `specs/*/spec.md`).

## Global Constraints

- Serena for all code edits.
- Commit straight to main and stage by name.
- Warnings are errors.
- TimeProvider only (ClockGuardTests).
- FusionCache only (no IMemoryCache).
- No magic strings: enums are parsed once at the data boundary.
- Pages fit one screen; only inner lists scroll.
- Every interactive page carries `<SignedOutGuard />`.
- Mutating admin services take `actingUserId` and re-check it with UserStatusCache.IsActiveAsync.
- A new /admin page needs `[Authorize(Policy = AuthPolicies.Admin)]` plus an AdminUiPaths entry.
- Any HTTP route change updates DndMcpAICsharpFun.http and dnd-mcp-api.insomnia.json (none are expected).
- Markdown must lint clean.
- Docker is needed for the Postgres tests.

## Review Focus

- The move in Task 1 is behaviour-preserving: tool flags, `run-full.sh` and the JSON report shape are unchanged, and
  the moved tests only change namespaces.
- The service gate: exactly one active run, the acting-user check before anything is created, Cancel stores the
  results so far as `Cancelled`, a crash or restart leaves no row `Running`.
- The importer is idempotent by report key and never throws on a bad file.
- No direct clock reads, no string comparisons of set/status/source values in logic.
- Admin route tests (`AdminRouteAuthorizationTests`) and `FullContainerScopeValidationTests` stay green.

## Conventions used below

- App code lives under `Features/Eval/`; namespace `DndMcpAICsharpFun.Features.Eval` (runner types in
  `DndMcpAICsharpFun.Features.Eval.Runner`).
- Migrations are in the repo-root `Migrations/` (latest `20261213233648_BookLastAction`); generate with
  `dotnet ef migrations add AddEvalRuns -o Migrations` (needs `dangerouslyDisableSandbox` for git-crypt, see the
  build-env memory). Persistence tests use `[Collection("postgres")]`, `PostgresFixture pg`, `TestDb`,
  `pg.ResetAsync()` and `FakeTimeProvider`, as in `McpApiKeyRepositoryTests`.
- Test commands: `dotnet test --filter "FullyQualifiedName~<Class>"`. Full suite before each commit that touches DI:
  `dotnet test`.
- Persisted enums use `HasConversion<string>()` like the existing entities.

---

## Task 1: Move the runner core into the app (tasks.md 1.1)

**Files:**

- Move (git mv) from `Tools/ModelEval/Full/` to `Features/Eval/Runner/`: `EvalCase.cs`, `EvalInfraException.cs`,
  `EvalReport.cs` (with `CaseReport`, `EvalReportStore`, and the `RunScore`/`RunOutcome`/`RunDetail`/`ToolTrace` types
  that live in `Attribution.cs`), `Attribution.cs`, `FactMatcher.cs`, `FullChainRunner.cs` (with `CaseResult`),
  `ManualCases.cs`, and from `EvalTurnClient.cs` the `ToolCallDto`, `AskedBookDto`, `TurnDto`, `IEvalTurnClient`.
- Create: `Features/Eval/Runner/CaseSetHasher.cs` (the hash body of `CaseGenerator.CaseSetHash`, which then delegates).
- Modify: `Tools/ModelEval/Full/EvalTurnClient.cs` (keeps only the HTTP `EvalTurnClient`), `CaseGenerator.cs`,
  `FullModeRunner.cs`, `BaselineComparer.cs`, `Tools/ModelEval/Trend/*` and any other tool file that names a moved
  type (add `using DndMcpAICsharpFun.Features.Eval.Runner;`).
- Move tests from `DndMcpAICsharpFun.Tests/ModelEval/` to `DndMcpAICsharpFun.Tests/Eval/Runner/`:
  `AttributionTests`, `FactMatcherTests`, `FullChainRunnerTests`, `ManualCasesTests`, `EvalReportTests`. The other
  tool tests (`CaseGeneratorTests`, `FullModeRunnerTests`, `EvalArgsTests`, Trend*, ...) stay and only get the new
  `using`.

**Interfaces:**

- Consumes: the existing internal types (unchanged shapes).
- Produces (all `public`, namespace `DndMcpAICsharpFun.Features.Eval.Runner`):
  - `record Fact(IReadOnlyList<string> Variants)`, `record EvalCase(string Id, string Category, string Tag, string Prompt,
    IReadOnlyList<string> ExpectedTools, IReadOnlyList<Fact>? ToolDataFacts, IReadOnlyList<Fact> AnswerFacts,
    IReadOnlyList<string>? Evidence = null)`
  - `enum RunOutcome`, `record RunScore`, `record RunDetail`, `record ToolTrace`, `record CaseReport`, `record EvalReport`,
    `static class EvalReportStore` (`Load(string path)` stays), `record CaseResult`, `class EvalInfraException`
  - `record ToolCallDto`, `record AskedBookDto`, `record TurnDto`, `interface IEvalTurnClient`
  - `static class ManualCases { static IReadOnlyList<EvalCase> Load(string path) }`, `static class FactMatcher`,
    `static class Attribution`
  - `static class CaseSetHasher { static string Hash(IEnumerable<EvalCase> cases, IReadOnlyList<string> books) }`
  - `FullChainRunner.RunAsync(IReadOnlyList<EvalCase> cases, int runs, IEvalTurnClient client, CancellationToken ct,
    Func<int, int, CaseResult, Task>? onCaseDone = null)` returning `(string Model, IReadOnlyList<CaseResult> Results)`
    as today. `onCaseDone(index, total, result)` is awaited after each case is scored (the new seam for per-case
    persistence and progress; null for the tool).

- [ ] **Step 1: Failing tests.** In the moved `FullChainRunnerTests` add
  `OnCaseDone_is_called_once_per_case_in_order_with_index_and_total` (two cases, fake client always passing; the
  callback list equals `[(0,2,"c1"),(1,2,"c2")]`) and
  `Cancellation_after_a_case_keeps_earlier_callbacks_and_throws` (callback cancels the CTS after case 1; the call
  throws `OperationCanceledException`; callbacks seen == 1). Add `CaseSetHasherTests.Hash_matches_CaseGenerator_CaseSetHash_for_the_same_input`
  (equal strings, order-independent) .
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~Eval.Runner"`. Expect compile failures (types not moved yet).
- [ ] **Step 3: Implement.** `git mv` the files, change namespace and `internal` to `public` as listed, add the
  `onCaseDone` parameter (the tool's calls need no change), add `CaseSetHasher` and make
  `CaseGenerator.CaseSetHash` call it. Do not change any scoring or JSON property behaviour. Fix `using`s in the
  tool and tests. `run-full.sh` is untouched.
- [ ] **Step 4: Run** `dotnet build` (warnings are errors) then `dotnet test --filter "FullyQualifiedName~ModelEval|FullyQualifiedName~Eval.Runner"`. Expect green, with the same test count as before plus the new tests.
- [ ] **Step 5: Commit** `refactor(eval): move the full-chain runner core into Features/Eval/Runner` (stage the moved files by name).

---

## Task 2: Storage, migration, repository (tasks.md 2.1)

**Files:**

- Create: `Features/Eval/EvalEnums.cs` (`EvalSet`, `EvalRunSource`, `EvalRunStatus`), `Features/Eval/EvalRun.cs`
  (`EvalRun`, `EvalCaseResult`), `Features/Eval/EvalSetInfo.cs`, `Features/Eval/EvalRunRepository.cs`,
  `Features/Eval/EvalDetailCap.cs`.
- Modify: `Infrastructure/Persistence/AppDbContext.cs` (two `DbSet`s plus `OnModelCreating` config),
  `Extensions/DatabaseExtensions.cs` (register the repository as singleton, like `McpApiKeyRepository`).
- Create (generated): `Migrations/<ts>_AddEvalRuns.cs`, `.Designer.cs`, update `AppDbContextModelSnapshot.cs`.
- Test: `DndMcpAICsharpFun.Tests/Eval/EvalRunRepositoryTests.cs`, `EvalDetailCapTests.cs`,
  `EvalSetInfoTests.cs`.

**Interfaces:**

- Produces:
  - `enum EvalSet { Reference, Crosscheck, Core }`, `enum EvalRunSource { App, Imported }`,
    `enum EvalRunStatus { Running, Completed, Failed, Cancelled, Interrupted }`
  - `EvalSetInfo` (static, the one place set strings live): `string CasesFile(EvalSet)` (reference.json,
    crosscheck.json, manual.json), `string? ReportFolder(EvalSet)` (reference, crosscheck, null for core),
    `string Label(EvalSet)`.
  - `class EvalRun { long Id; EvalSet Set; EvalRunSource Source; EvalRunStatus Status; string Model; DateTimeOffset
    StartedAt; DateTimeOffset? FinishedAt; int Passed; int Total; int InfraErrors; long? StartedByUserId;
    string? ReportFileName; string? CaseSetHash; string? Error; List<EvalCaseResult> Cases }`
  - `class EvalCaseResult { long Id; long RunId; string CaseId; string Category; string Tag; bool Passed;
    List<string> Outcomes; string? Detail }` (Outcomes and Detail are `jsonb`; Detail is the serialised
    `RunDetail` list, capped).
  - `static class EvalDetailCap { const int MaxChars = 16_000; static string? Cap(IReadOnlyList<RunDetail>? d) }`:
    serialise; if over the cap, drop the per-tool `Tools` traces and re-serialise; if still over, return null.
  - `record EvalRunSummary(long Id, EvalSet Set, EvalRunSource Source, EvalRunStatus Status, string Model,
    DateTimeOffset StartedAt, int Passed, int Total, int InfraErrors)` with `double Percent`
    (0 when Total is 0).
  - `record EvalRunPage(IReadOnlyList<EvalRunSummary> Items, int Total)`;
    `record EvalFailedCase(string CaseId, string Category, IReadOnlyList<string> Outcomes)`;
    `record EvalSeriesPoint(EvalSet Set, DateTimeOffset At, double Percent)`
  - `class EvalRunRepository(IDbContextFactory<AppDbContext> dbs)`:
    - `Task<long> CreateRunAsync(EvalSet set, EvalRunSource source, string model, long? startedByUserId, DateTimeOffset at, CancellationToken ct)` (Status Running)
    - `Task AddCaseResultAsync(long runId, EvalCaseResult result, CancellationToken ct)`
    - `Task FinishRunAsync(long runId, EvalRunStatus status, int passed, int total, int infraErrors, string? caseSetHash, string? error, DateTimeOffset at, CancellationToken ct)` (error capped at 500 chars)
    - `Task<int> MarkRunningInterruptedAsync(DateTimeOffset at, CancellationToken ct)` returns the row count
    - `Task<bool> AnyAsync(CancellationToken ct)`
    - `Task<bool> ReportImportedAsync(string reportFileName, CancellationToken ct)`
    - `Task AddImportedRunAsync(EvalRun run, CancellationToken ct)`
    - `Task<EvalRunPage> GetPageAsync(int page, int pageSize, CancellationToken ct)` (newest first, paged in SQL, page is 0-based)
    - `Task<IReadOnlyDictionary<EvalSet, EvalRunSummary>> GetLatestPerSetAsync(CancellationToken ct)` (Completed only)
    - `Task<IReadOnlyList<EvalSeriesPoint>> GetSeriesAsync(CancellationToken ct)` (Completed only, oldest first, capped at 500 newest)
    - `Task<IReadOnlyList<EvalFailedCase>> GetFailedCasesAsync(long runId, CancellationToken ct)`
- Model config: enums `HasConversion<string>().HasMaxLength(16)`; `HasIndex(r => new { r.Set, r.StartedAt })`;
  `HasIndex(r => r.ReportFileName).IsUnique()` (nullable, so only imports collide); `EvalCaseResult` FK to run with
  cascade delete, index on `RunId`; `Outcomes` and `Detail` as `jsonb` with the `ValueComparer` pattern used for
  `ChatTurn.Sources`.

- [ ] **Step 1: Failing tests.**
  - `EvalSetInfoTests.Cases_files_and_report_folders_are_pinned`: Reference gives `reference.json` and folder
    `reference`; Crosscheck `crosscheck.json` and `crosscheck`; Core `manual.json` and null.
  - `EvalDetailCapTests`: a small list round-trips unchanged; a list whose JSON exceeds `MaxChars` with big `Tools`
    comes back with `Tools` null; one still over the cap after that returns null.
  - `EvalRunRepositoryTests` (postgres collection): `Create_add_finish_round_trips_run_and_case_rows`;
    `MarkRunningInterrupted_flips_only_running_rows_and_returns_count` (Running to Interrupted with FinishedAt set,
    Completed untouched); `GetPage_is_newest_first_and_pages_in_sql` (25 rows, page 0 of 20 has 20 and Total 25, page
    1 has 5, order by StartedAt desc); `GetLatestPerSet_returns_latest_completed_per_set_and_skips_cancelled`;
    `GetSeries_is_oldest_first_completed_only`; `GetFailedCases_returns_only_failed_with_outcome_labels`;
    `Duplicate_report_file_name_is_rejected_and_ReportImported_reports_it`; `Deleting_a_run_cascades_its_case_rows`.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~EvalRunRepositoryTests|FullyQualifiedName~EvalDetailCap|FullyQualifiedName~EvalSetInfo"`. Expect compile failure, then failures.
- [ ] **Step 3: Implement** the types, model config, repository and the migration (`dotnet ef migrations add AddEvalRuns -o Migrations`, review the generated SQL for the unique index and cascade; do not hand-edit the snapshot).
- [ ] **Step 4: Run** the same filter plus `AppDbContextSmokeTests`. Expect green (Docker running).
- [ ] **Step 5: Commit** `feat(eval): EvalRuns and EvalCaseResults storage with repository` (stage the new and generated files by name).

---

## Task 3: Options, importer, compose mount (tasks.md 2.2)

**Files:**

- Create: `Features/Eval/EvalOptions.cs`, `Features/Eval/EvalReportImporter.cs`, `Extensions/EvalExtensions.cs`
  (this task registers options and the importer; later tasks add to it).
- Modify: `Program.cs` (`builder.Services.AddEvalRuns();` after `AddBookAdministration()`), `docker-compose.yml`
  (app service `volumes`: `- ./Tools/ModelEval:/app/eval:ro`, plus environment `Eval__CasesDir=/app/eval/cases` and
  `Eval__ReportsDir=/app/eval/reports`), `DndMcpAICsharpFun.Tests/Di/FullContainerScopeValidationTests.cs`
  (call `AddEvalRuns` in its service-collection builder).
- Test: `DndMcpAICsharpFun.Tests/Eval/EvalReportImporterTests.cs`, `EvalOptionsTests.cs`.

**Interfaces:**

- Consumes: `EvalReportStore.Load`, `EvalReport`, `EvalSetInfo`, `EvalRunRepository`, `TimeProvider`.
- Produces:
  - `class EvalOptions { const string Section = "Eval"; string CasesDir = "Tools/ModelEval/cases"; string ReportsDir = "Tools/ModelEval/reports" }`
    (defaults are the repo-relative dev paths; compose overrides them for the container).
  - `record EvalImportResult(int Imported, int Skipped, int Unreadable)`
  - `class EvalReportImporter(EvalRunRepository runs, IOptions<EvalOptions> options, ILogger<EvalReportImporter> log)`:
    `Task<EvalImportResult> ImportAsync(CancellationToken ct)`. Scans `<ReportsDir>/<ReportFolder>/*.json` for
    Reference and Crosscheck and the top-level `<ReportsDir>/*.json` for Core (not recursive, so `aieval/` is
    ignored). The report key is `<folder>/<file>` for the two folders and the bare file name for core. Imported run:
    Source Imported, Status Completed, Model and StartedAt from the report, FinishedAt = StartedAt,
    Passed = cases with `Passed`, Total = case count, InfraErrors, CaseSetHash, one case row per `CaseReport`
    (Outcomes, Detail via `EvalDetailCap`). A file that fails to parse or is not a `full` report counts as
    unreadable (logged, never thrown).

- [ ] **Step 1: Failing tests** (temp directory with copies of small hand-written report JSON, real Postgres):
  `Imports_reference_crosscheck_and_core_reports_with_the_right_set`; `Second_import_imports_nothing_and_reports_every_file_skipped`
  (result `(0, n, 0)`); `A_corrupt_file_is_counted_unreadable_and_does_not_stop_the_rest`;
  `Aieval_subfolder_and_non_json_files_are_ignored`; `Imported_run_totals_count_passed_cases_not_runs`
  (3 runs per case in the file, 2 of 3 cases passed gives Passed 2, Total 3); `Missing_reports_dir_returns_zeros`.
  `EvalOptionsTests.Defaults_are_the_repo_relative_dev_paths`.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~EvalReportImporterTests|FullyQualifiedName~EvalOptionsTests"`. Expect failures.
- [ ] **Step 3: Implement** options (bound with `AddOptions<EvalOptions>().BindConfiguration(EvalOptions.Section)`), importer,
  `AddEvalRuns`, the `Program.cs` call and the compose mount and env. Add `AddEvalRuns` to the container validation test.
- [ ] **Step 4: Run** the filter plus `FullContainerScopeValidationTests`. Expect green. Also run the importer once by hand against the real `Tools/ModelEval/reports` in a throw-away test DB check only if cheap; the live import is Task 8.
- [ ] **Step 5: Commit** `feat(eval): eval options, idempotent report importer, compose mount`.

---

## Task 4: In-process turn client and run service (tasks.md 3.1, part 1)

**Files:**

- Create: `Features/Eval/InProcessEvalTurnClient.cs`, `Features/Eval/EvalRunService.cs`,
  `Features/Eval/EvalProgress.cs`.
- Modify: `Extensions/EvalExtensions.cs` (register the client as scoped `IEvalTurnClient`, the service as singleton).
- Test: `DndMcpAICsharpFun.Tests/Eval/InProcessEvalTurnClientTests.cs`, `EvalRunServiceTests.cs`.

**Interfaces:**

- Consumes: `IEvalTurnRunner`, `IEvalUserResolver` (`Features/Admin/EvalAdminEndpoints.cs`),
  `IOptions<OllamaOptions>` (`ChatModel`), `UserStatusCache.IsActiveAsync(long, CancellationToken)`, `EvalOptions`,
  `ManualCases.Load`, `EvalSetInfo`, `TimeProvider`.
- Produces:
  - `class InProcessEvalTurnClient(IEvalTurnRunner runner, IEvalUserResolver users, IOptions<OllamaOptions> ollama) : IEvalTurnClient`.
    `RunAsync(prompt, ct, history)` resolves the eval user once (throws `EvalInfraException("The seeded 'eval' user was not found.")` when null), maps `(Role, Text)` history to `EvalMessage`, calls `runner.RunAsync(prompt, userId, allowWebSearch: false, ct, history)` and maps `ChatTurnResult` to `TurnDto(Model: ollama.Value.ChatModel, Text, OfferedTools, ToolCalls to ToolCallDto, LatencyMs, AskedBooks to AskedBookDto)`.
  - `record EvalProgressSnapshot(long RunId, EvalSet Set, int Done, int Total, int Passed, DateTimeOffset StartedAt)`
  - `record EvalStartResult(bool Started, long? RunId, string? Message)` with static `Refused(string)`.
  - `record EvalStartPreview(int CaseCount, TimeSpan Estimate, string? Error)`; `const int SecondsPerCase = 18`.
  - `record EvalRunRequest(long RunId, EvalSet Set, string CasesPath, CancellationToken Token)`
  - `class EvalRunService(EvalRunRepository runs, EvalReportImporter importer, UserStatusCache status,
    IOptions<EvalOptions> options, IOptions<OllamaOptions> ollama, TimeProvider time, ILogger<EvalRunService> log)`:
    - `event Action? Changed`; `EvalProgressSnapshot? Current`; `bool IsRunning`;
      `(EvalSet Set, EvalRunStatus Status, int Passed, int Total, string? Error, DateTimeOffset FinishedAt)? Last`
    - `EvalStartPreview Preview(EvalSet set)` (case count via `ManualCases.Load`; Error `"cases file not found: <path>"` when the folder or file is missing)
    - `Task<EvalStartResult> StartAsync(EvalSet set, long actingUserId, CancellationToken ct)`: order is (1) acting
      user inactive gives `Refused("Your account is no longer active; nothing was started.")`, (2) cases file missing
      gives `Refused("cases file not found: <path>")`, (3) a run already active gives
      `Refused("A run is already in progress.")`, (4) create the row (Status Running, Model from `ChatModel`),
      take the gate, create the per-run `CancellationTokenSource`, queue an `EvalRunRequest`, raise `Changed`.
    - `Task<bool> CancelAsync(long actingUserId)` (false when inactive or nothing running; cancels the CTS)
    - `Task<EvalImportResult?> ImportReportsAsync(long actingUserId, CancellationToken ct)` (null when the user is inactive)
    - Worker-side members (internal): `ChannelReader<EvalRunRequest> Requests`, `void ReportCase(int done, int total, bool passed)`,
      `Task CompleteAsync(long runId, EvalRunStatus status, string? error)` which clears the gate, stores `Last`, raises
      `Changed` (a throwing subscriber must never escape; same `RaiseChanged` pattern as `MaintenanceGate`).

- [ ] **Step 1: Failing tests.**
  - `InProcessEvalTurnClientTests`: `Maps_the_chat_turn_to_a_TurnDto_with_the_configured_model` (NSubstitute
    `IEvalTurnRunner`; asserts fields, `ByApp` and asked books carried over); `Calls_the_runner_with_web_search_off_and_the_eval_user`;
    `History_pairs_become_eval_messages_in_order`; `Missing_eval_user_throws_EvalInfraException`.
  - `EvalRunServiceTests` (real Postgres repo, `FakeUserStatus`, temp cases dir, `FakeTimeProvider`):
    `Inactive_acting_user_is_refused_and_creates_no_row`; `Missing_cases_file_is_refused_naming_the_path`;
    `Start_creates_a_Running_row_queues_a_request_and_exposes_progress` (Current has Done 0 and Total = case count);
    `Second_start_is_refused_while_a_run_is_active_and_creates_no_second_row`;
    `Cancel_cancels_the_request_token`; `Cancel_by_an_inactive_user_does_nothing`; `Preview_estimates_cases_times_18_seconds`;
    `Changed_fires_on_start_progress_and_completion_and_a_throwing_subscriber_is_ignored`.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~InProcessEvalTurnClientTests|FullyQualifiedName~EvalRunServiceTests"`. Expect failures.
- [ ] **Step 3: Implement** the client and service per the signatures (Channel with `SingleReader`, bounded 1).
  The service holds no scope; the worker owns execution.
- [ ] **Step 4: Run** the filter plus `FullContainerScopeValidationTests` and `ClockGuardTests`. Expect green.
- [ ] **Step 5: Commit** `feat(eval): in-process eval turn client and one-at-a-time run service`.

---

## Task 5: Run worker, persistence per case, interrupted on startup (tasks.md 3.1, part 2)

**Files:**

- Create: `Features/Eval/EvalRunWorker.cs`.
- Modify: `Extensions/EvalExtensions.cs` (`services.AddHostedService(sp => ActivatorUtilities.CreateInstance<EvalRunWorker>(sp))`, same style as `UserPurgeWorker`).
- Test: `DndMcpAICsharpFun.Tests/Eval/EvalRunWorkerTests.cs`.

**Interfaces:**

- Consumes: `EvalRunService.Requests/ReportCase/CompleteAsync`, `IServiceScopeFactory`, `FullChainRunner.RunAsync`
  with `onCaseDone`, `ManualCases.Load`, `CaseSetHasher.Hash`, `EvalReport.Label`, `EvalDetailCap.Cap`,
  `EvalRunRepository`, `EvalReportImporter`.
- Produces: `class EvalRunWorker(EvalRunService service, EvalRunRepository runs, EvalReportImporter importer,
  IServiceScopeFactory scopes, TimeProvider time, ILogger<EvalRunWorker> log) : BackgroundService`
  - `ExecuteAsync`: first `StartupAsync` (marks `Running` rows `Interrupted` via `MarkRunningInterruptedAsync`; runs
    `importer.ImportAsync` only when `runs.AnyAsync` is false; both wrapped so a failure only logs), then loops over
    `service.Requests`, calling `ExecuteRunAsync` one request at a time.
  - `internal async Task ExecuteRunAsync(EvalRunRequest request, CancellationToken stopping)`: new scope; resolves
    `IEvalTurnClient`; loads the cases; runs `FullChainRunner.RunAsync(cases, 1, client, linked token, onCaseDone)`
    where `onCaseDone` persists one `EvalCaseResult` (Outcomes = `EvalReport.Label` of each score, Detail via
    `EvalDetailCap`) and calls `service.ReportCase`. End states: normal gives `Completed` with Passed = cases with
    `Passed`, Total = case count, InfraErrors = outcomes labelled infra-error, CaseSetHash;
    `OperationCanceledException` from the run token gives `Cancelled` with the counts of the cases done so far (host
    shutdown gives `Interrupted`); `EvalInfraException` or any other exception gives `Failed` with the message as
    `Error`. Always calls `service.CompleteAsync` in a `finally`.

- [ ] **Step 1: Failing tests** (real Postgres; a `FakeEvalTurnClient` registered in a test `ServiceCollection` for the scope; `FakeUserStatus`):
  `Completed_run_stores_passed_total_and_one_case_row_per_question`;
  `Each_case_is_persisted_as_it_finishes` (callback-time row count via a client that checks the DB mid-run);
  `Cancel_after_two_of_five_stores_Cancelled_with_two_case_rows` (client cancels via `service.CancelAsync`);
  `Infra_exception_on_preflight_stores_Failed_with_the_message`;
  `Startup_marks_leftover_Running_rows_Interrupted`;
  `Startup_imports_reports_only_when_there_are_no_runs` (imports once; with a pre-existing run, importer not called);
  `Progress_snapshot_counts_done_and_passed_and_clears_after_completion`;
  `Gate_is_released_after_failure_so_the_next_start_is_accepted`.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~EvalRunWorkerTests"`. Expect failures.
- [ ] **Step 3: Implement** the worker.
- [ ] **Step 4: Run** the filter, then the whole `Eval` namespace and `FullContainerScopeValidationTests`. Expect green.
- [ ] **Step 5: Commit** `feat(eval): background eval run worker with per-case persistence, cancel and interrupted recovery`.

---

## Task 6: Admin > Eval tab (tasks.md 4.1)

**Files:**

- Create: `CompanionUI/Pages/Admin/AdminEval.razor`, `Features/Eval/EvalAdminViewModel.cs` (the pure display logic:
  progress text, percent, estimate text, warning text).
- Modify: `CompanionUI/Pages/Admin/AdminTabs.razor` (fifth `NavLink` to `/admin/eval`, label "Eval"),
  `Extensions/WebApplicationExtensions.cs` (`AdminUiPaths` gets `"/admin/eval"`), `wwwroot/app.css` (progress bar,
  only if no existing token fits).
- Test: `DndMcpAICsharpFun.Tests/Eval/EvalAdminViewModelTests.cs`; existing
  `AdminRouteAuthorizationTests` must pass unchanged (it checks the attribute and the path list).

**Interfaces:**

- Consumes: `EvalRunService` (`Preview`, `StartAsync`, `CancelAsync`, `ImportReportsAsync`, `Current`, `Last`,
  `Changed`), `EvalSetInfo.Label`, `AuthPolicies.Admin`.
- Produces: `static class EvalAdminViewModel`:
  - `string ProgressText(EvalProgressSnapshot p)` returns `"Question {min(Done+1,Total)} of {Total}, {Passed} passed so far"`
  - `int ProgressPercent(EvalProgressSnapshot p)` (Done / Total, 0 when Total is 0)
  - `string EstimateText(EvalStartPreview p)` returns for example `"about 15 minutes for 50 questions"` (rounded up to whole minutes, `"about 1 minute for 3 questions"`)
  - `string WarningText(EvalSet set, EvalStartPreview p)` containing "GPU" and the estimate
  - `string ImportText(EvalImportResult r)` returns `"Imported {n}, skipped {n}, unreadable {n}."`
- Page: route `/admin/eval`, `@rendermode @(new InteractiveServerRenderMode(prerender: false))`, `<SignedOutGuard />`,
  `@attribute [Authorize(Policy = AuthPolicies.Admin)]`, `<AdminTabs />`, `IDisposable` that unsubscribes
  `EvalRunService.Changed` and marshals with `InvokeAsync(StateHasChanged)` (copy the `AdminMaintenance` pattern).
  `actingUserId` from `ClaimTypes.NameIdentifier` of the cascading `AuthenticationState`. Layout: set picker, Start
  button that opens an inline confirm block (same `clear-confirm` markup as Maintenance) with `WarningText`; Cancel
  button while running; progress bar plus `ProgressText` from `Current` (so it survives navigating away and back);
  last result card from `Last`; refusal text in a `toast--warn` (already in progress, cases file not found with its
  path); "Import reports" button showing `ImportText`. The page fits one screen (no outer scroll).

- [ ] **Step 1: Failing tests** for `EvalAdminViewModel`: `ProgressText_shows_the_next_question_number_and_passes`
  (Done 10, Total 50, Passed 7 gives "Question 11 of 50, 7 passed so far"); `ProgressText_never_exceeds_total`;
  `ProgressPercent_is_done_over_total_and_zero_when_empty`; `EstimateText_rounds_up_to_minutes_and_singularises`
  (50 cases gives 900 s, "about 15 minutes for 50 questions"); `WarningText_mentions_GPU_and_the_estimate`;
  `ImportText_lists_the_three_counts`. Also add to `AdminRouteAuthorizationTests`-style coverage by running it (no new test needed).
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~EvalAdminViewModelTests|FullyQualifiedName~AdminRouteAuthorizationTests"`. Expect the new tests to fail and `Admin_ui_paths_match_the_admin_routes_exactly` to fail once the page exists without the path.
- [ ] **Step 3: Implement** the view model, the page, the tab link and the `AdminUiPaths` entry (no `.http` change: `/admin/eval` is a Blazor page, not a mapped route; `/admin/eval/turn` is untouched).
- [ ] **Step 4: Run** the filter plus `AdminApiKeyMiddlewareTests`. Expect green. Build with `dotnet build`.
- [ ] **Step 5: Commit** `feat(eval): Admin > Eval tab to start, watch and cancel a run`.

---

## Task 7: Quality page and sidebar link (tasks.md 4.2)

**Files:**

- Create: `CompanionUI/Pages/Quality.razor`, `Features/Eval/QualityChartModel.cs`.
- Modify: `CompanionUI/Layout/MainLayout.razor` (a `NavLink` to `/quality`, visible to every signed-in user, active on
  that route; reuse an existing `Icon` name, or add one to the `Icon` component), `wwwroot/app.css` (chart, tiles
  and run table classes using the existing CSS tokens; check `app.css` for the token names and colour-per-set
  variables before inventing any).
- Test: `DndMcpAICsharpFun.Tests/Eval/QualityChartModelTests.cs`.

**Interfaces:**

- Consumes: `EvalRunRepository.GetPageAsync(page, 20, ct)`, `GetLatestPerSetAsync`, `GetSeriesAsync`,
  `GetFailedCasesAsync`, `EvalSetInfo.Label`.
- Produces: `class QualityChartModel`
  - `static QualityChartModel Build(IReadOnlyList<EvalSeriesPoint> points, double width = 600, double height = 240)`
  - Fixed padding left 40, right 16, top 16, bottom 28, so the plot box is `width-56` by `height-44`.
  - `double YFor(double percent)` = `16 + (height-44) * (1 - percent/100)`; `GoalY` = `YFor(90)` (35.6 at the default size);
    `double XFor(DateTimeOffset at)` linear between the earliest and latest point (the centre of the plot box when all
    points share one time or there is one point).
  - `IReadOnlyList<ChartSeries> Series` (one per set that has points, in `EvalSet` order): `ChartSeries(EvalSet Set,
    IReadOnlyList<ChartPoint> Points, string Polyline)` where `ChartPoint(double X, double Y, DateTimeOffset At, double Percent)`
    and `Polyline` is the SVG `points` attribute (`"x,y x,y"`, invariant culture, two decimals); a single point has an
    empty `Polyline` (a dot only).
  - `IReadOnlyList<(double Y, string Label)> YTicks` for 0, 25, 50, 75, 100 (`"0%"`...); `IReadOnlyList<(double X, string Label)> XTicks`
    (first and last date, `"yyyy-MM-dd"`); `string Description` for the SVG `<desc>` (for example
    `"Pass rate per set; latest reference 86%, crosscheck 94%; goal 90%."`).
- Page: route `/quality`, `@rendermode @(new InteractiveServerRenderMode(prerender: false))`, `<SignedOutGuard />`,
  `@attribute [Authorize]` (no admin policy; not under `/admin`, so no `AdminUiPaths` entry). One screen: summary
  tiles (latest % per set), inline `<svg role="img">` with `<title>`, `<desc>`, polylines, point circles, the dashed
  90% goal line and axis ticks; a paged table (20 per page, previous and next, only the table body scrolls) of runs
  newest first with date, set, model, passed/total, %, source and status; selecting a row shows its failed questions
  (id, category, labels) in a side panel; no start, cancel or import controls.

- [ ] **Step 1: Failing tests** for `QualityChartModel`: `Goal_line_sits_at_y_35_point_6_for_the_default_size`;
  `Y_maps_0_and_100_to_the_plot_bottom_and_top` (0 gives 212, 100 gives 16); `X_is_linear_between_first_and_last_time`
  (first at 40, last at 584); `Single_point_is_centred_and_has_no_polyline`; `One_series_per_set_in_enum_order_and_empty_sets_omitted`;
  `Polyline_uses_invariant_culture_with_two_decimals` (run under `de-DE` culture); `Ticks_cover_0_to_100_and_first_last_dates`;
  `Description_names_latest_percent_per_set`.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~QualityChartModelTests"`. Expect failures.
- [ ] **Step 3: Implement** the model, the page and the nav link; keep all arithmetic in the model, all markup in the page.
- [ ] **Step 4: Run** the filter, `dotnet build`, then the full `dotnet test` (the nav and DI changed). Expect green.
- [ ] **Step 5: Commit** `feat(eval): Quality page with score history chart and sidebar link`.

---

## Task 8: Docs, then the live check (tasks.md 5.1 and 5.2)

**Files:**

- Modify: `README.md`, `CLAUDE.md` (Quality page, Admin > Eval, the `Tools/ModelEval:/app/eval:ro` mount and
  `Eval__CasesDir` / `Eval__ReportsDir`, the shared runner location), `.claude/skills/model-eval/SKILL.md` (the app
  can now start runs and shows history; the console tool is unchanged), `openspec/changes/eval-tab/tasks.md`
  (tick boxes at the end).
- No `.http` or `.insomnia.json` change is expected (no route changed); confirm with `git diff --stat` and say so in
  the commit body.

- [ ] **Step 1 (5.1): Edit the docs**, then run `/lint-md` (`pnpm lint:md:fix`, then `pnpm lint:md` must report `0 error(s)`).
- [ ] **Step 2: Run** the full `dotnet test` once more (Docker running). Expect green.
- [ ] **Step 3: Commit** `docs(eval): document the Quality page, Admin > Eval and the shared runner`.
- [ ] **Step 4 (5.2): Live check, done by the controller, not an implementer.** It uses the GPU, so the controller
  MUST warn the owner (timing and that games sharing the 8 GB VRAM will stall) and wait for a go before starting any
  run. Sequence: rebuild and restart the app image (`docker compose up -d --build app`); open Admin > Eval and
  press "Import reports", then press it again and confirm the second result is all skipped; open `/quality` as a
  non-admin user and confirm tiles, chart with the 90% line, the table and a run's failed questions show, with no
  start or import controls; as admin start a **core** run, confirm the progress text updates, cancel after a few
  questions, and confirm the run appears on `/quality` as Cancelled with that many results (check in pgAdmin if
  needed). Record the outcome in `tasks.md` (tick 5.2) and commit `docs(openspec): eval-tab live check done`.

---

## Self-review against the spec

- eval-history: store (Task 2, 5), import once (Task 3, 6 button), Quality page (Task 7), non-admin sees no controls (Task 7).
- eval-runs-in-app: warning and in-process turn as the eval user with web search off (Tasks 4, 6), one at a time and
  live progress after navigation (Tasks 4, 6), cancel and interrupted (Task 5), missing cases refusal naming the path (Task 4).
- admin-area: fifth tab and `AdminUiPaths` (Task 6). sidebar-navigation: Quality link (Task 7).

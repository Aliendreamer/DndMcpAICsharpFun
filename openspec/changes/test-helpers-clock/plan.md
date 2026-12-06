# Test Helpers + App Clock Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** All app wall-clock time comes from one injected `TimeProvider` (guarded by a test), and the tests use
Microsoft's `FakeTimeProvider`, `FakeLogger` and Hosting.Testing helpers.

**Architecture:** `TimeProvider.System` is registered once; every class that reads the clock takes `TimeProvider time`.
Data classes lose their `= DateTime.UtcNow` defaults; creators stamp them. A source-scanning test forbids direct clock
reads in app code. Test doubles move to the Microsoft packages.

**Tech Stack:** .NET 11, EF Core/Npgsql, Blazor Server, xunit v3, FluentAssertions 8, NSubstitute,
`Microsoft.Extensions.TimeProvider.Testing`, `.Diagnostics.Testing`, `.Hosting.Testing`, Testcontainers Postgres.

**Spec:** `openspec/changes/test-helpers-clock/specs/app-clock/spec.md`, design
`openspec/changes/test-helpers-clock/design.md` (D1-D10).

## Global Constraints

- Forbidden in app code: `DateTime.UtcNow`, `DateTime.Now`, `DateTime.Today`, `DateTimeOffset.UtcNow`,
  `DateTimeOffset.Now`. App code = `*.cs` and `*.razor` in the repo outside `Tools/`, `DndMcpAICsharpFun.Tests/`,
  `bin/`, `obj/`, `node_modules/`.
- Registration: `services.AddSingleton(TimeProvider.System)`; constructor parameter name `TimeProvider time`.
- `DateTimeOffset` values: `time.GetUtcNow()`; `DateTime` values: `time.GetUtcNow().UtcDateTime` (kind `Utc`). EF
  `SetProperty` uses a `now` captured before the query.
- Unchanged values: `McpApiKeyRepository.TouchInterval` = 1 minute; `NamedEntityLookup` `MaxAge` = 30 minutes; rate
  limit `RateLimit:MessagesPerMinute` default 10.
- Data-class initializers `= DateTime.UtcNow` removed from `ChatTurn`, `Note` (`CreatedAt`, `UpdatedAt`),
  `IngestionRecord`, `ChatNotes`.
- `CapturingLogger` is deleted; `NullLogger` uses stay.
- Packages test-only, versions in `Directory.Packages.props`, newest compatible with the repo's 11.x
  Microsoft.Extensions packages.
- Code edits with Serena; warnings are errors; `.editorconfig` `insert_final_newline = false`; implementers do not
  commit; scoped `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include <touched files>`.

## Review Focus

- A record created on a path the plan does not name (e.g. an `IngestionRecord` made by an admin endpoint) silently stores
  `0001-01-01` once its default is gone → Task 2 Step 1 enumerates every `new ChatTurn|Note|IngestionRecord|ChatNotes`
  in app code and each gets `<Type>_<Path>_StampedFromClock`.
- A `DateTime` with `Kind=Unspecified` reaching Npgsql throws at runtime → Task 2 stamp tests run against real Postgres
  (`[Collection("postgres")]`) and assert `Kind == DateTimeKind.Utc` after a round trip.
- Touch interval boundary: at exactly 1 minute since last use the key IS re-touched (`>=`) → Task 1
  `Touch_AtExactlyInterval_Rewrites`.
- `ChatRateLimiter` is built with `new` in `Extensions/DatabaseExtensions.cs`; it must get the registered clock, not a
  fresh `TimeProvider.System` → Task 1 `RateLimiter_ResolvedFromDi_UsesRegisteredTimeProvider`.
- The guard must not flag a comment that mentions `DateTime.UtcNow` (lines whose trimmed text starts with `//`, `///`,
  `*` or `@*`) but must flag `.razor` code → Task 2 guard test cases.

---

### Task 1: Clock registration and time-driven behaviour

**Files:**

- Modify: `Directory.Packages.props`, `DndMcpAICsharpFun.Tests/DndMcpAICsharpFun.Tests.csproj`,
  `Extensions/ServiceCollectionExtensions.cs` (registration), `Extensions/DatabaseExtensions.cs:29`,
  `Features/Mcp/McpAuthMiddleware.cs`, `Features/Mcp/McpApiKeyRepository.cs`,
  `Features/Retrieval/Entities/NamedEntityLookup.cs`, `Features/Chat/ChatRateLimiter.cs`, plus every construction site
  of these four classes (app and tests).
- Test: existing test files of these four classes (find with Serena references), new tests added there.

**Interfaces:**

- Produces: `TimeProvider` resolvable from DI (singleton `TimeProvider.System`);
  `ChatRateLimiter(int messagesPerMinute, TimeProvider time)`; `McpApiKeyRepository(IDbContextFactory<AppDbContext> dbf,
  TimeProvider time)`; `NamedEntityLookup` and `McpAuthMiddleware` take `TimeProvider time` in addition to today's
  dependencies.

- [ ] **Step 1: Failing tests** (use `FakeTimeProvider`, start `2026-01-02T03:04:05Z`):
  - `Touch_WithinInterval_DoesNotRewrite`, `Touch_AtExactlyInterval_Rewrites` (advance 1 minute) — personal key
    last-used.
  - `CreateKey_CreatedAtIsClockNow`, `RevokeKey_RevokedAtIsClockNow` (whichever stamps the repository writes).
  - `Lookup_BeforeMaxAge_ReusesSnapshot`, `Lookup_AfterMaxAge_Rebuilds` (advance 30 minutes + 1 tick; observe a rebuild
    through the repository/source call count).
  - Existing `ChatRateLimiter` tests rewritten from the `Func` clock to `FakeTimeProvider.Advance`; add
    `RateLimiter_ResolvedFromDi_UsesRegisteredTimeProvider` (register a `FakeTimeProvider` as `TimeProvider`, resolve
    the limiter through `DatabaseExtensions`' registration, exhaust the window, advance 1 minute, acquire succeeds).
- [ ] **Step 2:** Run those test classes → fail (compile).
- [ ] **Step 3:** Implement: register `TimeProvider.System`; the four classes take `TimeProvider time` and use it per
  Global Constraints; `ChatRateLimiter` drops the `Func<DateTimeOffset>` parameter; `DatabaseExtensions` builds it with
  `sp.GetRequiredService<TimeProvider>()`; update every construction site (tests not about time pass
  `TimeProvider.System`).
- [ ] **Step 4:** Those test classes → PASS; `dotnet build` 0 warnings.

### Task 2: Stamps, data-class defaults, Blazor, guard

**Files:**

- Modify: `Features/Combat/CombatRepository.cs`, `Features/Campaigns/CampaignRepository.cs`,
  `Features/Campaigns/CampaignLogRepository.cs`, `Features/Campaigns/HeroRepository.cs`,
  `Features/Campaigns/NoteRepository.cs`, `Features/Ingestion/Tracking/IngestionTracker.cs`,
  `Features/Admin/Review/EntityReviewService.cs`, `Features/Chat/DndChatService.cs`, `Features/Chat/ChatRepository.cs`,
  `Domain/ChatTurn.cs`, `Domain/Note.cs`, `Domain/IngestionRecord.cs`, `Domain/ChatNotes.cs`,
  `CompanionUI/Pages/Campaigns/Campaigns.razor`, `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, and every
  construction site of the changed classes.
- Create: `DndMcpAICsharpFun.Tests/Architecture/ClockGuardTests.cs`
- Test: persistence tests of the repositories above (`[Collection("postgres")]`).

**Interfaces:**

- Consumes: DI `TimeProvider` (Task 1).
- Produces: each class above takes `TimeProvider time`; `ClockGuard.FindDirectClockReads(string repoRoot)` →
  `IReadOnlyList<string>` of `"<relative path>:<line>"` (internal static, in the test project).

- [ ] **Step 1: Failing tests:**
  - `ClockGuardTests.AppCode_HasNoDirectClockReads` → `FindDirectClockReads(TestPaths.RepoRoot)` is empty, with the repo root from `TestPaths.RepoFile(".")` (red now,
    listing today's sites).
  - `ClockGuardTests.Guard_FlagsRazorAndCs_IgnoresComments` → on a temp tree: a `.cs` line `var t = DateTime.UtcNow;`
    and a `.razor` line `@{ var t = DateTimeOffset.Now; }` are flagged; `// DateTime.UtcNow` and `/// DateTime.Now` are
    not; a file under `Tools/` is not.
  - Enumerate every `new ChatTurn`, `new Note`, `new IngestionRecord`, `new ChatNotes` in app code; for each creation
    path a Postgres-backed `<Type>_<Path>_StampedFromClock` asserting the stored stamp equals the fake clock time and
    `Kind == DateTimeKind.Utc` after reload. Plus one stamp test per other write listed in Files (campaign, hero +
    snapshots, campaign log, note update, combat create/end, ingestion `IngestedAt` ×3, review override/approval/decline,
    chat notes update).
- [ ] **Step 2:** Run `--filter "FullyQualifiedName~ClockGuardTests|FullyQualifiedName~StampedFromClock"` → fail.
- [ ] **Step 3:** Implement: inject `TimeProvider time` into each class; replace each read per Global Constraints;
  remove the four data-class initializers and stamp at each creation path; Blazor pages `@inject TimeProvider Time`.
  Guard: scan files, skip excluded folders, skip comment lines (trimmed start `//`, `///`, `*`, `@*`), regex
  `\bDate(Time|TimeOffset)\.(UtcNow|Now|Today)\b`.
- [ ] **Step 4:** Same filter → PASS; full `dotnet test --project DndMcpAICsharpFun.Tests` green (Docker up).

### Task 3: FakeLogger and Hosting.Testing

**Files:**

- Delete: `DndMcpAICsharpFun.Tests/TestDoubles/CapturingLogger.cs`
- Modify: every test using `CapturingLogger` (27 uses: e.g. `Embedding/EmbeddingCacheTests.cs`,
  `Ingestion/EntityExtraction/ExtractionRetryPolicyTests.cs`), `Ingestion/IngestionQueueWorkerTests.cs`,
  `Infrastructure/QdrantStartupRetryTests.cs`, other tests that start/stop an `IHostedService` by hand.

**Interfaces:**

- Consumes: `FakeLogger<T>` (`.Collector.GetSnapshot()` records with `.Level`, `.Message`), Hosting.Testing helpers.

- [ ] **Step 1:** Replace `CapturingLogger<T>` with `FakeLogger<T>`; each assertion keeps its meaning (same level, same
  message text). Delete `CapturingLogger.cs`.
- [ ] **Step 2:** Where a test starts/stops a hosted service, use Hosting.Testing (`FakeHost` / start-stop-with-timeout
  helpers) when it makes the test shorter or removes a hand-rolled timeout; otherwise leave it and list it in the report
  with the reason (D9).
- [ ] **Step 3:** Touched test classes → PASS; `grep -rn CapturingLogger DndMcpAICsharpFun.Tests` → nothing; full suite
  green; build 0 warnings; scoped format rc 0 over every file touched in Tasks 1-3.

### Task 4 (controller): Skill, live smoke, close

- [ ] `dev-flow` skill: the clock rule (inject `TimeProvider`; `.UtcDateTime` for `DateTime`; guard test) and the test
  helpers (`FakeTimeProvider`, `FakeLogger`, Hosting.Testing).
- [ ] Rebuild the app; create a note and send a chat turn as `test`; their stored times (pgAdmin/psql) are now-UTC.
- [ ] Owner OK on rulings → commit → tick `tasks.md` → `openspec archive test-helpers-clock -y` → roadmap (Table 7
  done; dotnet/extensions tables finished) → skill-optimizer.

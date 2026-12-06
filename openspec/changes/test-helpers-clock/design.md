# Design

## Context

Direct clock reads today (app code, not `Tools/`):

- **Time drives behaviour:** `McpAuthMiddleware` (touch interval), `McpApiKeyRepository` (created/used/revoked),
  `NamedEntityLookup` (snapshot `MaxAge`), `ChatRateLimiter` (own `Func<DateTimeOffset>` hook).
- **Stamps only:** `CombatRepository`, `CampaignRepository`, `CampaignLogRepository`, `HeroRepository`, `NoteRepository`,
  `IngestionTracker` (three `SetProperty(IngestedAt, …)`), `EntityReviewService` (override/approval/decline),
  `DndChatService` (chat turn), `ChatRepository` (notes `UpdatedAt`), and the data-class defaults on `ChatTurn`, `Note`,
  `IngestionRecord`, `ChatNotes`.
- **Blazor:** `Campaigns.razor`, `CampaignDetail.razor` build placeholder `Campaign`s with `DateTime.UtcNow`.

Tests: 27 uses of the home-made `TestDoubles/CapturingLogger`; hosted services (`IngestionQueueWorker`, Qdrant startup)
are started and stopped by hand in tests.

## Goals / Non-Goals

**Goals:** one clock, a guard that keeps it that way, standard test helpers.

**Non-Goals:** changing any interval, timeout or stored value; `Stopwatch`/elapsed-time measurement (not wall-clock);
`Tools/` consoles; replacing the 118 `NullLogger` uses (they assert nothing about logs); Polly/resilience timing.

## Decisions

- **D1 Approach (owner, 2026-12-06): A — every clock read.** Alternative B (only the four time-driven spots) rejected by
  the owner: it leaves direct reads in the codebase and no single rule.
- **D2 Registration:** `services.AddSingleton(TimeProvider.System)` in the host's composition (with the other core
  registrations); classes take `TimeProvider time` via primary constructor. Tests pass `FakeTimeProvider` (or
  `TimeProvider.System` where time is irrelevant).
- **D3 Kinds:** `DateTimeOffset` fields use `time.GetUtcNow()`; `DateTime` fields use `time.GetUtcNow().UtcDateTime`
  (kind `Utc`, which Npgsql `timestamptz` requires). EF `SetProperty(..., now)` takes a `now` captured before the query.
- **D4 Data-class defaults removed:** the `= DateTime.UtcNow` initializers on `ChatTurn`, `Note`, `IngestionRecord`,
  `ChatNotes` go; every creation path sets the stamps from the clock. Each creation path gets a test asserting the stamp
  equals the fake clock's time (catches a forgotten stamp, which would otherwise store `0001-01-01`). Alternative: an EF
  `SaveChanges` interceptor that stamps — rejected: hidden magic, and not all stamps are on insert.
- **D5 Blazor:** the two pages `@inject TimeProvider` and use it for the placeholder campaigns.
- **D6 Rate limiter:** `ChatRateLimiter`'s optional `Func<DateTimeOffset>` parameter is replaced by `TimeProvider`; its
  tests move to `FakeTimeProvider.Advance`.
- **D7 Guard test:** a source-scanning test over `*.cs` and `*.razor` outside `Tools/`, `*.Tests/`, `bin/`, `obj/`
  fails on `DateTime.UtcNow`, `DateTime.Now`, `DateTime.Today`, `DateTimeOffset.UtcNow`, `DateTimeOffset.Now`, listing
  each file:line. No allow-list (none needed today); a future exception must be argued in review.
- **D8 FakeLogger:** `CapturingLogger` is deleted; its 27 uses move to `FakeLogger<T>` / `FakeLogCollector`, asserting
  the same messages/levels. `NullLogger` stays where nothing is asserted.
- **D9 Hosting.Testing:** used where a test starts/stops a hosted service (`IngestionQueueWorker` tests, Qdrant startup
  retry tests) — `FakeHost` / start-stop-with-timeout helpers in place of hand-rolled start/stop. If a test gains
  nothing (it calls the service method directly), it stays as is; the implementer notes each such case.
- **D10 Packages:** `Microsoft.Extensions.TimeProvider.Testing`, `Microsoft.Extensions.Diagnostics.Testing`,
  `Microsoft.Extensions.Hosting.Testing`, newest compatible with the repo's 11.x Microsoft.Extensions line, test project
  only, versions in `Directory.Packages.props`.

## Risks / Trade-offs

- [A creation path forgets its stamp after the default is removed → `0001-01-01` stored] → per-path stamp tests (D4) and
  the full persistence suite against real Postgres.
- [`DateTime` with `Kind=Unspecified` reaches Npgsql → runtime error] → D3 always uses `.UtcDateTime`; persistence tests
  cover each write.
- [Many constructor signatures change → many test call sites] → mechanical; tests not about time pass
  `TimeProvider.System`.
- [Hosting.Testing may not fit our hand-rolled tests] → D9 lets a test stay as is with a note.

## Migration Plan

No data migration. Ship in one change; rollback is a revert.

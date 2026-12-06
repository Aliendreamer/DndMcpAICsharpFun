# Proposal

## Why

dotnet/extensions Table 7. The app reads the clock directly (`DateTime.UtcNow`, `DateTimeOffset.UtcNow`) in about 30
places, so time-driven behaviour (personal-key touch interval, the entity-lookup cache age, the chat rate limit, every
created/updated stamp) cannot be tested at an exact moment. The tests also carry a home-made `CapturingLogger` and
hand-rolled host start/stop code where Microsoft ships standard helpers.

## What Changes

- The app takes all wall-clock time from one `TimeProvider` registered in DI (`TimeProvider.System` in production).
  Every repository, service, middleware and Blazor page that reads the clock gets it injected; the data classes
  (`ChatTurn`, `Note`, `IngestionRecord`, `ChatNotes`) stop stamping themselves and their creators stamp them.
  `ChatRateLimiter`'s own `Func<DateTimeOffset>` clock hook is replaced by `TimeProvider`.
- A guard test fails when app code (not `Tools/`, not tests) reads the clock directly.
- Tests adopt `Microsoft.Extensions.TimeProvider.Testing` (`FakeTimeProvider`) for time-driven behaviour,
  `Microsoft.Extensions.Diagnostics.Testing` (`FakeLogger`) in place of `CapturingLogger` (deleted), and
  `Microsoft.Extensions.Hosting.Testing` where tests start and stop background services.
- No behaviour change for users; no schema change; persisted data untouched.
- **Not adopted** (roadmap): AsyncState, AmbientMetadata, AutoActivation, ObjectPool, HeaderParsing; Options.Contextual
  stays a "maybe later".

## Capabilities

### New Capabilities

- `app-clock`: the app's single source of wall-clock time and the rule that app code never reads the clock directly.

### Modified Capabilities

None. Key, rate-limit, cache and persistence behaviour is unchanged; only where the time comes from changes.

## Impact

- About 17 app files (`Features/Mcp`, `Features/Campaigns`, `Features/Combat`, `Features/Chat`,
  `Features/Ingestion/Tracking`, `Features/Admin/Review`, `Features/Retrieval/Entities`, `Domain/`), two Blazor pages,
  `Program.cs` / DI registration, and their tests.
- Three new test-only packages in `Directory.Packages.props`.
- `dev-flow` skill: the clock rule and the test helpers to use.

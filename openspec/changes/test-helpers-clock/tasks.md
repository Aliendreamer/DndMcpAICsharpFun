# Tasks

## 1. Clock

- [x] 1.1 Register `TimeProvider.System`; add the three test packages; guard test for direct clock reads (D7), red at
  first. Verify: guard lists today's ~30 sites.
- [x] 1.2 Time-driven spots take `TimeProvider`: `McpAuthMiddleware`, `McpApiKeyRepository`, `NamedEntityLookup`,
  `ChatRateLimiter` (D6), with `FakeTimeProvider` tests for touch interval, cache expiry and rate window. Verify: tests.
- [x] 1.3 Stamps: repositories, services, `IngestionTracker`, `EntityReviewService`, `DndChatService`, Blazor pages;
  data-class defaults removed (D4) with a stamp test per creation path. Verify: guard test green; persistence suite green.

## 2. Test helpers

- [x] 2.1 `CapturingLogger` → `FakeLogger` (D8), file deleted. Verify: same assertions pass.
- [x] 2.2 Hosting.Testing in hosted-service tests (D9). Verify: those tests pass; cases left as is are noted. Outcome: no test gained anything, package removed (owner OK 2026-12-06).

## 3. Close

- [x] 3.1 Full gates: build 0 warnings, full suite green (Docker up), scoped `dotnet format`; live smoke: create a note
  and a chat turn in the rebuilt app, their stored times are now-UTC.
- [x] 3.2 `dev-flow` skill: the clock rule and the test helpers.

## Workflow follow-up

- Roadmap: Table 7 done; dotnet/extensions tables finished.

# http-resilience Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** every outgoing HTTP call gets the same retry and the same circuit breaker from
`Microsoft.Extensions.Http.Resilience`. The hand-written retry loops run on `Microsoft.Extensions.Resilience` pipelines.
Each retry and each breaker opening is visible in logs and metrics.

**Architecture:** one `IHttpClientBuilder` extension, `AddDndResilience`, builds a retry, a circuit breaker and an
optional per-try timeout from `ResilienceOptions`. Every named or typed client uses it. The Ollama, chat and MCP clients
become factory clients. Keyed `ResiliencePipeline`s (`"extraction"`, `"qdrant-startup"`) replace the two loops.

**Tech Stack:** .NET 11, Microsoft.Extensions.Http.Resilience 11.0.1, Microsoft.Extensions.Resilience 11.0.1 (Polly 8),
xunit v3, FluentAssertions 8, NSubstitute 6.

**Spec:** `openspec/changes/http-resilience/specs/outbound-call-resilience/spec.md`; design D1 to D9 in
`openspec/changes/http-resilience/design.md`.

## Global Constraints

- Retry: `MaxRetryAttempts` 2, `Delay` 200 ms, `BackoffType.Exponential`, `UseJitter` true. It handles connection errors
  and HTTP 5xx, 408 and 429 (`HttpClientResiliencePredicates.IsTransient`); any other 4xx is never retried.
- Breaker: `FailureRatio` 0.5, `MinimumThroughput` 5, `SamplingDuration` 30 s, `BreakDuration` 30 s. The retry is
  outside the breaker.
- No overall timeout. Per-try timeouts keep today's values (D2). `HttpClient.Timeout` = `Timeout.InfiniteTimeSpan` on
  resilient clients.

  | Client | Per-try timeout |
  | --- | --- |
  | embeddings `ollama` | none |
  | `ollama-chat` | `Ollama:ChatTimeoutSeconds` (600) |
  | `mcp-loopback` | `McpClient:TimeoutSeconds` (600) |
  | book extractor | 5 min |
  | MinerU | `MinerU:ConversionTimeoutMinutes` |
  | reranker | 10 min |
  | SearXNG | 10 s |
- `ResilienceOptions`, section `Resilience`:

  | Key | Default |
  | --- | --- |
  | `MaxRetryAttempts` | 2 |
  | `BaseDelayMilliseconds` | 200 |
  | `FailureRatio` | 0.5 |
  | `MinimumThroughput` | 5 |
  | `SamplingSeconds` | 30 |
  | `BreakSeconds` | 30 |
- Logs: one Warning per retry and per breaker opening, naming the client, the attempt and the status code or exception
  type. NEVER the request URL query or the body.
- Metrics: add the `Polly` meter in `AddObservability` (next to `AddMeter(AiTelemetry.SourceName)`).
- Keep: EF `EnableRetryOnFailure`. Keep the extraction values (3 attempts in total, 2 s doubling, no jitter). Keep the
  Qdrant startup values (10 attempts, 3 s constant, then rethrow).
- No endpoint or contract change. Never read `Config/appsettings*.json`. Build 0 warnings. Full suite:
  `dotnet test --project DndMcpAICsharpFun.Tests`.

## Review Focus

- A per-try timeout surfaces as `TimeoutRejectedException` (owner ruling D10); every caller that handled an
  `HttpClient` timeout must catch it the same way. An open breaker reaches callers as `HttpRequestException` 503.
- A retry must re-send a request body that was already consumed. `HttpClient` content is reusable for
  string/byte/stream content in Ollama/MinerU; test a POST with a body being retried (Task 1).
- The chat `IChatClient` is transient, and resolving it in a loop must not create a new handler per resolve (Task 2
  test).
- Caller cancellation (the player closes the page) must not be retried or counted as a breaker failure (Task 1 test).
- An open breaker on `mcp-loopback` must not leave `McpToolsProvider` in a state where tools never come back after it
  closes (Task 2 test).

---

### Task 1: Shared resilience extension

**Files:**

- Create: `Infrastructure/Http/ResilienceOptions.cs`, `Infrastructure/Http/DndResilience.cs`
- Modify: `Directory.Packages.props`, `DndMcpAICsharpFun.csproj` (package refs), `Extensions/ServiceCollectionExtensions.cs`
  (bind options; `AddMeter("Polly")`)
- Delete: `DndMcpAICsharpFun.Tests/coverlet.runsettings` if nothing references it (stale since coverlet was removed)
- Test: `DndMcpAICsharpFun.Tests/Infrastructure/DndResilienceTests.cs`

**Interfaces:**

- Produces:
  - `public sealed class ResilienceOptions`, with properties from Global Constraints and `const string Section = "Resilience"`.
  - `public static IHttpClientBuilder AddDndResilience(this IHttpClientBuilder builder, TimeSpan? perTryTimeout)`.
    It reads `IOptions<ResilienceOptions>` and sets `HttpClient.Timeout` to Infinite. Null means no per-try timeout.

- [ ] Tests first (record RED). Use a fake primary handler (`ConfigurePrimaryHttpMessageHandler`) that counts calls and
  plays scripted responses. Set `BaseDelayMilliseconds` to 0 in the tests through options.
  - `Retries_500_then_succeeds`: calls 2, status 200.
  - `Gives_up_after_three_tries`: 503×3 gives 3 calls, then 503.
  - `Does_not_retry_400_or_404`: 1 call each.
  - `Retries_connection_error`: throw `HttpRequestException`, then 200, gives 2 calls.
  - `Post_body_is_resent_on_retry`: the second call sees the same body bytes.
  - `Breaker_opens_after_half_of_five_fail`: 5 failing calls, then the next call throws `BrokenCircuitException` and the
    handler count does not grow.
  - `Per_try_timeout_applies_to_each_try`: the first try hangs past the timeout, the second returns 200, giving success.
  - `Timeout_surfaces_as_TimeoutRejectedException` (owner ruling D10; callers adapted).
  - `Caller_cancellation_is_not_retried`: a cancelled token gives 1 call and `OperationCanceledException`.
  - `Logs_warning_per_retry_without_query`: the logger receives 1 Warning per retry. It contains the client name and
    "500", and does not contain the request's query string.
  - `Defaults_apply_without_config`.
- [ ] Implement. Wire the options binding and the `Polly` meter.
- [ ] Build 0 warnings; full suite green; commit `feat(resilience): shared retry + circuit breaker for outgoing HTTP`.

### Task 2: All HTTP clients on the extension; MCP cooldown becomes the breaker

**Files:**

- Modify:
  - `Extensions/ServiceCollectionExtensions.cs` (the `OllamaApiClient` singleton from factory client `ollama`; book
    extractor, MinerU, reranker and SearXNG `.AddDndResilience(...)`)
  - `Extensions/ChatExtensions.cs` (chat `HttpClient` from factory client `ollama-chat`, with `ErrorBodyLoggingHandler`
    via `AddHttpMessageHandler`)
  - `Features/Chat/McpToolsProvider.cs` (client `mcp-loopback` from `IHttpClientFactory`; remove `_lastFailureAt`,
    `RetryCooldown` and the clock check)
  - `Infrastructure/Http/LongRunningHttpClient.cs` (delete it if it is unused)
- Test: `DndMcpAICsharpFun.Tests/Di/ResilientClientsTests.cs`, `DndMcpAICsharpFun.Tests/Chat/McpToolsProviderTests.cs`

**Interfaces:**

- Consumes: `AddDndResilience`.
- Produces: named clients `"ollama"`, `"ollama-chat"`, `"mcp-loopback"`. `McpToolsProvider` gets `IHttpClientFactory`
  (keep its test seam `connect`).

- [ ] Tests first.
  - `Every_outgoing_client_has_the_resilience_pipeline`: for each name or type, resolve it from the full container and
    assert the pipeline is present. Use `IHttpClientFactory` plus the handler chain, or a fake primary handler returning
    500 then 200 with calls == 2.
  - `Chat_client_resolves_reuse_pooled_handler`: resolve `IChatClient` twice; there is no new primary handler per resolve.
  - `Chat_path_keeps_error_body_logging`.
  - McpToolsProvider:
    - `Connect_failure_returns_no_tools_and_retries_next_turn`
    - `Open_breaker_returns_no_tools_immediately`
    - `Tools_return_after_breaker_closes`

    Rewrite the old cooldown tests to these; each removed test is a ruling.
  - `FullContainerScopeValidationTests` still passes. Mirror any new `Add*` there.
- [ ] Implement. Each per-try timeout follows the Global Constraints table.
- [ ] Build 0 warnings; full suite green; commit `feat(resilience): all outgoing HTTP clients resilient; MCP cooldown replaced by the breaker`.

### Task 3: Hand-written loops on keyed pipelines

**Files:**

- Modify: `Features/Ingestion/EntityExtraction/ExtractionRetryPolicy.cs`,
  `Infrastructure/Qdrant/QdrantCollectionInitializer.cs`, the pipeline registration in `Extensions/ServiceCollectionExtensions.cs`
- Test: `DndMcpAICsharpFun.Tests/Ingestion/EntityExtraction/ExtractionRetryPolicyTests.cs` (unchanged; must still
  pass), plus `QdrantStartupRetryTests`

**Interfaces:**

- `ExtractionRetryPolicy.ExecuteAsync<T>(Func<int, CancellationToken, Task<T>>, Func<T,bool>, CancellationToken)`, same
  signature, keeping `MaxAttempts`/`BaseDelay` init props. Internally it builds a `ResiliencePipeline<T>` with a
  result-based retry (`MaxRetryAttempts = MaxAttempts-1`, `Delay = BaseDelay`, Exponential, no jitter). It returns the
  last result when every attempt fails, as today. The attempt number is passed to the operation as today (1-based).
- `"qdrant-startup"` keyed `ResiliencePipeline`: 9 retries (10 attempts), 3 s constant, handling any exception except
  caller cancellation. The `LogCollectionInitRetry` warning is kept per retry, and `LogCollectionInitFailed` is kept
  before the final rethrow.

- [ ] Tests:
  - the existing `ExtractionRetryPolicyTests` pass unchanged;
  - `Qdrant_startup_retries_then_succeeds`;
  - `Qdrant_startup_rethrows_after_10_attempts` (inject delay 0 for tests via a constructor seam or options).
- [ ] Implement; build 0 warnings; full suite green; commit `refactor(resilience): extraction and Qdrant startup retries on library pipelines`.

### Task 4: Qdrant gRPC (proof first; controller does the live part)

- [ ] 4.1 Implementer (owner ruling D7): `QdrantClient` from a `GrpcChannel` whose `GrpcChannelOptions.ServiceConfig`
  has one `MethodConfig` (`MethodName.Default`) with `RetryPolicy` { MaxAttempts 3, InitialBackoff 200 ms,
  BackoffMultiplier 2, MaxBackoff 2 s, RetryableStatusCodes `Unavailable` }. Retries are logged by gRPC itself
  (Debug) through `GrpcChannelOptions.LoggerFactory` (owner ruling after the live proof: a handler under the channel
  never sees the retry of a refused connection). Keep host, port, https and API key exactly as today. Check the
  Qdrant.Client 1.20 API for the exact constructor; no flag. Unit tests `Qdrant_channel_has_retry_policy` and a
  real-channel Unavailable test asserting gRPC's retry log. Commit `feat(resilience): Qdrant gRPC retry policy`.
- [ ] 4.2 Controller, live:
  - search results are byte-identical to the pre-change snapshot;
  - `docker stop` then `start` of Qdrant during a search gives retries logged (a pause hangs, it does not refuse).

  If either check fails, revert 4.1 and report to the owner.

### Task 5: Live and close (controller)

- [ ] Rebuild, then check:
  - a chat turn with tools;
  - the 3 snapshot searches;
  - personal-key MCP edition checks;
  - `/metrics` (admin key, in the container) lists the Polly instruments;
  - no new warnings at idle.

  Then show the owner every implementer ruling before ticking tasks.md.

# Design

## Context

See proposal.md (Why). Today:

- **Ollama embeddings / `OllamaApiClient`:** a singleton with `new HttpClient { Timeout = Infinite }`, used for
  embeddings, notes, extraction and the grounding judge.
- **Chat:** an `IChatClient` registered as **transient**. Each resolve creates a new `HttpClient` through
  `LongRunningHttpClient` (`Ollama:ChatTimeoutSeconds`, default 600) with `ErrorBodyLoggingHandler`.
- **MCP loopback:** `McpToolsProvider` builds its `HttpClient` through `LongRunningHttpClient` (`McpClient:TimeoutSeconds`).
  It also keeps a manual 30 s cooldown after a connect failure.
- **Already on `IHttpClientFactory`:** the book extractor (5 min), MinerU (configured minutes), the reranker (10 min) and
  SearXNG (10 s).
- **Hand-written loops:**
  - `ExtractionRetryPolicy`: 3 tries, 2 s doubling, retries on a result predicate.
  - `QdrantCollectionInitializer`: 10 tries, 3 s apart, then rethrows and crashes the host.
  - EF `EnableRetryOnFailure` stays; it is EF's own mechanism.
- **Qdrant:** `new QdrantClient(host, port)` over gRPC, with 29 call sites.

## Goals / Non-Goals

**Goals:**

- Owner decisions 1 to 8, 2026-12-06: one retry and one breaker shape for every outgoing HTTP client.
- Library pipelines in place of the hand-written loops.
- Visibility of every retry and every breaker opening.

**Non-Goals:**

- Hedging, rate limiting, and an overall timeout.
- EF's retry.
- The `Tools/ModelEval` console's own clients.
- Retrying inside a streamed response. The chat does not stream from Ollama.

## Decisions

- **D1. Hand-built pipeline, not `AddStandardResilienceHandler`.** The standard handler has a 30 s total timeout and a
  10 s attempt timeout, which would kill model calls. One extension, `AddDndResilience(this IHttpClientBuilder, name)`,
  adds:
  - a retry: `MaxRetryAttempts` 2, `Delay` 200 ms (owner 2026-12-06: same container network, no point waiting seconds), exponential backoff, jitter on, handling
    `HttpClientResiliencePredicates.IsTransient` (connection errors, 5xx, 408, 429);
  - a circuit breaker: `FailureRatio` 0.5, `MinimumThroughput` 5, `SamplingDuration` 30 s, `BreakDuration` 30 s.

  Every named client uses it. Alternative: tuning the standard handler per client. Rejected, because the owner wants
  the same behaviour everywhere.
- **D2. Timeouts stay on `HttpClient.Timeout`.** That keeps today's values and semantics. The attempt timeout is not
  used. Note: `HttpClient.Timeout` covers the whole `SendAsync`, including the retries inside the handler. So that each
  try gets the full value, the per-client timeout moves to the pipeline's attempt-timeout strategy, the
  `HttpClient.Timeout` becomes Infinite, and there is still no total timeout. Embeddings keep an unlimited attempt
  timeout, so no timeout strategy is added for them.
- **D3. Named clients:** `ollama` (embeddings and `OllamaApiClient`), `ollama-chat` (chat, with `ErrorBodyLoggingHandler`
  as an additional handler) and `mcp-loopback`. The transient chat `IChatClient` takes its `HttpClient` from the factory.
  Pooled handlers fix the new-`HttpClient`-per-resolve problem. `LongRunningHttpClient` is removed if nothing else uses
  it.
- **D4. The retry is outside the breaker** (the library's order), so a retry that hits an open breaker fails fast.
- **D5. MCP cooldown → breaker.** `_lastFailureAt` and `RetryCooldown` are removed. A connect failure still returns no
  tools, and the next turn tries again. When the breaker is open, the try fails at once with `BrokenCircuitException` (callers see it as `HttpRequestException` 503, D10),
  which leads to no tools. Trade-off, accepted under "same everywhere": with fewer than 5 failing calls in 30 s the
  breaker does not open, so a failure no longer blocks reconnects for 30 s. A failed loopback connect costs
  milliseconds.
- **D6. Non-HTTP pipelines** through `Microsoft.Extensions.Resilience` (`"qdrant-startup"` registered with
  `AddResiliencePipeline`; the extraction pipeline is built inside `ExtractionRetryPolicy` because its values are init
  properties and its result type is generic):
  - `"extraction"`: retries a failing result AND any exception except caller cancellation (owner 2026-12-06), 3 attempts
    in total, 2 s doubling, no jitter, keeping today's exact delays. After the last attempt an exception rethrows.
    `ExtractionRetryPolicy` keeps its public shape, so `CandidateExtractor` does not change, and runs on the pipeline.
  - `"qdrant-startup"`: 10 attempts, a constant 3 s delay, then the original exception propagates and the host
    crashes as today. The warning log per retry is kept.
- **D7. Qdrant gRPC (owner 2026-12-06):** use gRPC's own retry policy, not the HTTP handler. The HTTP handler is a poor
  fit: gRPC status codes arrive in trailers with HTTP 200, and the request body is streamed, so re-sending it is unsafe.
  The `QdrantClient` is built from a `GrpcChannel` with a `ServiceConfig` `RetryPolicy` for every method: 3 attempts,
  200 ms initial backoff doubling, on `Unavailable`. gRPC buffers the call so a retry is safe. The channel gets the app's
  `ILoggerFactory`, so gRPC logs each retry itself at Debug (owner 2026-12-06: a handler under the channel never sees a
  retry of a refused connection, proved live). Calls over gRPC's retry buffer (1 MB per call) are not retried. There is no breaker on Qdrant. Task 4 starts with a proof:
  - `docker stop` then `start` of Qdrant during a search gives retries in the log (a paused container hangs instead
    of refusing, so it proves nothing);
  - a running Qdrant gives byte-identical search results.

  If the proof fails, Qdrant search stays without retry and the result goes to the owner.
- **D8. Telemetry.** The libraries emit the `Polly` meter and `Microsoft.Extensions.Resilience` enrichment. Add the meter
  to `AddObservability` when telemetry is enabled. Warning logs come from an `OnRetry`/`OnOpened` callback that logs the
  client name, attempt, and status code or exception type, and never the URL query or body.
- **D9. Config.** `ResilienceOptions` is bound to the `Resilience` section:
  - `MaxRetryAttempts` = 2
  - `BaseDelayMilliseconds` = 200 (range 0-10000; `MaxRetryAttempts` range 0-5)
  - `FailureRatio` = 0.5
  - `MinimumThroughput` = 5
  - `SamplingSeconds` = 30
  - `BreakSeconds` = 30

  The extraction and qdrant-startup values stay constants, per owner decision 5.

## Risks / Trade-offs

- [A retry adds GPU load during contention] → Only 2 retries. The breaker stops a storm.
- [The breaker opens during an eval when Ollama misbehaves, failing several cases fast] → It shows in the logs as
  breaker-open. The eval reports them as infra errors, the same as today.
- [D2's move of timeouts into the pipeline changes the error type on timeout] → Tests pin that a timeout still surfaces
  as a timeout/cancel to callers. Check `DndChatService`'s catch blocks.
- [POST retries: MinerU re-converts a PDF after a 5xx] → Conversion is idempotent, so the only cost is time.

## Migration Plan

This is code only, with no data change. Rollback is a revert. Live checks:

- chat turn
- search
- MCP tools
- PDF conversion skipped (expensive)
- the Qdrant-down proof

## Owner rulings during Task 1 (2026-12-06)

- **D10. Error types callers see.** A per-try timeout surfaces as Polly `TimeoutRejectedException`. Every caller that
  handled an `HttpClient` timeout also catches it, with the same handling. There is no mapping. An open breaker
  reaches callers as `HttpRequestException` with status 503 (the `BrokenCircuitException` is the inner exception),
  via one handler outside the resilience handler, so existing "call failed" handling covers it.
- **D11. Logs.** The library's own `Polly` log category logs Error and above only. Our one Warning per retry and per
  breaker opening stays. Polly metrics are unaffected.

## Owner rulings after the final review (2026-12-06)

- **D12. Timeouts are not retried.** A try that hits its per-try timeout fails to the caller at once (it still counts
  toward the breaker), so a chat request waits at most `Ollama:ChatTimeoutSeconds`, not three times that, and MinerU
  never starts a second conversion. One retry wait is capped at 5 s, so a long `Retry-After` cannot stall a call.
- **D13. Ingest has its own Ollama client.** Block ingestion and entity extraction use the named client
  `"ollama-ingest"`, so a burst of extraction failures opens only that breaker; player searches, the chat and
  `/health` stay on `"ollama"` / `"ollama-chat"`.
- **D14. Chat timeout shows the banner.** A timed-out chat answer gives the player the "Couldn't send" banner; only
  the caller cancelling rethrows. The extraction retry logs one Warning per retry. Pipeline metric labels read
  `<client>-dnd`.


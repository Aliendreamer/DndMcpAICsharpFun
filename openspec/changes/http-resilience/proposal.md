# Proposal

## Why

Calls from the app to other services have no shared failure handling. Ollama, MinerU, the reranker, SearXNG and the book
extractor get no retry at all. A recurring Ollama 500 fails a whole chat answer, and three hand-written loops each retry
their own way. The owner wants the library (`Microsoft.Extensions.Http.Resilience` / `Microsoft.Extensions.Resilience`,
dotnet/extensions table 4) instead of manual code, with the same behaviour everywhere.

## What Changes

- Every outgoing HTTP client gets the same retry and the same circuit breaker:
  - Ollama embeddings, Ollama chat, the MCP loopback client, MinerU, the reranker, SearXNG and the book extractor.
  - The retry makes up to 2 more tries after about 200 ms and 400 ms, with jitter, on connection errors and HTTP 5xx, 408 and
    429.
  - The breaker opens when at least half of at least 5 calls fail within 30 s, and stays open 30 s.
- Today's timeouts are kept and become per-try timeouts. There is no overall timeout.
- The three hand-made Ollama/MCP `HttpClient`s move to `IHttpClientFactory` named clients. The chat's `IChatClient` is
  transient and creates a new `HttpClient` on each resolve today; that goes away.
- The MCP client's hand-written 30 s cooldown is removed. The circuit breaker on its client takes its place.
- `ExtractionRetryPolicy` (it retries bad model output, keeping its 3 tries with a 2 s doubling delay) and the Qdrant
  startup retry (10 tries, 3 s apart, then crash) become library pipelines with their own values. The extraction retry
  also retries exceptions (owner 2026-12-06).
- Qdrant's gRPC channel gets gRPC's own retry policy (3 attempts, 200 ms then 400 ms, on `Unavailable`), after a live
  proof.
- Every retry and every breaker opening is logged as a warning and counted in metrics.
- A `Resilience` config section holds the numbers. The defaults above live in code.

## Capabilities

### New Capabilities

- `outbound-call-resilience`: how the app behaves when a service it calls fails or is slow. It covers retry, the circuit
  breaker, timeouts, visibility, and configuration.

### Modified Capabilities

None. The extraction retry and the Qdrant startup retry keep their specified behaviour; only their implementation
changes.

## Impact

- **Packages:** `Microsoft.Extensions.Http.Resilience` 11.0.1 and `Microsoft.Extensions.Resilience` 11.0.1.
- **Code:**
  - `Extensions/ServiceCollectionExtensions.cs`, `Extensions/ChatExtensions.cs`
  - `Features/Chat/McpToolsProvider.cs`
  - `Infrastructure/Http/LongRunningHttpClient.cs` (removed or reduced)
  - `Infrastructure/Qdrant/QdrantCollectionInitializer.cs`
  - `Features/Ingestion/EntityExtraction/ExtractionRetryPolicy.cs` and its user `CandidateExtractor`
  - the Qdrant client registration
- **Config:** a new optional `Resilience` section. Nothing is required, because the defaults are in code.
- **No API or MCP contract change.** The `.http` and Insomnia files are untouched.

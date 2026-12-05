# Tasks

## 1. Shared pipeline

- [ ] 1.1 Add the packages (central props). Add `ResilienceOptions` (D9) and `AddDndResilience(IHttpClientBuilder)`
  (D1, D2, D4, D8). Verify with handler tests against a fake inner handler:
  - a 500, then a 200, gives 2 calls and success;
  - 3×503 gives 3 calls, then failure;
  - a 400 gives 1 call;
  - a connection error is retried;
  - the breaker opens after ≥5 calls at ≥50% failures, and the next call fails without reaching the handler;
  - the per-try timeout applies to each try separately;
  - a warning is logged per retry;
  - the defaults apply when the config is empty.

## 2. HTTP clients

- [ ] 2.1 `ollama`, `ollama-chat` and `mcp-loopback` become named factory clients (D3). The book extractor, MinerU, the
  reranker and SearXNG get `AddDndResilience`. Per-client timeouts are kept per try (D2). Verify:
  - a DI test resolves each client with the pipeline;
  - the chat client resolved twice uses pooled handlers;
  - `ErrorBodyLoggingHandler` is still on the chat path;
  - the full suite passes.
- [ ] 2.2 Remove the MCP cooldown in favour of the breaker (D5). Verify:
  - a connect failure gives no tools and no exception to the chat;
  - an open breaker gives an immediate no-tools result;
  - the existing `McpToolsProvider` tests are adjusted, with each change listed as a ruling.

## 3. Hand-written loops

- [ ] 3.1 Run `ExtractionRetryPolicy` and the Qdrant startup retry on keyed pipelines (D6), keeping the same attempts,
  delays, logs and final behaviour. Verify the existing tests pass unchanged, plus a test showing the Qdrant start
  still crashes after 10 failures.

## 4. Qdrant gRPC (proof first)

- [ ] 4.1 Proof: a `QdrantClient` over a `GrpcChannel` with the resilience handler (D7). Verify it live:
  - search results are byte-identical to before;
  - with Qdrant stopped for under 3 s, a search survives with retries logged.

  If the proof fails, stop and report to the owner.
- [ ] 4.2 Wire it if the proof passes. Verify that the full suite passes.

## 5. Live and close

- [ ] 5.1 Rebuild the container. Verify live:
  - a chat turn with tools;
  - a search;
  - MCP personal-key calls;
  - metrics show `Polly` instruments at /metrics (via the admin key, in the container);
  - no new warnings at idle.
- [ ] 5.2 Commit per task; owner checkpoint with the implementer rulings before closing.

## Workflow follow-up

- Archive with `openspec archive http-resilience -y`, then write the skill notes (dev-flow: the resilience extension
  for new clients).

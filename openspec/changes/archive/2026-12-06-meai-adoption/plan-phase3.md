# meai-adoption Phase 3 Implementation Plan — embeddings on MEAI + FusionCache

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use `- [ ]`.

**Goal:** embeddings go through an MEAI `IEmbeddingGenerator` pipeline (telemetry + logging); query-time embeddings are
cached in FusionCache; bulk ingestion embeddings are not. Vectors stay bit-identical.

**Spec:** `specs/embedding-cache/spec.md`, `specs/ai-telemetry/spec.md` ("Embedding calls are traced"), design D6.
**Tasks:** 3.1–3.3 (3.4 live check = controller).

## Global Constraints

- `IEmbeddingService` stays the app-facing interface (signature unchanged).
- Default (unkeyed) `IEmbeddingService` = **bulk**, uncached — ingestion code does not change.
- Keyed `IEmbeddingService` `"query"` = cached. Consumers switched to it with `[FromKeyedServices("query")]`:
  `FusedRetrievalService`, `RagRetrievalService`, `EntityRetrievalService`, `QueryRouter`, `ExemplarIndex`.
  Stay on bulk: `BlockIngestionOrchestrator`, `EntityIngestionOrchestrator`, `FivetoolsIngestionService`,
  `EntityPieceEmbedding`, `RegroundService`, `Tier1EmbeddingGrounding`.
- Behaviour kept exactly: 2000-char truncation (+ its warning log), batching (`BatchSize`), Ollama `truncate=true`,
  the same `InvalidOperationException` messages on null embeddings / HTTP failure. If OllamaSharp's
  `IEmbeddingGenerator` implementation does not send `truncate=true`, pass it (EmbeddingGenerationOptions
  AdditionalProperties / RawRepresentationFactory, whichever OllamaSharp 5.5.2 honours — check its source) — never drop it.
- FusionCache `ZiggyCreatures.FusionCache` 2.10.0 + `ZiggyCreatures.FusionCache.OpenTelemetry` 2.10.0, memory only, named
  cache `"embeddings"`. Key `emb:{model}:{sha256-hex(text after truncation)}`. Options: `Embeddings:Cache:MaxEntries`
  default 20000 (entry size 1, `SizeLimit` = MaxEntries), `Embeddings:Cache:Duration` default 24 h. Cache errors → log
  warning, call the model (never fail the search). Implemented as a subclass of MEAI's `CachingEmbeddingGenerator<string, Embedding<float>>`
  (override its read/write hooks) backed by `IFusionCache`.
- Pipeline: query = OllamaApiClient → `.AsBuilder().Use(cache).UseOpenTelemetry(..., AiTelemetry.SourceName).UseLogging()`
  with the cache OUTSIDE telemetry (a hit makes no model span); bulk = same without the cache, and bulk telemetry only
  when `OpenTelemetry:TraceIngestion` (default false).
- FusionCache metrics: add its OpenTelemetry instrumentation to `AddObservability` (meter), only when telemetry enabled.
- Never read `Config/appsettings*.json`. No docker rebuild (controller does it).

## Review Focus

- Bit-identical vectors and identical requests (text, batch split, truncate flag) old vs new — test with a fake.
- A cache hit must not call the model; a different model name must not hit.
- Ingestion stays uncached (cache count unchanged after a bulk embed).
- Keyed DI wiring: each listed consumer gets the right one (DI test resolving them).
- Cache exception → model call, warning logged.

---

### Task 1 (3.1–3.3)

- [ ] Tests first (record RED): `Adapter_sends_same_truncated_batched_inputs_as_before`, `Adapter_returns_vectors_unchanged`,
  `Null_embeddings_throw_same_message`, `Query_cache_hit_skips_model`, `Different_model_does_not_hit`,
  `Cache_failure_falls_back_to_model`, `Bulk_embedding_does_not_fill_cache`, `Query_consumers_get_cached_service_and_ingestion_gets_bulk`,
  `Embedding_call_emits_span_with_model_and_input_count`.
- [ ] Implement per constraints; packages via central props.
- [ ] Build 0 warnings; full suite green (baseline 3054); commits:
  `refactor(embeddings): Ollama embeddings via the MEAI generator pipeline` and
  `feat(embeddings): FusionCache for query-time embeddings`.

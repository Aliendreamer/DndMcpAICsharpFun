# <a id="DndMcpAICsharpFun_Features_Retrieval"></a> Namespace DndMcpAICsharpFun.Features.Retrieval

### Namespaces

 [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)

### Classes

 [Bm25CorpusStatsStore](DndMcpAICsharpFun.Features.Retrieval.Bm25CorpusStatsStore.md)

EF Core implementation of `IBm25CorpusStats` over `AppDbContext`.
The global `Bm25TermStat` / `Bm25CorpusStat` aggregates are kept in lockstep
with the per-book `Bm25BookStat` rows: applying a book first subtracts any prior
contribution recorded for its <code>FileHash</code>, then adds the new one (self-correcting).

 [Bm25GlobalStats](DndMcpAICsharpFun.Features.Retrieval.Bm25GlobalStats.md)

A snapshot of the corpus-global BM25 statistics: how many documents make up the corpus,
the mean document length, and each term's global document frequency.

 [BookCatalog](DndMcpAICsharpFun.Features.Retrieval.BookCatalog.md)

 [BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)

Single source of truth for the known source books: stable 5etools Key ↔ exact
dnd_blocks.source_book DisplayName. Display names are copied VERBATIM from the live corpus.

 [CrossEncoderReranker](DndMcpAICsharpFun.Features.Retrieval.CrossEncoderReranker.md)

 [EditionOrder](DndMcpAICsharpFun.Features.Retrieval.EditionOrder.md)

Edition helpers: the year a `DndVersion` is shown as, and parsing it back.

 [FusedCandidate](DndMcpAICsharpFun.Features.Retrieval.FusedCandidate.md)

A candidate produced by fused cross-channel retrieval, carrying its source
("prose" from dnd_blocks, or "entity" from dnd_entities) plus enough
data for the caller (MCP tool, re-ranker, etc.) to use it.

 [FusedRetrievalService](DndMcpAICsharpFun.Features.Retrieval.FusedRetrievalService.md)

Fused cross-channel retrieval.
Embeds the query once, fetches candidate pools from dnd_blocks (prose) and
dnd_entities (structured entities), merges them into `FusedCandidate`s,
reranks the combined list via `RerankingService`, and returns the
merged top-K. Each result carries a <code>source</code> tag ("prose" | "entity").

 [ModelDownloader](DndMcpAICsharpFun.Features.Retrieval.ModelDownloader.md)

 [QdrantPayloadMapper](DndMcpAICsharpFun.Features.Retrieval.QdrantPayloadMapper.md)

 [RagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.RagRetrievalService.md)

 [RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)

 [RerankingService](DndMcpAICsharpFun.Features.Retrieval.RerankingService.md)

Generic shared reranking service. Wraps `IReranker` so all retrieval paths
(prose, entity, fused) share one code path. When reranking is unavailable (globally
disabled, per-channel disabled, or model not loaded) returns the first N candidates
unchanged.

 [RetrievalDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalDiagnosticResult.md)

 [RetrievalEndpoints](DndMcpAICsharpFun.Features.Retrieval.RetrievalEndpoints.md)

 [RetrievalOptions](DndMcpAICsharpFun.Features.Retrieval.RetrievalOptions.md)

 [RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

 [RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md)

 [ScopeHealthCheck](DndMcpAICsharpFun.Features.Retrieval.ScopeHealthCheck.md)

Startup guard: warns (non-fatal) when a scoped retrieval key — `Keys`,
`Keys`, or any `AllScopeKeys` — has zero
blocks in <code>dnd_blocks</code>. Scoped retrieval silently returns nothing for such a key (e.g. the
DMG-never-ingested gap that motivated this check), so this makes the gap visible in logs at
startup instead of surfacing as an empty answer at query time.

`IVectorStoreService` is scoped, but hosted services are singletons, so a DI scope is
created per `StartAsync` call to resolve it (mirrors `IngestionQueueWorker`).
Never throws — a failure to run the check itself (e.g. Qdrant unreachable) is logged at Warning
and startup proceeds.

### Interfaces

 [IBm25CorpusStats](DndMcpAICsharpFun.Features.Retrieval.IBm25CorpusStats.md)

Persisted, self-correcting corpus-statistics store for BM25 (COR-15 Stage A).
Global aggregates are the exact sum of per-book contributions, so re-ingesting or
deleting a book never double-counts or drifts.

 [IFusedRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IFusedRetrievalService.md)

 [IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

 [IReranker](DndMcpAICsharpFun.Features.Retrieval.IReranker.md)

### Enums

 [EntityTextMode](DndMcpAICsharpFun.Features.Retrieval.EntityTextMode.md)

How much of a long entity's text a search result carries.


# <a id="DndMcpAICsharpFun_Features_Embedding"></a> Namespace DndMcpAICsharpFun.Features.Embedding

### Classes

 [EmbeddingCacheOptions](DndMcpAICsharpFun.Features.Embedding.EmbeddingCacheOptions.md)

Query-time embedding cache (in memory). Bound from <code>Embeddings:Cache</code>.

 [EmbeddingPipeline](DndMcpAICsharpFun.Features.Embedding.EmbeddingPipeline.md)

The MEAI embedding pipelines over the Ollama client. Telemetry and logging wrap the model call, so every real call
is a span; bulk ingestion embeds are only traced when asked (thousands of calls per book).

 [EmbeddingServiceKeys](DndMcpAICsharpFun.Features.Embedding.EmbeddingServiceKeys.md)

Keys for `IEmbeddingService`. The unkeyed service is the bulk (ingestion) one; retrieval and routing
consumers ask for `Query`, which caches vectors.

 [FusionEmbeddingCache](DndMcpAICsharpFun.Features.Embedding.FusionEmbeddingCache.md)

MEAI's caching embedding generator backed by FusionCache. The key is <code>emb:{model}:{sha256(text)}</code>; the text is
already truncated by the caller, so equal prompts share an entry. A cache failure is logged and the model is called:
it must never fail a search.

 [OllamaEmbeddingService](DndMcpAICsharpFun.Features.Embedding.OllamaEmbeddingService.md)

### Interfaces

 [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)


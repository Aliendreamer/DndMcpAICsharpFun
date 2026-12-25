# <a id="DndMcpAICsharpFun_Features_Retrieval_FusedRetrievalService"></a> Class FusedRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Fused cross-channel retrieval.
Embeds the query once, fetches candidate pools from dnd_blocks (prose) and
dnd_entities (structured entities), merges them into `FusedCandidate`s,
reranks the combined list via `RerankingService`, and returns the
merged top-K. Each result carries a <code>source</code> tag ("prose" | "entity").

```csharp
public sealed class FusedRetrievalService : IFusedRetrievalService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FusedRetrievalService](DndMcpAICsharpFun.Features.Retrieval.FusedRetrievalService.md)

#### Implements

[IFusedRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IFusedRetrievalService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedRetrievalService__ctor_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Infrastructure_Qdrant_IQdrantSearchClient_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Retrieval_RerankingService_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RetrievalOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions__DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantSparseState_DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_IBookTypeLookup_DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables_"></a> FusedRetrievalService\(IEmbeddingService, IQdrantSearchClient, IEntityVectorStore, RerankingService, IOptions<QdrantOptions\>, IOptions<RetrievalOptions\>, IOptions<RerankerOptions\>, QdrantSparseState, IBookTypeLookup, ClassTables?\)

Fused cross-channel retrieval.
Embeds the query once, fetches candidate pools from dnd_blocks (prose) and
dnd_entities (structured entities), merges them into `FusedCandidate`s,
reranks the combined list via `RerankingService`, and returns the
merged top-K. Each result carries a <code>source</code> tag ("prose" | "entity").

```csharp
public FusedRetrievalService(IEmbeddingService embedding, IQdrantSearchClient qdrant, IEntityVectorStore entityStore, RerankingService rerankingService, IOptions<QdrantOptions> qdrantOptions, IOptions<RetrievalOptions> retrievalOptions, IOptions<RerankerOptions> rerankerOptions, QdrantSparseState sparseState, IBookTypeLookup bookTypeLookup, ClassTables? classTables = null)
```

#### Parameters

`embedding` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`qdrant` [IQdrantSearchClient](DndMcpAICsharpFun.Infrastructure.Qdrant.IQdrantSearchClient.md)

`entityStore` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`rerankingService` [RerankingService](DndMcpAICsharpFun.Features.Retrieval.RerankingService.md)

`qdrantOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)\>

`retrievalOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RetrievalOptions](DndMcpAICsharpFun.Features.Retrieval.RetrievalOptions.md)\>

`rerankerOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)\>

`sparseState` [QdrantSparseState](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSparseState.md)

`bookTypeLookup` [IBookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.IBookTypeLookup.md)

`classTables` [ClassTables](DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_FusedRetrievalService_SearchAsync_System_String_System_Int32_System_Threading_CancellationToken_"></a> SearchAsync\(string, int, CancellationToken\)

```csharp
public Task<IReadOnlyList<FusedCandidate>> SearchAsync(string query, int topK, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FusedCandidate](DndMcpAICsharpFun.Features.Retrieval.FusedCandidate.md)\>\>


# <a id="DndMcpAICsharpFun_Features_Retrieval_RagRetrievalService"></a> Class RagRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class RagRetrievalService : IRagRetrievalService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.RagRetrievalService.md)

#### Implements

[IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_RagRetrievalService__ctor_DndMcpAICsharpFun_Infrastructure_Qdrant_IQdrantSearchClient_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RetrievalOptions__DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantSparseState_DndMcpAICsharpFun_Features_Retrieval_RerankingService_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions__"></a> RagRetrievalService\(IQdrantSearchClient, IEmbeddingService, IOptions<QdrantOptions\>, IOptions<RetrievalOptions\>, QdrantSparseState, RerankingService, IOptions<RerankerOptions\>\)

```csharp
public RagRetrievalService(IQdrantSearchClient qdrant, IEmbeddingService embedding, IOptions<QdrantOptions> qdrantOptions, IOptions<RetrievalOptions> retrievalOptions, QdrantSparseState sparseState, RerankingService rerankingService, IOptions<RerankerOptions> rerankerOptions)
```

#### Parameters

`qdrant` [IQdrantSearchClient](DndMcpAICsharpFun.Infrastructure.Qdrant.IQdrantSearchClient.md)

`embedding` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`qdrantOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)\>

`retrievalOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RetrievalOptions](DndMcpAICsharpFun.Features.Retrieval.RetrievalOptions.md)\>

`sparseState` [QdrantSparseState](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSparseState.md)

`rerankingService` [RerankingService](DndMcpAICsharpFun.Features.Retrieval.RerankingService.md)

`rerankerOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_RagRetrievalService_SearchAsync_DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_System_Threading_CancellationToken_"></a> SearchAsync\(RetrievalQuery, CancellationToken\)

```csharp
public Task<IList<RetrievalResult>> SearchAsync(RetrievalQuery query, CancellationToken ct = default)
```

#### Parameters

`query` [RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[RetrievalResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_RagRetrievalService_SearchDiagnosticAsync_DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_System_Threading_CancellationToken_"></a> SearchDiagnosticAsync\(RetrievalQuery, CancellationToken\)

```csharp
public Task<IList<RetrievalDiagnosticResult>> SearchDiagnosticAsync(RetrievalQuery query, CancellationToken ct = default)
```

#### Parameters

`query` [RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[RetrievalDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.RetrievalDiagnosticResult.md)\>\>


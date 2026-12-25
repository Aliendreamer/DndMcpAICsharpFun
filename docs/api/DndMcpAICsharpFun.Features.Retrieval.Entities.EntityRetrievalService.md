# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService"></a> Class EntityRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EntityRetrievalService : IEntityRetrievalService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityRetrievalService.md)

#### Implements

[IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService__ctor_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RetrievalOptions__DndMcpAICsharpFun_Features_Retrieval_RerankingService_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RerankerOptions__DndMcpAICsharpFun_Features_Retrieval_Entities_SpellClassIndex_DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables_"></a> EntityRetrievalService\(IEmbeddingService, IEntityVectorStore, IOptions<RetrievalOptions\>, RerankingService, IOptions<RerankerOptions\>, SpellClassIndex, NamedEntityLookup?, ClassTables?\)

```csharp
public EntityRetrievalService(IEmbeddingService embeddings, IEntityVectorStore store, IOptions<RetrievalOptions> retrievalOptions, RerankingService rerankingService, IOptions<RerankerOptions> rerankerOptions, SpellClassIndex spellClassIndex, NamedEntityLookup? nameIndex = null, ClassTables? classTables = null)
```

#### Parameters

`embeddings` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`retrievalOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RetrievalOptions](DndMcpAICsharpFun.Features.Retrieval.RetrievalOptions.md)\>

`rerankingService` [RerankingService](DndMcpAICsharpFun.Features.Retrieval.RerankingService.md)

`rerankerOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RerankerOptions](DndMcpAICsharpFun.Features.Retrieval.RerankerOptions.md)\>

`spellClassIndex` [SpellClassIndex](DndMcpAICsharpFun.Features.Retrieval.Entities.SpellClassIndex.md)

`nameIndex` [NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)?

`classTables` [ClassTables](DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_GetByIdAsync_System_String_System_Threading_CancellationToken_"></a> GetByIdAsync\(string, CancellationToken\)

```csharp
public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)?\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_GetByIdsAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetByIdsAsync\(IReadOnlyList<string\>, CancellationToken\)

Several entities in one round trip, keyed by id (an id the index does not hold is absent). The default
falls back to one lookup per id; the real service overrides it with a single batched fetch.

```csharp
public Task<IReadOnlyDictionary<string, EntityFullResult>> GetByIdsAsync(IReadOnlyList<string> ids, CancellationToken ct)
```

#### Parameters

`ids` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_ListAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Int32_System_Threading_CancellationToken_"></a> ListAsync\(EntitySearchQuery, int, CancellationToken\)

Complete filter-set retrieval (entity-set-query): compact rows + honest total.

```csharp
public Task<EntitySetResult> ListAsync(EntitySearchQuery q, int cap, CancellationToken ct)
```

#### Parameters

`q` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`cap` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntitySetResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_ListFullAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> ListFullAsync\(EntitySearchQuery, CancellationToken\)

Every entity matching the structured filters (type, edition, source...), full envelopes, never a top-K sample.
The real service scrolls the store up to a large scan bound; the default falls back to one capped set listing.

```csharp
public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery q, CancellationToken ct)
```

#### Parameters

`q` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_SearchAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> SearchAsync\(EntitySearchQuery, CancellationToken\)

```csharp
public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery q, CancellationToken ct)
```

#### Parameters

`q` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_EntityRetrievalService_SearchDiagnosticAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> SearchDiagnosticAsync\(EntitySearchQuery, CancellationToken\)

```csharp
public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery q, CancellationToken ct)
```

#### Parameters

`q` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntityDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityDiagnosticResult.md)\>\>


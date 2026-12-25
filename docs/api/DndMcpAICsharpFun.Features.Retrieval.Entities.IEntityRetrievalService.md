# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService"></a> Interface IEntityRetrievalService

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IEntityRetrievalService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_GetByIdAsync_System_String_System_Threading_CancellationToken_"></a> GetByIdAsync\(string, CancellationToken\)

```csharp
Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)?\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_GetByIdsAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetByIdsAsync\(IReadOnlyList<string\>, CancellationToken\)

Several entities in one round trip, keyed by id (an id the index does not hold is absent). The default
falls back to one lookup per id; the real service overrides it with a single batched fetch.

```csharp
Task<IReadOnlyDictionary<string, EntityFullResult>> GetByIdsAsync(IReadOnlyList<string> ids, CancellationToken ct)
```

#### Parameters

`ids` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityFullResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityFullResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_ListAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Int32_System_Threading_CancellationToken_"></a> ListAsync\(EntitySearchQuery, int, CancellationToken\)

Complete filter-set retrieval (entity-set-query): compact rows + honest total.

```csharp
Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct)
```

#### Parameters

`query` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`cap` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntitySetResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySetResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_ListFullAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> ListFullAsync\(EntitySearchQuery, CancellationToken\)

Every entity matching the structured filters (type, edition, source...), full envelopes, never a top-K sample.
The real service scrolls the store up to a large scan bound; the default falls back to one capped set listing.

```csharp
Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
```

#### Parameters

`query` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_SearchAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> SearchAsync\(EntitySearchQuery, CancellationToken\)

```csharp
Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct)
```

#### Parameters

`query` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntitySearchResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchResult.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_SearchDiagnosticAsync_DndMcpAICsharpFun_Features_Retrieval_Entities_EntitySearchQuery_System_Threading_CancellationToken_"></a> SearchDiagnosticAsync\(EntitySearchQuery, CancellationToken\)

```csharp
Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct)
```

#### Parameters

`query` [EntitySearchQuery](DndMcpAICsharpFun.Features.Retrieval.Entities.EntitySearchQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntityDiagnosticResult](DndMcpAICsharpFun.Features.Retrieval.Entities.EntityDiagnosticResult.md)\>\>


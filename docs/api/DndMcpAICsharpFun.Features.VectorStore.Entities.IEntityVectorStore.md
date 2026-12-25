# <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore"></a> Interface IEntityVectorStore

Namespace: [DndMcpAICsharpFun.Features.VectorStore.Entities](DndMcpAICsharpFun.Features.VectorStore.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IEntityVectorStore
```

## Methods

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DeleteByFileHashAsync_System_String_System_Threading_CancellationToken_"></a> DeleteByFileHashAsync\(string, CancellationToken\)

```csharp
Task DeleteByFileHashAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DeleteByFileHashExceptAsync_System_String_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> DeleteByFileHashExceptAsync\(string, IReadOnlyCollection<string\>, CancellationToken\)

```csharp
Task DeleteByFileHashExceptAsync(string fileHash, IReadOnlyCollection<string> keepEntityIds, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`keepEntityIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DeleteByIdsAsync_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> DeleteByIdsAsync\(IReadOnlyCollection<string\>, CancellationToken\)

```csharp
Task DeleteByIdsAsync(IReadOnlyCollection<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DeleteStaleForBookAsync_System_String_System_String_System_Threading_CancellationToken_"></a> DeleteStaleForBookAsync\(string, string, CancellationToken\)

Deletes every point whose <code>source_book</code> is <code class="paramref">sourceBook</code> unless it carries BOTH
<code class="paramref">keepFileHash</code> and <code>data_source = "programmatic"</code> (i.e. was written by the current
programmatic run). Never touches other books' points.

```csharp
Task DeleteStaleForBookAsync(string sourceBook, string keepFileHash, CancellationToken ct = default)
```

#### Parameters

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`keepFileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_GetByIdAsync_System_String_System_Threading_CancellationToken_"></a> GetByIdAsync\(string, CancellationToken\)

```csharp
Task<EntityEnvelope?> GetByIdAsync(string id, CancellationToken ct = default)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_GetByIdsAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetByIdsAsync\(IReadOnlyList<string\>, CancellationToken\)

```csharp
Task<IReadOnlyDictionary<string, EntityEnvelope>> GetByIdsAsync(IReadOnlyList<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_GetDataSourcesAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetDataSourcesAsync\(IReadOnlyList<string\>, CancellationToken\)

```csharp
Task<IReadOnlyDictionary<string, string>> GetDataSourcesAsync(IReadOnlyList<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_ListByFilterAsync_DndMcpAICsharpFun_Features_VectorStore_Entities_EntityFilters_System_Int32_System_Threading_CancellationToken_"></a> ListByFilterAsync\(EntityFilters, int, CancellationToken\)

Complete, deterministic filter-only retrieval (entity-set-query): the EXACT total count of
entities matching <code class="paramref">filters</code> plus up to <code class="paramref">cap</code> of them, in
scroll order (no vector, no similarity ranking). For "all/every/how many" set queries.

```csharp
Task<(int Total, IReadOnlyList<EntitySearchHit> Rows)> ListByFilterAsync(EntityFilters filters, int cap, CancellationToken ct = default)
```

#### Parameters

`filters` [EntityFilters](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityFilters.md)

`cap` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([int](https://learn.microsoft.com/dotnet/api/system.int32) [Total](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.collections.generic.ireadonlylist\-dndmcpaicsharpfun.features.vectorstore.entities.entitysearchhit\-\-.total), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\> [Rows](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.collections.generic.ireadonlylist\-dndmcpaicsharpfun.features.vectorstore.entities.entitysearchhit\-\-.rows)\)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_ScrollAllAsync_System_Threading_CancellationToken_"></a> ScrollAllAsync\(CancellationToken\)

```csharp
Task<IReadOnlyList<EntitySearchHit>> ScrollAllAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_SearchAsync_System_Single___DndMcpAICsharpFun_Features_VectorStore_Entities_EntityFilters_System_Int32_System_Threading_CancellationToken_"></a> SearchAsync\(float\[\], EntityFilters, int, CancellationToken\)

```csharp
Task<IList<EntitySearchHit>> SearchAsync(float[] queryVector, EntityFilters filters, int topK, CancellationToken ct = default)
```

#### Parameters

`queryVector` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`filters` [EntityFilters](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityFilters.md)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_SetRelatedLoreAsync_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___System_Threading_CancellationToken_"></a> SetRelatedLoreAsync\(IReadOnlyDictionary<string, IReadOnlyList<string\>\>, CancellationToken\)

Sets only the <code>related_lore</code> payload of each entity's point (by point id); vectors are never touched
and nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.

```csharp
Task<int> SetRelatedLoreAsync(IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct = default)
```

#### Parameters

`byEntityId` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_SetTagsAsync_System_Collections_Generic_IReadOnlyCollection_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Threading_CancellationToken_"></a> SetTagsAsync\(IReadOnlyCollection<EntityEnvelope\>, CancellationToken\)

Sets only the tags a list filters by (<code>keywords</code> and <code>damage_type</code>) of each entity's point, an empty list
when it has none; nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.

```csharp
Task<int> SetTagsAsync(IReadOnlyCollection<EntityEnvelope> entities, CancellationToken ct = default)
```

#### Parameters

`entities` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_UpsertAsync_System_Collections_Generic_IList_DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint__System_Threading_CancellationToken_"></a> UpsertAsync\(IList<EntityPoint\>, CancellationToken\)

```csharp
Task UpsertAsync(IList<EntityPoint> points, CancellationToken ct = default)
```

#### Parameters

`points` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntityPoint](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityPoint.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


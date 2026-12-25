# <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore"></a> Class QdrantEntityVectorStore

Namespace: [DndMcpAICsharpFun.Features.VectorStore.Entities](DndMcpAICsharpFun.Features.VectorStore.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[ExcludeFromCodeCoverage]
public sealed class QdrantEntityVectorStore : IEntityVectorStore
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.QdrantEntityVectorStore.md)

#### Implements

[IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore__ctor_Qdrant_Client_QdrantClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions__"></a> QdrantEntityVectorStore\(QdrantClient, IOptions<QdrantOptions\>\)

```csharp
public QdrantEntityVectorStore(QdrantClient client, IOptions<QdrantOptions> options)
```

#### Parameters

`client` [QdrantClient](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/QdrantClient.cs)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_DeleteByFileHashAsync_System_String_System_Threading_CancellationToken_"></a> DeleteByFileHashAsync\(string, CancellationToken\)

```csharp
public Task DeleteByFileHashAsync(string fileHash, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_DeleteByFileHashExceptAsync_System_String_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> DeleteByFileHashExceptAsync\(string, IReadOnlyCollection<string\>, CancellationToken\)

```csharp
public Task DeleteByFileHashExceptAsync(string fileHash, IReadOnlyCollection<string> keepEntityIds, CancellationToken ct = default)
```

#### Parameters

`fileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`keepEntityIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_DeleteByIdsAsync_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> DeleteByIdsAsync\(IReadOnlyCollection<string\>, CancellationToken\)

```csharp
public Task DeleteByIdsAsync(IReadOnlyCollection<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_DeleteStaleForBookAsync_System_String_System_String_System_Threading_CancellationToken_"></a> DeleteStaleForBookAsync\(string, string, CancellationToken\)

Deletes every point whose <code>source_book</code> is <code class="paramref">sourceBook</code> unless it carries BOTH
<code class="paramref">keepFileHash</code> and <code>data_source = "programmatic"</code> (i.e. was written by the current
programmatic run). Never touches other books' points.

```csharp
public Task DeleteStaleForBookAsync(string sourceBook, string keepFileHash, CancellationToken ct = default)
```

#### Parameters

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`keepFileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_GetByIdAsync_System_String_System_Threading_CancellationToken_"></a> GetByIdAsync\(string, CancellationToken\)

```csharp
public Task<EntityEnvelope?> GetByIdAsync(string id, CancellationToken ct = default)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_GetByIdsAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetByIdsAsync\(IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, EntityEnvelope>> GetByIdsAsync(IReadOnlyList<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_GetDataSourcesAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> GetDataSourcesAsync\(IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, string>> GetDataSourcesAsync(IReadOnlyList<string> entityIds, CancellationToken ct = default)
```

#### Parameters

`entityIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_ListByFilterAsync_DndMcpAICsharpFun_Features_VectorStore_Entities_EntityFilters_System_Int32_System_Threading_CancellationToken_"></a> ListByFilterAsync\(EntityFilters, int, CancellationToken\)

Complete, deterministic filter-only retrieval (entity-set-query): the EXACT total count of
entities matching <code class="paramref">filters</code> plus up to <code class="paramref">cap</code> of them, in
scroll order (no vector, no similarity ranking). For "all/every/how many" set queries.

```csharp
public Task<(int Total, IReadOnlyList<EntitySearchHit> Rows)> ListByFilterAsync(EntityFilters filters, int cap, CancellationToken ct = default)
```

#### Parameters

`filters` [EntityFilters](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityFilters.md)

`cap` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([int](https://learn.microsoft.com/dotnet/api/system.int32) [Total](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.collections.generic.ireadonlylist\-dndmcpaicsharpfun.features.vectorstore.entities.entitysearchhit\-\-.total), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\> [Rows](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.collections.generic.ireadonlylist\-dndmcpaicsharpfun.features.vectorstore.entities.entitysearchhit\-\-.rows)\)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_ScrollAllAsync_System_Threading_CancellationToken_"></a> ScrollAllAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyList<EntitySearchHit>> ScrollAllAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_SearchAsync_System_Single___DndMcpAICsharpFun_Features_VectorStore_Entities_EntityFilters_System_Int32_System_Threading_CancellationToken_"></a> SearchAsync\(float\[\], EntityFilters, int, CancellationToken\)

```csharp
public Task<IList<EntitySearchHit>> SearchAsync(float[] queryVector, EntityFilters filters, int topK, CancellationToken ct = default)
```

#### Parameters

`queryVector` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`filters` [EntityFilters](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityFilters.md)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_SetRelatedLoreAsync_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Collections_Generic_IReadOnlyList_System_String___System_Threading_CancellationToken_"></a> SetRelatedLoreAsync\(IReadOnlyDictionary<string, IReadOnlyList<string\>\>, CancellationToken\)

Sets only the <code>related_lore</code> payload of each entity's point (by point id); vectors are never touched
and nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.

```csharp
public Task<int> SetRelatedLoreAsync(IReadOnlyDictionary<string, IReadOnlyList<string>> byEntityId, CancellationToken ct = default)
```

#### Parameters

`byEntityId` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_SetTagsAsync_System_Collections_Generic_IReadOnlyCollection_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Threading_CancellationToken_"></a> SetTagsAsync\(IReadOnlyCollection<EntityEnvelope\>, CancellationToken\)

Sets only the tags a list filters by (<code>keywords</code> and <code>damage_type</code>) of each entity's point, an empty list
when it has none; nothing is re-embedded. Ids with no point are skipped. Returns the number of points updated.

```csharp
public Task<int> SetTagsAsync(IReadOnlyCollection<EntityEnvelope> entities, CancellationToken ct = default)
```

#### Parameters

`entities` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_UpsertAsync_System_Collections_Generic_IList_DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint__System_Threading_CancellationToken_"></a> UpsertAsync\(IList<EntityPoint\>, CancellationToken\)

```csharp
public Task UpsertAsync(IList<EntityPoint> points, CancellationToken ct = default)
```

#### Parameters

`points` [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist\-1)<[EntityPoint](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityPoint.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_QdrantEntityVectorStore_VectorParams_System_Int32_Qdrant_Client_Grpc_QuantizationConfig_"></a> VectorParams\(int, QuantizationConfig?\)

The entities collection's vectors: several per point, the one closest to the query decides (MaxSim).

```csharp
public static VectorParams VectorParams(int size, QuantizationConfig? quantization = null)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`quantization` [QuantizationConfig](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Collections.cs)?

#### Returns

 [VectorParams](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/obj/Release/net6.0/Collections.cs)


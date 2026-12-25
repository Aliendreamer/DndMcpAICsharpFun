# <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityPieceEmbedding"></a> Class EntityPieceEmbedding

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Embeds entities piece by piece, so the whole text of each is searchable.

```csharp
public static class EntityPieceEmbedding
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityPieceEmbedding](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityPieceEmbedding.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityPieceEmbedding_EmbedAsync_DndMcpAICsharpFun_Features_Embedding_IEmbeddingService_System_Collections_Generic_IReadOnlyList_System_Collections_Generic_IReadOnlyList_System_String___System_Threading_CancellationToken_"></a> EmbedAsync\(IEmbeddingService, IReadOnlyList<IReadOnlyList<string\>\>, CancellationToken\)

One list of vectors per entity, in order.

```csharp
public static Task<IReadOnlyList<IReadOnlyList<float[]>>> EmbedAsync(IEmbeddingService embeddings, IReadOnlyList<IReadOnlyList<string>> pieces, CancellationToken ct)
```

#### Parameters

`embeddings` [IEmbeddingService](DndMcpAICsharpFun.Features.Embedding.IEmbeddingService.md)

`pieces` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>\>\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityPieceEmbedding_LoreByName_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> LoreByName\(IEnumerable<EntityEnvelope\>\)

The book's accepted Lore by normalised name: a monster's description is printed outside its stat block and is
embedded with it ("a demon prince with two heads").

```csharp
public static ILookup<string, EntityEnvelope> LoreByName(IEnumerable<EntityEnvelope> entities)
```

#### Parameters

`entities` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [ILookup](https://learn.microsoft.com/dotnet/api/system.linq.ilookup\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Entities_EntityPieceEmbedding_LoreOf_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_Linq_ILookup_System_String_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> LoreOf\(EntityEnvelope, ILookup<string, EntityEnvelope\>\)

```csharp
public static IEnumerable<EntityEnvelope> LoreOf(EntityEnvelope e, ILookup<string, EntityEnvelope> loreByName)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`loreByName` [ILookup](https://learn.microsoft.com/dotnet/api/system.linq.ilookup\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>


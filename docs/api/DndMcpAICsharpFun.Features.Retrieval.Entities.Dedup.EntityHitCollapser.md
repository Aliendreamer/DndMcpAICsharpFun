# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityHitCollapser"></a> Class EntityHitCollapser

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

Collapses duplicate entity search hits by dedup key before fusion/rerank.

```csharp
public static class EntityHitCollapser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityHitCollapser](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityHitCollapser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityHitCollapser_Collapse_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Domain_BookType__"></a> Collapse\(IReadOnlyList<EntitySearchHit\>, IReadOnlyDictionary<string, BookType\>\)

```csharp
public static IReadOnlyList<EntitySearchHit> Collapse(IReadOnlyList<EntitySearchHit> hits, IReadOnlyDictionary<string, BookType> bookTypes)
```

#### Parameters

`hits` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>

`bookTypes` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [BookType](DndMcpAICsharpFun.Domain.BookType.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)\>


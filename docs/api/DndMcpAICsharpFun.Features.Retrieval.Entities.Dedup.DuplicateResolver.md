# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateResolver"></a> Class DuplicateResolver

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

Picks the single winner of a duplicate group by authority-first precedence.

```csharp
public static class DuplicateResolver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DuplicateResolver](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateResolver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_DuplicateResolver_Winner_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__System_Collections_Generic_IReadOnlyDictionary_System_String_DndMcpAICsharpFun_Domain_BookType__"></a> Winner\(IReadOnlyList<EntityEnvelope\>, IReadOnlyDictionary<string, BookType\>\)

```csharp
public static EntityEnvelope Winner(IReadOnlyList<EntityEnvelope> group, IReadOnlyDictionary<string, BookType> bookTypeBySourceBook)
```

#### Parameters

`group` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

`bookTypeBySourceBook` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [BookType](DndMcpAICsharpFun.Domain.BookType.md)\>

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)


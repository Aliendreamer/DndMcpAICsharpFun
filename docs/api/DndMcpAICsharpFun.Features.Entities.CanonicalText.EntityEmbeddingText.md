# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityEmbeddingText"></a> Class EntityEmbeddingText

Namespace: [DndMcpAICsharpFun.Features.Entities.CanonicalText](DndMcpAICsharpFun.Features.Entities.CanonicalText.md)  
Assembly: DndMcpAICsharpFun.dll  

The text an entity is embedded as: its canonical text, then its margin notes under a "Notes:" line, so a search
for a note's words finds the entity. The stored canonical text itself never holds the notes.

```csharp
public static class EntityEmbeddingText
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityEmbeddingText](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityEmbeddingText.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityEmbeddingText_For_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityNote__"></a> For\(string, IReadOnlyList<EntityNote\>?\)

```csharp
public static string For(string canonicalText, IReadOnlyList<EntityNote>? notes)
```

#### Parameters

`canonicalText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)


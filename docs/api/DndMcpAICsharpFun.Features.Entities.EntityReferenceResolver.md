# <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceResolver"></a> Class EntityReferenceResolver

Namespace: [DndMcpAICsharpFun.Features.Entities](DndMcpAICsharpFun.Features.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EntityReferenceResolver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityReferenceResolver](DndMcpAICsharpFun.Features.Entities.EntityReferenceResolver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_EntityReferenceResolver_Resolve_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope__"></a> Resolve\(IReadOnlyList<EntityEnvelope\>\)

```csharp
public IEnumerable<EntityReferenceWarning> Resolve(IReadOnlyList<EntityEnvelope> entities)
```

#### Parameters

`entities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[EntityReferenceWarning](DndMcpAICsharpFun.Features.Entities.EntityReferenceWarning.md)\>


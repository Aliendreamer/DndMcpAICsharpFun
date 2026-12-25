# <a id="DndMcpAICsharpFun_Domain_Entities_EntityProvenance"></a> Class EntityProvenance

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Where on the source PDF an entity was read from (pages and bounding boxes).

```csharp
public sealed record EntityProvenance : IEquatable<EntityProvenance>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityProvenance](DndMcpAICsharpFun.Domain.Entities.EntityProvenance.md)

#### Implements

[IEquatable<EntityProvenance\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityProvenance__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_ProvenancePage__"></a> EntityProvenance\(IReadOnlyList<ProvenancePage\>\)

Where on the source PDF an entity was read from (pages and bounding boxes).

```csharp
public EntityProvenance(IReadOnlyList<ProvenancePage> Pages)
```

#### Parameters

`Pages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProvenancePage](DndMcpAICsharpFun.Domain.Entities.ProvenancePage.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityProvenance_Pages"></a> Pages

```csharp
public IReadOnlyList<ProvenancePage> Pages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ProvenancePage](DndMcpAICsharpFun.Domain.Entities.ProvenancePage.md)\>


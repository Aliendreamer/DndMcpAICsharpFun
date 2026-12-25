# <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint"></a> Class EntityPoint

Namespace: [DndMcpAICsharpFun.Features.VectorStore.Entities](DndMcpAICsharpFun.Features.VectorStore.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

An entity with one vector per piece of its text.

```csharp
public sealed record EntityPoint : IEquatable<EntityPoint>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityPoint](DndMcpAICsharpFun.Features.VectorStore.Entities.EntityPoint.md)

#### Implements

[IEquatable<EntityPoint\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint__ctor_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_Collections_Generic_IReadOnlyList_System_Single____System_String_"></a> EntityPoint\(EntityEnvelope, IReadOnlyList<float\[\]\>, string\)

An entity with one vector per piece of its text.

```csharp
public EntityPoint(EntityEnvelope Envelope, IReadOnlyList<float[]> Vectors, string FileHash)
```

#### Parameters

`Envelope` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`Vectors` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>

`FileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint__ctor_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_Single___System_String_"></a> EntityPoint\(EntityEnvelope, float\[\], string\)

```csharp
public EntityPoint(EntityEnvelope Envelope, float[] Vector, string FileHash)
```

#### Parameters

`Envelope` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`Vector` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`FileHash` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint_Envelope"></a> Envelope

```csharp
public EntityEnvelope Envelope { get; init; }
```

#### Property Value

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint_FileHash"></a> FileHash

```csharp
public string FileHash { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntityPoint_Vectors"></a> Vectors

```csharp
public IReadOnlyList<float[]> Vectors { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>


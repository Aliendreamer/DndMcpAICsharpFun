# <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit"></a> Class EntitySearchHit

Namespace: [DndMcpAICsharpFun.Features.VectorStore.Entities](DndMcpAICsharpFun.Features.VectorStore.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EntitySearchHit : IEquatable<EntitySearchHit>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySearchHit](DndMcpAICsharpFun.Features.VectorStore.Entities.EntitySearchHit.md)

#### Implements

[IEquatable<EntitySearchHit\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit__ctor_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_Single_System_String_System_Collections_Generic_IReadOnlyList_System_Single____"></a> EntitySearchHit\(EntityEnvelope, float, string, IReadOnlyList<float\[\]\>?\)

```csharp
public EntitySearchHit(EntityEnvelope Envelope, float Score, string PointId, IReadOnlyList<float[]>? PieceVectors = null)
```

#### Parameters

`Envelope` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`Score` [float](https://learn.microsoft.com/dotnet/api/system.single)

`PointId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PieceVectors` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>?

The stored vectors of the entity's text pieces, in order, when the search returned them.

## Properties

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit_Envelope"></a> Envelope

```csharp
public EntityEnvelope Envelope { get; init; }
```

#### Property Value

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit_PieceVectors"></a> PieceVectors

The stored vectors of the entity's text pieces, in order, when the search returned them.

```csharp
public IReadOnlyList<float[]>? PieceVectors { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>?

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit_PointId"></a> PointId

```csharp
public string PointId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_VectorStore_Entities_EntitySearchHit_Score"></a> Score

```csharp
public float Score { get; init; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)


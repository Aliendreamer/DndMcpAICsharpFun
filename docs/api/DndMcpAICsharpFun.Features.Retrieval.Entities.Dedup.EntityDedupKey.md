# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey"></a> Struct EntityDedupKey

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.md)  
Assembly: DndMcpAICsharpFun.dll  

Identity of a real-world entity for corpus dedup: normalized name + type + edition.

```csharp
public readonly record struct EntityDedupKey : IEquatable<EntityDedupKey>
```

#### Implements

[IEquatable<EntityDedupKey\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_"></a> EntityDedupKey\(string, EntityType, string\)

Identity of a real-world entity for corpus dedup: normalized name + type + edition.

```csharp
public EntityDedupKey(string NormalizedName, EntityType Type, string Edition)
```

#### Parameters

`NormalizedName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey_NormalizedName"></a> NormalizedName

```csharp
public string NormalizedName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup_EntityDedupKey_From_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> From\(EntityEnvelope\)

```csharp
public static EntityDedupKey From(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [EntityDedupKey](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityDedupKey.md)


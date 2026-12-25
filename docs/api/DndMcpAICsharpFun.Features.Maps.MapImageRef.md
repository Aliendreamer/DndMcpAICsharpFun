# <a id="DndMcpAICsharpFun_Features_Maps_MapImageRef"></a> Struct MapImageRef

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

The two stored pictures of one map, under its owner's id.

```csharp
public readonly record struct MapImageRef : IEquatable<MapImageRef>
```

#### Implements

[IEquatable<MapImageRef\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageRef__ctor_System_Int64_System_Guid_"></a> MapImageRef\(long, Guid\)

The two stored pictures of one map, under its owner's id.

```csharp
public MapImageRef(long UserId, Guid ImageKey)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ImageKey` [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageRef_ImageKey"></a> ImageKey

```csharp
public Guid ImageKey { get; init; }
```

#### Property Value

 [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageRef_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)


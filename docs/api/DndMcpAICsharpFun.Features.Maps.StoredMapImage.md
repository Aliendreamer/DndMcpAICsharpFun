# <a id="DndMcpAICsharpFun_Features_Maps_StoredMapImage"></a> Class StoredMapImage

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record StoredMapImage : IEquatable<StoredMapImage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StoredMapImage](DndMcpAICsharpFun.Features.Maps.StoredMapImage.md)

#### Implements

[IEquatable<StoredMapImage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_StoredMapImage__ctor_DndMcpAICsharpFun_Features_Maps_MapImageRef_System_DateTimeOffset_"></a> StoredMapImage\(MapImageRef, DateTimeOffset\)

```csharp
public StoredMapImage(MapImageRef Ref, DateTimeOffset StoredAt)
```

#### Parameters

`Ref` [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

`StoredAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_StoredMapImage_Ref"></a> Ref

```csharp
public MapImageRef Ref { get; init; }
```

#### Property Value

 [MapImageRef](DndMcpAICsharpFun.Features.Maps.MapImageRef.md)

### <a id="DndMcpAICsharpFun_Features_Maps_StoredMapImage_StoredAt"></a> StoredAt

```csharp
public DateTimeOffset StoredAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)


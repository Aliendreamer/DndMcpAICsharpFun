# <a id="DndMcpAICsharpFun_Features_Maps_MapPicture"></a> Class MapPicture

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

An accepted picture, written again as WebP: the full size and the thumbnail.

```csharp
public sealed record MapPicture : IEquatable<MapPicture>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md)

#### Implements

[IEquatable<MapPicture\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapPicture__ctor_System_Byte___System_Byte___System_Int32_System_Int32_"></a> MapPicture\(byte\[\], byte\[\], int, int\)

An accepted picture, written again as WebP: the full size and the thumbnail.

```csharp
public MapPicture(byte[] Full, byte[] Thumb, int Width, int Height)
```

#### Parameters

`Full` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

`Thumb` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

`Width` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Height` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapPicture_Full"></a> Full

```csharp
public byte[] Full { get; init; }
```

#### Property Value

 [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

### <a id="DndMcpAICsharpFun_Features_Maps_MapPicture_Height"></a> Height

```csharp
public int Height { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapPicture_Thumb"></a> Thumb

```csharp
public byte[] Thumb { get; init; }
```

#### Property Value

 [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

### <a id="DndMcpAICsharpFun_Features_Maps_MapPicture_Width"></a> Width

```csharp
public int Width { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


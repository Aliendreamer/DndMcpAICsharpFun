# <a id="DndMcpAICsharpFun_Features_Maps_NewMap"></a> Class NewMap

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

A map about to be added; its pictures are already in the store under <code class="paramref">ImageKey</code>.

```csharp
public sealed record NewMap : IEquatable<NewMap>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewMap](DndMcpAICsharpFun.Features.Maps.NewMap.md)

#### Implements

[IEquatable<NewMap\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap__ctor_System_String_System_Guid_System_Int64_System_Int32_System_Int32_DndMcpAICsharpFun_Domain_MapSource_"></a> NewMap\(string, Guid, long, int, int, MapSource\)

A map about to be added; its pictures are already in the store under <code class="paramref">ImageKey</code>.

```csharp
public NewMap(string Name, Guid ImageKey, long Bytes, int Width, int Height, MapSource Source)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ImageKey` [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

`Bytes` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Width` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Height` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Source` [MapSource](DndMcpAICsharpFun.Domain.MapSource.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_Bytes"></a> Bytes

```csharp
public long Bytes { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_Height"></a> Height

```csharp
public int Height { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_ImageKey"></a> ImageKey

```csharp
public Guid ImageKey { get; init; }
```

#### Property Value

 [Guid](https://learn.microsoft.com/dotnet/api/system.guid)

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_Source"></a> Source

```csharp
public MapSource Source { get; init; }
```

#### Property Value

 [MapSource](DndMcpAICsharpFun.Domain.MapSource.md)

### <a id="DndMcpAICsharpFun_Features_Maps_NewMap_Width"></a> Width

```csharp
public int Width { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


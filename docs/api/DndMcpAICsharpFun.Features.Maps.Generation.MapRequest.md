# <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest"></a> Class MapRequest

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

What the DM asks for. The description is never stored or logged.

```csharp
public sealed record MapRequest : IEquatable<MapRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md)

#### Implements

[IEquatable<MapRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest__ctor_System_String_DndMcpAICsharpFun_Features_Maps_Generation_MapKind_DndMcpAICsharpFun_Features_Maps_Generation_MapPlace_DndMcpAICsharpFun_Features_Maps_Generation_MapLight_DndMcpAICsharpFun_Features_Maps_Generation_MapShape_"></a> MapRequest\(string, MapKind, MapPlace, MapLight, MapShape\)

What the DM asks for. The description is never stored or logged.

```csharp
public MapRequest(string Description, MapKind Kind, MapPlace Place, MapLight Light, MapShape Shape)
```

#### Parameters

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Kind` [MapKind](DndMcpAICsharpFun.Features.Maps.Generation.MapKind.md)

`Place` [MapPlace](DndMcpAICsharpFun.Features.Maps.Generation.MapPlace.md)

`Light` [MapLight](DndMcpAICsharpFun.Features.Maps.Generation.MapLight.md)

`Shape` [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_Kind"></a> Kind

```csharp
public MapKind Kind { get; init; }
```

#### Property Value

 [MapKind](DndMcpAICsharpFun.Features.Maps.Generation.MapKind.md)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_Light"></a> Light

```csharp
public MapLight Light { get; init; }
```

#### Property Value

 [MapLight](DndMcpAICsharpFun.Features.Maps.Generation.MapLight.md)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_Place"></a> Place

```csharp
public MapPlace Place { get; init; }
```

#### Property Value

 [MapPlace](DndMcpAICsharpFun.Features.Maps.Generation.MapPlace.md)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_Shape"></a> Shape

```csharp
public MapShape Shape { get; init; }
```

#### Property Value

 [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)


# <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage"></a> Class ComfyImage

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

A picture ComfyUI holds, as its history names it.

```csharp
public sealed record ComfyImage : IEquatable<ComfyImage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComfyImage](DndMcpAICsharpFun.Features.Maps.Generation.ComfyImage.md)

#### Implements

[IEquatable<ComfyImage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage__ctor_System_String_System_String_System_String_"></a> ComfyImage\(string, string, string\)

A picture ComfyUI holds, as its history names it.

```csharp
public ComfyImage(string Filename, string Subfolder, string Type)
```

#### Parameters

`Filename` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Subfolder` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage_Filename"></a> Filename

```csharp
[JsonPropertyName("filename")]
public string Filename { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage_Subfolder"></a> Subfolder

```csharp
[JsonPropertyName("subfolder")]
public string Subfolder { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_ComfyImage_Type"></a> Type

```csharp
[JsonPropertyName("type")]
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)


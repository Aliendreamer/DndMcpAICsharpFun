# <a id="DndMcpAICsharpFun_Features_Maps_MapImages"></a> Class MapImages

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns an uploaded file into a `MapPicture`. Only the pixels survive: no metadata, no other content.

```csharp
public sealed class MapImages
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapImages](DndMcpAICsharpFun.Features.Maps.MapImages.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_MaxBytes"></a> MaxBytes

```csharp
public const int MaxBytes = 10485760
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_MaxPixels"></a> MaxPixels

```csharp
public const int MaxPixels = 40000000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_MaxSide"></a> MaxSide

```csharp
public const int MaxSide = 12000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_NotAPicture"></a> NotAPicture

```csharp
public const string NotAPicture = "That file is not a PNG, JPEG or WebP picture."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_ThumbSide"></a> ThumbSide

```csharp
public const int ThumbSide = 480
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_TooManyBytes"></a> TooManyBytes

```csharp
public const string TooManyBytes = "Keep the picture to 10 MB."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_TooManyPixels"></a> TooManyPixels

```csharp
public const string TooManyPixels = "That picture is too large. Keep it to 12,000 pixels a side and 40 megapixels."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapImages_ReadAsync_System_Byte___System_Threading_CancellationToken_"></a> ReadAsync\(byte\[\], CancellationToken\)

```csharp
public Task<PictureResult> ReadAsync(byte[] file, CancellationToken ct)
```

#### Parameters

`file` [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PictureResult](DndMcpAICsharpFun.Features.Maps.PictureResult.md)\>


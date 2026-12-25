# <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator"></a> Class MapGenerator

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

Draws one map at a time on the card that the chat model otherwise holds. Nothing is saved, and the description is
neither stored nor logged.

```csharp
public sealed class MapGenerator : IMapGenerator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapGenerator](DndMcpAICsharpFun.Features.Maps.Generation.MapGenerator.md)

#### Implements

[IMapGenerator](DndMcpAICsharpFun.Features.Maps.Generation.IMapGenerator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator__ctor_DndMcpAICsharpFun_Features_Maps_IMapService_DndMcpAICsharpFun_Features_Maps_Generation_ComfyUiClient_DndMcpAICsharpFun_Infrastructure_Ollama_GpuTurn_DndMcpAICsharpFun_Infrastructure_Ollama_IOllamaModels_DndMcpAICsharpFun_Features_Maps_MapImages_System_Func_System_Boolean__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Maps_MapOptions__System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator__"></a> MapGenerator\(IMapService, ComfyUiClient, GpuTurn, IOllamaModels, MapImages, Func<bool\>, IOptions<MapOptions\>, TimeProvider, ILogger<MapGenerator\>\)

Draws one map at a time on the card that the chat model otherwise holds. Nothing is saved, and the description is
neither stored nor logged.

```csharp
public MapGenerator(IMapService maps, ComfyUiClient comfy, GpuTurn turn, IOllamaModels ollama, MapImages images, Func<bool> evalRunning, IOptions<MapOptions> options, TimeProvider time, ILogger<MapGenerator> log)
```

#### Parameters

`maps` [IMapService](DndMcpAICsharpFun.Features.Maps.IMapService.md)

`comfy` [ComfyUiClient](DndMcpAICsharpFun.Features.Maps.Generation.ComfyUiClient.md)

`turn` [GpuTurn](DndMcpAICsharpFun.Infrastructure.Ollama.GpuTurn.md)

`ollama` [IOllamaModels](DndMcpAICsharpFun.Infrastructure.Ollama.IOllamaModels.md)

`images` [MapImages](DndMcpAICsharpFun.Features.Maps.MapImages.md)

`evalRunning` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[MapOptions](DndMcpAICsharpFun.Features.Maps.MapOptions.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[MapGenerator](DndMcpAICsharpFun.Features.Maps.Generation.MapGenerator.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_Busy"></a> Busy

```csharp
public const string Busy = "Another map is being made. Try again in a minute."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_DescriptionTooLong"></a> DescriptionTooLong

```csharp
public const string DescriptionTooLong = "Keep the description to 500 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_EvalRunning"></a> EvalRunning

```csharp
public const string EvalRunning = "A chat-quality eval is running. Try again when it is done."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_Failed"></a> Failed

```csharp
public const string Failed = "The map could not be made. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_MaxDescription"></a> MaxDescription

```csharp
public const int MaxDescription = 500
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_NoDescription"></a> NoDescription

```csharp
public const string NoDescription = "Describe the map first."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_ServerDown"></a> ServerDown

```csharp
public const string ServerDown = "The image server is not running, so no map can be made."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_Stopped"></a> Stopped

```csharp
public const string Stopped = "Stopped."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_TooSlow"></a> TooSlow

```csharp
public const string TooSlow = "The map took too long. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_Configured"></a> Configured

```csharp
public bool Configured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_MapGenerator_DrawAsync_System_Int64_DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_System_Threading_CancellationToken_"></a> DrawAsync\(long, MapRequest, CancellationToken\)

Never throws for a failed or stopped drawing; throws <code>LookOnlyException</code> in a look-only view.

```csharp
public Task<MapDrawing> DrawAsync(long userId, MapRequest request, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`request` [MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MapDrawing](DndMcpAICsharpFun.Features.Maps.Generation.MapDrawing.md)\>


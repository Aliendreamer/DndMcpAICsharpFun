# <a id="DndMcpAICsharpFun_Features_Maps_Generation_IMapGenerator"></a> Interface IMapGenerator

Namespace: [DndMcpAICsharpFun.Features.Maps.Generation](DndMcpAICsharpFun.Features.Maps.Generation.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IMapGenerator
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_IMapGenerator_Configured"></a> Configured

```csharp
bool Configured { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_Generation_IMapGenerator_DrawAsync_System_Int64_DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_System_Threading_CancellationToken_"></a> DrawAsync\(long, MapRequest, CancellationToken\)

Never throws for a failed or stopped drawing; throws <code>LookOnlyException</code> in a look-only view.

```csharp
Task<MapDrawing> DrawAsync(long userId, MapRequest request, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`request` [MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MapDrawing](DndMcpAICsharpFun.Features.Maps.Generation.MapDrawing.md)\>


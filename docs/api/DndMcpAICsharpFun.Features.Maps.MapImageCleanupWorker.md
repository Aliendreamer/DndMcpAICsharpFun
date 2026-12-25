# <a id="DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker"></a> Class MapImageCleanupWorker

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

Daily job: removes stored pictures older than seven days that no map names, such as those of a deleted map. When
the store or the rows cannot be read, it removes nothing.

```csharp
public sealed class MapImageCleanupWorker : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[MapImageCleanupWorker](DndMcpAICsharpFun.Features.Maps.MapImageCleanupWorker.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[BackgroundService.Dispose\(\)](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice.dispose), 
[BackgroundService.StartAsync\(CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice.startasync), 
[BackgroundService.StopAsync\(CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice.stopasync), 
[BackgroundService.ExecuteTask](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice.executetask), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker__ctor_DndMcpAICsharpFun_Features_Maps_IMapImageStore_DndMcpAICsharpFun_Features_Maps_MapLibraryRepository_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker__System_Nullable_System_TimeSpan__"></a> MapImageCleanupWorker\(IMapImageStore, MapLibraryRepository, DbSessionContext, TimeProvider, ILogger<MapImageCleanupWorker\>, TimeSpan?\)

Daily job: removes stored pictures older than seven days that no map names, such as those of a deleted map. When
the store or the rows cannot be read, it removes nothing.

```csharp
public MapImageCleanupWorker(IMapImageStore store, MapLibraryRepository maps, DbSessionContext session, TimeProvider clock, ILogger<MapImageCleanupWorker> log, TimeSpan? startDelay = null)
```

#### Parameters

`store` [IMapImageStore](DndMcpAICsharpFun.Features.Maps.IMapImageStore.md)

`maps` [MapLibraryRepository](DndMcpAICsharpFun.Features.Maps.MapLibraryRepository.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[MapImageCleanupWorker](DndMcpAICsharpFun.Features.Maps.MapImageCleanupWorker.md)\>

`startDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker_Passes"></a> Passes

How many passes have completed (a signal for tests).

```csharp
public int Passes { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

This method is called when the `IHostedService` starts. The implementation should return a task that represents
the lifetime of the long running operation(s) being performed.

```csharp
protected override Task ExecuteAsync(CancellationToken stoppingToken)
```

#### Parameters

`stoppingToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Triggered when `StopAsync` is called.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the long running operations.

#### Remarks

See <a href="https://learn.microsoft.com/dotnet/core/extensions/workers">Worker Services in .NET</a> for implementation guidelines.

### <a id="DndMcpAICsharpFun_Features_Maps_MapImageCleanupWorker_RunOnceAsync_System_Threading_CancellationToken_"></a> RunOnceAsync\(CancellationToken\)

```csharp
public Task RunOnceAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


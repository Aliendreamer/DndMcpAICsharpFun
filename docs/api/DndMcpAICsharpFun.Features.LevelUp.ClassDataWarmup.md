# <a id="DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup"></a> Class ClassDataWarmup

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Pre-loads the class data and option lists the creation page and the level-up engine read, so the first hero is not
built from a cold cache (a class lookup can take 30 s). It starts after the host is up, works a few loads at a time
at low priority, logs a failed item as a warning and goes on, stops at once when the host stops, and never throws.

```csharp
public sealed class ClassDataWarmup : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[ClassDataWarmup](DndMcpAICsharpFun.Features.LevelUp.ClassDataWarmup.md)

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

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup__System_Nullable_System_TimeSpan__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> ClassDataWarmup\(IServiceScopeFactory, ILogger<ClassDataWarmup\>, TimeSpan?, IFusionCache?\)

Pre-loads the class data and option lists the creation page and the level-up engine read, so the first hero is not
built from a cold cache (a class lookup can take 30 s). It starts after the host is up, works a few loads at a time
at low priority, logs a failed item as a warning and goes on, stops at once when the host stops, and never throws.

```csharp
public ClassDataWarmup(IServiceScopeFactory scopes, ILogger<ClassDataWarmup> log, TimeSpan? startDelay = null, IFusionCache? cache = null)
```

#### Parameters

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ClassDataWarmup](DndMcpAICsharpFun.Features.LevelUp.ClassDataWarmup.md)\>

`startDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

`cache` IFusionCache?

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup_Rewarm"></a> Rewarm\(\)

Loads everything again in the background, after a book change. Needs no signed-in user (like the start-up
run). One worker runs the passes one at a time; a call that arrives while a pass is going (or while the worker is
finishing) makes one more pass after it, which empties the cache first, so a pass that read old entities before
the change cannot leave them in the cache. Failures are logged, never thrown.

```csharp
public void Rewarm()
```

### <a id="DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup_WarmAsync_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_System_Threading_CancellationToken_"></a> WarmAsync\(IClassDataSource, CancellationToken\)

Every item is tried; a failure is logged and skipped. The requests are the ones the level-up engine
makes, with the same arguments (so the engine's first read of each is a cache hit).

```csharp
public Task WarmAsync(IClassDataSource data, CancellationToken ct)
```

#### Parameters

`data` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


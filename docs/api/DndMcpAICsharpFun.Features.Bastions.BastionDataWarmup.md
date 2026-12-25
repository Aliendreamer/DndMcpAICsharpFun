# <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataWarmup"></a> Class BastionDataWarmup

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Pre-loads the Bastion facilities and tables after the host is up, so the first Bastions page is not built from a cold
cache. Never blocks startup, logs a failure as a warning, stops at once when the host stops, and never throws.

```csharp
public sealed class BastionDataWarmup : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[BastionDataWarmup](DndMcpAICsharpFun.Features.Bastions.BastionDataWarmup.md)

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

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataWarmup__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Bastions_BastionDataWarmup__System_Nullable_System_TimeSpan__"></a> BastionDataWarmup\(IServiceScopeFactory, ILogger<BastionDataWarmup\>, TimeSpan?\)

Pre-loads the Bastion facilities and tables after the host is up, so the first Bastions page is not built from a cold
cache. Never blocks startup, logs a failure as a warning, stops at once when the host stops, and never throws.

```csharp
public BastionDataWarmup(IServiceScopeFactory scopes, ILogger<BastionDataWarmup> log, TimeSpan? startDelay = null)
```

#### Parameters

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BastionDataWarmup](DndMcpAICsharpFun.Features.Bastions.BastionDataWarmup.md)\>

`startDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataWarmup_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataWarmup_WarmAsync_DndMcpAICsharpFun_Features_Bastions_IBastionDataSource_System_Threading_CancellationToken_"></a> WarmAsync\(IBastionDataSource, CancellationToken\)

```csharp
public Task WarmAsync(IBastionDataSource data, CancellationToken ct)
```

#### Parameters

`data` [IBastionDataSource](DndMcpAICsharpFun.Features.Bastions.IBastionDataSource.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


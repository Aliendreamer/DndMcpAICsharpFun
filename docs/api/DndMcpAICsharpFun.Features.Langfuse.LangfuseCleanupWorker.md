# <a id="DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker"></a> Class LangfuseCleanupWorker

Namespace: [DndMcpAICsharpFun.Features.Langfuse](DndMcpAICsharpFun.Features.Langfuse.md)  
Assembly: DndMcpAICsharpFun.dll  

Daily job: deletes Langfuse traces older than <code>Langfuse:RetentionDays</code>. A failure is logged and the schedule goes on.

```csharp
public sealed class LangfuseCleanupWorker : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[LangfuseCleanupWorker](DndMcpAICsharpFun.Features.Langfuse.LangfuseCleanupWorker.md)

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

### <a id="DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Langfuse_LangfuseOptions__System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker__"></a> LangfuseCleanupWorker\(IServiceScopeFactory, IOptions<LangfuseOptions\>, TimeProvider, ILogger<LangfuseCleanupWorker\>\)

Daily job: deletes Langfuse traces older than <code>Langfuse:RetentionDays</code>. A failure is logged and the schedule goes on.

```csharp
public LangfuseCleanupWorker(IServiceScopeFactory scopes, IOptions<LangfuseOptions> options, TimeProvider clock, ILogger<LangfuseCleanupWorker> log)
```

#### Parameters

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[LangfuseOptions](DndMcpAICsharpFun.Infrastructure.Langfuse.LangfuseOptions.md)\>

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LangfuseCleanupWorker](DndMcpAICsharpFun.Features.Langfuse.LangfuseCleanupWorker.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker_Passes"></a> Passes

How many passes have finished, failed or not (a signal for tests).

```csharp
public int Passes { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Langfuse_LangfuseCleanupWorker_RunOnceAsync_System_Threading_CancellationToken_"></a> RunOnceAsync\(CancellationToken\)

One pass: delete everything older than now minus the retention.

```csharp
public Task RunOnceAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


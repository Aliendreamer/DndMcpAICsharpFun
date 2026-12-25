# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageHealthCheck"></a> Class FivetoolsCoverageHealthCheck

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Startup guard (Task 6, surface c): warns (non-fatal) for every registered official book (has a
<code>FivetoolsSourceKey</code>) whose `FivetoolsCoverageService` coverage against 5etools is
below 100% — mirrors `ScopeHealthCheck`'s shape. Never blocks startup; a
failure to run the check itself (e.g. a book's 5etools/canonical files unreadable) is logged at
Warning and startup proceeds. Silent for a book already at (or vacuously above, i.e. nothing to
cover) 100%.

`IIngestionTracker` and `FivetoolsCoverageService` are resolved from a
per-`StartAsync` DI scope (mirrors `ScopeHealthCheck` /
`IngestionQueueWorker`) since the tracker is Scoped.

```csharp
public sealed class FivetoolsCoverageHealthCheck : IHostedService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsCoverageHealthCheck](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageHealthCheck.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageHealthCheck__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageHealthCheck__"></a> FivetoolsCoverageHealthCheck\(IServiceScopeFactory, ILogger<FivetoolsCoverageHealthCheck\>\)

Startup guard (Task 6, surface c): warns (non-fatal) for every registered official book (has a
<code>FivetoolsSourceKey</code>) whose `FivetoolsCoverageService` coverage against 5etools is
below 100% — mirrors `ScopeHealthCheck`'s shape. Never blocks startup; a
failure to run the check itself (e.g. a book's 5etools/canonical files unreadable) is logged at
Warning and startup proceeds. Silent for a book already at (or vacuously above, i.e. nothing to
cover) 100%.

`IIngestionTracker` and `FivetoolsCoverageService` are resolved from a
per-`StartAsync` DI scope (mirrors `ScopeHealthCheck` /
`IngestionQueueWorker`) since the tracker is Scoped.

```csharp
public FivetoolsCoverageHealthCheck(IServiceScopeFactory scopeFactory, ILogger<FivetoolsCoverageHealthCheck> logger)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FivetoolsCoverageHealthCheck](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageHealthCheck.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageHealthCheck_StartAsync_System_Threading_CancellationToken_"></a> StartAsync\(CancellationToken\)

Triggered when the application host is ready to start the service.

```csharp
public Task StartAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the start process has been aborted.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Start operation.

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageHealthCheck_StopAsync_System_Threading_CancellationToken_"></a> StopAsync\(CancellationToken\)

Triggered when the application host is performing a graceful shutdown.

```csharp
public Task StopAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the shutdown process should no longer be graceful.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Stop operation.


# <a id="DndMcpAICsharpFun_Features_Retrieval_ScopeHealthCheck"></a> Class ScopeHealthCheck

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Startup guard: warns (non-fatal) when a scoped retrieval key — `Keys`,
`Keys`, or any `AllScopeKeys` — has zero
blocks in <code>dnd_blocks</code>. Scoped retrieval silently returns nothing for such a key (e.g. the
DMG-never-ingested gap that motivated this check), so this makes the gap visible in logs at
startup instead of surfacing as an empty answer at query time.

`IVectorStoreService` is scoped, but hosted services are singletons, so a DI scope is
created per `StartAsync` call to resolve it (mirrors `IngestionQueueWorker`).
Never throws — a failure to run the check itself (e.g. Qdrant unreachable) is logged at Warning
and startup proceeds.

```csharp
public sealed class ScopeHealthCheck : IHostedService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ScopeHealthCheck](DndMcpAICsharpFun.Features.Retrieval.ScopeHealthCheck.md)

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

### <a id="DndMcpAICsharpFun_Features_Retrieval_ScopeHealthCheck__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Retrieval_ScopeHealthCheck__"></a> ScopeHealthCheck\(IServiceScopeFactory, ILogger<ScopeHealthCheck\>\)

Startup guard: warns (non-fatal) when a scoped retrieval key — `Keys`,
`Keys`, or any `AllScopeKeys` — has zero
blocks in <code>dnd_blocks</code>. Scoped retrieval silently returns nothing for such a key (e.g. the
DMG-never-ingested gap that motivated this check), so this makes the gap visible in logs at
startup instead of surfacing as an empty answer at query time.

`IVectorStoreService` is scoped, but hosted services are singletons, so a DI scope is
created per `StartAsync` call to resolve it (mirrors `IngestionQueueWorker`).
Never throws — a failure to run the check itself (e.g. Qdrant unreachable) is logged at Warning
and startup proceeds.

```csharp
public ScopeHealthCheck(IServiceScopeFactory scopeFactory, ILogger<ScopeHealthCheck> logger)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ScopeHealthCheck](DndMcpAICsharpFun.Features.Retrieval.ScopeHealthCheck.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_ScopeHealthCheck_StartAsync_System_Threading_CancellationToken_"></a> StartAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Retrieval_ScopeHealthCheck_StopAsync_System_Threading_CancellationToken_"></a> StopAsync\(CancellationToken\)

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


# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue"></a> Class ProgrammaticExtractionQueue

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Own channel and in-flight guard, deliberately separate from `IngestionQueueWorker` (runs take hours).

```csharp
public sealed class ProgrammaticExtractionQueue : BackgroundService, IHostedService, IDisposable, IProgrammaticExtractionQueue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[ProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable), 
[IProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionQueue.md)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue__"></a> ProgrammaticExtractionQueue\(IServiceScopeFactory, BookJobTracker, ILogger<ProgrammaticExtractionQueue\>\)

Own channel and in-flight guard, deliberately separate from `IngestionQueueWorker` (runs take hours).

```csharp
public ProgrammaticExtractionQueue(IServiceScopeFactory scopeFactory, BookJobTracker jobs, ILogger<ProgrammaticExtractionQueue> logger)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionQueue.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue_IsBusy_System_Int32_"></a> IsBusy\(int\)

Whether the book is queued or being extracted.

```csharp
public bool IsBusy(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionQueue_TryEnqueue_System_Int32_"></a> TryEnqueue\(int\)

Enqueues a programmatic extraction; false when that book is already queued or running.

```csharp
public bool TryEnqueue(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)


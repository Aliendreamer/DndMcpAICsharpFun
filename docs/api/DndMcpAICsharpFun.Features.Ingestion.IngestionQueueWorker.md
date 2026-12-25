# <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker"></a> Class IngestionQueueWorker

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class IngestionQueueWorker : BackgroundService, IHostedService, IDisposable, IIngestionQueue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[IngestionQueueWorker](DndMcpAICsharpFun.Features.Ingestion.IngestionQueueWorker.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable), 
[IIngestionQueue](DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue.md)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker__ctor_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker__"></a> IngestionQueueWorker\(IServiceScopeFactory, BookJobTracker, ILogger<IngestionQueueWorker\>\)

```csharp
public IngestionQueueWorker(IServiceScopeFactory scopeFactory, BookJobTracker jobs, ILogger<IngestionQueueWorker> logger)
```

#### Parameters

`scopeFactory` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[IngestionQueueWorker](DndMcpAICsharpFun.Features.Ingestion.IngestionQueueWorker.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker_IsBusy_System_Int32_"></a> IsBusy\(int\)

Whether the book is enqueued or being processed.

```csharp
public bool IsBusy(int bookId)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Ingestion_IngestionQueueWorker_TryEnqueue_DndMcpAICsharpFun_Features_Ingestion_IngestionWorkItem_"></a> TryEnqueue\(IngestionWorkItem\)

Enqueues <code class="paramref">item</code> for background processing. Returns <code>false</code> (without
enqueueing) when the same `BookId` is already enqueued or
currently being processed — callers should treat this as a duplicate-request conflict.

```csharp
public bool TryEnqueue(IngestionWorkItem item)
```

#### Parameters

`item` [IngestionWorkItem](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkItem.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)


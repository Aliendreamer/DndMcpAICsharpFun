# <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexWorker"></a> Class ReviewReindexWorker

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ReviewReindexWorker : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[ReviewReindexWorker](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexWorker.md)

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

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexWorker__ctor_DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexQueue_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexWorker__"></a> ReviewReindexWorker\(ReviewReindexQueue, IServiceScopeFactory, CanonicalBookLocks, BookJobTracker, ILogger<ReviewReindexWorker\>\)

```csharp
public ReviewReindexWorker(ReviewReindexQueue queue, IServiceScopeFactory scopes, CanonicalBookLocks locks, BookJobTracker jobs, ILogger<ReviewReindexWorker> logger)
```

#### Parameters

`queue` [ReviewReindexQueue](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexQueue.md)

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ReviewReindexWorker](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexWorker.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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


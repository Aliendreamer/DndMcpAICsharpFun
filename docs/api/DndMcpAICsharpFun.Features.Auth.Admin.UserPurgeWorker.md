# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker"></a> Class UserPurgeWorker

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Daily job: purges every soft-deleted user whose purge date has passed. One failure never stops the rest.

```csharp
public sealed class UserPurgeWorker : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[UserPurgeWorker](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeWorker.md)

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

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker__ctor_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker__System_Nullable_System_TimeSpan__"></a> UserPurgeWorker\(UserRepository, UserPurgeService, TimeProvider, ILogger<UserPurgeWorker\>, TimeSpan?\)

Daily job: purges every soft-deleted user whose purge date has passed. One failure never stops the rest.

```csharp
public UserPurgeWorker(UserRepository users, UserPurgeService purge, TimeProvider clock, ILogger<UserPurgeWorker> log, TimeSpan? startDelay = null)
```

#### Parameters

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`purge` [UserPurgeService](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeService.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[UserPurgeWorker](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeWorker.md)\>

`startDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker_Passes"></a> Passes

How many passes have completed (a signal for tests).

```csharp
public int Passes { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeWorker_RunOnceAsync_System_Threading_CancellationToken_"></a> RunOnceAsync\(CancellationToken\)

One pass over the users that are due now.

```csharp
public Task RunOnceAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


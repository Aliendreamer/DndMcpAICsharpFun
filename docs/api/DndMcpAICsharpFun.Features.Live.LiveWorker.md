# <a id="DndMcpAICsharpFun_Features_Live_LiveWorker"></a> Class LiveWorker

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Delivers the queued announcements in order, takes connections out of a campaign that their user can no longer see
(failing closed when the check itself fails), and closes connections of disabled or deleted users.
A failure in one message or one connection never stops the loops.

```csharp
public sealed class LiveWorker : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[LiveWorker](DndMcpAICsharpFun.Features.Live.LiveWorker.md)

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

### <a id="DndMcpAICsharpFun_Features_Live_LiveWorker__ctor_DndMcpAICsharpFun_Features_Live_LiveAnnouncer_DndMcpAICsharpFun_Features_Live_LiveConnections_Microsoft_AspNetCore_SignalR_IHubContext_DndMcpAICsharpFun_Features_Live_LiveHub__DndMcpAICsharpFun_Features_Live_ILiveAccessCheck_DndMcpAICsharpFun_Features_Auth_UserStatusCache_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_DndMcpAICsharpFun_Features_Combat_Live_ITableNotifier_DndMcpAICsharpFun_Features_Live_CampaignPresence_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Live_LiveWorker__"></a> LiveWorker\(LiveAnnouncer, LiveConnections, IHubContext<LiveHub\>, ILiveAccessCheck, UserStatusCache, AdminRoleMembers, UserRepository, ViewAsRepository, ITableNotifier, CampaignPresence, TimeProvider, ILogger<LiveWorker\>\)

Delivers the queued announcements in order, takes connections out of a campaign that their user can no longer see
(failing closed when the check itself fails), and closes connections of disabled or deleted users.
A failure in one message or one connection never stops the loops.

```csharp
public LiveWorker(LiveAnnouncer announcer, LiveConnections connections, IHubContext<LiveHub> hub, ILiveAccessCheck access, UserStatusCache status, AdminRoleMembers admins, UserRepository users, ViewAsRepository views, ITableNotifier tables, CampaignPresence presence, TimeProvider time, ILogger<LiveWorker> log)
```

#### Parameters

`announcer` [LiveAnnouncer](DndMcpAICsharpFun.Features.Live.LiveAnnouncer.md)

`connections` [LiveConnections](DndMcpAICsharpFun.Features.Live.LiveConnections.md)

`hub` [IHubContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.ihubcontext\-1)<[LiveHub](DndMcpAICsharpFun.Features.Live.LiveHub.md)\>

`access` [ILiveAccessCheck](DndMcpAICsharpFun.Features.Live.ILiveAccessCheck.md)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`admins` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`tables` [ITableNotifier](DndMcpAICsharpFun.Features.Combat.Live.ITableNotifier.md)

`presence` [CampaignPresence](DndMcpAICsharpFun.Features.Live.CampaignPresence.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LiveWorker](DndMcpAICsharpFun.Features.Live.LiveWorker.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Live_LiveWorker_SweepInterval"></a> SweepInterval

```csharp
public static readonly TimeSpan SweepInterval
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveWorker_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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


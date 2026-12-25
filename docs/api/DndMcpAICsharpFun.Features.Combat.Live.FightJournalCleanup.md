# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournalCleanup"></a> Class FightJournalCleanup

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Once, after the actor system is up and without holding the start: removes the journal and snapshots of fights that are
over (their row is missing or not Active), left behind when the app died before an ended fight was purged or a
campaign was deleted while no actor ran. Only <code>fight-{id}</code> ids are looked at, and a fight with an Active row is
never touched. A failure is logged and the next start tries again.

```csharp
public sealed class FightJournalCleanup : BackgroundService, IHostedService, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BackgroundService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.backgroundservice) ← 
[FightJournalCleanup](DndMcpAICsharpFun.Features.Combat.Live.FightJournalCleanup.md)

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

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournalCleanup__ctor_System_IServiceProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Combat_Live_FightJournalCleanup__"></a> FightJournalCleanup\(IServiceProvider, ILogger<FightJournalCleanup\>\)

Once, after the actor system is up and without holding the start: removes the journal and snapshots of fights that are
over (their row is missing or not Active), left behind when the app died before an ended fight was purged or a
campaign was deleted while no actor ran. Only <code>fight-{id}</code> ids are looked at, and a fight with an Active row is
never touched. A failure is logged and the next start tries again.

```csharp
public FightJournalCleanup(IServiceProvider sp, ILogger<FightJournalCleanup> log)
```

#### Parameters

`sp` [IServiceProvider](https://learn.microsoft.com/dotnet/api/system.iserviceprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FightJournalCleanup](DndMcpAICsharpFun.Features.Combat.Live.FightJournalCleanup.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournalCleanup_ExecuteAsync_System_Threading_CancellationToken_"></a> ExecuteAsync\(CancellationToken\)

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


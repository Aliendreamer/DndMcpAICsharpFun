# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSystemHealthCheck"></a> Class FightSystemHealthCheck

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Asks the table actors for a sign of life. No fight is started, read or changed by it.

```csharp
public sealed class FightSystemHealthCheck : IHealthCheck
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightSystemHealthCheck](DndMcpAICsharpFun.Features.Combat.Live.FightSystemHealthCheck.md)

#### Implements

[IHealthCheck](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.healthchecks.ihealthcheck)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSystemHealthCheck__ctor_Akka_Hosting_IRequiredActor_DndMcpAICsharpFun_Features_Combat_Live_TablesActor__DndMcpAICsharpFun_Features_Combat_Live_FightTimings_"></a> FightSystemHealthCheck\(IRequiredActor<TablesActor\>, FightTimings?\)

Asks the table actors for a sign of life. No fight is started, read or changed by it.

```csharp
public FightSystemHealthCheck(IRequiredActor<TablesActor> tables, FightTimings? timings = null)
```

#### Parameters

`tables` IRequiredActor<[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)\>

`timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightSystemHealthCheck_CheckHealthAsync_Microsoft_Extensions_Diagnostics_HealthChecks_HealthCheckContext_System_Threading_CancellationToken_"></a> CheckHealthAsync\(HealthCheckContext, CancellationToken\)

Runs the health check, returning the status of the component being checked.

```csharp
public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
```

#### Parameters

`context` [HealthCheckContext](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.healthchecks.healthcheckcontext)

A context object associated with the current execution.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

A `CancellationToken` that can be used to cancel the health check.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HealthCheckResult](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.healthchecks.healthcheckresult)\>

A `Task` that completes when the health check has finished, yielding the status of the component being checked.


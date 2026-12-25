# <a id="DndMcpAICsharpFun_Infrastructure_Health_PostgresHealthCheck"></a> Class PostgresHealthCheck

Namespace: [DndMcpAICsharpFun.Infrastructure.Health](DndMcpAICsharpFun.Infrastructure.Health.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class PostgresHealthCheck : IHealthCheck
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PostgresHealthCheck](DndMcpAICsharpFun.Infrastructure.Health.PostgresHealthCheck.md)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Health_PostgresHealthCheck__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__"></a> PostgresHealthCheck\(IDbContextFactory<AppDbContext\>\)

```csharp
public PostgresHealthCheck(IDbContextFactory<AppDbContext> factory)
```

#### Parameters

`factory` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Health_PostgresHealthCheck_CheckHealthAsync_Microsoft_Extensions_Diagnostics_HealthChecks_HealthCheckContext_System_Threading_CancellationToken_"></a> CheckHealthAsync\(HealthCheckContext, CancellationToken\)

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


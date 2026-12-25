# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantHealthCheck"></a> Class QdrantHealthCheck

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[ExcludeFromCodeCoverage]
public sealed class QdrantHealthCheck : IHealthCheck
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantHealthCheck](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantHealthCheck.md)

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

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantHealthCheck__ctor_Qdrant_Client_QdrantClient_"></a> QdrantHealthCheck\(QdrantClient\)

```csharp
public QdrantHealthCheck(QdrantClient client)
```

#### Parameters

`client` [QdrantClient](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/QdrantClient.cs)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantHealthCheck_CheckHealthAsync_Microsoft_Extensions_Diagnostics_HealthChecks_HealthCheckContext_System_Threading_CancellationToken_"></a> CheckHealthAsync\(HealthCheckContext, CancellationToken\)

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


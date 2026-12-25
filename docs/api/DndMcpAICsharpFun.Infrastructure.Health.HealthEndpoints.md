# <a id="DndMcpAICsharpFun_Infrastructure_Health_HealthEndpoints"></a> Class HealthEndpoints

Namespace: [DndMcpAICsharpFun.Infrastructure.Health](DndMcpAICsharpFun.Infrastructure.Health.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class HealthEndpoints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HealthEndpoints](DndMcpAICsharpFun.Infrastructure.Health.HealthEndpoints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Health_HealthEndpoints_CheckTimeout"></a> CheckTimeout

```csharp
public static readonly TimeSpan CheckTimeout
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Infrastructure_Health_HealthEndpoints_ReadyTag"></a> ReadyTag

```csharp
public const string ReadyTag = "ready"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Health_HealthEndpoints_AddDndHealthChecks_Microsoft_Extensions_DependencyInjection_IServiceCollection_"></a> AddDndHealthChecks\(IServiceCollection\)

```csharp
public static IHealthChecksBuilder AddDndHealthChecks(this IServiceCollection services)
```

#### Parameters

`services` [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

#### Returns

 [IHealthChecksBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihealthchecksbuilder)

### <a id="DndMcpAICsharpFun_Infrastructure_Health_HealthEndpoints_MapDndHealthEndpoints_Microsoft_AspNetCore_Routing_IEndpointRouteBuilder_"></a> MapDndHealthEndpoints\(IEndpointRouteBuilder\)

```csharp
public static IEndpointRouteBuilder MapDndHealthEndpoints(this IEndpointRouteBuilder app)
```

#### Parameters

`app` [IEndpointRouteBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder)

#### Returns

 [IEndpointRouteBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder)


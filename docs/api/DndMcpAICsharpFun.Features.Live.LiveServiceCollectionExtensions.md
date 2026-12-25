# <a id="DndMcpAICsharpFun_Features_Live_LiveServiceCollectionExtensions"></a> Class LiveServiceCollectionExtensions

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class LiveServiceCollectionExtensions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveServiceCollectionExtensions](DndMcpAICsharpFun.Features.Live.LiveServiceCollectionExtensions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Live_LiveServiceCollectionExtensions_HubPath"></a> HubPath

```csharp
public const string HubPath = "/hubs/live"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveServiceCollectionExtensions_AddLiveUpdates_Microsoft_Extensions_DependencyInjection_IServiceCollection_"></a> AddLiveUpdates\(IServiceCollection\)

```csharp
public static IServiceCollection AddLiveUpdates(this IServiceCollection services)
```

#### Parameters

`services` [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

#### Returns

 [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

### <a id="DndMcpAICsharpFun_Features_Live_LiveServiceCollectionExtensions_MapLiveUpdates_Microsoft_AspNetCore_Routing_IEndpointRouteBuilder_"></a> MapLiveUpdates\(IEndpointRouteBuilder\)

The hub itself. Signed-in users only; the guard middleware answers 401 and 403 before this is reached.

```csharp
public static IEndpointRouteBuilder MapLiveUpdates(this IEndpointRouteBuilder app)
```

#### Parameters

`app` [IEndpointRouteBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder)

#### Returns

 [IEndpointRouteBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder)

### <a id="DndMcpAICsharpFun_Features_Live_LiveServiceCollectionExtensions_UseLiveHubGuard_Microsoft_AspNetCore_Builder_IApplicationBuilder_"></a> UseLiveHubGuard\(IApplicationBuilder\)

```csharp
public static IApplicationBuilder UseLiveHubGuard(this IApplicationBuilder app)
```

#### Parameters

`app` [IApplicationBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.iapplicationbuilder)

#### Returns

 [IApplicationBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.iapplicationbuilder)


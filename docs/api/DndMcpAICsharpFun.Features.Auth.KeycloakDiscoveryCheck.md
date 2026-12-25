# <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck"></a> Class KeycloakDiscoveryCheck

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

On startup, asks the Keycloak realm for its discovery document and logs one warning when it cannot be reached.
The app still starts (the realm may come up later); it never throws and waits at most `Timeout`.

```csharp
public sealed class KeycloakDiscoveryCheck : IHostedService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[KeycloakDiscoveryCheck](DndMcpAICsharpFun.Features.Auth.KeycloakDiscoveryCheck.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck__ctor_System_Net_Http_IHttpClientFactory_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Auth_KeycloakOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck__"></a> KeycloakDiscoveryCheck\(IHttpClientFactory, IOptions<KeycloakOptions\>, ILogger<KeycloakDiscoveryCheck\>\)

On startup, asks the Keycloak realm for its discovery document and logs one warning when it cannot be reached.
The app still starts (the realm may come up later); it never throws and waits at most `Timeout`.

```csharp
public KeycloakDiscoveryCheck(IHttpClientFactory httpClientFactory, IOptions<KeycloakOptions> options, ILogger<KeycloakDiscoveryCheck> logger)
```

#### Parameters

`httpClientFactory` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[KeycloakOptions](DndMcpAICsharpFun.Features.Auth.KeycloakOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[KeycloakDiscoveryCheck](DndMcpAICsharpFun.Features.Auth.KeycloakDiscoveryCheck.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck_ClientName"></a> ClientName

```csharp
public const string ClientName = "keycloak-discovery"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck_Timeout"></a> Timeout

```csharp
public static readonly TimeSpan Timeout
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck_StartAsync_System_Threading_CancellationToken_"></a> StartAsync\(CancellationToken\)

Triggered when the application host is ready to start the service.

```csharp
public Task StartAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the start process has been aborted.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Start operation.

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakDiscoveryCheck_StopAsync_System_Threading_CancellationToken_"></a> StopAsync\(CancellationToken\)

Triggered when the application host is performing a graceful shutdown.

```csharp
public Task StopAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the shutdown process should no longer be graceful.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Stop operation.


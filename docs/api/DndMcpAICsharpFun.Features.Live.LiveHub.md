# <a id="DndMcpAICsharpFun_Features_Live_LiveHub"></a> Class LiveHub

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells open pages that a campaign changed. It offers no way to change data: only join and leave. Calls run as the
connection's user through `LiveHubFilter`.

```csharp
public sealed class LiveHub : Hub, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Hub](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub) ← 
[LiveHub](DndMcpAICsharpFun.Features.Live.LiveHub.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[Hub.OnConnectedAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.onconnectedasync), 
[Hub.OnDisconnectedAsync\(Exception?\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.ondisconnectedasync), 
[Hub.OnAuthenticationRefreshedAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.onauthenticationrefreshedasync), 
[Hub.Dispose\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.dispose\#microsoft\-aspnetcore\-signalr\-hub\-dispose), 
[Hub.Clients](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.clients), 
[Hub.Context](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.context), 
[Hub.Groups](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.hub.groups), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_LiveHub__ctor_DndMcpAICsharpFun_Features_Live_LiveConnections_DndMcpAICsharpFun_Features_Live_ILiveAccessCheck_DndMcpAICsharpFun_Features_Live_CampaignPresence_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Live_LiveHub__"></a> LiveHub\(LiveConnections, ILiveAccessCheck, CampaignPresence, ILogger<LiveHub\>\)

Tells open pages that a campaign changed. It offers no way to change data: only join and leave. Calls run as the
connection's user through `LiveHubFilter`.

```csharp
public LiveHub(LiveConnections connections, ILiveAccessCheck access, CampaignPresence presence, ILogger<LiveHub> log)
```

#### Parameters

`connections` [LiveConnections](DndMcpAICsharpFun.Features.Live.LiveConnections.md)

`access` [ILiveAccessCheck](DndMcpAICsharpFun.Features.Live.ILiveAccessCheck.md)

`presence` [CampaignPresence](DndMcpAICsharpFun.Features.Live.CampaignPresence.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LiveHub](DndMcpAICsharpFun.Features.Live.LiveHub.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveHub_JoinCampaign_System_Int64_"></a> JoinCampaign\(long\)

False when refused: no access, too many campaigns on this connection, or the check could not be made.

```csharp
public Task<bool> JoinCampaign(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Live_LiveHub_LeaveCampaign_System_Int64_"></a> LeaveCampaign\(long\)

```csharp
public Task LeaveCampaign(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Live_LiveHub_OnConnectedAsync"></a> OnConnectedAsync\(\)

Called when a new connection is established with the hub.

```csharp
public override Task OnConnectedAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous connect.

### <a id="DndMcpAICsharpFun_Features_Live_LiveHub_OnDisconnectedAsync_System_Exception_"></a> OnDisconnectedAsync\(Exception?\)

Called when a connection with the hub is terminated.

```csharp
public override Task OnDisconnectedAsync(Exception? exception)
```

#### Parameters

`exception` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous disconnect.


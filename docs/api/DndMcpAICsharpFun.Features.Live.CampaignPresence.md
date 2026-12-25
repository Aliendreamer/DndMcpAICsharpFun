# <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence"></a> Class CampaignPresence

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Who has a page of a campaign open. All that is kept is who the pages were told about, checked against the open
connections at each step, so that a reload does not turn a dot grey and a second tab says nothing new. A "View as"
connection is never online. Nothing is saved and nothing here touches the database.

```csharp
public sealed class CampaignPresence : IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignPresence](DndMcpAICsharpFun.Features.Live.CampaignPresence.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence__ctor_DndMcpAICsharpFun_Features_Live_LiveConnections_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Live_CampaignPresence__Microsoft_Extensions_Hosting_IHostApplicationLifetime_"></a> CampaignPresence\(LiveConnections, ILiveAnnouncer, TimeProvider, ILogger<CampaignPresence\>, IHostApplicationLifetime?\)

```csharp
public CampaignPresence(LiveConnections connections, ILiveAnnouncer live, TimeProvider time, ILogger<CampaignPresence> log, IHostApplicationLifetime? lifetime = null)
```

#### Parameters

`connections` [LiveConnections](DndMcpAICsharpFun.Features.Live.LiveConnections.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CampaignPresence](DndMcpAICsharpFun.Features.Live.CampaignPresence.md)\>

`lifetime` [IHostApplicationLifetime](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostapplicationlifetime)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence_Grace"></a> Grace

How long someone may be without a connection before the pages are told they went: a page reload.

```csharp
public static readonly TimeSpan Grace
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence_Arrived_System_Int64_System_Int64_"></a> Arrived\(long, long\)

A connection of the user joined the campaign.

```csharp
public void Arrived(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence_Gone_System_Int64_System_Int64_"></a> Gone\(long, long\)

A connection of the user left the campaign, or closed.

```csharp
public void Gone(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_CampaignPresence_Online_System_Int64_"></a> Online\(long\)

Whom the pages were told is online, also during the wait: a page that loads while someone reloads theirs
would else show them as gone, and nothing would correct it.

```csharp
public IReadOnlySet<long> Online(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>


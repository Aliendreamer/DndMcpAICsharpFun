# <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer"></a> Class LiveAnnouncer

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Writes to an unbounded queue that `LiveWorker` reads in order. No caller identity flows into the worker,
so a save by one user never runs a reload as that user.

```csharp
public sealed class LiveAnnouncer : ILiveAnnouncer
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveAnnouncer](DndMcpAICsharpFun.Features.Live.LiveAnnouncer.md)

#### Implements

[ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer__ctor_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Live_LiveAnnouncer__"></a> LiveAnnouncer\(ILogger<LiveAnnouncer\>?\)

Writes to an unbounded queue that `LiveWorker` reads in order. No caller identity flows into the worker,
so a save by one user never runs a reload as that user.

```csharp
public LiveAnnouncer(ILogger<LiveAnnouncer>? log = null)
```

#### Parameters

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[LiveAnnouncer](DndMcpAICsharpFun.Features.Live.LiveAnnouncer.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer_Reader"></a> Reader

```csharp
public ChannelReader<LiveMessage> Reader { get; }
```

#### Property Value

 [ChannelReader](https://learn.microsoft.com/dotnet/api/system.threading.channels.channelreader\-1)<[LiveMessage](DndMcpAICsharpFun.Features.Live.LiveMessage.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer_CampaignChanged_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_System_Nullable_System_Int64__"></a> CampaignChanged\(long, CampaignPart, long?\)

```csharp
public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

`itemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer_CampaignChangedFor_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_"></a> CampaignChangedFor\(long, long, CampaignPart\)

Something private to one user changed: only that user's pages of the campaign are told.

```csharp
public void CampaignChangedFor(long userId, long campaignId, CampaignPart part)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer_InvitesChanged_System_Int64_"></a> InvitesChanged\(long\)

```csharp
public void InvitesChanged(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_LiveAnnouncer_LookupFailed_System_String_System_Exception_"></a> LookupFailed\(string, Exception\)

A save needed an extra id for its announcement and could not read it. The save is unaffected and the page is simply
not told; this only leaves a trace. The default does nothing.

```csharp
public void LookupFailed(string what, Exception error)
```

#### Parameters

`what` [string](https://learn.microsoft.com/dotnet/api/system.string)

`error` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)


# <a id="DndMcpAICsharpFun_Features_Live_ILiveAnnouncer"></a> Interface ILiveAnnouncer

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Tells open pages that something changed. Call it after the save has committed. It never throws and never waits:
the message is queued and a background worker delivers it.

```csharp
public interface ILiveAnnouncer
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_CampaignChanged_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_System_Nullable_System_Int64__"></a> CampaignChanged\(long, CampaignPart, long?\)

```csharp
void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

`itemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_CampaignChangedFor_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_"></a> CampaignChangedFor\(long, long, CampaignPart\)

Something private to one user changed: only that user's pages of the campaign are told.

```csharp
void CampaignChangedFor(long userId, long campaignId, CampaignPart part)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

### <a id="DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_InvitesChanged_System_Int64_"></a> InvitesChanged\(long\)

```csharp
void InvitesChanged(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_LookupFailed_System_String_System_Exception_"></a> LookupFailed\(string, Exception\)

A save needed an extra id for its announcement and could not read it. The save is unaffected and the page is simply
not told; this only leaves a trace. The default does nothing.

```csharp
void LookupFailed(string what, Exception error)
```

#### Parameters

`what` [string](https://learn.microsoft.com/dotnet/api/system.string)

`error` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)


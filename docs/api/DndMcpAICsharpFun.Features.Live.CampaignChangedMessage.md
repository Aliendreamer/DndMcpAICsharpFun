# <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage"></a> Class CampaignChangedMessage

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

With <code class="paramref">ForUserId</code> it goes to that user's pages of the campaign only, else to everyone there.

```csharp
public sealed record CampaignChangedMessage : LiveMessage, IEquatable<LiveMessage>, IEquatable<CampaignChangedMessage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveMessage](DndMcpAICsharpFun.Features.Live.LiveMessage.md) ← 
[CampaignChangedMessage](DndMcpAICsharpFun.Features.Live.CampaignChangedMessage.md)

#### Implements

[IEquatable<LiveMessage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<CampaignChangedMessage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage__ctor_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_System_Nullable_System_Int64__System_Nullable_System_Int64__"></a> CampaignChangedMessage\(long, CampaignPart, long?, long?\)

With <code class="paramref">ForUserId</code> it goes to that user's pages of the campaign only, else to everyone there.

```csharp
public CampaignChangedMessage(long CampaignId, CampaignPart Part, long? ItemId, long? ForUserId = null)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

`ItemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ForUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage_ForUserId"></a> ForUserId

```csharp
public long? ForUserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage_ItemId"></a> ItemId

```csharp
public long? ItemId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Live_CampaignChangedMessage_Part"></a> Part

```csharp
public CampaignPart Part { get; init; }
```

#### Property Value

 [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)


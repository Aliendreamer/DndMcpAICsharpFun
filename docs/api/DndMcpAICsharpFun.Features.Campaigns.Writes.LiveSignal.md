# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal"></a> Class LiveSignal

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

Whom a saved write tells; `CampaignWriter` sends it after the commit.

```csharp
public abstract record LiveSignal : IEquatable<LiveSignal>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)

#### Implements

[IEquatable<LiveSignal\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal_Campaign_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_System_Nullable_System_Int64__"></a> Campaign\(long, CampaignPart, long?\)

```csharp
public static LiveSignal Campaign(long campaignId, CampaignPart part, long? itemId = null)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

`itemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

#### Returns

 [LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal_CampaignFor_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Live_CampaignPart_"></a> CampaignFor\(long, long, CampaignPart\)

Something private to <code class="paramref">userId</code> changed, a note: nobody else is told.

```csharp
public static LiveSignal CampaignFor(long userId, long campaignId, CampaignPart part)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)

#### Returns

 [LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal_Invites_System_Int64_"></a> Invites\(long\)

```csharp
public static LiveSignal Invites(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_LiveSignal_None_System_String_"></a> None\(string\)

The write tells nobody; <code class="paramref">reason</code> says why, for whoever reads the code.

```csharp
public static IReadOnlyList<LiveSignal> None(string reason)
```

#### Parameters

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)\>


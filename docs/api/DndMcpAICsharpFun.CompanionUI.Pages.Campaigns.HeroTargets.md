# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets"></a> Class HeroTargets

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaigns a hero may be moved or copied into. One without a free place for a hero is listed with the reason; one
where the user can't bring a hero at all is left out.

```csharp
public sealed record HeroTargets : IEquatable<HeroTargets>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroTargets](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroTargets.md)

#### Implements

[IEquatable<HeroTargets\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_CampaignSummary__System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_String__"></a> HeroTargets\(IReadOnlyList<CampaignSummary\>, IReadOnlyDictionary<long, string\>\)

The campaigns a hero may be moved or copied into. One without a free place for a hero is listed with the reason; one
where the user can't bring a hero at all is left out.

```csharp
public HeroTargets(IReadOnlyList<CampaignSummary> Campaigns, IReadOnlyDictionary<long, string> Reasons)
```

#### Parameters

`Campaigns` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>

`Reasons` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets_None"></a> None

```csharp
public static readonly HeroTargets None
```

#### Field Value

 [HeroTargets](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroTargets.md)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets_Campaigns"></a> Campaigns

```csharp
public IReadOnlyList<CampaignSummary> Campaigns { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets_Reasons"></a> Reasons

```csharp
public IReadOnlyDictionary<long, string> Reasons { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets_ReadAsync_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_CampaignSummary__System_Threading_CancellationToken_"></a> ReadAsync\(ICampaignDetailSource, IReadOnlyList<CampaignSummary\>, CancellationToken\)

```csharp
public static Task<HeroTargets> ReadAsync(ICampaignDetailSource source, IReadOnlyList<CampaignSummary> candidates, CancellationToken ct)
```

#### Parameters

`source` [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

`candidates` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroTargets](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroTargets.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroTargets_Reason_System_Int64_"></a> Reason\(long\)

```csharp
public string? Reason(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?


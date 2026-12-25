# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm"></a> Class HeroCopyForm

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

"Copy to campaign" on the page of an own hero: which campaign, which saved version and what name. Made anew each time
it is opened.

```csharp
public sealed class HeroCopyForm
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroCopyForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroCopyForm.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_System_Int64_"></a> HeroCopyForm\(ICampaignDetailSource, long\)

"Copy to campaign" on the page of an own hero: which campaign, which saved version and what name. Made anew each time
it is opened.

```csharp
public HeroCopyForm(ICampaignDetailSource source, long userId)
```

#### Parameters

`source` [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_FailureNotice"></a> FailureNotice

```csharp
public const string FailureNotice = "The hero couldn't be copied. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_FreshText"></a> FreshText

```csharp
public const string FreshText = "The copy starts fresh: full HP, all slots and Hit Dice, no exhaustion. This hero stays as it is."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_ListFailedText"></a> ListFailedText

```csharp
public const string ListFailedText = "Your campaigns couldn't be read. Close this and try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_NameMax"></a> NameMax

```csharp
public const int NameMax = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_Ready"></a> Ready

```csharp
public bool Ready { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_SnapshotId"></a> SnapshotId

```csharp
public long SnapshotId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_Targets"></a> Targets

Null while they are being read.

```csharp
public IReadOnlyList<CampaignSummary>? Targets { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_CopyAsync_System_Threading_CancellationToken_"></a> CopyAsync\(CancellationToken\)

```csharp
public Task<HeroCopyResult> CopyAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_LoadAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> LoadAsync\(DndVersion, long?, CancellationToken\)

The user's campaigns of the hero's edition they may bring a hero into, without the one it is in.

```csharp
public Task LoadAsync(DndVersion edition, long? inCampaign, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`inCampaign` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_Message_DndMcpAICsharpFun_Features_Campaigns_HeroCopyRefusal_"></a> Message\(HeroCopyRefusal\)

```csharp
public static string Message(HeroCopyRefusal refusal)
```

#### Parameters

`refusal` [HeroCopyRefusal](DndMcpAICsharpFun.Features.Campaigns.HeroCopyRefusal.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_Reason_System_Int64_"></a> Reason\(long\)

Why the campaign can't be picked; null when it can.

```csharp
public string? Reason(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroCopyForm_VersionText_DndMcpAICsharpFun_Domain_HeroSnapshotMeta_"></a> VersionText\(HeroSnapshotMeta\)

A saved version in the list: "Level 5 · After the crypt · 2026-12-20".

```csharp
public static string VersionText(HeroSnapshotMeta version)
```

#### Parameters

`version` [HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)


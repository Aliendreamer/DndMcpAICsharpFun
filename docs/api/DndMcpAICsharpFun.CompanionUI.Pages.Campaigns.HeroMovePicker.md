# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker"></a> Class HeroMovePicker

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The move-in list on a practice hero's page: the user's own campaigns of the hero's edition where they may bring a hero.

```csharp
public sealed class HeroMovePicker
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroMovePicker](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroMovePicker.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_Microsoft_Extensions_Logging_ILogger_"></a> HeroMovePicker\(ICampaignDetailSource, long, DndVersion, ILogger?\)

The move-in list on a practice hero's page: the user's own campaigns of the hero's edition where they may bring a hero.

```csharp
public HeroMovePicker(ICampaignDetailSource source, long userId, DndVersion edition, ILogger? logger = null)
```

#### Parameters

`source` [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)?

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_FailureNotice"></a> FailureNotice

```csharp
public const string FailureNotice = "The hero couldn't be moved. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_Notice"></a> Notice

```csharp
public string? Notice { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_SelectedId"></a> SelectedId

```csharp
public long SelectedId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_Targets"></a> Targets

```csharp
public IReadOnlyList<CampaignSummary> Targets { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignSummary](DndMcpAICsharpFun.Domain.CampaignSummary.md)\>

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_LoadAsync_System_Threading_CancellationToken_"></a> LoadAsync\(CancellationToken\)

```csharp
public Task LoadAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_Message_DndMcpAICsharpFun_Features_Campaigns_MoveResult_"></a> Message\(MoveResult\)

```csharp
public static string Message(MoveResult result)
```

#### Parameters

`result` [MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_MoveAsync_System_Int64_System_Threading_CancellationToken_"></a> MoveAsync\(long, CancellationToken\)

True when the hero moved into the selected campaign.

```csharp
public Task<bool> MoveAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroMovePicker_Reason_System_Int64_"></a> Reason\(long\)

Why the campaign can't be picked; null when it can.

```csharp
public string? Reason(long campaignId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?


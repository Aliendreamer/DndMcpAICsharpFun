# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel"></a> Class PartyTabModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The Party tab: whether the reader may add or change their hero, their own request, the requests a DM answers, and the
picker. It lives as long as the campaign page, so a live reload or a look at another tab loses nothing. Its methods
run only from component callbacks: the database user exists only there.

```csharp
public sealed class PartyTabModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyTabModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.PartyTabModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_ICampaignDetailSource_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> PartyTabModel\(ICampaignDetailSource, long, ILogger?\)

The Party tab: whether the reader may add or change their hero, their own request, the requests a DM answers, and the
picker. It lives as long as the campaign page, so a live reload or a look at another tab loses nothing. Its methods
run only from component callbacks: the database user exists only there.

```csharp
public PartyTabModel(ICampaignDetailSource source, long userId, ILogger? logger = null)
```

#### Parameters

`source` [ICampaignDetailSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.ICampaignDetailSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)?

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_ListFailedText"></a> ListFailedText

```csharp
public const string ListFailedText = "Your heroes couldn't be read. Try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_UnreadText"></a> UnreadText

```csharp
public const string UnreadText = "Your choices couldn't be read. Reload the page."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Act"></a> Act

```csharp
public UiAction Act { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Active"></a> Active

```csharp
public IReadOnlyList<Hero> Active { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Choices"></a> Choices

```csharp
public IReadOnlyList<Hero> Choices { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Former"></a> Former

```csharp
public IReadOnlyList<Hero> Former { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Heroes"></a> Heroes

```csharp
public IReadOnlyList<Hero> Heroes { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Last"></a> Last

How the last pick ended.

```csharp
public HeroChangeResult? Last { get; }
```

#### Property Value

 [HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Own"></a> Own

```csharp
public OwnHeroRequest? Own { get; }
```

#### Property Value

 [OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Picked"></a> Picked

```csharp
public long Picked { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_PickerOpen"></a> PickerOpen

```csharp
public bool PickerOpen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Place"></a> Place

```csharp
public HeroPlace Place { get; }
```

#### Property Value

 [HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Refused"></a> Refused

```csharp
public OwnHeroRequest? Refused { get; }
```

#### Property Value

 [OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Requests"></a> Requests

```csharp
public IReadOnlyList<HeroRequestView> Requests { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_RunsCampaign"></a> RunsCampaign

```csharp
public bool RunsCampaign { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_ShowAdd"></a> ShowAdd

```csharp
public bool ShowAdd { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_ShowAfterFight"></a> ShowAfterFight

```csharp
public bool ShowAfterFight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_ShowChange"></a> ShowChange

```csharp
public bool ShowChange { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Unread"></a> Unread

The first read failed, so nothing is offered.

```csharp
public bool Unread { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_Waiting"></a> Waiting

```csharp
public OwnHeroRequest? Waiting { get; }
```

#### Property Value

 [OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_AnswerAsync_DndMcpAICsharpFun_Features_Campaigns_HeroRequestView_System_Boolean_System_Threading_CancellationToken_"></a> AnswerAsync\(HeroRequestView, bool, CancellationToken\)

The DM's answer, about the hero the DM was shown.

```csharp
public Task AnswerAsync(HeroRequestView request, bool allow, CancellationToken ct)
```

#### Parameters

`request` [HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)

`allow` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_CanPlayAgain_DndMcpAICsharpFun_Domain_Hero_"></a> CanPlayAgain\(Hero\)

```csharp
public bool CanPlayAgain(Hero hero)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_CancelRequestAsync_System_Threading_CancellationToken_"></a> CancelRequestAsync\(CancellationToken\)

Drops the own request: "Cancel" on a waiting one, "OK" on a refused one.

```csharp
public Task CancelRequestAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_ClosePicker"></a> ClosePicker\(\)

```csharp
public void ClosePicker()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_LoadAsync_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Hero__System_Threading_CancellationToken_System_Boolean_"></a> LoadAsync\(CampaignAccessInfo, IReadOnlyList<Hero\>, CancellationToken, bool\)

Reads what the tab offers, for the campaign's heroes as the page just read them. An open picker and its choice
stay. <code class="paramref">quiet</code> is for a reload: a failure is logged and keeps what is shown.

```csharp
public Task LoadAsync(CampaignAccessInfo access, IReadOnlyList<Hero> heroes, CancellationToken ct, bool quiet = false)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

`heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`quiet` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_OpenPickerAsync_System_Threading_CancellationToken_"></a> OpenPickerAsync\(CancellationToken\)

```csharp
public Task OpenPickerAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_PlayAgainAsync_System_Int64_System_Threading_CancellationToken_"></a> PlayAgainAsync\(long, CancellationToken\)

```csharp
public Task PlayAgainAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_SubmitAsync_System_Threading_CancellationToken_"></a> SubmitAsync\(CancellationToken\)

Brings the picked hero, or asks the DM to; true when that was taken.

```csharp
public Task<bool> SubmitAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_PartyTabModel_TakeFight_System_Boolean_"></a> TakeFight\(bool\)

Whether a fight of the campaign runs, as the page just read it.

```csharp
public void TakeFight(bool runs)
```

#### Parameters

`runs` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)


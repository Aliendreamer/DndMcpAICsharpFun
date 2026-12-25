# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel"></a> Class HeroPageModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The hero shown, what is shown beside it and what the reader may do with it. Its methods run only from component
callbacks: the database user exists only there.

```csharp
public sealed class HeroPageModel : HeroNowModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md) ← 
[HeroPageModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageModel.md)

#### Inherited Members

[HeroNowModel.Now](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_Now), 
[HeroNowModel.NowFailed](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_NowFailed), 
[HeroNowModel.NowRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_NowRead), 
[HeroNowModel.Amount](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_Amount), 
[HeroNowModel.NowAction](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_NowAction), 
[HeroNowModel.CanChangeNow](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CanChangeNow), 
[HeroNowModel.InFight](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_InFight), 
[HeroNowModel.CanChangeBelongings](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CanChangeBelongings), 
[HeroNowModel.GameTableHref](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_GameTableHref), 
[HeroNowModel.MarkAction](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_MarkAction), 
[HeroNowModel.IsDead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_IsDead), 
[HeroNowModel.FightRuns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_FightRuns), 
[HeroNowModel.CanMark](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CanMark), 
[HeroNowModel.MarkBlocked](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_MarkBlocked), 
[HeroNowModel.MarkAsked](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_MarkAsked), 
[HeroNowModel.AskMarkDead\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_AskMarkDead), 
[HeroNowModel.CancelMark\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CancelMark), 
[HeroNowModel.MarkDeadAsync\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_MarkDeadAsync), 
[HeroNowModel.MarkAliveAsync\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_MarkAliveAsync), 
[HeroNowModel.ChangeHpAsync\(Func<int, HeroStep\>\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_ChangeHpAsync\_System\_Func\_System\_Int32\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_\_), 
[HeroNowModel.StepAsync\(HeroStep\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_StepAsync\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_), 
[HeroNowModel.CanSeeCoins](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CanSeeCoins), 
[HeroNowModel.CoinAmount](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CoinAmount), 
[HeroNowModel.CoinKind](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CoinKind), 
[HeroNowModel.AddCoinsAsync\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_AddCoinsAsync), 
[HeroNowModel.TakeCoinsAsync\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_TakeCoinsAsync), 
[HeroNowModel.CanSetConditions](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CanSetConditions), 
[HeroNowModel.ConditionMenuOpen](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_ConditionMenuOpen), 
[HeroNowModel.ToggleConditionMenu\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_ToggleConditionMenu), 
[HeroNowModel.ToggleConditionAsync\(Condition\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_ToggleConditionAsync\_DndMcpAICsharpFun\_Features\_Combat\_Condition\_), 
[HeroNowModel.CounterAction](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CounterAction), 
[HeroNowModel.CounterForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CounterForm), 
[HeroNowModel.EditedCounterGone](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_EditedCounterGone), 
[HeroNowModel.RemoveAsked](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_RemoveAsked), 
[HeroNowModel.UseAmount\(string\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_UseAmount\_System\_String\_), 
[HeroNowModel.TypeUseAmount\(string, string\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_TypeUseAmount\_System\_String\_System\_String\_), 
[HeroNowModel.SpendUseAsync\(HeroCounter\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_SpendUseAsync\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroCounter\_), 
[HeroNowModel.RestoreUseAsync\(HeroCounter\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_RestoreUseAsync\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroCounter\_), 
[HeroNowModel.OpenCounterForm\(string\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_OpenCounterForm\_System\_String\_), 
[HeroNowModel.EditCounter\(HeroCounter\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_EditCounter\_DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroCounter\_), 
[HeroNowModel.CloseCounterForm\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CloseCounterForm), 
[HeroNowModel.SaveCounterAsync\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_SaveCounterAsync), 
[HeroNowModel.AskRemoveCounter\(string\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_AskRemoveCounter\_System\_String\_), 
[HeroNowModel.CancelRemoveCounter\(\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_CancelRemoveCounter), 
[HeroNowModel.RemoveCounterAsync\(string\)](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md\#DndMcpAICsharpFun\_CompanionUI\_Pages\_Campaigns\_HeroNowModel\_RemoveCounterAsync\_System\_String\_), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPageSource_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroPagePanels_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> HeroPageModel\(IHeroPageSource, IHeroPagePanels, long, ILogger\)

The hero shown, what is shown beside it and what the reader may do with it. Its methods run only from component
callbacks: the database user exists only there.

```csharp
public HeroPageModel(IHeroPageSource source, IHeroPagePanels panels, long userId, ILogger log)
```

#### Parameters

`source` [IHeroPageSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPageSource.md)

`panels` [IHeroPagePanels](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPagePanels.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DeadInFightText"></a> DeadInFightText

```csharp
public const string DeadInFightText = "A dead hero can't be deleted during a fight."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_HeroInFightText"></a> HeroInFightText

```csharp
public const string HeroInFightText = "This hero is in a fight. It can be deleted when the fight is over."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_HistoryTab"></a> HistoryTab

```csharp
public const string HistoryTab = "History"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LevelUpTab"></a> LevelUpTab

```csharp
public const string LevelUpTab = "Level up"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SheetTab"></a> SheetTab

```csharp
public const string SheetTab = "Sheet"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SimulateTab"></a> SimulateTab

```csharp
public const string SimulateTab = "Simulate"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SummaryTab"></a> SummaryTab

```csharp
public const string SummaryTab = "Summary"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_AsksAboutFood"></a> AsksAboutFood

```csharp
public bool AsksAboutFood { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_AteAndDrank"></a> AteAndDrank

```csharp
public bool AteAndDrank { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Bastions"></a> Bastions

```csharp
public IReadOnlyList<BastionLink> Bastions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_BuildLinkError"></a> BuildLinkError

```csharp
public string? BuildLinkError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_BuildLinkOpen"></a> BuildLinkOpen

```csharp
public bool BuildLinkOpen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_BuildStatus"></a> BuildStatus

```csharp
public HeroBuildStatus? BuildStatus { get; }
```

#### Property Value

 [HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CampaignName"></a> CampaignName

```csharp
public string CampaignName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanCopy"></a> CanCopy

```csharp
public bool CanCopy { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanEdit"></a> CanEdit

```csharp
public bool CanEdit { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanGive"></a> CanGive

```csharp
public bool CanGive { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanRepair"></a> CanRepair

```csharp
public bool CanRepair { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanRest"></a> CanRest

```csharp
public bool CanRest { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanReveal"></a> CanReveal

```csharp
public bool CanReveal { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanSeeSheets"></a> CanSeeSheets

```csharp
public bool CanSeeSheets { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanSimulate"></a> CanSimulate

Only the hero's own player tries rolls out, also with a dead or former hero; never from a sheet that
can't be read.

```csharp
public bool CanSimulate { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanTakeLongRest"></a> CanTakeLongRest

```csharp
public bool CanTakeLongRest { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanUseExtraDie"></a> CanUseExtraDie

```csharp
public bool CanUseExtraDie { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Changes"></a> Changes

```csharp
public EditNoticeState Changes { get; }
```

#### Property Value

 [EditNoticeState](DndMcpAICsharpFun.CompanionUI.Live.EditNoticeState.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ChoosesDice"></a> ChoosesDice

Spent dice of several sizes, and fewer come back than are spent.

```csharp
public bool ChoosesDice { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CopyError"></a> CopyError

```csharp
public string? CopyError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CopyForm"></a> CopyForm

The open "Copy to campaign" form, or null.

```csharp
public HeroCopyForm? CopyForm { get; }
```

#### Property Value

 [HeroCopyForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroCopyForm.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Critique"></a> Critique

```csharp
public BuildCritique? Critique { get; }
```

#### Property Value

 [BuildCritique](DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritique.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CritiqueError"></a> CritiqueError

```csharp
public string? CritiqueError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DeleteAsked"></a> DeleteAsked

```csharp
public bool DeleteAsked { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DeleteError"></a> DeleteError

```csharp
public string? DeleteError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DeleteNeedsYes"></a> DeleteNeedsYes

Deleting it leaves its player needing the DM's yes for the next one.

```csharp
public bool DeleteNeedsYes { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DiceChoice"></a> DiceChoice

Per spent size, how many come back; never more than are spent.

```csharp
public IReadOnlyDictionary<int, int> DiceChoice { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_EditBase"></a> EditBase

```csharp
public long? EditBase { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Editing"></a> Editing

```csharp
public bool Editing { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Edition"></a> Edition

```csharp
public DndVersion Edition { get; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Editor"></a> Editor

```csharp
public HeroEditor Editor { get; }
```

#### Property Value

 [HeroEditor](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroEditor.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_GiftDone"></a> GiftDone

The line about the gift just made.

```csharp
public string? GiftDone { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_GiftForm"></a> GiftForm

The open form, or null.

```csharp
public HeroGiftForm? GiftForm { get; }
```

#### Property Value

 [HeroGiftForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroGiftForm.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_GiveAction"></a> GiveAction

```csharp
public UiAction GiveAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Hero"></a> Hero

```csharp
public Hero? Hero { get; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_HitDieModifier"></a> HitDieModifier

```csharp
public int HitDieModifier { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LanguageNames"></a> LanguageNames

The languages the books of the hero's edition list.

```csharp
public IReadOnlyList<string> LanguageNames { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LeftCampaign"></a> LeftCampaign

```csharp
public bool LeftCampaign { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LiveError"></a> LiveError

```csharp
public string? LiveError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LoadingNew"></a> LoadingNew

```csharp
public bool LoadingNew { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LongRead"></a> LongRead

The rest the long form shows, with the food box as it is; its stamp goes with the rest.

```csharp
public HeroRestRead? LongRead { get; }
```

#### Property Value

 [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_MayNavigate"></a> MayNavigate

```csharp
public bool MayNavigate { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_NotFound"></a> NotFound

```csharp
public bool NotFound { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_NoticeVisible"></a> NoticeVisible

```csharp
public bool NoticeVisible { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OwnerActionRunning"></a> OwnerActionRunning

```csharp
public bool OwnerActionRunning { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OwnerButtons"></a> OwnerButtons

```csharp
public bool OwnerButtons { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Picker"></a> Picker

```csharp
public HeroMovePicker Picker { get; }
```

#### Property Value

 [HeroMovePicker](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroMovePicker.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_PracticeHref"></a> PracticeHref

```csharp
public string PracticeHref { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RepairAction"></a> RepairAction

```csharp
public UiAction RepairAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RepairDone"></a> RepairDone

The line about the repair just made.

```csharp
public string? RepairDone { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RestAction"></a> RestAction

```csharp
public UiAction RestAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RestDone"></a> RestDone

The line about the rest just taken.

```csharp
public string? RestDone { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RestForm"></a> RestForm

The form the reader opened; an open short rest shows without one.

```csharp
public RestKind? RestForm { get; }
```

#### Property Value

 [RestKind](DndMcpAICsharpFun.Features.Campaigns.Rests.RestKind.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RevealAction"></a> RevealAction

```csharp
public UiAction RevealAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Reviewing"></a> Reviewing

```csharp
public bool Reviewing { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SaveError"></a> SaveError

Why the last save did not happen; empty otherwise.

```csharp
public string SaveError { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Saving"></a> Saving

```csharp
public bool Saving { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SheetUnreadable"></a> SheetUnreadable

The newest saved sheet can't be read: the page says so, and nothing may be edited or levelled from it.

```csharp
public bool SheetUnreadable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Shown"></a> Shown

The hero whose state this is; null until it is known.

```csharp
protected override Hero? Shown { get; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Snapshots"></a> Snapshots

```csharp
public IReadOnlyList<HeroSnapshotMeta> Snapshots { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SpellInfo"></a> SpellInfo

```csharp
public SpellInfo? SpellInfo { get; }
```

#### Property Value

 [SpellInfo](DndMcpAICsharpFun.Features.LevelUp.SpellInfo.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SpellLoading"></a> SpellLoading

```csharp
public bool SpellLoading { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SpellOpen"></a> SpellOpen

```csharp
public string? SpellOpen { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Tab"></a> Tab

```csharp
public string Tab { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Tabs"></a> Tabs

```csharp
public string[] Tabs { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_UsesExtraDie"></a> UsesExtraDie

```csharp
public bool UsesExtraDie { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ViewingSnapshot"></a> ViewingSnapshot

```csharp
public HeroSnapshot? ViewingSnapshot { get; }
```

#### Property Value

 [HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_AddClass"></a> AddClass\(\)

```csharp
public void AddClass()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_AfterMarkAsync"></a> AfterMarkAsync\(\)

Reads again what a mark changed.

```csharp
protected override Task AfterMarkAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_BookWeight_System_String_"></a> BookWeight\(string\)

What the books give for one piece; null when they don't say.

```csharp
public decimal? BookWeight(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_BuildLinkedAsync_System_Int64_"></a> BuildLinkedAsync\(long\)

The build link form of <code class="paramref">heroId</code> linked a build.

```csharp
public Task BuildLinkedAsync(long heroId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CanPickSlot_DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_System_Int32_"></a> CanPickSlot\(SlotChoice, int\)

```csharp
public bool CanPickSlot(SlotChoice choice, int slotLevel)
```

#### Parameters

`choice` [SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

`slotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CancelCopy"></a> CancelCopy\(\)

```csharp
public void CancelCopy()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CancelDelete"></a> CancelDelete\(\)

```csharp
public void CancelDelete()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CancelGift"></a> CancelGift\(\)

```csharp
public void CancelGift()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CancelShortRestAsync"></a> CancelShortRestAsync\(\)

```csharp
public Task CancelShortRestAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CarriedShown_DndMcpAICsharpFun_Domain_CharacterSheet_System_Boolean_"></a> CarriedShown\(CharacterSheet, bool\)

The load whose total the page may show: it counts the coins, so only who sees those gets it. The speed
and its reason stay visible to everyone (`LoadFor`).

```csharp
public CarriedLoad? CarriedShown(CharacterSheet sheet, bool current = true)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`current` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ChangeTabAsync_System_String_"></a> ChangeTabAsync\(string\)

```csharp
public Task<HeroPageStep> ChangeTabAsync(string tab)
```

#### Parameters

`tab` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ChooseDice_System_Int32_System_Int32_"></a> ChooseDice\(int, int\)

```csharp
public void ChooseDice(int size, int by)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`by` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ClearSnapshot"></a> ClearSnapshot\(\)

```csharp
public void ClearSnapshot()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Close"></a> Close\(\)

The page was left.

```csharp
public void Close()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CloseBuildLink"></a> CloseBuildLink\(\)

```csharp
public void CloseBuildLink()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CloseRestForm"></a> CloseRestForm\(\)

```csharp
public void CloseRestForm()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CloseSpell"></a> CloseSpell\(\)

```csharp
public void CloseSpell()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_CopyAsync"></a> CopyAsync\(\)

```csharp
public Task<HeroPageStep> CopyAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_DeleteAsync"></a> DeleteAsync\(\)

```csharp
public Task<HeroPageStep> DeleteAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_FinishShortRestAsync"></a> FinishShortRestAsync\(\)

```csharp
public Task FinishShortRestAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_GiveAsync"></a> GiveAsync\(\)

```csharp
public Task GiveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LevelTakenAsync_System_Int64_"></a> LevelTakenAsync\(long\)

The wizard saved a level of <code class="paramref">heroId</code>: the hero and its history are read again (through the
ownership check) and the stale critique is dropped.

```csharp
public Task LevelTakenAsync(long heroId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LevelsLeft_DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_"></a> LevelsLeft\(SlotChoice\)

```csharp
public int LevelsLeft(SlotChoice choice)
```

#### Parameters

`choice` [SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LoadFor_DndMcpAICsharpFun_Domain_CharacterSheet_System_Boolean_"></a> LoadFor\(CharacterSheet, bool\)

What the hero carries with <code class="paramref">sheet</code>'s equipment; null while the state is unread, without
a Strength or for a sheet that can't be read. The coins and the campaign's variant are those of now, so an old
sheet (<code class="paramref">current</code> false) counts its items only.

```csharp
public CarriedLoad? LoadFor(CharacterSheet sheet, bool current = true)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`current` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_LoadNewVersionAsync"></a> LoadNewVersionAsync\(\)

```csharp
public Task LoadNewVersionAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_MoveAsync"></a> MoveAsync\(\)

```csharp
public Task<HeroPageStep> MoveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_NowTaken_System_Boolean_DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_"></a> NowTaken\(bool, HeroRestRead?\)

The state was read; <code class="paramref">fightOver</code> says the hero's fight has just ended.

```csharp
protected override void NowTaken(bool fightOver, HeroRestRead? unfed)
```

#### Parameters

`fightOver` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`unfed` [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OnLiveAsync_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> OnLiveAsync\(LiveChange\)

```csharp
public Task<HeroPageStep> OnLiveAsync(LiveChange change)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OpenAsync_System_Int64_System_Threading_CancellationToken_"></a> OpenAsync\(long, CancellationToken\)

Takes a hero the page was not showing: everything read for the one before it is dropped.

```csharp
public Task<HeroPageStep> OpenAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OpenBuildLink"></a> OpenBuildLink\(\)

```csharp
public void OpenBuildLink()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OpenLongForm"></a> OpenLongForm\(\)

```csharp
public void OpenLongForm()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OpenShortForm"></a> OpenShortForm\(\)

```csharp
public void OpenShortForm()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_OpenSpellAsync_System_String_"></a> OpenSpellAsync\(string\)

```csharp
public Task OpenSpellAsync(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_PickSlot_DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_System_Int32_System_Int32_"></a> PickSlot\(SlotChoice, int, int\)

```csharp
public void PickSlot(SlotChoice choice, int slotLevel, int by)
```

#### Parameters

`choice` [SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

`slotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`by` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_PicksPoints_System_String_"></a> PicksPoints\(string\)

```csharp
public bool PicksPoints(string key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ReadUnfedAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_System_Threading_CancellationToken_"></a> ReadUnfedAsync\(long, HeroNowRead?, CancellationToken\)

The rest without food and drink, for who shows rests; read along with the state.

```csharp
protected override Task<HeroRestRead?> ReadUnfedAsync(long heroId, HeroNowRead? read, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`read` [HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RepairAsync"></a> RepairAsync\(\)

```csharp
public Task RepairAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RevealAsync_System_String_"></a> RevealAsync\(string\)

```csharp
public Task RevealAsync(string item)
```

#### Parameters

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ReviewBuildAsync"></a> ReviewBuildAsync\(\)

```csharp
public Task ReviewBuildAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_RollHitDieAsync_System_Int32_"></a> RollHitDieAsync\(int\)

```csharp
public Task RollHitDieAsync(int size)
```

#### Parameters

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SaveAsync"></a> SaveAsync\(\)

```csharp
public Task<HeroPageStep> SaveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPageStep](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageStep.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SetAteAndDrank_System_Boolean_"></a> SetAteAndDrank\(bool\)

```csharp
public void SetAteAndDrank(bool value)
```

#### Parameters

`value` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SetExtraDie_System_Boolean_"></a> SetExtraDie\(bool\)

```csharp
public void SetExtraDie(bool on)
```

#### Parameters

`on` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SetPoints_System_String_System_Boolean_"></a> SetPoints\(string, bool\)

```csharp
public void SetPoints(string key, bool on)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`on` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_Shows_System_Int64_"></a> Shows\(long\)

```csharp
public bool Shows(long heroId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SlotPick_DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice_System_Int32_"></a> SlotPick\(SlotChoice, int\)

```csharp
public int SlotPick(SlotChoice choice, int slotLevel)
```

#### Parameters

`choice` [SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)

`slotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SlotsUsed_System_Int32_"></a> SlotsUsed\(int\)

Used slots of a level, as they are now.

```csharp
public int SlotsUsed(int slotLevel)
```

#### Parameters

`slotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_StartCopyAsync"></a> StartCopyAsync\(\)

Opens the form with the newest version and the hero's name, and reads the campaigns to choose from.

```csharp
public Task StartCopyAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_StartDelete"></a> StartDelete\(\)

```csharp
public void StartDelete()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_StartGiftAsync"></a> StartGiftAsync\(\)

```csharp
public Task StartGiftAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_StartShortRestAsync"></a> StartShortRestAsync\(\)

```csharp
public Task StartShortRestAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_SyncEditorAsync_System_Boolean_"></a> SyncEditorAsync\(bool\)

Opens or leaves the editor as the address asks (?edit=true), for who may edit.

```csharp
public Task SyncEditorAsync(bool wanted)
```

#### Parameters

`wanted` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_TakeLongRestAsync"></a> TakeLongRestAsync\(\)

```csharp
public Task TakeLongRestAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ToggleAttuneAsync_System_String_"></a> ToggleAttuneAsync\(string\)

```csharp
public Task ToggleAttuneAsync(string item)
```

#### Parameters

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_UnlinkBuildAsync"></a> UnlinkBuildAsync\(\)

```csharp
public Task UnlinkBuildAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroPageModel_ViewSnapshotAsync_System_Int64_"></a> ViewSnapshotAsync\(long\)

```csharp
public Task ViewSnapshotAsync(long snapshotId)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


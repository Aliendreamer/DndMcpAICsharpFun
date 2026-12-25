# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel"></a> Class TableHeroModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The hero on the Game table's "Hero" tab: whom the reader may pick (their own, or every hero for who runs the
campaign), the one picked, and its state.

```csharp
public sealed class TableHeroModel : HeroNowModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md) ← 
[TableHeroModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.TableHeroModel.md)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> TableHeroModel\(IHeroNowSource, long, ILogger\)

The hero on the Game table's "Hero" tab: whom the reader may pick (their own, or every hero for who runs the
campaign), the one picked, and its state.

```csharp
public TableHeroModel(IHeroNowSource source, long userId, ILogger log)
```

#### Parameters

`source` [IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_AtTable"></a> AtTable

The Game table is part of the fight: what a fight uses up is spent there.

```csharp
protected override bool AtTable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_Chosen"></a> Chosen

```csharp
public Hero? Chosen { get; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_Heroes"></a> Heroes

```csharp
public IReadOnlyList<Hero> Heroes { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_Marked"></a> Marked

Reads the heroes again after a mark: the hero's standing is on it, not on its state.

```csharp
public Func<Task>? Marked { get; set; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_Shown"></a> Shown

The hero whose state this is; null until it is known.

```csharp
protected override Hero? Shown { get; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_AfterMarkAsync"></a> AfterMarkAsync\(\)

Reads again what a mark changed.

```csharp
protected override Task AfterMarkAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_PickAsync_System_Int64_"></a> PickAsync\(long\)

```csharp
public Task PickAsync(long heroId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_TableHeroModel_TakeAsync_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Hero__DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> TakeAsync\(IReadOnlyList<Hero\>, CampaignAccessInfo\)

The campaign's heroes and the reader's rights, as just read. The living are offered first, the dead
after them and former ones not at all, except the picked hero that was dead: marked alive it may turn former,
and it stays with what the mark said. The picked hero stays while it is offered, else the first one is taken.

```csharp
public Task TakeAsync(IReadOnlyList<Hero> campaignHeroes, CampaignAccessInfo access)
```

#### Parameters

`campaignHeroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


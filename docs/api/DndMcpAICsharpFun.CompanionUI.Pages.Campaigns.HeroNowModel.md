# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel"></a> Class HeroNowModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's current state: read, one step at a time, and its counters. The hero page and the Game table share it. What
is typed lives here, so a live reload, which replaces `Now`, leaves it alone. Its methods run only from
component callbacks: the database user exists only there.

```csharp
public abstract class HeroNowModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroNowModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroNowModel.md)

#### Derived

[HeroPageModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageModel.md), 
[TableHeroModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.TableHeroModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel__ctor_DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_IHeroNowSource_System_Int64_Microsoft_Extensions_Logging_ILogger_"></a> HeroNowModel\(IHeroNowSource, long, ILogger\)

A hero's current state: read, one step at a time, and its counters. The hero page and the Game table share it. What
is typed lives here, so a live reload, which replaces `Now`, leaves it alone. Its methods run only from
component callbacks: the database user exists only there.

```csharp
protected HeroNowModel(IHeroNowSource source, long userId, ILogger log)
```

#### Parameters

`source` [IHeroNowSource](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroNowSource.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel__heroId"></a> \_heroId

```csharp
protected long _heroId
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel__now"></a> \_now

```csharp
protected UiAction _now
```

#### Field Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel__opens"></a> \_opens

```csharp
protected long _opens
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel__rights"></a> \_rights

```csharp
protected CampaignAccessInfo? _rights
```

#### Field Value

 [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_Amount"></a> Amount

What is typed in the field of Damage, Heal and Temp HP.

```csharp
public string Amount { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_AtTable"></a> AtTable

The Game table is part of the fight: what a fight uses up is spent there.

```csharp
protected virtual bool AtTable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CanChangeBelongings"></a> CanChangeBelongings

Coins and own counters wait for the end of a fight everywhere.

```csharp
public bool CanChangeBelongings { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CanChangeNow"></a> CanChangeNow

```csharp
public bool CanChangeNow { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CanMark"></a> CanMark

```csharp
public bool CanMark { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CanSeeCoins"></a> CanSeeCoins

What a hero has in its purse is a secret from the other players: its owner, the campaign's Owner and
Co-DMs and its viewers see it, also when nothing can be changed (an archived campaign, a dead hero).

```csharp
public bool CanSeeCoins { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CanSetConditions"></a> CanSetConditions

The Owner and Co-DMs set the conditions of an active hero of a live campaign, outside a fight; a
running fight holds them. The database decides, this only hides the buttons.

```csharp
public bool CanSetConditions { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CoinAmount"></a> CoinAmount

What is typed beside the coins, and the kind picked.

```csharp
public string CoinAmount { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CoinKind"></a> CoinKind

```csharp
public Coin CoinKind { get; set; }
```

#### Property Value

 [Coin](DndMcpAICsharpFun.Domain.Coin.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ConditionMenuOpen"></a> ConditionMenuOpen

The list of conditions to tick is open; a live reload leaves it so.

```csharp
public bool ConditionMenuOpen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CounterAction"></a> CounterAction

The save button of the own counter form.

```csharp
public UiAction CounterAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CounterForm"></a> CounterForm

The open own counter form, or null.

```csharp
public OwnCounterForm? CounterForm { get; }
```

#### Property Value

 [OwnCounterForm](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.OwnCounterForm.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_EditedCounterGone"></a> EditedCounterGone

```csharp
public bool EditedCounterGone { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_FightRuns"></a> FightRuns

A fight of the hero's campaign is running.

```csharp
public bool FightRuns { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_GameTableHref"></a> GameTableHref

The Game table of the hero's campaign, for who can open it; else null.

```csharp
public string? GameTableHref { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_InFight"></a> InFight

The hero is a fighter in a running fight.

```csharp
public bool InFight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_IsDead"></a> IsDead

```csharp
public bool IsDead { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_MarkAction"></a> MarkAction

```csharp
public UiAction MarkAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_MarkAsked"></a> MarkAsked

"Mark dead" was pressed and waits for the yes.

```csharp
public bool MarkAsked { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_MarkBlocked"></a> MarkBlocked

Why nobody is marked now; null when they can be.

```csharp
public string? MarkBlocked { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_Now"></a> Now

The hero's hit points, slots, Hit Dice and exhaustion; null while unread or after a failed read.

```csharp
public HeroNowRead? Now { get; }
```

#### Property Value

 [HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_NowAction"></a> NowAction

```csharp
public UiAction NowAction { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_NowFailed"></a> NowFailed

```csharp
public bool NowFailed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_NowRead"></a> NowRead

Told when `Now` was read again, so the parts of the page outside the panel redraw.

```csharp
public Action? NowRead { get; set; }
```

#### Property Value

 [Action](https://learn.microsoft.com/dotnet/api/system.action)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_RemoveAsked"></a> RemoveAsked

The own counter whose removal is asked about.

```csharp
public string? RemoveAsked { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_Shown"></a> Shown

The hero whose state this is; null until it is known.

```csharp
protected abstract Hero? Shown { get; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_AddCoinsAsync"></a> AddCoinsAsync\(\)

```csharp
public Task AddCoinsAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_AfterMarkAsync"></a> AfterMarkAsync\(\)

Reads again what a mark changed.

```csharp
protected virtual Task AfterMarkAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_AskMarkDead"></a> AskMarkDead\(\)

```csharp
public void AskMarkDead()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_AskRemoveCounter_System_String_"></a> AskRemoveCounter\(string\)

```csharp
public void AskRemoveCounter(string id)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CancelMark"></a> CancelMark\(\)

```csharp
public void CancelMark()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CancelRemoveCounter"></a> CancelRemoveCounter\(\)

```csharp
public void CancelRemoveCounter()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ChangeHpAsync_System_Func_System_Int32_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep__"></a> ChangeHpAsync\(Func<int, HeroStep\>\)

```csharp
public Task ChangeHpAsync(Func<int, HeroStep> change)
```

#### Parameters

`change` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_CloseCounterForm"></a> CloseCounterForm\(\)

```csharp
public void CloseCounterForm()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_EditCounter_DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_"></a> EditCounter\(HeroCounter\)

```csharp
public void EditCounter(HeroCounter counter)
```

#### Parameters

`counter` [HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ForgetNow"></a> ForgetNow\(\)

Drops everything about the hero shown before.

```csharp
protected void ForgetNow()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_MarkAliveAsync"></a> MarkAliveAsync\(\)

```csharp
public Task MarkAliveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_MarkDeadAsync"></a> MarkDeadAsync\(\)

```csharp
public Task MarkDeadAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_NowTaken_System_Boolean_DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_"></a> NowTaken\(bool, HeroRestRead?\)

The state was read; <code class="paramref">fightOver</code> says the hero's fight has just ended.

```csharp
protected virtual void NowTaken(bool fightOver, HeroRestRead? unfed)
```

#### Parameters

`fightOver` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`unfed` [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_OpenCounterForm_System_String_"></a> OpenCounterForm\(string\)

```csharp
public void OpenCounterForm(string name = "")
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ReadNowAsync_System_Threading_CancellationToken_"></a> ReadNowAsync\(CancellationToken\)

```csharp
protected Task ReadNowAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ReadUnfedAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_State_HeroNowRead_System_Threading_CancellationToken_"></a> ReadUnfedAsync\(long, HeroNowRead?, CancellationToken\)

The rest without food and drink, for who shows rests; read along with the state.

```csharp
protected virtual Task<HeroRestRead?> ReadUnfedAsync(long heroId, HeroNowRead? read, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`read` [HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_RemoveCounterAsync_System_String_"></a> RemoveCounterAsync\(string\)

```csharp
public Task RemoveCounterAsync(string id)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_RestoreUseAsync_DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_"></a> RestoreUseAsync\(HeroCounter\)

```csharp
public Task RestoreUseAsync(HeroCounter counter)
```

#### Parameters

`counter` [HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_SaveCounterAsync"></a> SaveCounterAsync\(\)

```csharp
public Task SaveCounterAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_SpendUseAsync_DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_"></a> SpendUseAsync\(HeroCounter\)

```csharp
public Task SpendUseAsync(HeroCounter counter)
```

#### Parameters

`counter` [HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_StepAsync_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_"></a> StepAsync\(HeroStep\)

```csharp
public Task StepAsync(HeroStep step)
```

#### Parameters

`step` [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_TakeCoinsAsync"></a> TakeCoinsAsync\(\)

```csharp
public Task TakeCoinsAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ToggleConditionAsync_DndMcpAICsharpFun_Features_Combat_Condition_"></a> ToggleConditionAsync\(Condition\)

Sets or clears one condition; the others stay as the database holds them.

```csharp
public Task ToggleConditionAsync(Condition condition)
```

#### Parameters

`condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_ToggleConditionMenu"></a> ToggleConditionMenu\(\)

```csharp
public void ToggleConditionMenu()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_TypeUseAmount_System_String_System_String_"></a> TypeUseAmount\(string, string\)

```csharp
public void TypeUseAmount(string key, string text)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroNowModel_UseAmount_System_String_"></a> UseAmount\(string\)

```csharp
public string UseAmount(string key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)


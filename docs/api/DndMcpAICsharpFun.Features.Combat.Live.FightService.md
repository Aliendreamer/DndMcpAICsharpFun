# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService"></a> Class FightService

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The only way pages reach the fight actors, so the only place that decides who may do what: every call asks
`CampaignAccess` first (no cache), and the actors trust the role this puts in the message. A user with no
access, or in an archived campaign, gets nothing and changes nothing; a role that can never make a change is refused
here, before any actor is asked. Never logs a command, a state or a view: they hold secrets.

```csharp
public sealed class FightService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightService](DndMcpAICsharpFun.Features.Combat.Live.FightService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService__ctor_Akka_Hosting_IRequiredActor_DndMcpAICsharpFun_Features_Combat_Live_TablesActor__DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_State_IHeroExhaustion_DndMcpAICsharpFun_Features_Combat_Live_FightTimings_"></a> FightService\(IRequiredActor<TablesActor\>, CampaignAccess, DbSessionContext, TimeProvider, IHeroExhaustion, FightTimings?\)

The only way pages reach the fight actors, so the only place that decides who may do what: every call asks
`CampaignAccess` first (no cache), and the actors trust the role this puts in the message. A user with no
access, or in an archived campaign, gets nothing and changes nothing; a role that can never make a change is refused
here, before any actor is asked. Never logs a command, a state or a view: they hold secrets.

```csharp
public FightService(IRequiredActor<TablesActor> tables, CampaignAccess access, DbSessionContext session, TimeProvider clock, IHeroExhaustion levels, FightTimings? timings = null)
```

#### Parameters

`tables` IRequiredActor<[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)\>

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`levels` [IHeroExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.IHeroExhaustion.md)

`timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_DefaultTimeout"></a> DefaultTimeout

```csharp
public static readonly TimeSpan DefaultTimeout
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_AddFighterAsync_System_Int64_System_Int64_System_String_System_Int32_System_Boolean_System_String_System_Boolean_"></a> AddFighterAsync\(long, long, string, int, bool, string?, bool\)

```csharp
public Task<FightRefusal> AddFighterAsync(long campaignId, long userId, string name, int maxHp, bool isPlayer, string? playerName, bool hidden)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`isPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`playerName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_AddPartyAsync_System_Int64_System_Int64_"></a> AddPartyAsync\(long, long\)

```csharp
public Task<FightRefusal> AddPartyAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_AdjustHpAsync_System_Int64_System_Int64_System_Int64_System_Int32_"></a> AdjustHpAsync\(long, long, long, int\)

A hit (negative) or heal, with what it changed so that the DM can take it back with `UndoHp`.

```csharp
public Task<HpAdjusted> AdjustHpAsync(long campaignId, long userId, long fighterId, int delta)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`fighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`delta` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HpAdjusted](DndMcpAICsharpFun.Features.Combat.Live.HpAdjusted.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_EndAsync_System_Int64_System_Int64_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Int32__System_Boolean_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition___"></a> EndAsync\(long, long, IReadOnlyDictionary<long, int\>, bool, IReadOnlyDictionary<long, IReadOnlyList<Condition\>\>?\)

<code class="paramref">defeated</code> counts only for a fight started from an encounter.
<code class="paramref">keptConditions</code> (by fighter id) are those each hero keeps; without it, those without a round
count.

```csharp
public Task<FightEnded> EndAsync(long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHp, bool defeated, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? keptConditions = null)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`approvedHp` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`keptConditions` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightEnded](DndMcpAICsharpFun.Features.Combat.Live.FightEnded.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_GetForDmAsync_System_Int64_System_Int64_"></a> GetForDmAsync\(long, long\)

The whole fight for the Owner and Co-DM; null for anyone else, or when no fight runs.

```csharp
public Task<DmFight?> GetForDmAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[DmFight](DndMcpAICsharpFun.Features.Combat.Live.DmFight.md)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_GetForPlayerAsync_System_Int64_System_Int64_"></a> GetForPlayerAsync\(long, long\)

The masked fight for anyone who can see a live campaign (the DM too); null when no fight runs.

```csharp
public Task<PlayerFightView?> GetForPlayerAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_HeroHpAsync_System_Int64_System_Int64_"></a> HeroHpAsync\(long, long\)

The hit points of the heroes in the running fight, by hero id; empty when none runs. The DM gets every hero, anyone
else those whose numbers their own view of the fight shows.

```csharp
public Task<IReadOnlyDictionary<long, FightHp>> HeroHpAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_SendAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCommand_"></a> SendAsync\(long, long, FightCommand\)

A death save is taken and counted only by <code>RollService</code>, with the server's dice.

```csharp
public Task<FightRefusal> SendAsync(long campaignId, long userId, FightCommand command)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`command` [FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_SetConcentrationAsync_System_Int64_System_Int64_System_Int64_System_String_"></a> SetConcentrationAsync\(long, long, long, string?\)

Sets or clears (null or blank) what a fighter concentrates on; the DM for any fighter, a player for their own hero.

```csharp
public Task<FightRefusal> SetConcentrationAsync(long campaignId, long userId, long fighterId, string? spell)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`fighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`spell` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightService_StartEncounterAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> StartEncounterAsync\(long, long, long, DndVersion, bool\)

A new fight with the encounter's monsters and the party, all of it or nothing. The only way a page starts a fight:
one fight is one encounter.

```csharp
public Task<FightRefusal> StartEncounterAsync(long campaignId, long userId, long encounterId, DndVersion edition, bool hidden)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md)\>


# <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository"></a> Class CombatRepository

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

Persistence for combats and their combatants behind the campaign access gate: the Owner and Co-DM of a campaign run
its combats (whoever started one), everyone else reads nothing and their commands change nothing. A live campaign only.
Uses short-lived contexts from `IDbContextFactory` (Blazor-safe).

```csharp
public sealed class CombatRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatRepository](DndMcpAICsharpFun.Features.Combat.CombatRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> CombatRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, ILiveAnnouncer?, DbSessionContext?\)

Persistence for combats and their combatants behind the campaign access gate: the Owner and Co-DM of a campaign run
its combats (whoever started one), everyone else reads nothing and their commands change nothing. A live campaign only.
Uses short-lived contexts from `IDbContextFactory` (Blazor-safe).

```csharp
public CombatRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null, DbSessionContext? session = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_ActiveIdsAsync_System_Collections_Generic_IReadOnlyCollection_System_Int64__System_Threading_CancellationToken_"></a> ActiveIdsAsync\(IReadOnlyCollection<long\>, CancellationToken\)

Of the given fights, the ones that are still running.

```csharp
public Task<IReadOnlyList<long>> ActiveIdsAsync(IReadOnlyCollection<long> combatIds, CancellationToken ct)
```

#### Parameters

`combatIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_AddCombatantAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Combatant_"></a> AddCombatantAsync\(long, long, long, Combatant\)

A hero's fighter starts with the hit points its state holds (at most its maximum), not with those the caller read:
the state row is locked, so a rest or a change being saved is waited for. Joining the fight locks the same row.

```csharp
public Task<long> AddCombatantAsync(long combatId, long campaignId, long userId, Combatant combatant)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`combatant` [Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_EndAsync_System_Int64_System_Int64_System_Int64_System_Boolean_"></a> EndAsync\(long, long, long, bool\)

```csharp
public Task EndAsync(long combatId, long campaignId, long userId, bool defeated = false)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_FindActiveIdAsync_System_Int64_System_Threading_CancellationToken_"></a> FindActiveIdAsync\(long, CancellationToken\)

The id of the campaign's running fight, if any.

```csharp
public Task<long?> FindActiveIdAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_FindCampaignOwnerAsync_System_Int64_System_Threading_CancellationToken_"></a> FindCampaignOwnerAsync\(long, CancellationToken\)

Who owns the campaign; the fight acts as them when nobody asked for a change.

```csharp
public Task<long?> FindCampaignOwnerAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_GetByIdAsync_System_Int64_System_Int64_System_Int64_"></a> GetByIdAsync\(long, long, long\)

```csharp
public Task<Combat?> GetByIdAsync(long combatId, long campaignId, long userId)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_GetCombatantsAsync_System_Int64_System_Int64_System_Int64_"></a> GetCombatantsAsync\(long, long, long\)

```csharp
public Task<IReadOnlyList<Combatant>> GetCombatantsAsync(long combatId, long campaignId, long userId)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_GetEncounterAsync_System_Int64_System_Int64_System_Int64_"></a> GetEncounterAsync\(long, long, long\)

A campaign's encounter as its Owner or Co-DM reads it; null when it isn't there.

```csharp
public Task<CampaignEncounter?> GetEncounterAsync(long campaignEncounterId, long campaignId, long userId)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignEncounter](DndMcpAICsharpFun.Features.Encounters.CampaignEncounter.md)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_GetHistoryAsync_System_Int64_System_Int64_"></a> GetHistoryAsync\(long, long\)

```csharp
public Task<IReadOnlyList<Combat>> GetHistoryAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_LoadFightAsync_System_Int64_System_Threading_CancellationToken_"></a> LoadFightAsync\(long, CancellationToken\)

The running fight as its rows hold it; null when there is no such fight or it is no longer running.

```csharp
public Task<FightState?> LoadFightAsync(long combatId, CancellationToken ct)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_StartAsync_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_DndVersion_"></a> StartAsync\(long, long, string, DndVersion\)

```csharp
public Task<long?> StartAsync(long userId, long campaignId, string name, DndVersion edition)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_StartWithFightersAsync_System_Int64_System_Int64_System_Int64_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Combatant__"></a> StartWithFightersAsync\(long, long, long, string, DndVersion, IReadOnlyList<Combatant\>\)

A new fight of an encounter with its fighters, in one transaction. A hero's fighter takes its hit points from the
locked state row, as in `AddCombatantAsync`; the rows are locked in hero id order, so two such writes
cannot wait for each other. Nothing is written when a fight already runs.

```csharp
public Task<(FightRefusal Refusal, long CombatId)> StartWithFightersAsync(long userId, long campaignId, long campaignEncounterId, string name, DndVersion edition, IReadOnlyList<Combatant> fighters)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`fighters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md) [Refusal](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,system.int64\-.refusal), [long](https://learn.microsoft.com/dotnet/api/system.int64) [CombatId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,system.int64\-.combatid)\)\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatRepository_SyncFightAsync_DndMcpAICsharpFun_Features_Combat_Live_FightState_System_Collections_Generic_IReadOnlyCollection_System_Int64__System_Threading_CancellationToken_"></a> SyncFightAsync\(FightState, IReadOnlyCollection<long\>, CancellationToken\)

Writes what changed in the live fight to the tables, in one transaction: the dirty fighters, the removed ones and the
fight row. Only updates and deletes, so a removed fighter is never brought back.

```csharp
public Task SyncFightAsync(FightState state, IReadOnlyCollection<long> dirtyIds, CancellationToken ct)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`dirtyIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


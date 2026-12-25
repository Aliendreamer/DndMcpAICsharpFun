# <a id="DndMcpAICsharpFun_Features_Combat_CombatService"></a> Class CombatService

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

Cross-aggregate orchestration for combats: drafting combatants from the party, a built encounter,
or a manual entry, and ending a combat (DM-approved HP write-back + campaign-log breadcrumb).
The thin data gateway is `CombatRepository`; this composes it with the hero, log, and
dice services that a repository should not reach into.

```csharp
public sealed class CombatService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatService](DndMcpAICsharpFun.Features.Combat.CombatService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService__ctor_DndMcpAICsharpFun_Features_Combat_CombatRepository_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_DndMcpAICsharpFun_Features_Dice_DiceRoller_DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Combat_CombatService__"></a> CombatService\(CombatRepository, HeroRepository, CampaignLogRepository, DiceRoller, AttendanceRepository, ILogger<CombatService\>?\)

Cross-aggregate orchestration for combats: drafting combatants from the party, a built encounter,
or a manual entry, and ending a combat (DM-approved HP write-back + campaign-log breadcrumb).
The thin data gateway is `CombatRepository`; this composes it with the hero, log, and
dice services that a repository should not reach into.

```csharp
public CombatService(CombatRepository combats, HeroRepository heroes, CampaignLogRepository log, DiceRoller roller, AttendanceRepository attendance, ILogger<CombatService>? logger = null)
```

#### Parameters

`combats` [CombatRepository](DndMcpAICsharpFun.Features.Combat.CombatRepository.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`log` [CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

`roller` [DiceRoller](DndMcpAICsharpFun.Features.Dice.DiceRoller.md)

`attendance` [AttendanceRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CombatService](DndMcpAICsharpFun.Features.Combat.CombatService.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_AddManualAsync_System_Int64_System_Int64_System_Int64_System_String_System_Int32_System_Nullable_System_Int32__System_Boolean_System_Int32_System_String_System_Boolean_"></a> AddManualAsync\(long, long, long, string, int, int?, bool, int, string?, bool\)

```csharp
public Task AddManualAsync(long combatId, long campaignId, long userId, string name, int maxHp, int? ac, bool isPlayer, int initiativeModifier, string? playerName = null, bool hidden = false)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`maxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`isPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`initiativeModifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`playerName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_AddSessionHeroesAsync_System_Int64_System_Int64_System_Int64_System_Collections_Generic_IReadOnlyList_System_Int64__"></a> AddSessionHeroesAsync\(long, long, long, IReadOnlyList<long\>\)

Of <code class="paramref">heroIds</code>, adds those in the session now and not in the fight yet.

```csharp
public Task AddSessionHeroesAsync(long combatId, long campaignId, long userId, IReadOnlyList<long> heroIds)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_DraftPartyAsync_System_Int64_System_Int64_System_Int64_"></a> DraftPartyAsync\(long, long, long\)

Adds the heroes in the session, or all of the campaign's without one, that are not in the fight yet.

```csharp
public Task DraftPartyAsync(long combatId, long campaignId, long userId)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_EndCombatAsync_System_Int64_System_Int64_System_Int64_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Int32__System_Boolean_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition___"></a> EndCombatAsync\(long, long, long, IReadOnlyDictionary<long, int\>, bool, IReadOnlyDictionary<long, IReadOnlyList<Condition\>\>?\)

Ends a combat: for each player combatant linked to a hero, sets the hero's current hit points (no new
version of the sheet) to the DM-approved value
(falling back to the combatant's tracked HP if not in the map) and the temporary hit points the fighter has
left; then marks the combat ended and
drops a Combat breadcrumb in the campaign log. Callers invoke this only after the DM approves
the end-combat review — nothing here re-prompts; the approval gate lives in the UI.
The hero also gets the conditions of <code class="paramref">keptConditions</code> (by fighter id) that its fighter has; a
fighter that is not in it keeps those without a round count.
The Owner and Co-DM set the HP of every hero in the fight, other players' heroes too. Returns the names of
heroes whose HP was not saved (the hero left the fight or the campaign meanwhile).

```csharp
public Task<IReadOnlyList<string>> EndCombatAsync(long combatId, long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHpByCombatantId, bool defeated = false, IReadOnlyDictionary<long, IReadOnlyList<Condition>>? keptConditions = null)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`approvedHpByCombatantId` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`defeated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`keptConditions` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_RollInitiative_System_Int32_"></a> RollInitiative\(int\)

```csharp
public int RollInitiative(int modifier)
```

#### Parameters

`modifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_CombatService_StartEncounterAsync_System_Int64_System_Int64_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_"></a> StartEncounterAsync\(long, long, long, DndVersion, bool\)

Starts a fight from a campaign encounter: its monsters and the party (`PartyAsync`), all of it or
nothing. The encounter and the heroes are read as the user.

```csharp
public Task<(FightRefusal Refusal, long CombatId)> StartEncounterAsync(long campaignId, long userId, long encounterId, DndVersion edition, bool hidden)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`encounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([FightRefusal](DndMcpAICsharpFun.Features.Combat.Live.FightRefusal.md) [Refusal](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,system.int64\-.refusal), [long](https://learn.microsoft.com/dotnet/api/system.int64) [CombatId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.features.combat.live.fightrefusal,system.int64\-.combatid)\)\>


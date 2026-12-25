# <a id="DndMcpAICsharpFun_Features_Dice_RollService"></a> Class RollService

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

The only way pages reach the table's rolls, and so the only place that decides who may roll: every call asks
`CampaignAccess` first (no cache). The log writes the actor makes skip the database's role checks, so this
class is their guard: a user without a rolling role, an archived campaign, a hero that is not the caller's own in this
campaign, or a reroll by someone who is no longer a Player all end here, before any actor is asked. Never logs a
purpose, a name or a face.

```csharp
public sealed class RollService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollService](DndMcpAICsharpFun.Features.Dice.RollService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollService__ctor_Akka_Hosting_IRequiredActor_DndMcpAICsharpFun_Features_Combat_Live_TablesActor__DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_HeroAuraRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_DndMcpAICsharpFun_Features_Auth_UserRepository_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Dice_RollService__DndMcpAICsharpFun_Features_Combat_Live_FightTimings_DndMcpAICsharpFun_Features_Resolution_IItemWeightSource_"></a> RollService\(IRequiredActor<TablesActor\>, CampaignAccess, DbSessionContext, HeroRepository, HeroAuraRepository, CampaignLogRepository, UserRepository, IServiceScopeFactory, TimeProvider, ILogger<RollService\>, FightTimings?, IItemWeightSource?\)

The only way pages reach the table's rolls, and so the only place that decides who may roll: every call asks
`CampaignAccess` first (no cache). The log writes the actor makes skip the database's role checks, so this
class is their guard: a user without a rolling role, an archived campaign, a hero that is not the caller's own in this
campaign, or a reroll by someone who is no longer a Player all end here, before any actor is asked. Never logs a
purpose, a name or a face.

```csharp
public RollService(IRequiredActor<TablesActor> tables, CampaignAccess access, DbSessionContext session, HeroRepository heroes, HeroAuraRepository auras, CampaignLogRepository logs, UserRepository users, IServiceScopeFactory scopes, TimeProvider clock, ILogger<RollService> log, FightTimings? timings = null, IItemWeightSource? weights = null)
```

#### Parameters

`tables` IRequiredActor<[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)\>

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`auras` [HeroAuraRepository](DndMcpAICsharpFun.Features.Campaigns.HeroAuraRepository.md)

`logs` [CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[RollService](DndMcpAICsharpFun.Features.Dice.RollService.md)\>

`timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)?

`weights` [IItemWeightSource](DndMcpAICsharpFun.Features.Resolution.IItemWeightSource.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_DeathSaveLabel"></a> DeathSaveLabel

```csharp
public const string DeathSaveLabel = "Death save"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_DmName"></a> DmName

```csharp
public const string DmName = "DM"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_FreeRollLabel"></a> FreeRollLabel

```csharp
public const string FreeRollLabel = "Free roll"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_MaxPurposeLength"></a> MaxPurposeLength

```csharp
public const int MaxPurposeLength = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_AllowRerollAsync_System_Int64_System_Int64_System_Int64_"></a> AllowRerollAsync\(long, long, long\)

The DM lets the player reroll their latest roll once. Owner and Co-DM only.

```csharp
public Task<RollRefusal> AllowRerollAsync(long campaignId, long userId, long entryId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`entryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_GetAsync_System_Int64_System_Int64_"></a> GetAsync\(long, long\)

The rolls the caller may read, newest first, and the entries with an unused allowance; null without access.
A campaign that is archived still shows its rolls, with no allowance.

```csharp
public Task<TableRolls?> GetAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[TableRolls](DndMcpAICsharpFun.Features.Dice.TableRolls.md)?\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_PreviewAsync_System_Int64_DndMcpAICsharpFun_Features_Dice_RollRequest_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Dice_SimulatedHero_"></a> PreviewAsync\(long, RollRequest, DndVersion, SimulatedHero?\)

What a roll would be for the caller's own hero, without rolling or saving anything; null for any other
hero or a request that names nothing real. Without <code class="paramref">simulated</code> the hero's own stored state.

```csharp
public Task<RollPreview?> PreviewAsync(long userId, RollRequest request, DndVersion edition, SimulatedHero? simulated)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`request` [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`simulated` [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollPreview](DndMcpAICsharpFun.Features.Dice.RollPreview.md)?\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_RerollAsync_System_Int64_System_Int64_System_Int64_"></a> RerollAsync\(long, long, long\)

Rolls the caller's own latest roll again, if the DM allowed it. Asked again here, every time: the caller is still a
Player of this live campaign, the roll is theirs, and the hero it was for is still theirs and still in it.

```csharp
public Task<RollOutcome> RerollAsync(long campaignId, long userId, long entryId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`entryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollOutcome](DndMcpAICsharpFun.Features.Dice.RollOutcome.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_RollAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Dice_RollRequest_"></a> RollAsync\(long, long, RollRequest\)

Rolls the pool as the caller. Owner and Co-DM roll as the DM; a Player rolls for their own hero or freely.

```csharp
public Task<RollOutcome> RollAsync(long campaignId, long userId, RollRequest request)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`request` [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollOutcome](DndMcpAICsharpFun.Features.Dice.RollOutcome.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_RollDeathSaveAsync_System_Int64_System_Int64_System_Int64_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Dice_RollBuff__"></a> RollDeathSaveAsync\(long, long, long, IReadOnlySet<RollBuff\>?\)

The death save of a hero in the running fight, rolled for its player or a DM. The fight takes the turn's save
first (refused: nothing is rolled), then the server rolls, then the fight counts the kept d20 and the total. When it
does not, the roll stays in the history and the outcome is `NotCounted`. Never rerollable.

```csharp
public Task<RollOutcome> RollDeathSaveAsync(long campaignId, long userId, long fighterId, IReadOnlySet<RollBuff>? buffs)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`fighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`buffs` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RollOutcome](DndMcpAICsharpFun.Features.Dice.RollOutcome.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_RollUnsavedAsync_System_Int64_DndMcpAICsharpFun_Features_Dice_RollRequest_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_CampaignLogEntry_DndMcpAICsharpFun_Features_Dice_SimulatedHero_"></a> RollUnsavedAsync\(long, RollRequest, DndVersion, CampaignLogEntry?, SimulatedHero?\)

A roll off the table (the hero page's Simulate tab): the caller's own hero (any campaign or none) or a free roll, bonuses by
<code class="paramref">edition</code>. The faces come from the server's random source; nothing is saved, no actor is asked and
nothing is announced. The entry returned is only for the page to show; its id is 0 and it exists nowhere else.

```csharp
public Task<UnsavedRollOutcome> RollUnsavedAsync(long userId, RollRequest request, DndVersion edition, CampaignLogEntry? again = null, SimulatedHero? simulated = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`request` [RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`again` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)?

`simulated` [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UnsavedRollOutcome](DndMcpAICsharpFun.Features.Dice.UnsavedRollOutcome.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollService_WeightsAsync_System_Threading_CancellationToken_"></a> WeightsAsync\(CancellationToken\)

The books' weights, for what a page says before a roll; null where they aren't to be had.

```csharp
public Task<WeightBook?> WeightsAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)?\>


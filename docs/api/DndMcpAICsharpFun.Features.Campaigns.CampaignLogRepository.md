# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository"></a> Class CampaignLogRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The campaign's shared log of dice rolls and encounter resolutions, behind the access gate: every entry is inserted
as the caller, hidden entries are read only by Owner, Co-DM and admin, and reveal/delete are Owner and Co-DM only.

```csharp
public sealed class CampaignLogRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> CampaignLogRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, ILiveAnnouncer?, DbSessionContext?\)

The campaign's shared log of dice rolls and encounter resolutions, behind the access gate: every entry is inserted
as the caller, hidden entries are read only by Owner, Co-DM and admin, and reveal/delete are Owner and Co-DM only.

```csharp
public CampaignLogRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null, DbSessionContext? session = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_AddCombatAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload_System_String_"></a> AddCombatAsync\(long, long, CombatLogPayload, string?\)

```csharp
public Task<long> AddCombatAsync(long userId, long campaignId, CombatLogPayload payload, string? label)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`payload` [CombatLogPayload](DndMcpAICsharpFun.Features.Campaigns.CombatLogPayload.md)

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_AddEncounterAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Campaigns_EncounterLogPayload_System_String_System_Boolean_"></a> AddEncounterAsync\(long, long, EncounterLogPayload, string?, bool\)

```csharp
public Task<long> AddEncounterAsync(long userId, long campaignId, EncounterLogPayload payload, string? label, bool hidden)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`payload` [EncounterLogPayload](DndMcpAICsharpFun.Features.Campaigns.EncounterLogPayload.md)

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_AddTableRollAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Dice_PoolResult_DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_System_String_System_Boolean_"></a> AddTableRollAsync\(long, long, PoolResult, RollLogPayload, string, bool\)

Adds a table roll's final result as a <code>Roll</code> entry written for <code class="paramref">userId</code>, revealed
unless <code class="paramref">hidden</code>; for the table actor only (system mode). Does not announce: the actor does, after
this commits.

```csharp
public Task<long> AddTableRollAsync(long campaignId, long userId, PoolResult result, RollLogPayload payload, string label, bool hidden = false)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`result` [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

`payload` [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

`label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_DeleteAsync_System_Int64_System_Int64_System_Int64_"></a> DeleteAsync\(long, long, long\)

Deletes an entry; Owner and Co-DM of a live campaign only (others change nothing).

```csharp
public Task DeleteAsync(long id, long campaignId, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_GetByCampaignAsync_System_Int64_System_Int64_System_Nullable_System_Int32__"></a> GetByCampaignAsync\(long, long, int?\)

The campaign's log, newest first, whoever wrote it: what the caller's role may read (row-level security hides
the hidden entries from Players, Viewers and watchers); empty when the caller has no role in the campaign.

```csharp
public Task<List<CampaignLogEntry>> GetByCampaignAsync(long campaignId, long userId, int? take = null)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_GetRollsAsync_System_Int64_System_Int64_System_Int32_"></a> GetRollsAsync\(long, long, int\)

The campaign's latest rolls, newest first, as the caller (row-level security applies); empty without access.

```csharp
public Task<IReadOnlyList<CampaignLogEntry>> GetRollsAsync(long campaignId, long userId, int take = 50)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`take` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_PayloadWithResult_DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_DndMcpAICsharpFun_Features_Dice_PoolResult_System_Boolean_"></a> PayloadWithResult\(RollLogPayload, PoolResult, bool\)

The payload with the dice, bonus and total of <code class="paramref">result</code>, and the old fields filled so
readers that know only those keep working.

```csharp
public static RollLogPayload PayloadWithResult(RollLogPayload payload, PoolResult result, bool rerolled)
```

#### Parameters

`payload` [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

`result` [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

`rerolled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_RevealAsync_System_Int64_System_Int64_System_Int64_"></a> RevealAsync\(long, long, long\)

Reveals a hidden entry; Owner and Co-DM of a live campaign only (others change nothing). The entry of a secret
gift opens the item on its hero's sheet in the same transaction, so it can be refused: by a running fight.

```csharp
public Task<GiftResult> RevealAsync(long id, long campaignId, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_UpdateTableRollAsync_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Dice_PoolResult_DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_"></a> UpdateTableRollAsync\(long, long, PoolResult, RollLogPayload\)

Replaces a table roll's result with a reroll's and marks it rerolled; only a <code>Roll</code> entry of that campaign
changes. For the table actor only (system mode); does not announce.

```csharp
public Task<bool> UpdateTableRollAsync(long entryId, long campaignId, PoolResult result, RollLogPayload payload)
```

#### Parameters

`entryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`result` [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)

`payload` [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>


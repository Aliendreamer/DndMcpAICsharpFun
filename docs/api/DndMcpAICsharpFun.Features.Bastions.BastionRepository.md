# <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository"></a> Class BastionRepository

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Persists Bastions, their hero links and turn log behind the campaign access gate. A Bastion's plan, links,
Stores and campaign change only by its owner; turns by the owner or the campaign's Owner and Co-DM (R5). Campaign members
read each other's Bastions; anything else behaves as not found.

```csharp
public sealed class BastionRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionRepository](DndMcpAICsharpFun.Features.Bastions.BastionRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> BastionRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, ILiveAnnouncer?\)

Persists Bastions, their hero links and turn log behind the campaign access gate. A Bastion's plan, links,
Stores and campaign change only by its owner; turns by the owner or the campaign's Owner and Co-DM (R5). Campaign members
read each other's Bastions; anything else behaves as not found.

```csharp
public BastionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_GoneMessage"></a> GoneMessage

```csharp
public const string GoneMessage = "Not in the Stores any more."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_NotFoundMessage"></a> NotFoundMessage

```csharp
public const string NotFoundMessage = "Bastion not found."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_StaleMessage"></a> StaleMessage

```csharp
public const string StaleMessage = "This Bastion changed in another tab. Reload and try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_AddTurnAsync_System_Int64_DndMcpAICsharpFun_Domain_BastionTurn_System_Int64_"></a> AddTurnAsync\(long, BastionTurn, long\)

Appends a turn to the Bastion's log; null when the Bastion is not the user's.

```csharp
public Task<BastionTurn?> AddTurnAsync(long id, BastionTurn turn, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`turn` [BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_CreateAsync_System_Int64_System_String_System_Int32_"></a> CreateAsync\(long, string, int\)

```csharp
public Task<Bastion> CreateAsync(long userId, string name, int funLevel = 0)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`funLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

Deletes the Bastion with its links and turns (FK cascade). Heroes and campaigns stay.

```csharp
public Task DeleteAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_GetAsync_System_Int64_System_Int64_"></a> GetAsync\(long, long\)

```csharp
public Task<Bastion?> GetAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_LastTurnNumberAsync_System_Int64_System_Int64_"></a> LastTurnNumberAsync\(long, long\)

The highest turn number of the Bastion's log (0 when none or not visible to the caller); reads one number, not the turns.

```csharp
public Task<int> LastTurnNumberAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_LinkHeroAsync_System_Int64_System_Int64_System_Int64_System_Nullable_System_UInt32__"></a> LinkHeroAsync\(long, long, long, uint?\)

```csharp
public Task<LinkResult> LinkHeroAsync(long id, long heroId, long userId, uint? expectedVersion = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LinkResult](DndMcpAICsharpFun.Domain.LinkResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListAsync_System_Int64_"></a> ListAsync\(long\)

```csharp
public Task<List<Bastion>> ListAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListForCampaignAsync_System_Int64_System_Int64_"></a> ListForCampaignAsync\(long, long\)

Every member's Bastion in the campaign, to any role (read-only for Viewers); empty when the caller has no role in it.

```csharp
public Task<List<Bastion>> ListForCampaignAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListForHeroAsync_System_Int64_System_Int64_"></a> ListForHeroAsync\(long, long\)

```csharp
public Task<List<Bastion>> ListForHeroAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListHeroIdsAsync_System_Int64_System_Int64_"></a> ListHeroIdsAsync\(long, long\)

The heroes linked to a Bastion (ids), empty when the caller cannot see the Bastion.

```csharp
public Task<List<long>> ListHeroIdsAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListOwnHeroIdsAsync_System_Collections_Generic_IReadOnlyCollection_System_Int64__System_Int64_"></a> ListOwnHeroIdsAsync\(IReadOnlyCollection<long\>, long\)

The linked hero ids of the user's own Bastions among <code class="paramref">ids</code>, in one query.

```csharp
public Task<ILookup<long, long>> ListOwnHeroIdsAsync(IReadOnlyCollection<long> ids, long userId)
```

#### Parameters

`ids` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ILookup](https://learn.microsoft.com/dotnet/api/system.linq.ilookup\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ListTurnsAsync_System_Int64_System_Int64_"></a> ListTurnsAsync\(long, long\)

The turn log, newest turn first; empty when the caller cannot see the Bastion.

```csharp
public Task<List<BastionTurn>> ListTurnsAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_ReturnToStoresAsync_System_Int64_System_String_System_Int64_"></a> ReturnToStoresAsync\(long, string, long\)

Puts one unit back into the Stores (used when a give-away could not be completed).

```csharp
public Task<uint?> ReturnToStoresAsync(long id, string itemName, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`itemName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[uint](https://learn.microsoft.com/dotnet/api/system.uint32)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_SaveAsync_DndMcpAICsharpFun_Domain_Bastion_System_Int64_"></a> SaveAsync\(Bastion, long\)

Saves the planner's fields (name, fun level/ticks, turn length, special and basic picks, history); play
state is never written here. The campaign changes only through `SetCampaignAsync`. Returns an error
string (not found, or `StaleMessage` when the row's version is not the bastion's) or null, and then
<code>bastion.Version</code> is the new version.

```csharp
public Task<string?> SaveAsync(Bastion bastion, long userId)
```

#### Parameters

`bastion` [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_SaveTurnAsync_DndMcpAICsharpFun_Domain_Bastion_DndMcpAICsharpFun_Domain_BastionTurn_System_Int64_System_Int32_"></a> SaveTurnAsync\(Bastion, BastionTurn, long, int\)

Saves a finished turn and the Bastion's new state (day, layout, stores, gold, history) in one
transaction. Returns an error string (null on success); a turn number that is already taken, because another
turn was saved meanwhile, comes back as an error and nothing is changed.

```csharp
public Task<string?> SaveTurnAsync(Bastion bastion, BastionTurn turn, long userId, int expectedDay)
```

#### Parameters

`bastion` [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

`turn` [BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedDay` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_SetCampaignAsync_System_Int64_System_Nullable_System_Int64__System_Int64_System_Nullable_System_UInt32__"></a> SetCampaignAsync\(long, long?, long, uint?\)

Sets or clears (null) the Bastion's campaign. The campaign must be the user's 2024 campaign and every
linked hero must belong to it.

```csharp
public Task<LinkResult> SetCampaignAsync(long id, long? campaignId, long userId, uint? expectedVersion = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LinkResult](DndMcpAICsharpFun.Domain.LinkResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_SpendGoldAsync_System_Int64_System_Int32_System_String_System_Int64_System_Nullable_System_UInt32__"></a> SpendGoldAsync\(long, int, string, long, uint?\)

Takes <code class="paramref">amount</code> GP out of the Stores' gold and adds one History entry; refused with an error
string for a stale version, a bad amount or too little gold. Returns the new gold, history and version.

```csharp
public Task<GoldSpend> SpendGoldAsync(long id, int amount, string note, long userId, uint? expectedVersion = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`note` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GoldSpend](DndMcpAICsharpFun.Features.Bastions.GoldSpend.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_TakeFromStoresAsync_System_Int64_System_String_System_Int64_System_Nullable_System_UInt32__"></a> TakeFromStoresAsync\(long, string, long, uint?\)

Takes one unit of a stored item out of the Bastion's Stores (an item left at 0 is removed). Reads the row's
current Stores, so a stale page can't take what is gone. Returns the Stores afterwards, or null when the Bastion is
not the user's or the item is not there.

```csharp
public Task<StoreTake> TakeFromStoresAsync(long id, string itemName, long userId, uint? expectedVersion = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`itemName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StoreTake](DndMcpAICsharpFun.Features.Bastions.StoreTake.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionRepository_UnlinkHeroAsync_System_Int64_System_Int64_System_Int64_System_Nullable_System_UInt32__"></a> UnlinkHeroAsync\(long, long, long, uint?\)

Removes the link and that hero's special facility picks; the turn log is untouched.

```csharp
public Task<LinkResult> UnlinkHeroAsync(long id, long heroId, long userId, uint? expectedVersion = null)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`expectedVersion` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LinkResult](DndMcpAICsharpFun.Domain.LinkResult.md)\>


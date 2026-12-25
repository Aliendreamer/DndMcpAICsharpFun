# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiftRepository"></a> Class RewardGiftRepository

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

Gives a campaign encounter's reward to the party: in one transaction it is marked given, the coins and items arrive and
the log tells it, or nothing happens. The database lets only the Owner and Co-DMs of a live campaign do it. A look-only
session throws <code>LookOnlyException</code>.

```csharp
public sealed class RewardGiftRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardGiftRepository](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiftRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiftRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_DndMcpAICsharpFun_Features_Encounters_Treasure_ITreasureSource_System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> RewardGiftRepository\(IDbContextFactory<AppDbContext\>, IEquipmentCatalog, ITreasureSource, TimeProvider, ILiveAnnouncer?\)

Gives a campaign encounter's reward to the party: in one transaction it is marked given, the coins and items arrive and
the log tells it, or nothing happens. The database lets only the Owner and Co-DMs of a live campaign do it. A look-only
session throws <code>LookOnlyException</code>.

```csharp
public RewardGiftRepository(IDbContextFactory<AppDbContext> dbf, IEquipmentCatalog catalog, ITreasureSource treasure, TimeProvider clock, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`catalog` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`treasure` [ITreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiftRepository_GiveAsync_System_Int64_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare__System_Threading_CancellationToken_"></a> GiveAsync\(long, EncounterReward, IReadOnlyList<HeroShare\>, CancellationToken\)

```csharp
public Task<RewardGiveResult> GiveAsync(long campaignEncounterId, EncounterReward shown, IReadOnlyList<HeroShare> shares, CancellationToken ct)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`shown` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

The reward the DM saw; a stored one that differs refuses the give.

`shares` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroShare](DndMcpAICsharpFun.Features.Encounters.Treasure.HeroShare.md)\>

What each hero gets; what no share takes stays ungiven, and the log names such items.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RewardGiveResult](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiveResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiftRepository_ListPendingAsync_System_Int64_System_Threading_CancellationToken_"></a> ListPendingAsync\(long, CancellationToken\)

The rewards of a campaign that wait after a fight marked "Defeated": not empty and not given. Empty for who
may not give them.

```csharp
public Task<IReadOnlyList<RewardOffer>> ListPendingAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiftRepository_ReadAsync_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, CancellationToken\)

Null when there is nothing to give: the caller may not see it, the campaign is archived, or the encounter has
no reward, gave it already or was never fought to its end.

```csharp
public Task<RewardOffer?> ReadAsync(long campaignEncounterId, CancellationToken ct)
```

#### Parameters

`campaignEncounterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RewardOffer](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardOffer.md)?\>


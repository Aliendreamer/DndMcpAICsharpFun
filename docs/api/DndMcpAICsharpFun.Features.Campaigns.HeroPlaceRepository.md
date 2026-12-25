# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository"></a> Class HeroPlaceRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Which hero a person plays in a campaign: bringing one, asking for a change, the DM's answer, and marking a hero dead
or alive. Database functions check the caller and make every change. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public sealed class HeroPlaceRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroPlaceRepository](DndMcpAICsharpFun.Features.Campaigns.HeroPlaceRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes_"></a> HeroPlaceRepository\(IDbContextFactory<AppDbContext\>, ILiveAnnouncer?, IFightLateHeroes?\)

Which hero a person plays in a campaign: bringing one, asking for a change, the DM's answer, and marking a hero dead
or alive. Database functions check the caller and make every change. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public HeroPlaceRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`late` [IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_ActivateAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ActivateAsync\(long, long, CancellationToken\)

For the Owner and Co-DMs: a former hero plays again while its player has no active one.

```csharp
public Task<HeroChangeResult> ActivateAsync(long campaignId, long heroId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_AnswerAsync_System_Int64_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> AnswerAsync\(long, long, long, bool, CancellationToken\)

For the Owner and Co-DMs. <code class="paramref">heroId</code> is the hero the DM was shown: when the request names
another one by now, the answer is `Gone` and nothing changes.

```csharp
public Task<HeroChangeResult> AnswerAsync(long campaignId, long userId, long heroId, bool allow, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`allow` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_CancelAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelAsync\(long, CancellationToken\)

Drops the caller's own request, open or refused; false when there is none.

```csharp
public Task<bool> CancelAsync(long campaignId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_ChangeAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> ChangeAsync\(long, long, CancellationToken\)

Makes the hero the caller's active one, or asks the DM to.

```csharp
public Task<HeroChangeResult> ChangeAsync(long campaignId, long heroId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_MarkAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> MarkAsync\(long, long, bool, CancellationToken\)

For the Owner and Co-DMs: marks a hero of the campaign dead or alive.

```csharp
public Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`alive` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroChangeResult](DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_OwnRequestAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> OwnRequestAsync\(long, long, CancellationToken\)

The request of <code class="paramref">userId</code>, who must be the caller; null when there is none.

```csharp
public Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_PlaceAsync_System_Int64_System_Threading_CancellationToken_"></a> PlaceAsync\(long, CancellationToken\)

```csharp
public Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroPlace](DndMcpAICsharpFun.Features.Campaigns.HeroPlace.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroPlaceRepository_RequestsAsync_System_Int64_System_Threading_CancellationToken_"></a> RequestsAsync\(long, CancellationToken\)

The open requests, oldest first; empty for anyone but the Owner and Co-DMs.

```csharp
public Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct = default)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroRequestView](DndMcpAICsharpFun.Features.Campaigns.HeroRequestView.md)\>\>


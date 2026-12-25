# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroAuraRepository"></a> Class HeroAuraRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Each hero's aura state on the Game table (standing in an Aura of Protection, aura switched on). Row-level security
decides who may change which hero; a refusal reads as <code>false</code>, never as an error. A hero without a row has
`Default`.

```csharp
public sealed class HeroAuraRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroAuraRepository](DndMcpAICsharpFun.Features.Campaigns.HeroAuraRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroAuraRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> HeroAuraRepository\(IDbContextFactory<AppDbContext\>, ILiveAnnouncer?\)

Each hero's aura state on the Game table (standing in an Aura of Protection, aura switched on). Row-level security
decides who may change which hero; a refusal reads as <code>false</code>, never as an error. A hero without a row has
`Default`.

```csharp
public HeroAuraRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroAuraRepository_ForCampaignAsync_System_Int64_System_Threading_CancellationToken_"></a> ForCampaignAsync\(long, CancellationToken\)

The stored states of the campaign's heroes that have one. Rows left behind by a hero that moved to another
campaign are ignored.

```csharp
public Task<IReadOnlyDictionary<long, AuraState>> ForCampaignAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroAuraRepository_SetAsync_System_Int64_System_Int64_System_Nullable_System_Boolean__System_Nullable_System_Boolean__System_Threading_CancellationToken_"></a> SetAsync\(long, long, bool?, bool?, CancellationToken\)

Sets one hero's aura state; a null value is left as it is (a new row takes the default). False when the
change is refused (no right, hero not in the campaign, archived campaign, look-only session).

```csharp
public Task<bool> SetAsync(long campaignId, long heroId, bool? inAura, bool? auraOn, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`inAura` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`auraOn` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>


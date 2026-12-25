# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository"></a> Class RestRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

Short and long rests, for one hero or the party. Row-level security decides who may; each call is one transaction
that holds the heroes' state rows, so a second press, another rest or joining a fight waits and then sees the outcome.
A campaign's finished rest is written to its log in the same transaction. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public sealed class RestRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestRepository](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_Resolution_IFeatureUseSource_DndMcpAICsharpFun_Features_Dice_IRandomSource_System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository__"></a> RestRepository\(IDbContextFactory<AppDbContext\>, IClassDataSource, IFeatureUseSource, IRandomSource, TimeProvider, ILiveAnnouncer?, ILogger<RestRepository\>?\)

Short and long rests, for one hero or the party. Row-level security decides who may; each call is one transaction
that holds the heroes' state rows, so a second press, another rest or joining a fight waits and then sees the outcome.
A campaign's finished rest is written to its log in the same transaction. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public RestRepository(IDbContextFactory<AppDbContext> dbf, IClassDataSource classes, IFeatureUseSource uses, IRandomSource random, TimeProvider time, ILiveAnnouncer? live = null, ILogger<RestRepository>? logger = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`uses` [IFeatureUseSource](DndMcpAICsharpFun.Features.Resolution.IFeatureUseSource.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[RestRepository](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_CancelShortAsync_System_Int64_System_Threading_CancellationToken_"></a> CancelShortAsync\(long, CancellationToken\)

Closes the open rest: what was rolled stays, nothing else is given.

```csharp
public Task<RestResult> CancelShortAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_FinishPartyShortAsync_System_Int64_System_Threading_CancellationToken_"></a> FinishPartyShortAsync\(long, CancellationToken\)

Finishes every open short rest of the campaign's heroes; what a player may choose stays unused.

```csharp
public Task<PartyRestResult> FinishPartyShortAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PartyRestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_FinishShortAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_ShortRestOptions_System_Threading_CancellationToken_"></a> FinishShortAsync\(long, ShortRestOptions, CancellationToken\)

```csharp
public Task<RestResult> FinishShortAsync(long heroId, ShortRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [ShortRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.ShortRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_LongAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_DateTime_System_Threading_CancellationToken_"></a> LongAsync\(long, LongRestOptions, DateTime, CancellationToken\)

Takes the long rest the page showed: <code class="paramref">seenStamp</code> is its
`StateStamp`.

```csharp
public Task<RestResult> LongAsync(long heroId, LongRestOptions options, DateTime seenStamp, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`seenStamp` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_PartyLongAsync_System_Int64_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_DateTime__System_Threading_CancellationToken_"></a> PartyLongAsync\(long, IReadOnlyDictionary<long, DateTime\>, CancellationToken\)

A long rest, at once, for those of the campaign's heroes who may take one. <code class="paramref">seen</code> is the
`StateStamp` the page showed for each: a hero that changed since is left out.

```csharp
public Task<PartyRestResult> PartyLongAsync(long campaignId, IReadOnlyDictionary<long, DateTime> seen, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`seen` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PartyRestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_PartyReadAsync_System_Int64_System_Threading_CancellationToken_"></a> PartyReadAsync\(long, CancellationToken\)

Every active hero of the campaign the user sees, each as `ReadAsync` with the first choices
reads it, in one query per kind of row.

```csharp
public Task<IReadOnlyList<PartyRestRead>> PartyReadAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestRead.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_PartyShortAsync_System_Int64_System_Collections_Generic_IReadOnlyList_System_Int64__System_Threading_CancellationToken_"></a> PartyShortAsync\(long, IReadOnlyList<long\>, CancellationToken\)

Opens a short rest for each of the campaign's <code class="paramref">heroIds</code> who may take one; a rest of
their own that is open already joins, with what was rolled. One that is in a party's entry already stays as it is.
The players roll their own.

```csharp
public Task<PartyRestResult> PartyShortAsync(long campaignId, IReadOnlyList<long> heroIds, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PartyRestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_ReadAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Rests_LongRestOptions_System_Threading_CancellationToken_"></a> ReadAsync\(long, LongRestOptions, CancellationToken\)

Null when the hero is hidden or gone. A hit dice choice that does not add up gives an empty long
preview and `WrongDice`.

```csharp
public Task<HeroRestRead?> ReadAsync(long heroId, LongRestOptions options, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`options` [LongRestOptions](DndMcpAICsharpFun.Features.Campaigns.Rests.LongRestOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_RollAsync_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> RollAsync\(long, int, CancellationToken\)

```csharp
public Task<RestResult> RollAsync(long heroId, int size, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestRepository_StartShortAsync_System_Int64_System_Threading_CancellationToken_"></a> StartShortAsync\(long, CancellationToken\)

```csharp
public Task<RestResult> StartShortAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)\>


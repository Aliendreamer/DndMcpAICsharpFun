# <a id="DndMcpAICsharpFun_Features_Maps_MapRepository"></a> Class MapRepository

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

The library maps linked to a campaign; every <code>mapId</code> is the library map's id. Row-level security decides who
reads and writes (a hidden map only reaches the Owner and Co-DMs); a refusal returns false/null and announces nothing.

```csharp
public sealed class MapRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapRepository](DndMcpAICsharpFun.Features.Maps.MapRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> MapRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

The library maps linked to a campaign; every <code>mapId</code> is the library map's id. Row-level security decides who
reads and writes (a hidden map only reaches the Owner and Co-DMs); a refusal returns false/null and announces nothing.

```csharp
public MapRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_MaxPerCampaign"></a> MaxPerCampaign

```csharp
public const int MaxPerCampaign = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_PageSize"></a> PageSize

```csharp
public const int PageSize = 24
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_GetAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> GetAsync\(long, long, CancellationToken\)

```csharp
public Task<CampaignMapView?> GetAsync(long campaignId, long mapId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_LinkAsync_System_Int64_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> LinkAsync\(long, long, long, CancellationToken\)

Links one of the user's own maps, hidden. The database refuses another user's map.

```csharp
public Task<LinkMapResult> LinkAsync(long userId, long campaignId, long mapId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LinkMapResult](DndMcpAICsharpFun.Features.Maps.LinkMapResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_LinkedMapIdsAsync_System_Int64_System_Threading_CancellationToken_"></a> LinkedMapIdsAsync\(long, CancellationToken\)

The maps already in the campaign, as far as the user may read them.

```csharp
public Task<IReadOnlySet<long>> LinkedMapIdsAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_ListPageAsync_System_Int64_System_Nullable_System_Int64__System_Threading_CancellationToken_"></a> ListPageAsync\(long, long?, CancellationToken\)

```csharp
public Task<MapPage> ListPageAsync(long campaignId, long? beforeLinkId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`beforeLinkId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

The `LinkId` of the last map already read.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MapPage](DndMcpAICsharpFun.Features.Maps.MapPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_OnTableAsync_System_Int64_System_Threading_CancellationToken_"></a> OnTableAsync\(long, CancellationToken\)

```csharp
public Task<CampaignMapView?> OnTableAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)?\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_SetOnTableAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetOnTableAsync\(long, long, bool, CancellationToken\)

Putting a map on the table also shows it to players and takes the one before off.

```csharp
public Task<bool> SetOnTableAsync(long campaignId, long mapId, bool onTable, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`onTable` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_SetShownAsync_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetShownAsync\(long, long, bool, CancellationToken\)

Hiding a map also takes it off the table.

```csharp
public Task<bool> SetShownAsync(long campaignId, long mapId, bool shown, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`shown` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Maps_MapRepository_UnlinkAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> UnlinkAsync\(long, long, CancellationToken\)

Takes the map out of the campaign; it stays in its owner's library.

```csharp
public Task<bool> UnlinkAsync(long campaignId, long mapId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>


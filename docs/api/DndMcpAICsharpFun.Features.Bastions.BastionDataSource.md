# <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource"></a> Class BastionDataSource

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads the Bastion facilities (<code>BastionFacility</code> entities of the 2024 edition) and the book's Bastion tables
(structured tables of the 2024 DMG, <code>dmg24.table.*</code>). Cached six hours (keys <code>bastion:facilities:2024:v3</code> and
<code>bastion:rules:2024</code>); an empty answer is kept thirty seconds. A missing table gives empty rules, not an error.

```csharp
public sealed class BastionDataSource : IBastionDataSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionDataSource](DndMcpAICsharpFun.Features.Bastions.BastionDataSource.md)

#### Implements

[IBastionDataSource](DndMcpAICsharpFun.Features.Bastions.IBastionDataSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_System_Nullable_System_TimeSpan__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Bastions_BastionDataSource__"></a> BastionDataSource\(IEntityRetrievalService, IDbContextFactory<AppDbContext\>, IFusionCache, TimeSpan?, ILogger<BastionDataSource\>?\)

Reads the Bastion facilities (<code>BastionFacility</code> entities of the 2024 edition) and the book's Bastion tables
(structured tables of the 2024 DMG, <code>dmg24.table.*</code>). Cached six hours (keys <code>bastion:facilities:2024:v3</code> and
<code>bastion:rules:2024</code>); an empty answer is kept thirty seconds. A missing table gives empty rules, not an error.

```csharp
public BastionDataSource(IEntityRetrievalService retrieval, IDbContextFactory<AppDbContext> dbf, IFusionCache cache, TimeSpan? emptyDuration = null, ILogger<BastionDataSource>? log = null)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

`emptyDuration` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BastionDataSource](DndMcpAICsharpFun.Features.Bastions.BastionDataSource.md)\>?

## Fields

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_CacheDuration"></a> CacheDuration

```csharp
public static readonly TimeSpan CacheDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_EmptyDuration"></a> EmptyDuration

```csharp
public static readonly TimeSpan EmptyDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_FacilitiesKey"></a> FacilitiesKey

```csharp
public const string FacilitiesKey = "bastion:facilities:2024:v3"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_RulesKey"></a> RulesKey

```csharp
public const string RulesKey = "bastion:rules:2024"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_GetFacilitiesAsync_System_Threading_CancellationToken_"></a> GetFacilitiesAsync\(CancellationToken\)

Every 2024 Bastion facility, basic first then by level and name.

```csharp
public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionDataSource_GetRulesAsync_System_Threading_CancellationToken_"></a> GetRulesAsync\(CancellationToken\)

The slot, price, crafting and event tables.

```csharp
public Task<BastionRules> GetRulesAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)\>


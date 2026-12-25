# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCatalog"></a> Class MonsterCatalog

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The monsters the manual picker offers, per rules edition: read from `ListAllAsync`
once and kept in the cache (the list is a full scan of the entity store, so it is not read on every keystroke).
An empty list is kept only briefly: it may come from a half-loaded store.

```csharp
public sealed class MonsterCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterCatalog](DndMcpAICsharpFun.Features.Encounters.MonsterCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCatalog__ctor_DndMcpAICsharpFun_Features_Encounters_IEncounterMonsterSource_ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> MonsterCatalog\(IEncounterMonsterSource, IFusionCache\)

The monsters the manual picker offers, per rules edition: read from `ListAllAsync`
once and kept in the cache (the list is a full scan of the entity store, so it is not read on every keystroke).
An empty list is kept only briefly: it may come from a half-loaded store.

```csharp
public MonsterCatalog(IEncounterMonsterSource source, IFusionCache cache)
```

#### Parameters

`source` [IEncounterMonsterSource](DndMcpAICsharpFun.Features.Encounters.IEncounterMonsterSource.md)

`cache` IFusionCache

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCatalog_CacheDuration"></a> CacheDuration

```csharp
public static readonly TimeSpan CacheDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCatalog_CacheName"></a> CacheName

```csharp
public const string CacheName = "encounter-monsters"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterCatalog_GetAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAsync\(DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<MonsterRef>> GetAsync(DndVersion ed, CancellationToken ct)
```

#### Parameters

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>\>


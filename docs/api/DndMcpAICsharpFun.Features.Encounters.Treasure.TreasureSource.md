# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureSource"></a> Class TreasureSource

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

The projected tables. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public sealed class TreasureSource : ITreasureSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureSource.md)

#### Implements

[ITreasureSource](DndMcpAICsharpFun.Features.Encounters.Treasure.ITreasureSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureSource__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> TreasureSource\(IDbContextFactory<AppDbContext\>, IFusionCache\)

The projected tables. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public TreasureSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_TreasureSource_GetAsync_System_Threading_CancellationToken_"></a> GetAsync\(CancellationToken\)

```csharp
public Task<TreasureBook> GetAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[TreasureBook](DndMcpAICsharpFun.Features.Encounters.Treasure.TreasureBook.md)\>


# <a id="DndMcpAICsharpFun_Features_Resolution_ItemWeightSource"></a> Class ItemWeightSource

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

The projected weights. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public sealed class ItemWeightSource : IItemWeightSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ItemWeightSource](DndMcpAICsharpFun.Features.Resolution.ItemWeightSource.md)

#### Implements

[IItemWeightSource](DndMcpAICsharpFun.Features.Resolution.IItemWeightSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_ItemWeightSource__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> ItemWeightSource\(IDbContextFactory<AppDbContext\>, IFusionCache\)

The projected weights. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public ItemWeightSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_ItemWeightSource_GetAsync_System_Threading_CancellationToken_"></a> GetAsync\(CancellationToken\)

```csharp
public Task<WeightBook> GetAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[WeightBook](DndMcpAICsharpFun.Features.Resolution.WeightBook.md)\>


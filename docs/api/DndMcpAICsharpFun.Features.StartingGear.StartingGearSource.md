# <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearSource"></a> Class StartingGearSource

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

The projected packages. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public sealed class StartingGearSource : IStartingGearSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingGearSource](DndMcpAICsharpFun.Features.StartingGear.StartingGearSource.md)

#### Implements

[IStartingGearSource](DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearSource__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> StartingGearSource\(IDbContextFactory<AppDbContext\>, IFusionCache\)

The projected packages. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public StartingGearSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

## Methods

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearSource_GetAsync_System_Threading_CancellationToken_"></a> GetAsync\(CancellationToken\)

```csharp
public Task<StartingGearBook> GetAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[StartingGearBook](DndMcpAICsharpFun.Features.StartingGear.StartingGearBook.md)\>


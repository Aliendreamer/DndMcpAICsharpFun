# <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUseSource"></a> Class FeatureUseSource

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

The projected uses of an edition. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public sealed class FeatureUseSource : IFeatureUseSource
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureUseSource](DndMcpAICsharpFun.Features.Resolution.FeatureUseSource.md)

#### Implements

[IFeatureUseSource](DndMcpAICsharpFun.Features.Resolution.IFeatureUseSource.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUseSource__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ZiggyCreatures_Caching_Fusion_IFusionCache_System_Nullable_System_TimeSpan__"></a> FeatureUseSource\(IDbContextFactory<AppDbContext\>, IFusionCache, TimeSpan?\)

The projected uses of an edition. Kept in the "levelup" cache, which a book change and a projection empty.

```csharp
public FeatureUseSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache, TimeSpan? emptyDuration = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`cache` IFusionCache

`emptyDuration` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUseSource_EmptyDuration"></a> EmptyDuration

```csharp
public static readonly TimeSpan EmptyDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_FeatureUseSource_ListAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ListAsync\(DndVersion, CancellationToken\)

```csharp
public Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>\>


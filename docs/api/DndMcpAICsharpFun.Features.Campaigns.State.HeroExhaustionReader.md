# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroExhaustionReader"></a> Class HeroExhaustionReader

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class HeroExhaustionReader : IHeroExhaustion
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroExhaustionReader](DndMcpAICsharpFun.Features.Campaigns.State.HeroExhaustionReader.md)

#### Implements

[IHeroExhaustion](DndMcpAICsharpFun.Features.Campaigns.State.IHeroExhaustion.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroExhaustionReader__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Campaigns_State_HeroExhaustionReader__"></a> HeroExhaustionReader\(IDbContextFactory<AppDbContext\>, ILogger<HeroExhaustionReader\>\)

```csharp
public HeroExhaustionReader(IDbContextFactory<AppDbContext> dbf, ILogger<HeroExhaustionReader> logger)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[HeroExhaustionReader](DndMcpAICsharpFun.Features.Campaigns.State.HeroExhaustionReader.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroExhaustionReader_ReadAsync_System_Collections_Generic_IReadOnlyCollection_System_Int64__"></a> ReadAsync\(IReadOnlyCollection<long\>\)

By hero id, as the current user may read them; only levels above 0. Never throws: a failed read is empty.

```csharp
public Task<IReadOnlyDictionary<long, int>> ReadAsync(IReadOnlyCollection<long> heroIds)
```

#### Parameters

`heroIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>\>


# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository"></a> Class HeroStateRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads and changes a hero's state. Row-level security decides who may do either; a step holds the hero's row while the
rule checks the limit, so two presses at once both count and neither overwrites the other.

```csharp
public sealed class HeroStateRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStateRepository](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_Resolution_IFeatureUseSource_DndMcpAICsharpFun_Features_Dice_IRandomSource_System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository__DndMcpAICsharpFun_Features_Combat_Live_IFightHeroMax_DndMcpAICsharpFun_Features_Resolution_IItemWeightSource_"></a> HeroStateRepository\(IDbContextFactory<AppDbContext\>, IClassDataSource, IFeatureUseSource, IRandomSource, TimeProvider, ILiveAnnouncer?, ILogger<HeroStateRepository\>?, IFightHeroMax?, IItemWeightSource?\)

Reads and changes a hero's state. Row-level security decides who may do either; a step holds the hero's row while the
rule checks the limit, so two presses at once both count and neither overwrites the other.

```csharp
public HeroStateRepository(IDbContextFactory<AppDbContext> dbf, IClassDataSource classes, IFeatureUseSource uses, IRandomSource random, TimeProvider time, ILiveAnnouncer? live = null, ILogger<HeroStateRepository>? logger = null, IFightHeroMax? fights = null, IItemWeightSource? weights = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`uses` [IFeatureUseSource](DndMcpAICsharpFun.Features.Resolution.IFeatureUseSource.md)

`random` [IRandomSource](DndMcpAICsharpFun.Features.Dice.IRandomSource.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[HeroStateRepository](DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository.md)\>?

`fights` [IFightHeroMax](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroMax.md)?

`weights` [IItemWeightSource](DndMcpAICsharpFun.Features.Resolution.IItemWeightSource.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository_ReadAsync_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, CancellationToken\)

Null when the hero is hidden or gone.

```csharp
public Task<HeroNowRead?> ReadAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroNowRead](DndMcpAICsharpFun.Features.Campaigns.State.HeroNowRead.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStateRepository_StepAsync_System_Int64_DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_System_Threading_CancellationToken_"></a> StepAsync\(long, HeroStep, CancellationToken\)

Takes one step. A look-only session throws <code>LookOnlyException</code>.

```csharp
public Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`step` [HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroStepResult](DndMcpAICsharpFun.Features.Campaigns.State.HeroStepResult.md)\>


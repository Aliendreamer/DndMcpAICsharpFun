# <a id="DndMcpAICsharpFun_Features_LevelUp_HeroCreationService"></a> Class HeroCreationService

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
Nothing is saved unless every check and the engine step pass.

```csharp
public sealed class HeroCreationService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroCreationService](DndMcpAICsharpFun.Features.LevelUp.HeroCreationService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroCreationService__ctor_DndMcpAICsharpFun_Features_LevelUp_LevelUpEngine_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_DndMcpAICsharpFun_Features_LevelUp_IOriginData_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirementService_DndMcpAICsharpFun_Features_LevelUp_ILanguageCatalog_DndMcpAICsharpFun_Features_StartingGear_IStartingGearSource_DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_"></a> HeroCreationService\(LevelUpEngine, IClassDataSource, IOriginData, HeroRepository, PopularBuildRepository, BuildRequirementService, ILanguageCatalog, IStartingGearSource, IEquipmentCatalog\)

Builds a practice hero: validates the origin, applies level 1 through the engine, saves hero and snapshot.
Nothing is saved unless every check and the engine step pass.

```csharp
public HeroCreationService(LevelUpEngine engine, IClassDataSource classes, IOriginData origins, HeroRepository heroes, PopularBuildRepository builds, BuildRequirementService requirements, ILanguageCatalog languages, IStartingGearSource gearBooks, IEquipmentCatalog equipment)
```

#### Parameters

`engine` [LevelUpEngine](DndMcpAICsharpFun.Features.LevelUp.LevelUpEngine.md)

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

`origins` [IOriginData](DndMcpAICsharpFun.Features.LevelUp.IOriginData.md)

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`builds` [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

`requirements` [BuildRequirementService](DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirementService.md)

`languages` [ILanguageCatalog](DndMcpAICsharpFun.Features.LevelUp.ILanguageCatalog.md)

`gearBooks` [IStartingGearSource](DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource.md)

`equipment` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroCreationService_CreateAsync_System_Int64_DndMcpAICsharpFun_Features_LevelUp_NewHeroInput_System_Threading_CancellationToken_"></a> CreateAsync\(long, NewHeroInput, CancellationToken\)

```csharp
public Task<CreateResult> CreateAsync(long userId, NewHeroInput input, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`input` [NewHeroInput](DndMcpAICsharpFun.Features.LevelUp.NewHeroInput.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CreateResult](DndMcpAICsharpFun.Features.LevelUp.CreateResult.md)\>


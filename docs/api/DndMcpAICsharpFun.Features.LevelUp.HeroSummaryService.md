# <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummaryService"></a> Class HeroSummaryService

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Works the summary out of the sheet alone (its features, classes, proficiencies and slots); no model is
involved.

```csharp
public sealed class HeroSummaryService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroSummaryService](DndMcpAICsharpFun.Features.LevelUp.HeroSummaryService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummaryService__ctor_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> HeroSummaryService\(PopularBuildRepository, IClassDataSource\)

Works the summary out of the sheet alone (its features, classes, proficiencies and slots); no model is
involved.

```csharp
public HeroSummaryService(PopularBuildRepository builds, IClassDataSource classes)
```

#### Parameters

`builds` [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

`classes` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummaryService_AskPrompt_System_Int64_System_String_"></a> AskPrompt\(long, string\)

The companion chat link prefill for a hero snapshot.

```csharp
public static string AskPrompt(long snapshotId, string heroName)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_HeroSummaryService_BuildAsync_DndMcpAICsharpFun_Domain_CharacterSheet_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> BuildAsync\(CharacterSheet, DndVersion, CancellationToken\)

```csharp
public Task<HeroSummary> BuildAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroSummary](DndMcpAICsharpFun.Features.LevelUp.HeroSummary.md)\>


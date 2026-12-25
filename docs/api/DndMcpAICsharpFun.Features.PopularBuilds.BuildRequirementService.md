# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirementService"></a> Class BuildRequirementService

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Works out a build's needs from the class data. Scoped because the class data source is.

```csharp
public sealed class BuildRequirementService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRequirementService](DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirementService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirementService__ctor_DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_"></a> BuildRequirementService\(IClassDataSource\)

Works out a build's needs from the class data. Scoped because the class data source is.

```csharp
public BuildRequirementService(IClassDataSource data)
```

#### Parameters

`data` [IClassDataSource](DndMcpAICsharpFun.Features.LevelUp.IClassDataSource.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildRequirementService_NeedsAsync_DndMcpAICsharpFun_Domain_PopularBuild_System_Threading_CancellationToken_"></a> NeedsAsync\(PopularBuild, CancellationToken\)

```csharp
public Task<IReadOnlyList<ScoreNeed>> NeedsAsync(PopularBuild build, CancellationToken ct = default)
```

#### Parameters

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)\>\>


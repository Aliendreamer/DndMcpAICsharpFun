# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService"></a> Class BuildFollowService

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero following a curated build: link, unlink, compare, status and per-level guidance. Never
changes the hero's levels; every call is scoped to the acting user.

```csharp
public sealed class BuildFollowService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildFollowService](DndMcpAICsharpFun.Features.PopularBuilds.BuildFollowService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_"></a> BuildFollowService\(HeroRepository, PopularBuildRepository\)

A hero following a curated build: link, unlink, compare, status and per-level guidance. Never
changes the hero's levels; every call is scoped to the acting user.

```csharp
public BuildFollowService(HeroRepository heroes, PopularBuildRepository builds)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`builds` [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_CompareAsync_System_Int64_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> CompareAsync\(long, long, int, CancellationToken\)

Compares the hero with a build without linking anything; null for an unknown hero or build.

```csharp
public Task<BuildCompare?> CompareAsync(long heroId, long userId, int buildId, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`buildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildCompare](DndMcpAICsharpFun.Features.PopularBuilds.BuildCompare.md)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_GuidanceAsync_System_Int64_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> GuidanceAsync\(long, long, int, CancellationToken\)

The build and its row for a character level; null when not linked, the build is gone or its
edition no longer matches the hero's.

```csharp
public Task<BuildGuidance?> GuidanceAsync(long heroId, long userId, int characterLevel, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`characterLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BuildGuidance](DndMcpAICsharpFun.Features.PopularBuilds.BuildGuidance.md)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_LinkAsync_System_Int64_System_Int64_System_Int32_System_Threading_CancellationToken_"></a> LinkAsync\(long, long, int, CancellationToken\)

Error text, or null when the link was stored.

```csharp
public Task<string?> LinkAsync(long heroId, long userId, int buildId, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`buildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_StatusAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> StatusAsync\(long, long, CancellationToken\)

```csharp
public Task<HeroBuildStatus?> StatusAsync(long heroId, long userId, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_StatusFor_DndMcpAICsharpFun_Domain_Hero_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_PopularBuild_"></a> StatusFor\(Hero, DndVersion, PopularBuild?\)

Pure status for a hero whose build is already loaded (the hero list).

```csharp
public HeroBuildStatus? StatusFor(Hero hero, DndVersion edition, PopularBuild? build)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?

#### Returns

 [HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildFollowService_UnlinkAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> UnlinkAsync\(long, long, CancellationToken\)

```csharp
public Task UnlinkAsync(long heroId, long userId, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


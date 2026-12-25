# <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService"></a> Class PopularBuildService

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Validation, admin-gated writes and filtering for popular builds.

```csharp
public sealed class PopularBuildService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PopularBuildService](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService__ctor_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_Microsoft_AspNetCore_Authorization_IAuthorizationService_System_TimeProvider_DndMcpAICsharpFun_Features_PopularBuilds_BuildPickValidator_"></a> PopularBuildService\(PopularBuildRepository, IAuthorizationService, TimeProvider, BuildPickValidator\)

Validation, admin-gated writes and filtering for popular builds.

```csharp
public PopularBuildService(PopularBuildRepository repo, IAuthorizationService authz, TimeProvider time, BuildPickValidator picks)
```

#### Parameters

`repo` [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

`authz` [IAuthorizationService](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization.iauthorizationservice)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`picks` [BuildPickValidator](DndMcpAICsharpFun.Features.PopularBuilds.BuildPickValidator.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService_DeleteAsync_System_Security_Claims_ClaimsPrincipal_System_Int32_System_Threading_CancellationToken_"></a> DeleteAsync\(ClaimsPrincipal, int, CancellationToken\)

```csharp
public Task<bool> DeleteAsync(ClaimsPrincipal user, int id, CancellationToken ct = default)
```

#### Parameters

`user` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService_Filter_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Domain_PopularBuild__System_String_System_String_System_String_"></a> Filter\(IEnumerable<PopularBuild\>, string?, string?, string?\)

```csharp
public static IReadOnlyList<PopularBuild> Filter(IEnumerable<PopularBuild> builds, string? edition, string? @class, string? tag)
```

#### Parameters

`builds` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)\>

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`class` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService_SaveAsync_System_Security_Claims_ClaimsPrincipal_DndMcpAICsharpFun_Domain_PopularBuild_System_Threading_CancellationToken_"></a> SaveAsync\(ClaimsPrincipal, PopularBuild, CancellationToken\)

```csharp
public Task<SaveResult> SaveAsync(ClaimsPrincipal user, PopularBuild build, CancellationToken ct = default)
```

#### Parameters

`user` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

`build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SaveResult](DndMcpAICsharpFun.Features.PopularBuilds.SaveResult.md)\>

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildService_Validate_DndMcpAICsharpFun_Domain_PopularBuild_"></a> Validate\(PopularBuild?\)

```csharp
public static IReadOnlyList<string> Validate(PopularBuild? b)
```

#### Parameters

`b` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>


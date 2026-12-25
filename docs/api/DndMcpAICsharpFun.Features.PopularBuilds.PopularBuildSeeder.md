# <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildSeeder"></a> Class PopularBuildSeeder

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Adds the starting list of popular builds from a JSON file; never overwrites an existing build. Once per
build it also fills the allowed subclass and feat lists of rows that have none.

```csharp
public sealed class PopularBuildSeeder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PopularBuildSeeder](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildSeeder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Remarks

The pick validator is scoped (it reads the scoped class data), so each run resolves it in its own scope.

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildSeeder__ctor_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildRepository_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildSeeder__"></a> PopularBuildSeeder\(PopularBuildRepository, IServiceScopeFactory, TimeProvider, ILogger<PopularBuildSeeder\>\)

Adds the starting list of popular builds from a JSON file; never overwrites an existing build. Once per
build it also fills the allowed subclass and feat lists of rows that have none.

```csharp
public PopularBuildSeeder(PopularBuildRepository repo, IServiceScopeFactory scopes, TimeProvider time, ILogger<PopularBuildSeeder> logger)
```

#### Parameters

`repo` [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[PopularBuildSeeder](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildSeeder.md)\>

#### Remarks

The pick validator is scoped (it reads the scoped class data), so each run resolves it in its own scope.

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_PopularBuildSeeder_SeedAsync_System_String_System_Threading_CancellationToken_"></a> SeedAsync\(string, CancellationToken\)

Returns the number of builds added. Missing or malformed files add nothing and never throw.

```csharp
public Task<int> SeedAsync(string path, CancellationToken ct)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>


# <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService"></a> Class MaintenanceService

Namespace: [DndMcpAICsharpFun.Features.Admin.Maintenance](DndMcpAICsharpFun.Features.Admin.Maintenance.md)  
Assembly: DndMcpAICsharpFun.dll  

Runs the whole-index one-off actions behind the same services the <code>/admin</code> routes use. Each action runs
in its own DI scope so a circuit teardown cannot dispose the services mid-run.

```csharp
public sealed class MaintenanceService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MaintenanceService](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService__ctor_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceGate_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_DndMcpAICsharpFun_Features_Auth_UserStatusCache_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService__"></a> MaintenanceService\(MaintenanceGate, IServiceScopeFactory, UserStatusCache, ILogger<MaintenanceService\>\)

Runs the whole-index one-off actions behind the same services the <code>/admin</code> routes use. Each action runs
in its own DI scope so a circuit teardown cannot dispose the services mid-run.

```csharp
public MaintenanceService(MaintenanceGate gate, IServiceScopeFactory scopes, UserStatusCache status, ILogger<MaintenanceService> logger)
```

#### Parameters

`gate` [MaintenanceGate](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceGate.md)

`scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[MaintenanceService](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceService.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_BackfillSourceKeysAsync_System_Int64_"></a> BackfillSourceKeysAsync\(long\)

```csharp
public Task<MaintenanceResult> BackfillSourceKeysAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_CompactDuplicatesAsync_System_Int64_"></a> CompactDuplicatesAsync\(long\)

```csharp
public Task<MaintenanceResult> CompactDuplicatesAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_FindDuplicatesAsync_System_Int64_"></a> FindDuplicatesAsync\(long\)

```csharp
public Task<MaintenanceResult> FindDuplicatesAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_ImportFivetoolsAsync_System_Int64_"></a> ImportFivetoolsAsync\(long\)

```csharp
public Task<MaintenanceResult> ImportFivetoolsAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_Label_DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceAction_"></a> Label\(MaintenanceAction\)

```csharp
public static string Label(MaintenanceAction action)
```

#### Parameters

`action` [MaintenanceAction](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceAction.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_RebuildBm25Async_System_Int64_"></a> RebuildBm25Async\(long\)

```csharp
public Task<MaintenanceResult> RebuildBm25Async(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_ReconcileRegistryAsync_System_Int64_"></a> ReconcileRegistryAsync\(long\)

```csharp
public Task<MaintenanceResult> ReconcileRegistryAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Maintenance_MaintenanceService_ValidateCanonicalAsync_System_Int64_"></a> ValidateCanonicalAsync\(long\)

```csharp
public Task<MaintenanceResult> ValidateCanonicalAsync(long actingUserId)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MaintenanceResult](DndMcpAICsharpFun.Features.Admin.Maintenance.MaintenanceResult.md)\>


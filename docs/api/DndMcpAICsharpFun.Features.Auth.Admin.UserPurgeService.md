# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService"></a> Class UserPurgeService

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Removes everything a soft-deleted user owns, and their Keycloak account. The database part is one
row-locked transaction under the retrying execution strategy. Keycloak is deleted first, inside that
transaction; any failure rolls the local deletes back and the account is retried on the next daily pass.

```csharp
public sealed class UserPurgeService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserPurgeService](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_DndMcpAICsharpFun_Features_Auth_UserStatusCache_System_TimeProvider_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> UserPurgeService\(IDbContextFactory<AppDbContext\>, IKeycloakAdminClient, UserStatusCache, TimeProvider, DbSessionContext, ILogger<UserPurgeService\>, ILiveAnnouncer?\)

Removes everything a soft-deleted user owns, and their Keycloak account. The database part is one
row-locked transaction under the retrying execution strategy. Keycloak is deleted first, inside that
transaction; any failure rolls the local deletes back and the account is retried on the next daily pass.

```csharp
public UserPurgeService(IDbContextFactory<AppDbContext> dbf, IKeycloakAdminClient keycloak, UserStatusCache status, TimeProvider clock, DbSessionContext session, ILogger<UserPurgeService> log, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`keycloak` [IKeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.IKeycloakAdminClient.md)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[UserPurgeService](DndMcpAICsharpFun.Features.Auth.Admin.UserPurgeService.md)\>

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService_CoveredEntityTypes"></a> CoveredEntityTypes

Every entity type that carries a <code>UserId</code> property, plus the ones removed only indirectly. A test checks
that each model entity with a <code>UserId</code> is listed here, so a future per-user table cannot be forgotten.

```csharp
public static readonly IReadOnlySet<Type> CoveredEntityTypes
```

#### Field Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Type](https://learn.microsoft.com/dotnet/api/system.type)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService_GlobalEntityTypes"></a> GlobalEntityTypes

Entity types that hold no user data (shared catalog, ingestion and retrieval statistics). A new entity must be classified here or in `CoveredEntityTypes`.

```csharp
public static readonly IReadOnlySet<Type> GlobalEntityTypes
```

#### Field Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Type](https://learn.microsoft.com/dotnet/api/system.type)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService_CleanupArchivedCampaignsAsync_System_Threading_CancellationToken_"></a> CleanupArchivedCampaignsAsync\(CancellationToken\)

Daily cleanup: deletes every archived campaign that has no accepted member besides its Owner row, through
<code>app_delete_campaign</code>. One failing campaign never stops the rest. Returns how many were deleted.

```csharp
public Task<int> CleanupArchivedCampaignsAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserPurgeService_PurgeAsync_System_Int64_System_Threading_CancellationToken_"></a> PurgeAsync\(long, CancellationToken\)

Purges one soft-deleted user whose purge date has passed. False (nothing deleted anywhere) when the user is
unknown, not Deleted, not yet due, or the Keycloak delete failed (they stay Deleted locally and the next run retries).

```csharp
public Task<bool> PurgeAsync(long userId, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>


# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService"></a> Class UserAdminService

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Orchestrates account administration across Keycloak (account store), the local Users table and the status cache.
Revoking actions (disable, delete) block locally first and then update Keycloak; enable and restore update
Keycloak first and leave the local row unchanged if it fails. Every change first re-checks that the acting admin
is still Active.

```csharp
public sealed class UserAdminService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserAdminService](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService__ctor_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_DndMcpAICsharpFun_Features_Auth_UserStatusCache_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService__DndMcpAICsharpFun_Features_Auth_Admin_UserCampaignLookup_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> UserAdminService\(UserRepository, IKeycloakAdminClient, UserStatusCache, AdminRoleMembers, TimeProvider, ILogger<UserAdminService\>, UserCampaignLookup?, ILiveAnnouncer?\)

Orchestrates account administration across Keycloak (account store), the local Users table and the status cache.
Revoking actions (disable, delete) block locally first and then update Keycloak; enable and restore update
Keycloak first and leave the local row unchanged if it fails. Every change first re-checks that the acting admin
is still Active.

```csharp
public UserAdminService(UserRepository users, IKeycloakAdminClient keycloak, UserStatusCache status, AdminRoleMembers adminRole, TimeProvider clock, ILogger<UserAdminService> logger, UserCampaignLookup? campaigns = null, ILiveAnnouncer? live = null)
```

#### Parameters

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`keycloak` [IKeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.IKeycloakAdminClient.md)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`adminRole` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[UserAdminService](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminService.md)\>

`campaigns` [UserCampaignLookup](DndMcpAICsharpFun.Features.Auth.Admin.UserCampaignLookup.md)?

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_PageSize"></a> PageSize

Rows per page of the Users tab.

```csharp
public const int PageSize = 15
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_CreateAsync_System_String_System_String_System_Int64_System_Threading_CancellationToken_"></a> CreateAsync\(string, string, long, CancellationToken\)

```csharp
public Task<UserAdminResult> CreateAsync(string username, string email, long actingUserId, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_DeleteAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, long, CancellationToken\)

```csharp
public Task<UserAdminResult> DeleteAsync(long id, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_DisableAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> DisableAsync\(long, long, CancellationToken\)

```csharp
public Task<UserAdminResult> DisableAsync(long id, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_EnableAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> EnableAsync\(long, long, CancellationToken\)

```csharp
public Task<UserAdminResult> EnableAsync(long id, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_ListPageAsync_System_String_DndMcpAICsharpFun_Features_Auth_UserStatusFilter_System_Boolean_System_Int32_System_Threading_CancellationToken_"></a> ListPageAsync\(string?, UserStatusFilter, bool, int, CancellationToken\)

One page of accounts (`PageSize` rows). A page past the end falls back to the last page; the
returned `Page` is the one actually shown. Throws
`KeycloakAdminException` when Keycloak is unreachable (the admin flags come from it); the Users page catches it.

```csharp
public Task<UserAccountViewPage> ListPageAsync(string? search, UserStatusFilter statusFilter, bool adminsOnly, int page, CancellationToken ct)
```

#### Parameters

`search` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`statusFilter` [UserStatusFilter](DndMcpAICsharpFun.Features.Auth.UserStatusFilter.md)

`adminsOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAccountViewPage](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountViewPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_RestoreAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> RestoreAsync\(long, long, CancellationToken\)

```csharp
public Task<UserAdminResult> RestoreAsync(long id, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_SendPasswordResetAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> SendPasswordResetAsync\(long, long, CancellationToken\)

```csharp
public Task<UserAdminResult> SendPasswordResetAsync(long id, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_SetAdminAsync_System_Int64_System_Boolean_System_Int64_System_Threading_CancellationToken_"></a> SetAdminAsync\(long, bool, long, CancellationToken\)

```csharp
public Task<UserAdminResult> SetAdminAsync(long id, bool isAdmin, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminService_SetTemporaryPasswordAsync_System_Int64_System_String_System_Int64_System_Threading_CancellationToken_"></a> SetTemporaryPasswordAsync\(long, string, long, CancellationToken\)

Sets a temporary password Keycloak makes the user change at next sign-in. The password is never logged or stored.

```csharp
public Task<UserAdminResult> SetTemporaryPasswordAsync(long id, string password, long actingUserId, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`password` [string](https://learn.microsoft.com/dotnet/api/system.string)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)\>


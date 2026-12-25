# <a id="DndMcpAICsharpFun_Features_Auth_UserRepository"></a> Class UserRepository

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class UserRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_"></a> UserRepository\(IDbContextFactory<AppDbContext\>, TimeProvider\)

```csharp
public UserRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider clock)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_CreateAsync_System_String_System_Threading_CancellationToken_"></a> CreateAsync\(string, CancellationToken\)

Creates a user with no Keycloak subject (the eval seed, tests).

```csharp
public Task<long> CreateAsync(string username, CancellationToken ct = default)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_CreateLinkedAsync_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> CreateLinkedAsync\(string, string, string?, CancellationToken\)

Creates the local row for a Keycloak account an admin just created (no sign-in yet).

```csharp
public Task<long> CreateLinkedAsync(string subject, string username, string? email, CancellationToken ct)
```

#### Parameters

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_EnsureServiceUserAsync_System_String_System_Threading_CancellationToken_"></a> EnsureServiceUserAsync\(string, CancellationToken\)

Returns the service user's id, creating the subject-less row if it does not exist yet.

```csharp
public Task<long> EnsureServiceUserAsync(string username, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_FindBySubjectAsync_System_String_System_Threading_CancellationToken_"></a> FindBySubjectAsync\(string, CancellationToken\)

```csharp
public Task<User?> FindBySubjectAsync(string subject, CancellationToken ct)
```

#### Parameters

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[User](DndMcpAICsharpFun.Domain.User.md)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_FindServiceUserAsync_System_String_System_Threading_CancellationToken_"></a> FindServiceUserAsync\(string, CancellationToken\)

Finds a local service user (e.g. <code>eval</code>): only rows with NO Keycloak subject match, so a Keycloak account sharing the name is never picked.

```csharp
public Task<User?> FindServiceUserAsync(string username, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[User](DndMcpAICsharpFun.Domain.User.md)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_GetAsync_System_Int64_System_Threading_CancellationToken_"></a> GetAsync\(long, CancellationToken\)

```csharp
public Task<User?> GetAsync(long id, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[User](DndMcpAICsharpFun.Domain.User.md)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_GetStatusAsync_System_Int64_System_Threading_CancellationToken_"></a> GetStatusAsync\(long, CancellationToken\)

```csharp
public Task<UserStatus?> GetStatusAsync(long id, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_ListAccountsPageAsync_DndMcpAICsharpFun_Features_Auth_UserListQuery_System_Threading_CancellationToken_"></a> ListAccountsPageAsync\(UserListQuery, CancellationToken\)

One page of the Keycloak-linked accounts (service users such as <code>eval</code> have no subject and are excluded),
by username, with the total that match the filters. Paging and filtering run in SQL.

```csharp
public Task<UserAccountPage> ListAccountsPageAsync(UserListQuery query, CancellationToken ct)
```

#### Parameters

`query` [UserListQuery](DndMcpAICsharpFun.Features.Auth.UserListQuery.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UserAccountPage](DndMcpAICsharpFun.Features.Auth.UserAccountPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_ListPurgeDueAsync_System_DateTimeOffset_System_Threading_CancellationToken_"></a> ListPurgeDueAsync\(DateTimeOffset, CancellationToken\)

Soft-deleted accounts whose purge date has arrived.

```csharp
public Task<IReadOnlyList<User>> ListPurgeDueAsync(DateTimeOffset now, CancellationToken ct)
```

#### Parameters

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[User](DndMcpAICsharpFun.Domain.User.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_SetStatusAsync_System_Int64_DndMcpAICsharpFun_Domain_UserStatus_System_Nullable_System_DateTimeOffset__System_Nullable_System_DateTimeOffset__System_Threading_CancellationToken_"></a> SetStatusAsync\(long, UserStatus, DateTimeOffset?, DateTimeOffset?, CancellationToken\)

Returns the number of rows updated (0 when the user no longer exists).

```csharp
public Task<int> SetStatusAsync(long id, UserStatus status, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter, CancellationToken ct)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`status` [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

`deletedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`purgeAfter` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserRepository_UpsertByKeycloakSubjectAsync_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> UpsertByKeycloakSubjectAsync\(string, string, string?, CancellationToken\)

Creates the local row for a Keycloak account on first sight and refreshes its username/email after.
Matches by <code class="paramref">subject</code> only — a same-named local user (e.g. <code>eval</code>) is never taken over.

```csharp
public Task<UpsertResult> UpsertByKeycloakSubjectAsync(string subject, string username, string? email, CancellationToken ct)
```

#### Parameters

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[UpsertResult](DndMcpAICsharpFun.Features.Auth.UpsertResult.md)\>


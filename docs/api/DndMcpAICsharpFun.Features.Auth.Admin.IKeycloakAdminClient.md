# <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient"></a> Interface IKeycloakAdminClient

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Keycloak admin REST calls made with the <code>dnd-web</code> service account.

```csharp
public interface IKeycloakAdminClient
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_AddRealmRoleAsync_System_String_System_String_System_Threading_CancellationToken_"></a> AddRealmRoleAsync\(string, string, CancellationToken\)

```csharp
Task AddRealmRoleAsync(string userId, string role, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_CreateUserAsync_System_String_System_String_System_Threading_CancellationToken_"></a> CreateUserAsync\(string, string, CancellationToken\)

```csharp
Task<string> CreateUserAsync(string username, string email, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_DeleteUserAsync_System_String_System_Threading_CancellationToken_"></a> DeleteUserAsync\(string, CancellationToken\)

```csharp
Task DeleteUserAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_FindUserIdByUsernameAsync_System_String_System_Threading_CancellationToken_"></a> FindUserIdByUsernameAsync\(string, CancellationToken\)

```csharp
Task<string?> FindUserIdByUsernameAsync(string username, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_GetRealmRoleMemberIdsAsync_System_String_System_Threading_CancellationToken_"></a> GetRealmRoleMemberIdsAsync\(string, CancellationToken\)

```csharp
Task<IReadOnlySet<string>> GetRealmRoleMemberIdsAsync(string role, CancellationToken ct)
```

#### Parameters

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_LogoutAsync_System_String_System_Threading_CancellationToken_"></a> LogoutAsync\(string, CancellationToken\)

```csharp
Task LogoutAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_RemoveRealmRoleAsync_System_String_System_String_System_Threading_CancellationToken_"></a> RemoveRealmRoleAsync\(string, string, CancellationToken\)

```csharp
Task RemoveRealmRoleAsync(string userId, string role, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_SendUpdatePasswordEmailAsync_System_String_System_Threading_CancellationToken_"></a> SendUpdatePasswordEmailAsync\(string, CancellationToken\)

```csharp
Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_SetEnabledAsync_System_String_System_Boolean_System_Threading_CancellationToken_"></a> SetEnabledAsync\(string, bool, CancellationToken\)

```csharp
Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`enabled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_IKeycloakAdminClient_SetTemporaryPasswordAsync_System_String_System_String_System_Threading_CancellationToken_"></a> SetTemporaryPasswordAsync\(string, string, CancellationToken\)

```csharp
Task SetTemporaryPasswordAsync(string userId, string password, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`password` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


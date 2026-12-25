# <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient"></a> Class KeycloakAdminClient

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Small client over Keycloak's admin REST API, authenticated with a client-credentials token of the
<code>dnd-web</code> service account (cached until 30 s before it expires).

```csharp
public sealed class KeycloakAdminClient : IKeycloakAdminClient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[KeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.KeycloakAdminClient.md)

#### Implements

[IKeycloakAdminClient](DndMcpAICsharpFun.Features.Auth.Admin.IKeycloakAdminClient.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient__ctor_System_Net_Http_IHttpClientFactory_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Auth_KeycloakOptions__System_TimeProvider_"></a> KeycloakAdminClient\(IHttpClientFactory, IOptions<KeycloakOptions\>, TimeProvider\)

Small client over Keycloak's admin REST API, authenticated with a client-credentials token of the
<code>dnd-web</code> service account (cached until 30 s before it expires).

```csharp
public KeycloakAdminClient(IHttpClientFactory httpClientFactory, IOptions<KeycloakOptions> options, TimeProvider time)
```

#### Parameters

`httpClientFactory` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[KeycloakOptions](DndMcpAICsharpFun.Features.Auth.KeycloakOptions.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_ClientName"></a> ClientName

```csharp
public const string ClientName = "keycloak-admin"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_AddRealmRoleAsync_System_String_System_String_System_Threading_CancellationToken_"></a> AddRealmRoleAsync\(string, string, CancellationToken\)

```csharp
public Task AddRealmRoleAsync(string userId, string role, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_CreateUserAsync_System_String_System_String_System_Threading_CancellationToken_"></a> CreateUserAsync\(string, string, CancellationToken\)

```csharp
public Task<string> CreateUserAsync(string username, string email, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`email` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_DeleteUserAsync_System_String_System_Threading_CancellationToken_"></a> DeleteUserAsync\(string, CancellationToken\)

```csharp
public Task DeleteUserAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_FindUserIdByUsernameAsync_System_String_System_Threading_CancellationToken_"></a> FindUserIdByUsernameAsync\(string, CancellationToken\)

```csharp
public Task<string?> FindUserIdByUsernameAsync(string username, CancellationToken ct)
```

#### Parameters

`username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_GetRealmRoleMemberIdsAsync_System_String_System_Threading_CancellationToken_"></a> GetRealmRoleMemberIdsAsync\(string, CancellationToken\)

```csharp
public Task<IReadOnlySet<string>> GetRealmRoleMemberIdsAsync(string role, CancellationToken ct)
```

#### Parameters

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_LogoutAsync_System_String_System_Threading_CancellationToken_"></a> LogoutAsync\(string, CancellationToken\)

```csharp
public Task LogoutAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_RemoveRealmRoleAsync_System_String_System_String_System_Threading_CancellationToken_"></a> RemoveRealmRoleAsync\(string, string, CancellationToken\)

```csharp
public Task RemoveRealmRoleAsync(string userId, string role, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_SendUpdatePasswordEmailAsync_System_String_System_Threading_CancellationToken_"></a> SendUpdatePasswordEmailAsync\(string, CancellationToken\)

```csharp
public Task SendUpdatePasswordEmailAsync(string userId, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_SetEnabledAsync_System_String_System_Boolean_System_Threading_CancellationToken_"></a> SetEnabledAsync\(string, bool, CancellationToken\)

```csharp
public Task SetEnabledAsync(string userId, bool enabled, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`enabled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_KeycloakAdminClient_SetTemporaryPasswordAsync_System_String_System_String_System_Threading_CancellationToken_"></a> SetTemporaryPasswordAsync\(string, string, CancellationToken\)

```csharp
public Task SetTemporaryPasswordAsync(string userId, string password, CancellationToken ct)
```

#### Parameters

`userId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`password` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


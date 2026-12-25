# <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn"></a> Class KeycloakSignIn

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns a validated Keycloak principal into the local cookie principal (local user id + role claims).

```csharp
public static class KeycloakSignIn
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[KeycloakSignIn](DndMcpAICsharpFun.Features.Auth.KeycloakSignIn.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_AdminRole"></a> AdminRole

```csharp
public const string AdminRole = "dnd-admin"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_RolesClaim"></a> RolesClaim

```csharp
public const string RolesClaim = "roles"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_SubjectMarkerClaim"></a> SubjectMarkerClaim

Marker claim (the Keycloak <code>sub</code>) proving the cookie came from the Keycloak sign-in, not the retired password login.

```csharp
public const string SubjectMarkerClaim = "kc_sub"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_KeepsItsRolesAsync_System_Security_Claims_ClaimsPrincipal_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_System_Threading_CancellationToken_"></a> KeepsItsRolesAsync\(ClaimsPrincipal, AdminRoleMembers, CancellationToken\)

False only for a principal that carries the admin role while Keycloak says its subject no longer has it. Others
never cause a Keycloak call.

```csharp
public static Task<bool> KeepsItsRolesAsync(ClaimsPrincipal principal, AdminRoleMembers admins, CancellationToken ct)
```

#### Parameters

`principal` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

`admins` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_RejectLegacyCookieAsync_Microsoft_AspNetCore_Authentication_Cookies_CookieValidatePrincipalContext_"></a> RejectLegacyCookieAsync\(CookieValidatePrincipalContext\)

Cookie validation: rejects (and signs out) any principal lacking the `SubjectMarkerClaim`.

```csharp
public static Task RejectLegacyCookieAsync(CookieValidatePrincipalContext context)
```

#### Parameters

`context` [CookieValidatePrincipalContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.cookies.cookievalidateprincipalcontext)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_ToLocalPrincipalAsync_System_Security_Claims_ClaimsPrincipal_DndMcpAICsharpFun_Features_Auth_UserRepository_System_Threading_CancellationToken_"></a> ToLocalPrincipalAsync\(ClaimsPrincipal, UserRepository, CancellationToken\)

Maps a Keycloak principal to the local one; throws `AccountInactiveException` when the account is Disabled or Deleted.

```csharp
public static Task<ClaimsPrincipal> ToLocalPrincipalAsync(ClaimsPrincipal keycloak, UserRepository users, CancellationToken ct)
```

#### Parameters

`keycloak` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)\>

### <a id="DndMcpAICsharpFun_Features_Auth_KeycloakSignIn_ValidateCookieAsync_Microsoft_AspNetCore_Authentication_Cookies_CookieValidatePrincipalContext_"></a> ValidateCookieAsync\(CookieValidatePrincipalContext\)

Cookie validation: the legacy-marker check first, then rejects (and signs out) a user who is no longer Active or who
lost the admin role the cookie carries.

```csharp
public static Task ValidateCookieAsync(CookieValidatePrincipalContext context)
```

#### Parameters

`context` [CookieValidatePrincipalContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.cookies.cookievalidateprincipalcontext)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)


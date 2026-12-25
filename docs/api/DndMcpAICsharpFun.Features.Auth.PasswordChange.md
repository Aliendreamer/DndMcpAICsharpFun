# <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange"></a> Class PasswordChange

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

"Change password" through Keycloak: the app sends the user to the realm's own update-password page with
<code>kc_action=UPDATE_PASSWORD</code>. The app never sees a password.

```csharp
public static class PasswordChange
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PasswordChange](DndMcpAICsharpFun.Features.Auth.PasswordChange.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_ItemKey"></a> ItemKey

The `Items` key that marks a challenge as a password change.

```csharp
public const string ItemKey = ".dnd.kc_action"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_KcActionParameter"></a> KcActionParameter

```csharp
public const string KcActionParameter = "kc_action"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_Route"></a> Route

```csharp
public const string Route = "/account/password"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_UpdatePasswordAction"></a> UpdatePasswordAction

```csharp
public const string UpdatePasswordAction = "UPDATE_PASSWORD"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_AddActionParameter_Microsoft_AspNetCore_Authentication_AuthenticationProperties_Microsoft_IdentityModel_Protocols_OpenIdConnect_OpenIdConnectMessage_"></a> AddActionParameter\(AuthenticationProperties?, OpenIdConnectMessage\)

```csharp
public static void AddActionParameter(AuthenticationProperties? props, OpenIdConnectMessage message)
```

#### Parameters

`props` [AuthenticationProperties](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationproperties)?

`message` [OpenIdConnectMessage](https://learn.microsoft.com/dotnet/api/microsoft.identitymodel.protocols.openidconnect.openidconnectmessage)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_IsPasswordChange_Microsoft_AspNetCore_Authentication_AuthenticationProperties_"></a> IsPasswordChange\(AuthenticationProperties?\)

```csharp
public static bool IsPasswordChange(AuthenticationProperties? props)
```

#### Parameters

`props` [AuthenticationProperties](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationproperties)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_LinkVisible_System_Security_Claims_ClaimsPrincipal_"></a> LinkVisible\(ClaimsPrincipal\)

```csharp
public static bool LinkVisible(ClaimsPrincipal user)
```

#### Parameters

`user` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_PasswordChange_Start_Microsoft_AspNetCore_Http_HttpContext_System_String_"></a> Start\(HttpContext, string?\)

```csharp
public static IResult Start(HttpContext ctx, string? returnUrl)
```

#### Parameters

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

`returnUrl` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IResult](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iresult)


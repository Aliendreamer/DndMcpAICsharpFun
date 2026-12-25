# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints"></a> Class ViewAsEndpoints

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

The HTTP endpoints that start and exit a look-only view.

```csharp
public sealed class ViewAsEndpoints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsEndpoints](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsEndpoints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_ExitRoute"></a> ExitRoute

```csharp
public const string ExitRoute = "/view-as/exit"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_ExitedByGetPath"></a> ExitedByGetPath

```csharp
public const string ExitedByGetPath = "/admin/users"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_ExitedPath"></a> ExitedPath

```csharp
public const string ExitedPath = "/login?returnUrl=/admin/users"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_StartRefusedPath"></a> StartRefusedPath

```csharp
public const string StartRefusedPath = "/admin/users?viewError=1"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_StartRoute"></a> StartRoute

```csharp
public const string StartRoute = "/view-as/{userId:long}"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_StartedPath"></a> StartedPath

```csharp
public const string StartedPath = "/campaigns"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_CanView_DndMcpAICsharpFun_Domain_User_System_Int64_"></a> CanView\(User, long\)

Whether an admin may start a view of this user: not themselves, not Deleted, and with a Keycloak account.

```csharp
public static bool CanView(User target, long adminId)
```

#### Parameters

`target` [User](DndMcpAICsharpFun.Domain.User.md)

`adminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_CanView_System_Int64_DndMcpAICsharpFun_Domain_UserStatus_System_String_System_Int64_"></a> CanView\(long, UserStatus, string?, long\)

Whether an admin may start a view of this user: not themselves, not Deleted, and with a Keycloak account.

```csharp
public static bool CanView(long targetId, UserStatus status, string? keycloakSubject, long adminId)
```

#### Parameters

`targetId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`status` [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

`keycloakSubject` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`adminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_EndViewOnLogoutAsync_System_Security_Claims_ClaimsPrincipal_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints__"></a> EndViewOnLogoutAsync\(ClaimsPrincipal, ViewAsRepository, ILogger<ViewAsEndpoints\>\)

Signing out during a view ends its record (reason Exit) first, so it does not stay open until the time limit.

```csharp
public static Task EndViewOnLogoutAsync(ClaimsPrincipal user, ViewAsRepository views, ILogger<ViewAsEndpoints> log)
```

#### Parameters

`user` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ViewAsEndpoints](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsEndpoints.md)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_ExitAfterViewEnded"></a> ExitAfterViewEnded\(\)

The GET form of Exit. The banner's form can post after the view cookie has expired; the sign-in challenge then
signs the admin back in and the browser comes back here with a GET. The view is already over, so this changes nothing.

```csharp
public static IResult ExitAfterViewEnded()
```

#### Returns

 [IResult](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iresult)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_ExitAsync_Microsoft_AspNetCore_Http_HttpContext_Microsoft_AspNetCore_Antiforgery_IAntiforgery_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints__"></a> ExitAsync\(HttpContext, IAntiforgery, ViewAsRepository, ILogger<ViewAsEndpoints\>\)

```csharp
public static Task<IResult> ExitAsync(HttpContext ctx, IAntiforgery antiforgery, ViewAsRepository views, ILogger<ViewAsEndpoints> log)
```

#### Parameters

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

`antiforgery` [IAntiforgery](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.antiforgery.iantiforgery)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ViewAsEndpoints](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsEndpoints.md)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IResult](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iresult)\>

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_MapViewAsEndpoints_Microsoft_AspNetCore_Builder_WebApplication_"></a> MapViewAsEndpoints\(WebApplication\)

```csharp
public static WebApplication MapViewAsEndpoints(WebApplication app)
```

#### Parameters

`app` [WebApplication](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.webapplication)

#### Returns

 [WebApplication](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.webapplication)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints_StartAsync_System_Int64_Microsoft_AspNetCore_Http_HttpContext_Microsoft_AspNetCore_Antiforgery_IAntiforgery_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_System_TimeProvider_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsEndpoints__"></a> StartAsync\(long, HttpContext, IAntiforgery, UserRepository, ViewAsRepository, TimeProvider, ILogger<ViewAsEndpoints\>\)

```csharp
public static Task<IResult> StartAsync(long userId, HttpContext ctx, IAntiforgery antiforgery, UserRepository users, ViewAsRepository views, TimeProvider clock, ILogger<ViewAsEndpoints> log)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ctx` [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext)

`antiforgery` [IAntiforgery](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.antiforgery.iantiforgery)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ViewAsEndpoints](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsEndpoints.md)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IResult](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iresult)\>


# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal"></a> Class ViewingPrincipal

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

The cookie principal of a look-only view: the target user's id, name and Keycloak subject, no roles, and the
<code>view_by</code>, <code>view_id</code> and <code>view_until</code> claims that mark it.

```csharp
public static class ViewingPrincipal
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewingPrincipal](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewingPrincipal.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_ViewBy"></a> ViewBy

```csharp
public const string ViewBy = "view_by"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_ViewId"></a> ViewId

```csharp
public const string ViewId = "view_id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_ViewUntil"></a> ViewUntil

```csharp
public const string ViewUntil = "view_until"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_CheckAsync_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_System_Int64_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_UserStatusCache_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_System_DateTimeOffset_System_Threading_CancellationToken_"></a> CheckAsync\(ViewInfo, long, UserRepository, UserStatusCache, AdminRoleMembers, ViewAsRepository, DateTimeOffset, CancellationToken\)

Whether a view may go on. A Disabled target stays viewable; the time limit, an admin who is no longer Active or has
lost the admin role, and a Deleted (or missing) target end it, and so does a record that was ended or does not match
the cookie.

```csharp
public static Task<ViewCheck> CheckAsync(ViewInfo view, long targetId, UserRepository users, UserStatusCache status, AdminRoleMembers admins, ViewAsRepository views, DateTimeOffset now, CancellationToken ct)
```

#### Parameters

`view` [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)

`targetId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`admins` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ViewCheck](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewCheck.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_Create_DndMcpAICsharpFun_Domain_User_System_Int64_System_Int64_System_DateTimeOffset_"></a> Create\(User, long, long, DateTimeOffset\)

```csharp
public static ClaimsPrincipal Create(User target, long adminId, long viewId, DateTimeOffset until)
```

#### Parameters

`target` [User](DndMcpAICsharpFun.Domain.User.md)

`adminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`viewId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`until` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

#### Returns

 [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_IsView_System_Security_Claims_ClaimsPrincipal_"></a> IsView\(ClaimsPrincipal\)

True when the principal carries any view claim, parsed or not. A view that does not parse must fail closed:
never be treated as a normal (writable) session.

```csharp
public static bool IsView(ClaimsPrincipal principal)
```

#### Parameters

`principal` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_Read_System_Security_Claims_ClaimsPrincipal_"></a> Read\(ClaimsPrincipal\)

The view the principal carries, or null when it has none or its claims do not parse.

```csharp
public static ViewInfo? Read(ClaimsPrincipal principal)
```

#### Parameters

`principal` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

#### Returns

 [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)?

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_ToEndReason_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewCheck_"></a> ToEndReason\(ViewCheck\)

```csharp
public static ViewEndReason ToEndReason(ViewCheck check)
```

#### Parameters

`check` [ViewCheck](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewCheck.md)

#### Returns

 [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewingPrincipal_ValidateAsync_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_System_Int64_DndMcpAICsharpFun_Features_Auth_UserRepository_DndMcpAICsharpFun_Features_Auth_UserStatusCache_DndMcpAICsharpFun_Features_Auth_Admin_AdminRoleMembers_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsRepository_System_DateTimeOffset_System_Threading_CancellationToken_"></a> ValidateAsync\(ViewInfo, long, UserRepository, UserStatusCache, AdminRoleMembers, ViewAsRepository, DateTimeOffset, CancellationToken\)

Runs `CheckAsync` and, when the view must stop, ends its record with the mapped reason. True when the
view may go on.

```csharp
public static Task<bool> ValidateAsync(ViewInfo view, long targetId, UserRepository users, UserStatusCache status, AdminRoleMembers admins, ViewAsRepository views, DateTimeOffset now, CancellationToken ct)
```

#### Parameters

`view` [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)

`targetId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`admins` [AdminRoleMembers](DndMcpAICsharpFun.Features.Auth.Admin.AdminRoleMembers.md)

`views` [ViewAsRepository](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.md)

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>


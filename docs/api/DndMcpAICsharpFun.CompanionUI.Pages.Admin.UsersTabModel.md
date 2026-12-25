# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel"></a> Class UsersTabModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Admin](DndMcpAICsharpFun.CompanionUI.Pages.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

The decisions of the Users tab, kept out of the markup so they can be unit-tested.

```csharp
public static class UsersTabModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UsersTabModel](DndMcpAICsharpFun.CompanionUI.Pages.Admin.UsersTabModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_RecentViewCount"></a> RecentViewCount

```csharp
public const int RecentViewCount = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_ViewErrorQuery"></a> ViewErrorQuery

```csharp
public const string ViewErrorQuery = "viewError"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_ViewErrorText"></a> ViewErrorText

```csharp
public const string ViewErrorText = "Can't view as that user."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_ActionsFor_DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_System_Int64_System_Nullable_DndMcpAICsharpFun_CompanionUI_Pages_Admin_UserRowAction__"></a> ActionsFor\(UserAccountView, long, UserRowAction?\)

The actions a row offers. <code class="paramref">retry</code> is an action whose Keycloak step failed and
may be repeated; it is offered even if the status would not list it, except on the admin's own row.

```csharp
public static IReadOnlyList<UserRowAction> ActionsFor(UserAccountView user, long actingUserId, UserRowAction? retry = null)
```

#### Parameters

`user` [UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`retry` [UserRowAction](DndMcpAICsharpFun.CompanionUI.Pages.Admin.UserRowAction.md)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[UserRowAction](DndMcpAICsharpFun.CompanionUI.Pages.Admin.UserRowAction.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_GeneratePassword"></a> GeneratePassword\(\)

A 16-character suggestion from a cryptographically secure generator, with upper, lower and digit.

```csharp
public static string GeneratePassword()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_LastSignInText_System_Nullable_System_DateTimeOffset__"></a> LastSignInText\(DateTimeOffset?\)

```csharp
public static string LastSignInText(DateTimeOffset? lastSignInAt)
```

#### Parameters

`lastSignInAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_StatusText_DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_"></a> StatusText\(UserAccountView\)

```csharp
public static string StatusText(UserAccountView user)
```

#### Parameters

`user` [UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_ToastKindFor_DndMcpAICsharpFun_Features_Auth_Admin_UserAdminOutcome_"></a> ToastKindFor\(UserAdminOutcome\)

```csharp
public static ToastKind ToastKindFor(UserAdminOutcome outcome)
```

#### Parameters

`outcome` [UserAdminOutcome](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminOutcome.md)

#### Returns

 [ToastKind](DndMcpAICsharpFun.CompanionUI.Pages.Admin.ToastKind.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Admin_UsersTabModel_ToastText_DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_System_String_"></a> ToastText\(UserAdminResult, string\)

```csharp
public static string ToastText(UserAdminResult result, string successText)
```

#### Parameters

`result` [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

`successText` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)


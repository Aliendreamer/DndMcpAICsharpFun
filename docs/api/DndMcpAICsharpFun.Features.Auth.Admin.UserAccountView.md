# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView"></a> Class UserAccountView

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of the Admin Users tab.

```csharp
public sealed record UserAccountView : IEquatable<UserAccountView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)

#### Implements

[IEquatable<UserAccountView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView__ctor_System_Int64_System_String_System_String_System_Boolean_DndMcpAICsharpFun_Domain_UserStatus_System_Nullable_System_DateTimeOffset__System_Nullable_System_DateTimeOffset__System_String_"></a> UserAccountView\(long, string, string?, bool, UserStatus, DateTimeOffset?, DateTimeOffset?, string?\)

One row of the Admin Users tab.

```csharp
public UserAccountView(long Id, string Username, string? Email, bool IsAdmin, UserStatus Status, DateTimeOffset? LastSignInAt, DateTimeOffset? PurgeAfter, string? KeycloakSubject = null)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Username` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Email` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`IsAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Status` [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

`LastSignInAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`PurgeAfter` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`KeycloakSubject` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_Email"></a> Email

```csharp
public string? Email { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_IsAdmin"></a> IsAdmin

```csharp
public bool IsAdmin { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_KeycloakSubject"></a> KeycloakSubject

```csharp
public string? KeycloakSubject { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_LastSignInAt"></a> LastSignInAt

```csharp
public DateTimeOffset? LastSignInAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_PurgeAfter"></a> PurgeAfter

```csharp
public DateTimeOffset? PurgeAfter { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_Status"></a> Status

```csharp
public UserStatus Status { get; init; }
```

#### Property Value

 [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView_Username"></a> Username

```csharp
public string Username { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)


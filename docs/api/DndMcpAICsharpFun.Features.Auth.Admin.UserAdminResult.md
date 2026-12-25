# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult"></a> Class UserAdminResult

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

What an administration action did; `Message` is readable enough for a toast.

```csharp
public sealed record UserAdminResult : IEquatable<UserAdminResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

#### Implements

[IEquatable<UserAdminResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult__ctor_DndMcpAICsharpFun_Features_Auth_Admin_UserAdminOutcome_System_String_"></a> UserAdminResult\(UserAdminOutcome, string?\)

What an administration action did; `Message` is readable enough for a toast.

```csharp
public UserAdminResult(UserAdminOutcome Outcome, string? Message = null)
```

#### Parameters

`Outcome` [UserAdminOutcome](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminOutcome.md)

`Message` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Message"></a> Message

```csharp
public string? Message { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Outcome"></a> Outcome

```csharp
public UserAdminOutcome Outcome { get; init; }
```

#### Property Value

 [UserAdminOutcome](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminOutcome.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Succeeded"></a> Succeeded

```csharp
public bool Succeeded { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_BlockedKeycloakNotUpdated_System_String_"></a> BlockedKeycloakNotUpdated\(string\)

```csharp
public static UserAdminResult BlockedKeycloakNotUpdated(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Conflict_System_String_"></a> Conflict\(string\)

```csharp
public static UserAdminResult Conflict(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Created"></a> Created\(\)

```csharp
public static UserAdminResult Created()
```

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_CreatedEmailFailed_System_String_"></a> CreatedEmailFailed\(string\)

```csharp
public static UserAdminResult CreatedEmailFailed(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Failed_System_String_"></a> Failed\(string\)

```csharp
public static UserAdminResult Failed(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Ok"></a> Ok\(\)

```csharp
public static UserAdminResult Ok()
```

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAdminResult_Refused_System_String_"></a> Refused\(string\)

```csharp
public static UserAdminResult Refused(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UserAdminResult](DndMcpAICsharpFun.Features.Auth.Admin.UserAdminResult.md)


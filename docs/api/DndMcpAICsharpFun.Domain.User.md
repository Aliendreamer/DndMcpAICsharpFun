# <a id="DndMcpAICsharpFun_Domain_User"></a> Class User

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A local user row. Identity lives in Keycloak: `KeycloakSubject` (the token <code>sub</code>) is the
match key; `Username` is only a display name and is deliberately not unique against other
accounts' names. The <code>eval</code> user has no subject.

```csharp
public sealed record User : IEquatable<User>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[User](DndMcpAICsharpFun.Domain.User.md)

#### Implements

[IEquatable<User\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_User__ctor_System_Int64_System_String_"></a> User\(long, string\)

A local user row. Identity lives in Keycloak: `KeycloakSubject` (the token <code>sub</code>) is the
match key; `Username` is only a display name and is deliberately not unique against other
accounts' names. The <code>eval</code> user has no subject.

```csharp
public User(long Id, string Username)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Username` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_User_CreatedAt"></a> CreatedAt

```csharp
public DateTimeOffset CreatedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Domain_User_DeletedAt"></a> DeletedAt

```csharp
public DateTimeOffset? DeletedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_User_Email"></a> Email

```csharp
public string? Email { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_User_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_User_KeycloakSubject"></a> KeycloakSubject

```csharp
public string? KeycloakSubject { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_User_LastSignInAt"></a> LastSignInAt

```csharp
public DateTimeOffset? LastSignInAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_User_PurgeAfter"></a> PurgeAfter

```csharp
public DateTimeOffset? PurgeAfter { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Domain_User_Status"></a> Status

```csharp
public UserStatus Status { get; init; }
```

#### Property Value

 [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

### <a id="DndMcpAICsharpFun_Domain_User_Username"></a> Username

```csharp
public string Username { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)


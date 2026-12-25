# <a id="DndMcpAICsharpFun_Features_Auth_UpsertResult"></a> Class UpsertResult

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

Outcome of a sign-in upsert: the local id and the account's current status (never changed by the upsert).

```csharp
public sealed record UpsertResult : IEquatable<UpsertResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UpsertResult](DndMcpAICsharpFun.Features.Auth.UpsertResult.md)

#### Implements

[IEquatable<UpsertResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_UpsertResult__ctor_System_Int64_DndMcpAICsharpFun_Domain_UserStatus_"></a> UpsertResult\(long, UserStatus\)

Outcome of a sign-in upsert: the local id and the account's current status (never changed by the upsert).

```csharp
public UpsertResult(long UserId, UserStatus Status)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Status` [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_UpsertResult_Status"></a> Status

```csharp
public UserStatus Status { get; init; }
```

#### Property Value

 [UserStatus](DndMcpAICsharpFun.Domain.UserStatus.md)

### <a id="DndMcpAICsharpFun_Features_Auth_UpsertResult_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)


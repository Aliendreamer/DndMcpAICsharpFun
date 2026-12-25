# <a id="DndMcpAICsharpFun_Features_Auth_UserAccountPage"></a> Class UserAccountPage

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record UserAccountPage : IEquatable<UserAccountPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserAccountPage](DndMcpAICsharpFun.Features.Auth.UserAccountPage.md)

#### Implements

[IEquatable<UserAccountPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_UserAccountPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_User__System_Int32_"></a> UserAccountPage\(IReadOnlyList<User\>, int\)

```csharp
public UserAccountPage(IReadOnlyList<User> Items, int Total)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[User](DndMcpAICsharpFun.Domain.User.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_UserAccountPage_Items"></a> Items

```csharp
public IReadOnlyList<User> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[User](DndMcpAICsharpFun.Domain.User.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_UserAccountPage_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


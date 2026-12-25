# <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery"></a> Class UserListQuery

Namespace: [DndMcpAICsharpFun.Features.Auth](DndMcpAICsharpFun.Features.Auth.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of the Users list. <code class="paramref">Search</code> is a case-insensitive "contains" on username or email;
<code class="paramref">OnlySubjects</code> (when set) keeps only accounts whose Keycloak subject is in the set.

```csharp
public sealed record UserListQuery : IEquatable<UserListQuery>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserListQuery](DndMcpAICsharpFun.Features.Auth.UserListQuery.md)

#### Implements

[IEquatable<UserListQuery\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery__ctor_System_String_DndMcpAICsharpFun_Features_Auth_UserStatusFilter_System_Collections_Generic_IReadOnlySet_System_String__System_Int32_System_Int32_"></a> UserListQuery\(string?, UserStatusFilter, IReadOnlySet<string\>?, int, int\)

One page of the Users list. <code class="paramref">Search</code> is a case-insensitive "contains" on username or email;
<code class="paramref">OnlySubjects</code> (when set) keeps only accounts whose Keycloak subject is in the set.

```csharp
public UserListQuery(string? Search, UserStatusFilter Status, IReadOnlySet<string>? OnlySubjects, int Page, int PageSize)
```

#### Parameters

`Search` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Status` [UserStatusFilter](DndMcpAICsharpFun.Features.Auth.UserStatusFilter.md)

`OnlySubjects` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PageSize` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery_OnlySubjects"></a> OnlySubjects

```csharp
public IReadOnlySet<string>? OnlySubjects { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery_PageSize"></a> PageSize

```csharp
public int PageSize { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery_Search"></a> Search

```csharp
public string? Search { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Auth_UserListQuery_Status"></a> Status

```csharp
public UserStatusFilter Status { get; init; }
```

#### Property Value

 [UserStatusFilter](DndMcpAICsharpFun.Features.Auth.UserStatusFilter.md)


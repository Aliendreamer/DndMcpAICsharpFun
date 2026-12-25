# <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountViewPage"></a> Class UserAccountViewPage

Namespace: [DndMcpAICsharpFun.Features.Auth.Admin](DndMcpAICsharpFun.Features.Auth.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of the Users tab: its rows, the total matching the filters, and the 1-based page shown.

```csharp
public sealed record UserAccountViewPage : IEquatable<UserAccountViewPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UserAccountViewPage](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountViewPage.md)

#### Implements

[IEquatable<UserAccountViewPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountViewPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Auth_Admin_UserAccountView__System_Int32_System_Int32_"></a> UserAccountViewPage\(IReadOnlyList<UserAccountView\>, int, int\)

One page of the Users tab: its rows, the total matching the filters, and the 1-based page shown.

```csharp
public UserAccountViewPage(IReadOnlyList<UserAccountView> Items, int Total, int Page)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountViewPage_Items"></a> Items

```csharp
public IReadOnlyList<UserAccountView> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[UserAccountView](DndMcpAICsharpFun.Features.Auth.Admin.UserAccountView.md)\>

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountViewPage_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Auth_Admin_UserAccountViewPage_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


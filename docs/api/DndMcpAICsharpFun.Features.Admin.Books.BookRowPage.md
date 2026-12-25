# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRowPage"></a> Class BookRowPage

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of the Books tab: its rows, the total matching the filters, and the 1-based page shown.

```csharp
public sealed record BookRowPage : IEquatable<BookRowPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRowPage](DndMcpAICsharpFun.Features.Admin.Books.BookRowPage.md)

#### Implements

[IEquatable<BookRowPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRowPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_Books_BookRow__System_Int32_System_Int32_"></a> BookRowPage\(IReadOnlyList<BookRow\>, int, int\)

One page of the Books tab: its rows, the total matching the filters, and the 1-based page shown.

```csharp
public BookRowPage(IReadOnlyList<BookRow> Items, int Total, int Page)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRowPage_Items"></a> Items

```csharp
public IReadOnlyList<BookRow> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookRow](DndMcpAICsharpFun.Features.Admin.Books.BookRow.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRowPage_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookRowPage_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


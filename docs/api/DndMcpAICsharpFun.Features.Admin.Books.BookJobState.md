# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState"></a> Class BookJobState

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

Immutable view of one running book job. <code>Total</code> is 0 while unknown.

```csharp
public sealed record BookJobState : IEquatable<BookJobState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookJobState](DndMcpAICsharpFun.Features.Admin.Books.BookJobState.md)

#### Implements

[IEquatable<BookJobState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState__ctor_DndMcpAICsharpFun_Domain_BookAction_System_DateTimeOffset_System_Int32_System_Int32_System_String_"></a> BookJobState\(BookAction, DateTimeOffset, int, int, string?\)

Immutable view of one running book job. <code>Total</code> is 0 while unknown.

```csharp
public BookJobState(BookAction Action, DateTimeOffset StartedAt, int Done, int Total, string? Note)
```

#### Parameters

`Action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

`StartedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`Done` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Note` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState_Action"></a> Action

```csharp
public BookAction Action { get; init; }
```

#### Property Value

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState_Done"></a> Done

```csharp
public int Done { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState_Note"></a> Note

```csharp
public string? Note { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState_StartedAt"></a> StartedAt

```csharp
public DateTimeOffset StartedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookJobState_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


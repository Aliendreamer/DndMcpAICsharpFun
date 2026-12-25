# <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState"></a> Class RenderAllState

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

Immutable view of the app-wide "render all pages" job. <code>CurrentBook</code> is null until the first book starts.

```csharp
public sealed record RenderAllState : IEquatable<RenderAllState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RenderAllState](DndMcpAICsharpFun.Features.Admin.Books.RenderAllState.md)

#### Implements

[IEquatable<RenderAllState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState__ctor_System_DateTimeOffset_System_Int32_System_Int32_System_String_"></a> RenderAllState\(DateTimeOffset, int, int, string?\)

Immutable view of the app-wide "render all pages" job. <code>CurrentBook</code> is null until the first book starts.

```csharp
public RenderAllState(DateTimeOffset StartedAt, int BooksDone, int BooksTotal, string? CurrentBook)
```

#### Parameters

`StartedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`BooksDone` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`BooksTotal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CurrentBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState_BooksDone"></a> BooksDone

```csharp
public int BooksDone { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState_BooksTotal"></a> BooksTotal

```csharp
public int BooksTotal { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState_CurrentBook"></a> CurrentBook

```csharp
public string? CurrentBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_Books_RenderAllState_StartedAt"></a> StartedAt

```csharp
public DateTimeOffset StartedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)


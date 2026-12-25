# <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery"></a> Class BookListQuery

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Tracking](DndMcpAICsharpFun.Features.Ingestion.Tracking.md)  
Assembly: DndMcpAICsharpFun.dll  

A filtered, ordered (by name) slice of the book registry. <code class="paramref">Search</code> is a case-insensitive
"contains" on the display name or the 5etools source key. The slice starts at <code class="paramref">Offset</code> when
given, else at the start of <code class="paramref">Page</code> (1-based).

```csharp
public sealed record BookListQuery : IEquatable<BookListQuery>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookListQuery](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookListQuery.md)

#### Implements

[IEquatable<BookListQuery\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery__ctor_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Int32_System_Int32_System_Nullable_System_Int32__"></a> BookListQuery\(string?, DndVersion?, int, int, int?\)

A filtered, ordered (by name) slice of the book registry. <code class="paramref">Search</code> is a case-insensitive
"contains" on the display name or the 5etools source key. The slice starts at <code class="paramref">Offset</code> when
given, else at the start of <code class="paramref">Page</code> (1-based).

```csharp
public BookListQuery(string? Search, DndVersion? Edition, int Page, int PageSize, int? Offset = null)
```

#### Parameters

`Search` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PageSize` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Offset` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_Edition"></a> Edition

```csharp
public DndVersion? Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_Offset"></a> Offset

```csharp
public int? Offset { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_PageSize"></a> PageSize

```csharp
public int PageSize { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_Search"></a> Search

```csharp
public string? Search { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_Skip"></a> Skip

```csharp
public int Skip { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


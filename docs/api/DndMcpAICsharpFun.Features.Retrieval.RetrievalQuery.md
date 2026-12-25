# <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery"></a> Class RetrievalQuery

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RetrievalQuery : IEquatable<RetrievalQuery>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RetrievalQuery](DndMcpAICsharpFun.Features.Retrieval.RetrievalQuery.md)

#### Implements

[IEquatable<RetrievalQuery\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery__ctor_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Nullable_DndMcpAICsharpFun_Domain_ContentCategory__System_String_System_Nullable_DndMcpAICsharpFun_Domain_BookType__System_Int32_System_Collections_Generic_IReadOnlyCollection_System_String__"></a> RetrievalQuery\(string, DndVersion?, ContentCategory?, string?, BookType?, int, IReadOnlyCollection<string\>?\)

```csharp
public RetrievalQuery(string QueryText, DndVersion? Version = null, ContentCategory? Category = null, string? SourceBook = null, BookType? BookType = null, int TopK = 5, IReadOnlyCollection<string>? SourceKeys = null)
```

#### Parameters

`QueryText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Version` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`Category` [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)?

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`BookType` [BookType](DndMcpAICsharpFun.Domain.BookType.md)?

`TopK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SourceKeys` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_BookType"></a> BookType

```csharp
public BookType? BookType { get; init; }
```

#### Property Value

 [BookType](DndMcpAICsharpFun.Domain.BookType.md)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_Category"></a> Category

```csharp
public ContentCategory? Category { get; init; }
```

#### Property Value

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_QueryText"></a> QueryText

```csharp
public string QueryText { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_SourceBook"></a> SourceBook

```csharp
public string? SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_SourceKeys"></a> SourceKeys

```csharp
public IReadOnlyCollection<string>? SourceKeys { get; init; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_TopK"></a> TopK

```csharp
public int TopK { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Retrieval_RetrievalQuery_Version"></a> Version

```csharp
public DndVersion? Version { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?


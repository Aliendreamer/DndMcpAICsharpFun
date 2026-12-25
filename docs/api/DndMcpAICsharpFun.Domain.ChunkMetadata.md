# <a id="DndMcpAICsharpFun_Domain_ChunkMetadata"></a> Class ChunkMetadata

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ChunkMetadata : IEquatable<ChunkMetadata>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChunkMetadata](DndMcpAICsharpFun.Domain.ChunkMetadata.md)

#### Implements

[IEquatable<ChunkMetadata\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_ContentCategory_System_String_System_String_System_Int32_System_Int32_System_Nullable_System_Int32__System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_BookType_"></a> ChunkMetadata\(string, DndVersion, ContentCategory, string?, string, int, int, int?, string?, int?, int?, BookType\)

```csharp
public ChunkMetadata(string SourceBook, DndVersion Version, ContentCategory Category, string? EntityName, string Chapter, int PageNumber, int ChunkIndex, int? PageEnd = null, string? SectionTitle = null, int? SectionStart = null, int? SectionEnd = null, BookType BookType = BookType.Unknown)
```

#### Parameters

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Version` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Category` [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)

`EntityName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Chapter` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ChunkIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PageEnd` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SectionTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SectionStart` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SectionEnd` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`BookType` [BookType](DndMcpAICsharpFun.Domain.BookType.md)

## Properties

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_BookType"></a> BookType

```csharp
public BookType BookType { get; init; }
```

#### Property Value

 [BookType](DndMcpAICsharpFun.Domain.BookType.md)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_Category"></a> Category

```csharp
public ContentCategory Category { get; init; }
```

#### Property Value

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_Chapter"></a> Chapter

```csharp
public string Chapter { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_ChunkIndex"></a> ChunkIndex

```csharp
public int ChunkIndex { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_EntityName"></a> EntityName

```csharp
public string? EntityName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_PageEnd"></a> PageEnd

```csharp
public int? PageEnd { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_PageNumber"></a> PageNumber

```csharp
public int PageNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_SectionEnd"></a> SectionEnd

```csharp
public int? SectionEnd { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_SectionStart"></a> SectionStart

```csharp
public int? SectionStart { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_SectionTitle"></a> SectionTitle

```csharp
public string? SectionTitle { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_ChunkMetadata_Version"></a> Version

```csharp
public DndVersion Version { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)


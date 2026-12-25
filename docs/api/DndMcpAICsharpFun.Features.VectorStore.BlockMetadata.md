# <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata"></a> Class BlockMetadata

Namespace: [DndMcpAICsharpFun.Features.VectorStore](DndMcpAICsharpFun.Features.VectorStore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BlockMetadata : IEquatable<BlockMetadata>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BlockMetadata](DndMcpAICsharpFun.Features.VectorStore.BlockMetadata.md)

#### Implements

[IEquatable<BlockMetadata\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata__ctor_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_ContentCategory_System_String_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_DndMcpAICsharpFun_Domain_BookType_System_String_"></a> BlockMetadata\(string, DndVersion, ContentCategory, string, int, int, int, int, int, BookType, string?\)

```csharp
public BlockMetadata(string SourceBook, DndVersion Version, ContentCategory Category, string SectionTitle, int SectionStart, int SectionEnd, int PageNumber, int BlockOrder, int GlobalIndex, BookType BookType = BookType.Unknown, string? SourceKey = null)
```

#### Parameters

`SourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Version` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Category` [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)

`SectionTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SectionStart` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SectionEnd` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`BlockOrder` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GlobalIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`BookType` [BookType](DndMcpAICsharpFun.Domain.BookType.md)

`SourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_BlockOrder"></a> BlockOrder

```csharp
public int BlockOrder { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_BookType"></a> BookType

```csharp
public BookType BookType { get; init; }
```

#### Property Value

 [BookType](DndMcpAICsharpFun.Domain.BookType.md)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_Category"></a> Category

```csharp
public ContentCategory Category { get; init; }
```

#### Property Value

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_GlobalIndex"></a> GlobalIndex

```csharp
public int GlobalIndex { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_PageNumber"></a> PageNumber

```csharp
public int PageNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_SectionEnd"></a> SectionEnd

```csharp
public int SectionEnd { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_SectionStart"></a> SectionStart

```csharp
public int SectionStart { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_SectionTitle"></a> SectionTitle

```csharp
public string SectionTitle { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_SourceBook"></a> SourceBook

```csharp
public string SourceBook { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_SourceKey"></a> SourceKey

```csharp
public string? SourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_Version"></a> Version

```csharp
public DndVersion Version { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)


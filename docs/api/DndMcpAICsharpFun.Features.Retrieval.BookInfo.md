# <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo"></a> Class BookInfo

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Single source of truth for the known source books: stable 5etools Key ↔ exact
dnd_blocks.source_book DisplayName. Display names are copied VERBATIM from the live corpus.

```csharp
public sealed record BookInfo : IEquatable<BookInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)

#### Implements

[IEquatable<BookInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo__ctor_System_String_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_Boolean_System_Nullable_System_Int32__System_Boolean_"></a> BookInfo\(string, string, DndVersion, string?, bool, int?, bool\)

Single source of truth for the known source books: stable 5etools Key ↔ exact
dnd_blocks.source_book DisplayName. Display names are copied VERBATIM from the live corpus.

```csharp
public BookInfo(string Key, string DisplayName, DndVersion Version, string? FivetoolsSourceKey, bool IsCore = false, int? PageOffset = null, bool IsWorld = false)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DisplayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Version` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`FivetoolsSourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`IsCore` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether this is one of its edition's three core rulebooks. Drives the
core-only default allowlist a new campaign receives, so that default is derived from this catalog
rather than a second hardcoded list that could drift from it.

`PageOffset` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

How far the stored page (a PDF page) lies past the printed one, measured against
5etools' page numbers; null when it is not known.

`IsWorld` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether this is a setting book, shown apart from the rulebooks in the library.

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_FivetoolsSourceKey"></a> FivetoolsSourceKey

```csharp
public string? FivetoolsSourceKey { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_IsCore"></a> IsCore

Whether this is one of its edition's three core rulebooks. Drives the
core-only default allowlist a new campaign receives, so that default is derived from this catalog
rather than a second hardcoded list that could drift from it.

```csharp
public bool IsCore { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_IsWorld"></a> IsWorld

Whether this is a setting book, shown apart from the rulebooks in the library.

```csharp
public bool IsWorld { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_PageOffset"></a> PageOffset

How far the stored page (a PDF page) lies past the printed one, measured against
5etools' page numbers; null when it is not known.

```csharp
public int? PageOffset { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookInfo_Version"></a> Version

```csharp
public DndVersion Version { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)


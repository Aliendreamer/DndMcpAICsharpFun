# <a id="DndMcpAICsharpFun_Features_Library_BookChapter"></a> Class BookChapter

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BookChapter : IEquatable<BookChapter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookChapter](DndMcpAICsharpFun.Features.Library.BookChapter.md)

#### Implements

[IEquatable<BookChapter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_BookChapter__ctor_System_String_System_Int32_"></a> BookChapter\(string, int\)

```csharp
public BookChapter(string Name, int PdfPage)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

The chapter's PDF page (5etools' printed page plus the book's offset).

## Properties

### <a id="DndMcpAICsharpFun_Features_Library_BookChapter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Library_BookChapter_PdfPage"></a> PdfPage

The chapter's PDF page (5etools' printed page plus the book's offset).

```csharp
public int PdfPage { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)


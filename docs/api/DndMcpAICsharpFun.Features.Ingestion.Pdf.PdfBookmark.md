# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark"></a> Class PdfBookmark

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PdfBookmark : IEquatable<PdfBookmark>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfBookmark](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBookmark.md)

#### Implements

[IEquatable<PdfBookmark\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark__ctor_System_String_System_Int32_System_String_"></a> PdfBookmark\(string, int, string?\)

```csharp
public PdfBookmark(string Title, int PageNumber, string? ParentTitle = null)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`PageNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ParentTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark_PageNumber"></a> PageNumber

```csharp
public int PageNumber { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark_ParentTitle"></a> ParentTitle

```csharp
public string? ParentTitle { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)


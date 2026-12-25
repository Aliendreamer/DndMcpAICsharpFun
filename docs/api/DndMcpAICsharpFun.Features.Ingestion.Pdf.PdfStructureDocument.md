# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureDocument"></a> Class PdfStructureDocument

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

Our internal representation of a PDF structure conversion result. The
`BookExtractorStructureConverter` maps the book extractor's output into this simplified shape.

```csharp
public sealed record PdfStructureDocument : IEquatable<PdfStructureDocument>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfStructureDocument](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureDocument.md)

#### Implements

[IEquatable<PdfStructureDocument\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureDocument__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem__"></a> PdfStructureDocument\(string, IReadOnlyList<PdfStructureItem\>\)

Our internal representation of a PDF structure conversion result. The
`BookExtractorStructureConverter` maps the book extractor's output into this simplified shape.

```csharp
public PdfStructureDocument(string Markdown, IReadOnlyList<PdfStructureItem> Items)
```

#### Parameters

`Markdown` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureDocument_Items"></a> Items

```csharp
public IReadOnlyList<PdfStructureItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureDocument_Markdown"></a> Markdown

```csharp
public string Markdown { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)


# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfExtraction"></a> Class PdfExtraction

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

The result of extracting a PDF: the ordered prose blocks, plus the section-header
structure items from the same single conversion. Consumers use the headings to
build a fallback table of contents when the PDF has no embedded bookmarks, without
re-converting the file.

```csharp
public sealed record PdfExtraction : IEquatable<PdfExtraction>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfExtraction](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfExtraction.md)

#### Implements

[IEquatable<PdfExtraction\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfExtraction__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBlock__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem__"></a> PdfExtraction\(IReadOnlyList<PdfBlock\>, IReadOnlyList<PdfStructureItem\>\)

The result of extracting a PDF: the ordered prose blocks, plus the section-header
structure items from the same single conversion. Consumers use the headings to
build a fallback table of contents when the PDF has no embedded bookmarks, without
re-converting the file.

```csharp
public PdfExtraction(IReadOnlyList<PdfBlock> Blocks, IReadOnlyList<PdfStructureItem> Headings)
```

#### Parameters

`Blocks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfBlock](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBlock.md)\>

`Headings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfExtraction_Blocks"></a> Blocks

```csharp
public IReadOnlyList<PdfBlock> Blocks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfBlock](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBlock.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfExtraction_Headings"></a> Headings

```csharp
public IReadOnlyList<PdfStructureItem> Headings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)\>


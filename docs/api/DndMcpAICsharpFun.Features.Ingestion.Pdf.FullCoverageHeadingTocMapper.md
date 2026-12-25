# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_FullCoverageHeadingTocMapper"></a> Class FullCoverageHeadingTocMapper

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds a FULL-COVERAGE table of contents from section-header items for the
block-ingestion fallback: every heading becomes a titled section boundary, categories
carry forward from the last typed heading, and catch-all entries guarantee that — once
assembled into a TocCategoryMap — every page from 1 onward resolves to a section (no
block is dropped).

Full coverage is deliberate: dropping a heading here would lose content.
A heading "anchors" the carry-forward category when the classifier gives any typed result
(i.e. not the `Rule` fallback); unlike the extraction path this
keeps the broader block-useful categories (Combat, Lore, Adventuring, Encounter, Trait).

```csharp
public static class FullCoverageHeadingTocMapper
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FullCoverageHeadingTocMapper](DndMcpAICsharpFun.Features.Ingestion.Pdf.FullCoverageHeadingTocMapper.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_FullCoverageHeadingTocMapper_Map_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfStructureItem__System_String_"></a> Map\(IReadOnlyList<PdfStructureItem\>, string\)

```csharp
public static IReadOnlyList<TocSectionEntry> Map(IReadOnlyList<PdfStructureItem> headings, string bookTitle)
```

#### Parameters

`headings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfStructureItem](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureItem.md)\>

`bookTitle` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)\>


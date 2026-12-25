# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_BookmarkTocMapper"></a> Class BookmarkTocMapper

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class BookmarkTocMapper
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookmarkTocMapper](DndMcpAICsharpFun.Features.Ingestion.Pdf.BookmarkTocMapper.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_BookmarkTocMapper_Map_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfBookmark__"></a> Map\(IReadOnlyList<PdfBookmark\>\)

```csharp
public static IReadOnlyList<TocSectionEntry> Map(IReadOnlyList<PdfBookmark> bookmarks)
```

#### Parameters

`bookmarks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfBookmark](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBookmark.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)\>


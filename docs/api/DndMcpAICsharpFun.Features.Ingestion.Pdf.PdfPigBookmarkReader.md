# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfPigBookmarkReader"></a> Class PdfPigBookmarkReader

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class PdfPigBookmarkReader : IPdfBookmarkReader
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PdfPigBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfPigBookmarkReader.md)

#### Implements

[IPdfBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBookmarkReader.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfPigBookmarkReader__ctor_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfPigBookmarkReader__"></a> PdfPigBookmarkReader\(ILogger<PdfPigBookmarkReader\>\)

```csharp
public PdfPigBookmarkReader(ILogger<PdfPigBookmarkReader> logger)
```

#### Parameters

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[PdfPigBookmarkReader](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfPigBookmarkReader.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_PdfPigBookmarkReader_ReadBookmarks_System_String_"></a> ReadBookmarks\(string\)

```csharp
public IReadOnlyList<PdfBookmark> ReadBookmarks(string filePath)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PdfBookmark](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfBookmark.md)\>


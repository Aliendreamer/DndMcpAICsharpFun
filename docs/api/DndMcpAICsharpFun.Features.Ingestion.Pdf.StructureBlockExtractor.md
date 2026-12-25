# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_StructureBlockExtractor"></a> Class StructureBlockExtractor

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class StructureBlockExtractor : IPdfBlockExtractor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StructureBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.StructureBlockExtractor.md)

#### Implements

[IPdfBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfBlockExtractor.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_StructureBlockExtractor__ctor_DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfStructureConverter_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Pdf_StructureBlockExtractor__"></a> StructureBlockExtractor\(IPdfStructureConverter, ILogger<StructureBlockExtractor\>\)

```csharp
public StructureBlockExtractor(IPdfStructureConverter converter, ILogger<StructureBlockExtractor> logger)
```

#### Parameters

`converter` [IPdfStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfStructureConverter.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[StructureBlockExtractor](DndMcpAICsharpFun.Features.Ingestion.Pdf.StructureBlockExtractor.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_StructureBlockExtractor_ExtractBlocksAsync_System_String_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> ExtractBlocksAsync\(string, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
public Task<PdfExtraction> ExtractBlocksAsync(string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PdfExtraction](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfExtraction.md)\>


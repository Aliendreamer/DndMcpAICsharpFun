# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfBlockExtractor"></a> Interface IPdfBlockExtractor

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IPdfBlockExtractor
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfBlockExtractor_ExtractBlocksAsync_System_String_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> ExtractBlocksAsync\(string, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
Task<PdfExtraction> ExtractBlocksAsync(string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PdfExtraction](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfExtraction.md)\>


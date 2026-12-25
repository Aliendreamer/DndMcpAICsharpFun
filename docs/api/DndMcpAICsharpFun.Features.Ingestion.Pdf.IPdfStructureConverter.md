# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfStructureConverter"></a> Interface IPdfStructureConverter

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IPdfStructureConverter
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_IPdfStructureConverter_ConvertAsync_System_String_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> ConvertAsync\(string, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
Task<PdfStructureDocument> ConvertAsync(string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PdfStructureDocument](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureDocument.md)\>


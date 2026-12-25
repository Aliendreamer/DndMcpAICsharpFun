# <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_BookExtractorStructureConverter"></a> Class BookExtractorStructureConverter

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)  
Assembly: DndMcpAICsharpFun.dll  

`IPdfStructureConverter` backed by the Python book extractor's "blocks" job:
submits the PDF, polls until done, and maps the prose items 1:1 to `PdfStructureItem`.

```csharp
public sealed class BookExtractorStructureConverter : IPdfStructureConverter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookExtractorStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.BookExtractorStructureConverter.md)

#### Implements

[IPdfStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.IPdfStructureConverter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_BookExtractorStructureConverter__ctor_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IBookExtractorClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Pdf_BookExtractorStructureConverter__"></a> BookExtractorStructureConverter\(IBookExtractorClient, IOptions<BookExtractorOptions\>, IOptions<IngestionOptions\>, ILogger<BookExtractorStructureConverter\>\)

`IPdfStructureConverter` backed by the Python book extractor's "blocks" job:
submits the PDF, polls until done, and maps the prose items 1:1 to `PdfStructureItem`.

```csharp
public BookExtractorStructureConverter(IBookExtractorClient client, IOptions<BookExtractorOptions> extractorOptions, IOptions<IngestionOptions> ingestionOptions, ILogger<BookExtractorStructureConverter> logger)
```

#### Parameters

`client` [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

`extractorOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[BookExtractorOptions](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorOptions.md)\>

`ingestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BookExtractorStructureConverter](DndMcpAICsharpFun.Features.Ingestion.Pdf.BookExtractorStructureConverter.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Pdf_BookExtractorStructureConverter_ConvertAsync_System_String_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> ConvertAsync\(string, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
public Task<PdfStructureDocument> ConvertAsync(string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PdfStructureDocument](DndMcpAICsharpFun.Features.Ingestion.Pdf.PdfStructureDocument.md)\>


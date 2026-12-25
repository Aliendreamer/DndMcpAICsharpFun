# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient"></a> Class BookExtractorClient

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

HTTP client for the Python book-extractor service (<code>Tools/BookExtractor</code>).

```csharp
public sealed class BookExtractorClient : IBookExtractorClient
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorClient.md)

#### Implements

[IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient__ctor_System_Net_Http_HttpClient_"></a> BookExtractorClient\(HttpClient\)

HTTP client for the Python book-extractor service (<code>Tools/BookExtractor</code>).

```csharp
public BookExtractorClient(HttpClient http)
```

#### Parameters

`http` [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetBlocksResultAsync_System_String_System_Threading_CancellationToken_"></a> GetBlocksResultAsync\(string, CancellationToken\)

```csharp
public Task<ExtractorBlocksResult> GetBlocksResultAsync(string jobId, CancellationToken ct)
```

#### Parameters

`jobId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ExtractorBlocksResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorBlocksResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetPageCountAsync_System_String_System_Threading_CancellationToken_"></a> GetPageCountAsync\(string, CancellationToken\)

```csharp
public Task<int> GetPageCountAsync(string pdfPath, CancellationToken ct)
```

#### Parameters

`pdfPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetPageImageAsync_System_String_System_Int32_System_Threading_CancellationToken_"></a> GetPageImageAsync\(string, int, CancellationToken\)

```csharp
public Task<byte[]> GetPageImageAsync(string pdfPath, int page, CancellationToken ct)
```

#### Parameters

`pdfPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetPageJpegAsync_System_String_System_Int32_System_String_System_Threading_CancellationToken_"></a> GetPageJpegAsync\(string, int, string, CancellationToken\)

A PDF page (1-based, by position) as a JPEG; <code class="paramref">size</code> is <code>page</code> or <code>cover</code>.

```csharp
public Task<byte[]> GetPageJpegAsync(string pdfPath, int page, string size, CancellationToken ct)
```

#### Parameters

`pdfPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`size` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetRenderPagesStatusAsync_System_Threading_CancellationToken_"></a> GetRenderPagesStatusAsync\(CancellationToken\)

```csharp
public Task<RenderPagesStatus> GetRenderPagesStatusAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RenderPagesStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.RenderPagesStatus.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetResultAsync_System_String_System_Threading_CancellationToken_"></a> GetResultAsync\(string, CancellationToken\)

```csharp
public Task<ExtractorResult> GetResultAsync(string jobId, CancellationToken ct)
```

#### Parameters

`jobId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ExtractorResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_GetStatusAsync_System_String_System_Threading_CancellationToken_"></a> GetStatusAsync\(string, CancellationToken\)

```csharp
public Task<ExtractorJobStatus> GetStatusAsync(string jobId, CancellationToken ct)
```

#### Parameters

`jobId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ExtractorJobStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ExtractorJobStatus.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_StartRenderPagesAsync_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> StartRenderPagesAsync\(IReadOnlyList<string\>, CancellationToken\)

Starts the render-every-page job for the given PDFs (relative to the books dir); returns the running job's status if one is already running.

```csharp
public Task<RenderPagesStatus> StartRenderPagesAsync(IReadOnlyList<string> pdfPaths, CancellationToken ct)
```

#### Parameters

`pdfPaths` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[RenderPagesStatus](DndMcpAICsharpFun.Features.Ingestion.Programmatic.RenderPagesStatus.md)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_SubmitAsync_System_String_System_String_System_Threading_CancellationToken_"></a> SubmitAsync\(string, string, CancellationToken\)

```csharp
public Task<string> SubmitAsync(string pdfPath, string bookSlug, CancellationToken ct)
```

#### Parameters

`pdfPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`bookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorClient_SubmitBlocksAsync_System_String_System_Threading_CancellationToken_"></a> SubmitBlocksAsync\(string, CancellationToken\)

Starts a prose-blocks job for the PDF (path relative to the books dir). Either job: a 409 throws `BookExtractorBusyException`.

```csharp
public Task<string> SubmitBlocksAsync(string pdfPath, CancellationToken ct)
```

#### Parameters

`pdfPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>


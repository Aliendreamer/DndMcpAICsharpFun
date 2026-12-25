# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService"></a> Class BookAdminService

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

The Books tab's actions, calling the same services as the <code>/admin/books</code> routes. Every action holds a job in
`BookJobTracker`: inline actions end it themselves, queued ones are ended by their queue worker (and by
this service when the enqueue is refused or throws).

```csharp
public sealed class BookAdminService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookAdminService](DndMcpAICsharpFun.Features.Admin.Books.BookAdminService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_DndMcpAICsharpFun_Features_Ingestion_IIngestionQueue_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IProgrammaticExtractionQueue_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IOverridesApplier_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Resolution_StructuredFactProjector_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IBookExtractorClient_DndMcpAICsharpFun_Features_Ingestion_IBookDeletionService_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageService_DndMcpAICsharpFun_Features_Admin_BookRegistrationService_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityExtractionOptions__ZiggyCreatures_Caching_Fusion_IFusionCache_DndMcpAICsharpFun_Features_Admin_Books_BookListCache_System_TimeProvider_DndMcpAICsharpFun_Features_Auth_UserStatusCache_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_Books_BookAdminService__"></a> BookAdminService\(IIngestionTracker, BookJobTracker, IIngestionQueue, IProgrammaticExtractionQueue, IOverridesApplier, EntityFieldFillService, CanonicalJsonLoader, IEntityVectorStore, StructuredFactProjector, CanonicalBookLocks, IBookExtractorClient, IBookDeletionService, FivetoolsCoverageService, BookRegistrationService, IOptions<IngestionOptions\>, IOptions<EntityIngestionOptions\>, IOptions<EntityExtractionOptions\>, IFusionCache, BookListCache, TimeProvider, UserStatusCache, ILogger<BookAdminService\>\)

The Books tab's actions, calling the same services as the <code>/admin/books</code> routes. Every action holds a job in
`BookJobTracker`: inline actions end it themselves, queued ones are ended by their queue worker (and by
this service when the enqueue is refused or throws).

```csharp
public BookAdminService(IIngestionTracker tracker, BookJobTracker jobs, IIngestionQueue queue, IProgrammaticExtractionQueue extractQueue, IOverridesApplier overridesApplier, EntityFieldFillService fieldFill, CanonicalJsonLoader loader, IEntityVectorStore entityStore, StructuredFactProjector projector, CanonicalBookLocks locks, IBookExtractorClient extractor, IBookDeletionService deletion, FivetoolsCoverageService coverage, BookRegistrationService registration, IOptions<IngestionOptions> ingestionOptions, IOptions<EntityIngestionOptions> entityIngestionOptions, IOptions<EntityExtractionOptions> extractionOptions, IFusionCache cache, BookListCache listCache, TimeProvider time, UserStatusCache status, ILogger<BookAdminService> logger)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`queue` [IIngestionQueue](DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue.md)

`extractQueue` [IProgrammaticExtractionQueue](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionQueue.md)

`overridesApplier` [IOverridesApplier](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IOverridesApplier.md)

`fieldFill` [EntityFieldFillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityFieldFillService.md)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`entityStore` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`projector` [StructuredFactProjector](DndMcpAICsharpFun.Features.Resolution.StructuredFactProjector.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`extractor` [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

`deletion` [IBookDeletionService](DndMcpAICsharpFun.Features.Ingestion.IBookDeletionService.md)

`coverage` [FivetoolsCoverageService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageService.md)

`registration` [BookRegistrationService](DndMcpAICsharpFun.Features.Admin.BookRegistrationService.md)

`ingestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`entityIngestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`extractionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityExtractionOptions](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions.md)\>

`cache` IFusionCache

`listCache` [BookListCache](DndMcpAICsharpFun.Features.Admin.Books.BookListCache.md)

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`status` [UserStatusCache](DndMcpAICsharpFun.Features.Auth.UserStatusCache.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BookAdminService](DndMcpAICsharpFun.Features.Admin.Books.BookAdminService.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_CacheName"></a> CacheName

```csharp
public const string CacheName = "book-admin"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_PageSize"></a> PageSize

Rows per page of the Books tab.

```csharp
public const int PageSize = 50
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_AdoptRunningRenderAllAsync_System_Threading_CancellationToken_"></a> AdoptRunningRenderAllAsync\(CancellationToken\)

When the page opens after a restart or in another session: if the extractor is still rendering and nothing is
held here, hold the job and watch it. Silent when the extractor cannot be reached.

```csharp
public Task AdoptRunningRenderAllAsync(CancellationToken ct = default)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_CoverageAsync_System_Int32_System_Threading_CancellationToken_"></a> CoverageAsync\(int, CancellationToken\)

The 5etools coverage report, or null when the book is unknown.

```csharp
public Task<BookCoverage?> CoverageAsync(int bookId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookCoverage](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookCoverage.md)?\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_DeleteAsync_System_Int32_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(int, long, CancellationToken\)

```csharp
public Task<BookActionResult> DeleteAsync(int bookId, long actingUserId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookActionResult](DndMcpAICsharpFun.Features.Admin.Books.BookActionResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_ListPageAsync_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_Int32_System_Threading_CancellationToken_"></a> ListPageAsync\(string?, DndVersion?, int, CancellationToken\)

One page of books (`PageSize` rows, by name). The records come from a one-minute cache that is
dropped when a job ends or a book is registered; the live job state is always read fresh. A page past the
end falls back to the last page; the returned `Page` is the one actually shown.

```csharp
public Task<BookRowPage> ListPageAsync(string? search, DndVersion? edition, int page, CancellationToken ct = default)
```

#### Parameters

`search` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRowPage](DndMcpAICsharpFun.Features.Admin.Books.BookRowPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_RegisterAsync_System_IO_Stream_System_String_System_String_System_String_System_String_System_String_System_Int64_System_Threading_CancellationToken_"></a> RegisterAsync\(Stream, string, string, string?, string?, string?, long, CancellationToken\)

Registers an uploaded PDF (same validation as the register route) and, like the route, quietly starts rendering
its pages. <code class="paramref">version</code> is a `DndVersion` name.

```csharp
public Task<BookRegistrationResult> RegisterAsync(Stream pdf, string fileName, string displayName, string? version, string? bookType, string? sourceKey, long actingUserId, CancellationToken ct = default)
```

#### Parameters

`pdf` [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`version` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`bookType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_RenderAllAsync_System_Int64_System_Threading_CancellationToken_"></a> RenderAllAsync\(long, CancellationToken\)

Starts the page render for every book with a PDF (the extractor runs it in the background). The job is held
in `BookJobTracker` and watched here every 30 s, so it outlives the page; a second start is refused.

```csharp
public Task<BookActionResult> RenderAllAsync(long actingUserId, CancellationToken ct = default)
```

#### Parameters

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookActionResult](DndMcpAICsharpFun.Features.Admin.Books.BookActionResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookAdminService_RunAsync_System_Int32_DndMcpAICsharpFun_Domain_BookAction_System_Int64_System_Threading_CancellationToken_"></a> RunAsync\(int, BookAction, long, CancellationToken\)

```csharp
public Task<BookActionResult> RunAsync(int bookId, BookAction action, long actingUserId, CancellationToken ct = default)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`action` [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)

`actingUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookActionResult](DndMcpAICsharpFun.Features.Admin.Books.BookActionResult.md)\>


# <a id="DndMcpAICsharpFun_Features_Library_BookLibrary"></a> Class BookLibrary

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookLibrary : IBookLibrary
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookLibrary](DndMcpAICsharpFun.Features.Library.BookLibrary.md)

#### Implements

[IBookLibrary](DndMcpAICsharpFun.Features.Library.IBookLibrary.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary__ctor_DndMcpAICsharpFun_Features_BookPages_IBookFileLocator_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IBookExtractorClient_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__ZiggyCreatures_Caching_Fusion_IFusionCache_"></a> BookLibrary\(IBookFileLocator, IBookExtractorClient, IIngestionTracker, IOptions<IngestionOptions\>, IOptions<EntityIngestionOptions\>, IFusionCache\)

```csharp
public BookLibrary(IBookFileLocator locator, IBookExtractorClient extractor, IIngestionTracker tracker, IOptions<IngestionOptions> ingestion, IOptions<EntityIngestionOptions> entityIngestion, IFusionCache cache)
```

#### Parameters

`locator` [IBookFileLocator](DndMcpAICsharpFun.Features.BookPages.IBookFileLocator.md)

`extractor` [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`ingestion` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`entityIngestion` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`cache` IFusionCache

## Fields

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_ListKey"></a> ListKey

The cache key of the library's book list.

```csharp
public const string ListKey = "list"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_ChaptersAsync_System_String_System_Threading_CancellationToken_"></a> ChaptersAsync\(string, CancellationToken\)

```csharp
public Task<IReadOnlyList<BookChapter>> ChaptersAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookChapter](DndMcpAICsharpFun.Features.Library.BookChapter.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_EntriesAsync_System_String_System_Threading_CancellationToken_"></a> EntriesAsync\(string, CancellationToken\)

The book's accepted entities by name, each with its stored PDF page.

```csharp
public Task<IReadOnlyList<BookEntry>> EntriesAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookEntry](DndMcpAICsharpFun.Features.Library.BookEntry.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_FindAsync_System_String_System_Threading_CancellationToken_"></a> FindAsync\(string, CancellationToken\)

```csharp
public Task<LibraryBook?> FindAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)?\>

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

```csharp
public Task<IReadOnlyList<LibraryBook>> ListAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_BookLibrary_PageCountAsync_System_String_System_Threading_CancellationToken_"></a> PageCountAsync\(string, CancellationToken\)

The PDF's page count; null when the book is not stored or the extractor cannot say.

```csharp
public Task<int?> PageCountAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)?\>


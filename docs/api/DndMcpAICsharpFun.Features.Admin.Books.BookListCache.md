# <a id="DndMcpAICsharpFun_Features_Admin_Books_BookListCache"></a> Class BookListCache

Namespace: [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)  
Assembly: DndMcpAICsharpFun.dll  

The Books tab's pages of records, cached for a minute per search/edition/page. Everything cached here is
dropped when a book job ends (its outcome changed a record) or `Invalidate` is called (a book was
registered). Live job state is not cached here.

```csharp
public sealed class BookListCache : IBookListInvalidator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookListCache](DndMcpAICsharpFun.Features.Admin.Books.BookListCache.md)

#### Implements

[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookListCache__ctor_ZiggyCreatures_Caching_Fusion_IFusionCache_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_"></a> BookListCache\(IFusionCache, BookJobTracker\)

```csharp
public BookListCache(IFusionCache cache, BookJobTracker jobs)
```

#### Parameters

`cache` IFusionCache

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookListCache_GetOrAddAsync_DndMcpAICsharpFun_Features_Ingestion_Tracking_BookListQuery_System_Func_System_Threading_CancellationToken_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Ingestion_Tracking_BookRecordPage___System_Threading_CancellationToken_"></a> GetOrAddAsync\(BookListQuery, Func<CancellationToken, Task<BookRecordPage\>\>, CancellationToken\)

```csharp
public Task<BookRecordPage> GetOrAddAsync(BookListQuery query, Func<CancellationToken, Task<BookRecordPage>> load, CancellationToken ct)
```

#### Parameters

`query` [BookListQuery](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookListQuery.md)

`load` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRecordPage](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookRecordPage.md)\>\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRecordPage](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookRecordPage.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Books_BookListCache_Invalidate"></a> Invalidate\(\)

```csharp
public void Invalidate()
```


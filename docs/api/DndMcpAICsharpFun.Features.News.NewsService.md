# <a id="DndMcpAICsharpFun_Features_News_NewsService"></a> Class NewsService

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

One FusionCache entry per source (one read per source for any number of simultaneous callers; sources are read in
parallel). A failed read never throws: it returns that source's last good list (or nothing) marked stale, kept only
15 minutes so the next open retries soon. The last good list is remembered here, not read back from the cache, so
staleness is explicit.

```csharp
public sealed class NewsService : INewsService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewsService](DndMcpAICsharpFun.Features.News.NewsService.md)

#### Implements

[INewsService](DndMcpAICsharpFun.Features.News.INewsService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_News_NewsService__ctor_System_Net_Http_IHttpClientFactory_ZiggyCreatures_Caching_Fusion_IFusionCache_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_News_NewsSource__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_News_NewsService__"></a> NewsService\(IHttpClientFactory, IFusionCache, IReadOnlyList<NewsSource\>, ILogger<NewsService\>\)

One FusionCache entry per source (one read per source for any number of simultaneous callers; sources are read in
parallel). A failed read never throws: it returns that source's last good list (or nothing) marked stale, kept only
15 minutes so the next open retries soon. The last good list is remembered here, not read back from the cache, so
staleness is explicit.

```csharp
public NewsService(IHttpClientFactory http, IFusionCache cache, IReadOnlyList<NewsSource> sources, ILogger<NewsService> log)
```

#### Parameters

`http` [IHttpClientFactory](https://learn.microsoft.com/dotnet/api/system.net.http.ihttpclientfactory)

`cache` IFusionCache

`sources` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)\>

`log` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[NewsService](DndMcpAICsharpFun.Features.News.NewsService.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_News_NewsService_CacheKeyPrefix"></a> CacheKeyPrefix

```csharp
public const string CacheKeyPrefix = "news:feed:"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsService_ClientName"></a> ClientName

```csharp
public const string ClientName = "dnd-news"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsService_RetryAfter"></a> RetryAfter

```csharp
public static readonly TimeSpan RetryAfter
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_News_NewsService_GetAllAsync_System_Threading_CancellationToken_"></a> GetAllAsync\(CancellationToken\)

One `SourceNews` per source, in source order; a failing source never throws.

```csharp
public Task<IReadOnlyList<SourceNews>> GetAllAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SourceNews](DndMcpAICsharpFun.Features.News.SourceNews.md)\>\>


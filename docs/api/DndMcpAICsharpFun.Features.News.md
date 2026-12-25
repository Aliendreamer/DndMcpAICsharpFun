# <a id="DndMcpAICsharpFun_Features_News"></a> Namespace DndMcpAICsharpFun.Features.News

### Classes

 [NewsFeedParser](DndMcpAICsharpFun.Features.News.NewsFeedParser.md)

Reads an RSS 2.0 or Atom feed into a short list of safe, plain-text items for one source.

 [NewsItem](DndMcpAICsharpFun.Features.News.NewsItem.md)

 [NewsService](DndMcpAICsharpFun.Features.News.NewsService.md)

One FusionCache entry per source (one read per source for any number of simultaneous callers; sources are read in
parallel). A failed read never throws: it returns that source's last good list (or nothing) marked stale, kept only
15 minutes so the next open retries soon. The last good list is remembered here, not read back from the cache, so
staleness is explicit.

 [NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)

 [SourceNews](DndMcpAICsharpFun.Features.News.SourceNews.md)

### Interfaces

 [INewsService](DndMcpAICsharpFun.Features.News.INewsService.md)

### Enums

 [NewsTag](DndMcpAICsharpFun.Features.News.NewsTag.md)


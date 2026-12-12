namespace DndMcpAICsharpFun.Features.News;

public enum NewsTag { News, Playtest, NewBook }

/// <param name="Summary">Plain text, at most 240 characters.</param>
public sealed record NewsItem(string Title, Uri Link, DateTimeOffset? Published, string Summary, NewsTag Tag);

/// <param name="Stale">True when the last read failed, so the items are an older list (or empty).</param>
public sealed record SourceNews(NewsSource Source, IReadOnlyList<NewsItem> Items, bool Stale);
namespace DndMcpAICsharpFun.Features.News;

/// <param name="Host">Only items linking to this host are kept.</param>
/// <param name="TitleFilter">Optional: pipe-separated words; a title must contain one (case-insensitive, after entity decoding).</param>
public sealed record NewsSource(string Name, string FeedUrl, string SiteUrl, string Host, string? TitleFilter = null)
{
    public static IReadOnlyList<NewsSource> Defaults { get; } =
    [
        new("D&D Beyond", "https://www.dndbeyond.com/posts.rss", "https://www.dndbeyond.com/posts", "www.dndbeyond.com"),
        new("EN World", "https://www.enworld.org/ewr-porta/index.rss", "https://www.enworld.org/", "www.enworld.org"),
        new("Wargamer", "https://www.wargamer.com/dnd/feed", "https://www.wargamer.com/dnd", "www.wargamer.com"),
        new("Bell of Lost Souls", "https://www.belloflostsouls.net/feed", "https://www.belloflostsouls.net/", "www.belloflostsouls.net", "D&D|Dungeons"),
        new("Polygon", "https://www.polygon.com/rss/tabletop-games/index.xml", "https://www.polygon.com/tabletop-games", "www.polygon.com"),
    ];
}
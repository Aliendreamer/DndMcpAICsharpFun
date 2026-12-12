using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace DndMcpAICsharpFun.Features.News;

/// <summary>Reads an RSS 2.0 or Atom feed into a short list of safe, plain-text items for one source.</summary>
public static partial class NewsFeedParser
{
    public const int MaxItems = 20;
    public const int MaxSummaryLength = 240;

    /// <summary>
    /// Newest first, at most 20. Malformed XML gives an empty list; items without a title, without a link on the
    /// source's host, or failing the source's title filter are dropped.
    /// </summary>
    public static IReadOnlyList<NewsItem> Parse(string xml, NewsSource source)
    {
        XDocument doc;
        try
        {
            using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            doc = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            return [];
        }

        var filter = (source.TitleFilter ?? "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var items = new List<NewsItem>();
        foreach (var node in doc.Descendants().Where(e => e.Name.LocalName is "item" or "entry"))
        {
            var title = Collapse(WebUtility.HtmlDecode(Child(node, "title")?.Value));
            if (title.Length == 0 || !TryLink(LinkOf(node), source.Host, out var link)
                || (filter.Length > 0 && !filter.Any(f => Has(title, f))))
            {
                continue;
            }

            var summary = Summarize(Child(node, "description")?.Value ?? Child(node, "summary")?.Value ?? Child(node, "content")?.Value);
            var rawDate = Child(node, "pubDate")?.Value ?? Child(node, "updated")?.Value ?? Child(node, "published")?.Value;
            DateTimeOffset? published = DateTimeOffset.TryParse(rawDate, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var date) ? date : null;
            items.Add(new NewsItem(title, link, published, summary, TagFor(title, summary)));
        }

        return [.. items.OrderByDescending(i => i.Published ?? DateTimeOffset.MinValue).Take(MaxItems)];
    }

    public static NewsTag TagFor(string title, string summary)
    {
        if (Has(title, "Unearthed Arcana") || Has(title, "playtest"))
        {
            return NewsTag.Playtest;
        }

        string[] release = ["release", "available now", "preorder", "pre-order", "out now"];
        return release.Any(k => Has(title, k) || Has(summary, k)) ? NewsTag.NewBook : NewsTag.News;
    }

    private static bool Has(string text, string needle) => text.Contains(needle, StringComparison.OrdinalIgnoreCase);

    private static XElement? Child(XElement node, string localName) =>
        node.Elements().FirstOrDefault(e => e.Name.LocalName == localName && e.Name.Namespace == node.Name.Namespace);

    /// <summary>RSS: the link text. Atom: <c>link@href</c>, preferring rel="alternate" (or no rel).</summary>
    private static string? LinkOf(XElement node)
    {
        var links = node.Elements().Where(e => e.Name.LocalName == "link" && e.Name.Namespace == node.Name.Namespace).ToList();
        var atom = links.FirstOrDefault(l => l.Attribute("href") is not null
            && ((string?)l.Attribute("rel") is null or "alternate"));
        return atom?.Attribute("href")?.Value ?? links.FirstOrDefault(l => l.Attribute("href") is null)?.Value;
    }

    private static bool TryLink(string? raw, string host, out Uri link)
    {
        link = null!;
        if (!Uri.TryCreate(raw?.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || !string.Equals(uri.Host, host, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        link = new UriBuilder(uri) { Scheme = Uri.UriSchemeHttps, Port = -1 }.Uri;
        return true;
    }

    private static string Summarize(string? html)
    {
        var text = Collapse(WebUtility.HtmlDecode(TagRegex().Replace(html ?? "", " ")));
        return text.Length <= MaxSummaryLength ? text : text[..(MaxSummaryLength - 1)].TrimEnd() + "…";
    }

    private static string Collapse(string? text) => SpaceRegex().Replace(text ?? "", " ").Trim();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpaceRegex();
}
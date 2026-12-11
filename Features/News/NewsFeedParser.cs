using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace DndMcpAICsharpFun.Features.News;

/// <summary>Reads the D&amp;D Beyond RSS 2.0 feed into a short list of safe, plain-text items.</summary>
public static partial class NewsFeedParser
{
    public const int MaxItems = 20;
    public const int MaxSummaryLength = 240;
    private const string AllowedHost = "www.dndbeyond.com";

    /// <summary>Newest first, at most 20. Malformed XML gives an empty list; items without a title or a dndbeyond link are dropped.</summary>
    public static IReadOnlyList<NewsItem> Parse(string xml)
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

        var items = new List<NewsItem>();
        foreach (var node in doc.Descendants("item"))
        {
            var title = Collapse(node.Element("title")?.Value);
            if (title.Length == 0 || !TryLink(node.Element("link")?.Value, out var link))
            {
                continue;
            }

            var summary = Summarize(node.Element("description")?.Value);
            DateTimeOffset? published = DateTimeOffset.TryParse(node.Element("pubDate")?.Value, CultureInfo.InvariantCulture,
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

    private static bool TryLink(string? raw, out Uri link)
    {
        link = null!;
        if (!Uri.TryCreate(raw?.Trim(), UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || !string.Equals(uri.Host, AllowedHost, StringComparison.OrdinalIgnoreCase))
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
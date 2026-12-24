using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.News;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsFeedParserTests
{
    internal static readonly NewsSource Beyond = NewsSource.Defaults[0];
    internal static readonly NewsSource EnWorld = NewsSource.Defaults[1];
    internal static readonly NewsSource Bols = new("Filtered Site", "https://filtered.example/feed", "https://filtered.example/", "www.filtered.example", "D&D|Dungeons");
    internal static readonly NewsSource AtomSite = new("Atom Site", "https://atom.example/feed.xml", "https://atom.example/", "www.atom.example");

    internal const string Sample = """
        <?xml version="1.0" encoding="utf-8"?>
        <rss xmlns:a10="http://www.w3.org/2005/Atom" version="2.0"><channel><title>Posts</title>
        <item>
          <link>http://www.dndbeyond.com/posts/2288-december-drop</link>
          <title>D&amp;D Beyond's December Drop: Treasures of Baldur's Gate</title>
          <description>&lt;p&gt;Return to Baldur's Gate with new monsters in the final Drop of 2026.&lt;/p&gt;</description>
          <pubDate>Thu, 03 Dec 2026 21:09:25 Z</pubDate>
        </item>
        <item>
          <link>http://www.dndbeyond.com/posts/2293-designer-insights-from-unearthed-arcana-underdark</link>
          <title>Designer Insights from Unearthed Arcana: Underdark Options 3</title>
          <description>&lt;p&gt;Looking for the perfect gift for the D&amp;amp;D fan in your life?&lt;/p&gt;</description>
          <pubDate>Thu, 10 Dec 2026 18:08:41 Z</pubDate>
        </item>
        <item>
          <link>http://evil.example.com/posts/1</link>
          <title>Elsewhere</title>
          <description>x</description>
          <pubDate>Fri, 11 Dec 2026 10:00:00 Z</pubDate>
        </item>
        <item>
          <link>http://www.dndbeyond.com/posts/3-no-title</link>
          <description>no title here</description>
          <pubDate>Fri, 11 Dec 2026 11:00:00 Z</pubDate>
        </item>
        </channel></rss>
        """;

    internal const string EnWorldSample = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0"><channel><title>EN World</title>
        <item><title>Kobold Press announces a new setting</title><link>https://www.enworld.org/threads/kobold-setting.1/</link>
          <description>News</description><pubDate>Fri, 11 Dec 2026 10:00:00 +0000</pubDate></item>
        <item><title>From D&amp;D Beyond</title><link>https://www.dndbeyond.com/posts/9</link>
          <description>Wrong host</description><pubDate>Fri, 11 Dec 2026 11:00:00 +0000</pubDate></item>
        </channel></rss>
        """;

    internal const string BolsSample = """
        <?xml version="1.0" encoding="UTF-8"?>
        <rss version="2.0"><channel><title>Filtered Site</title>
        <item><title>D&#038;D: Trying To Make Healing Paladins A Thing</title><link>https://www.filtered.example/2026/12/paladins.html</link>
          <description>Paladin healing.</description><pubDate>Fri, 11 Dec 2026 10:00:00 +0000</pubDate></item>
        <item><title>Warhammer 40K: The Warbringer Battle Titan</title><link>https://www.filtered.example/2026/12/titan.html</link>
          <description>Big robot.</description><pubDate>Fri, 11 Dec 2026 09:00:00 +0000</pubDate></item>
        <item><title>Dungeons Deep: a crawl</title><link>https://www.filtered.example/2026/12/crawl.html</link>
          <description>Crawl.</description><pubDate>Fri, 11 Dec 2026 08:00:00 +0000</pubDate></item>
        </channel></rss>
        """;

    internal const string AtomSample = """
        <?xml version="1.0" encoding="UTF-8"?>
        <feed xmlns="http://www.w3.org/2005/Atom"><title>Atom Site</title>
        <entry><title>Critical Role announces a new campaign</title>
          <link rel="alternate" type="text/html" href="https://www.atom.example/tabletop-games/1/critical-role"/>
          <updated>2026-12-10T12:00:00-05:00</updated>
          <summary type="html">&lt;p&gt;A new campaign begins.&lt;/p&gt;</summary></entry>
        <entry><title>Board game of the year</title>
          <link href="https://www.atom.example/tabletop-games/2/board-game"/>
          <published>2026-12-09T09:00:00Z</published>
          <content type="html">&lt;p&gt;Winner.&lt;/p&gt;</content></entry>
        <entry><title>Elsewhere</title>
          <link href="https://example.com/x"/><updated>2026-12-11T09:00:00Z</updated></entry>
        </feed>
        """;

    [Fact]
    public void Items_are_newest_first_and_foreign_or_untitled_items_are_dropped()
    {
        var items = NewsFeedParser.Parse(Sample, Beyond);

        items.Select(i => i.Title).Should().Equal(
            "Designer Insights from Unearthed Arcana: Underdark Options 3",
            "D&D Beyond's December Drop: Treasures of Baldur's Gate");
    }

    [Fact]
    public void The_summary_is_plain_text_and_the_link_is_https()
    {
        var item = NewsFeedParser.Parse(Sample, Beyond)[0];

        item.Summary.Should().Be("Looking for the perfect gift for the D&D fan in your life?");
        item.Link.ToString().Should().StartWith("https://www.dndbeyond.com/posts/2293");
        item.Published.Should().Be(new DateTimeOffset(2026, 12, 10, 18, 8, 41, TimeSpan.Zero));
        item.Tag.Should().Be(NewsTag.Playtest);
    }

    [Fact]
    public void A_source_keeps_its_own_host_and_drops_another()
    {
        var items = NewsFeedParser.Parse(EnWorldSample, EnWorld);

        items.Should().ContainSingle().Which.Link.Host.Should().Be("www.enworld.org");
        NewsFeedParser.Parse(EnWorldSample, Beyond).Should().ContainSingle().Which.Link.Host.Should().Be("www.dndbeyond.com");
    }

    [Fact]
    public void The_title_filter_keeps_dnd_titles_after_decoding_entities()
    {
        var titles = NewsFeedParser.Parse(BolsSample, Bols).Select(i => i.Title).ToList();

        titles.Should().Contain("D&D: Trying To Make Healing Paladins A Thing");
        titles.Should().Contain("Dungeons Deep: a crawl");
        titles.Should().NotContain("Warhammer 40K: The Warbringer Battle Titan");
    }

    [Fact]
    public void An_atom_feed_is_parsed_with_title_link_and_date()
    {
        var items = NewsFeedParser.Parse(AtomSample, AtomSite);

        items.Select(i => i.Title).Should().Equal("Critical Role announces a new campaign", "Board game of the year");
        items[0].Link.ToString().Should().Be("https://www.atom.example/tabletop-games/1/critical-role");
        items[0].Published.Should().Be(new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.FromHours(-5)));
        items[0].Summary.Should().Be("A new campaign begins.");
        items[1].Published.Should().Be(new DateTimeOffset(2026, 12, 9, 9, 0, 0, TimeSpan.Zero));
        items[1].Summary.Should().Be("Winner.");
    }

    [Fact]
    public void Atom_content_fallback_ignores_media_content()
    {
        const string xml = """
            <feed xmlns="http://www.w3.org/2005/Atom" xmlns:media="http://search.yahoo.com/mrss/">
            <entry><title>T</title><link href="https://www.atom.example/1"/>
              <media:content url="https://img.example/x.jpg"/>
              <content type="html">&lt;p&gt;Real text.&lt;/p&gt;</content></entry>
            <entry><title>U</title><link href="https://www.atom.example/2"/>
              <media:content url="https://img.example/y.jpg">Media text</media:content></entry>
            </feed>
            """;

        var items = NewsFeedParser.Parse(xml, AtomSite);

        items.Single(i => i.Title == "T").Summary.Should().Be("Real text.");
        items.Single(i => i.Title == "U").Summary.Should().BeEmpty();
    }

    [Fact]
    public void A_long_summary_is_capped()
    {
        var xml = $"<rss><channel><item><link>https://www.dndbeyond.com/posts/1</link><title>T</title><description>&lt;p&gt;{new string('a', 500)}&lt;/p&gt;</description></item></channel></rss>";

        var item = NewsFeedParser.Parse(xml, Beyond).Single();

        item.Summary.Length.Should().BeLessThanOrEqualTo(240);
        item.Published.Should().BeNull();
    }

    [Fact]
    public void At_most_twenty_items_are_kept()
    {
        var items = string.Concat(Enumerable.Range(1, 30).Select(i =>
            $"<item><link>https://www.dndbeyond.com/posts/{i}</link><title>T{i}</title><pubDate>Thu, 03 Dec 2026 10:{i:00}:00 Z</pubDate></item>"));

        var parsed = NewsFeedParser.Parse($"<rss><channel>{items}</channel></rss>", Beyond);

        parsed.Should().HaveCount(20);
        parsed[0].Title.Should().Be("T30");
    }

    [Theory]
    [InlineData("<rss><channel><item>")]
    [InlineData("not xml at all")]
    [InlineData("")]
    public void Malformed_xml_gives_an_empty_list(string xml) =>
        NewsFeedParser.Parse(xml, Beyond).Should().BeEmpty();

    [Fact]
    public void Tags_follow_the_title_and_summary()
    {
        using var _ = new AssertionScope();
        foreach (var (title, summary, expected) in new[]
        {
            ("Designer Insights from Unearthed Arcana: Underdark Options 3", "", NewsTag.Playtest),
            ("Subclass PLAYTEST begins", "", NewsTag.Playtest),
            ("Treasures of Baldur's Gate", "New book out now!", NewsTag.NewBook),
            ("Pre-order the new Player's Handbook", "", NewsTag.NewBook),
            ("Hero Forge Is Joining the Wizards of the Coast", "Today we share news.", NewsTag.News),
        })
            NewsFeedParser.TagFor(title, summary).Should().Be(expected, $"title '{title}'");
    }
}
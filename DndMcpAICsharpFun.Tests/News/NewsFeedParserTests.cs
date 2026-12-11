using AwesomeAssertions;

using DndMcpAICsharpFun.Features.News;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsFeedParserTests
{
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

    [Fact]
    public void Items_are_newest_first_and_foreign_or_untitled_items_are_dropped()
    {
        var items = NewsFeedParser.Parse(Sample);

        items.Select(i => i.Title).Should().Equal(
            "Designer Insights from Unearthed Arcana: Underdark Options 3",
            "D&D Beyond's December Drop: Treasures of Baldur's Gate");
    }

    [Fact]
    public void The_summary_is_plain_text_and_the_link_is_https()
    {
        var item = NewsFeedParser.Parse(Sample)[0];

        item.Summary.Should().Be("Looking for the perfect gift for the D&D fan in your life?");
        item.Link.ToString().Should().StartWith("https://www.dndbeyond.com/posts/2293");
        item.Published.Should().Be(new DateTimeOffset(2026, 12, 10, 18, 8, 41, TimeSpan.Zero));
        item.Tag.Should().Be(NewsTag.Playtest);
    }

    [Fact]
    public void A_long_summary_is_capped()
    {
        var xml = $"<rss><channel><item><link>https://www.dndbeyond.com/posts/1</link><title>T</title><description>&lt;p&gt;{new string('a', 500)}&lt;/p&gt;</description></item></channel></rss>";

        var item = NewsFeedParser.Parse(xml).Single();

        item.Summary.Length.Should().BeLessThanOrEqualTo(240);
        item.Published.Should().BeNull();
    }

    [Fact]
    public void At_most_twenty_items_are_kept()
    {
        var items = string.Concat(Enumerable.Range(1, 30).Select(i =>
            $"<item><link>https://www.dndbeyond.com/posts/{i}</link><title>T{i}</title><pubDate>Thu, 03 Dec 2026 10:{i:00}:00 Z</pubDate></item>"));

        var parsed = NewsFeedParser.Parse($"<rss><channel>{items}</channel></rss>");

        parsed.Should().HaveCount(20);
        parsed[0].Title.Should().Be("T30");
    }

    [Theory]
    [InlineData("<rss><channel><item>")]
    [InlineData("not xml at all")]
    [InlineData("")]
    public void Malformed_xml_gives_an_empty_list(string xml) =>
        NewsFeedParser.Parse(xml).Should().BeEmpty();

    [Theory]
    [InlineData("Designer Insights from Unearthed Arcana: Underdark Options 3", "", NewsTag.Playtest)]
    [InlineData("Subclass PLAYTEST begins", "", NewsTag.Playtest)]
    [InlineData("Treasures of Baldur's Gate", "New book out now!", NewsTag.NewBook)]
    [InlineData("Pre-order the new Player's Handbook", "", NewsTag.NewBook)]
    [InlineData("Hero Forge Is Joining the Wizards of the Coast", "Today we share news.", NewsTag.News)]
    public void Tags_follow_the_title_and_summary(string title, string summary, NewsTag expected) =>
        NewsFeedParser.TagFor(title, summary).Should().Be(expected);
}
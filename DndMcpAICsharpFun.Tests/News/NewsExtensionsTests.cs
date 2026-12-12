using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;

using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsExtensionsTests
{
    private static IConfiguration Config(params (string Key, string Value)[] pairs) =>
        new ConfigurationBuilder().AddInMemoryCollection(pairs.Select(p => new KeyValuePair<string, string?>(p.Key, p.Value))).Build();

    [Fact]
    public void No_configuration_gives_the_defaults()
    {
        var warnings = new List<string>();

        NewsExtensions.ResolveSources(Config(), warnings).Should().HaveCount(5);
        warnings.Should().BeEmpty();
    }

    [Fact]
    public void Configured_sources_bind_into_the_positional_record_with_an_optional_filter()
    {
        var config = Config(
            ("News:Sources:0:Name", "A"), ("News:Sources:0:FeedUrl", "https://a.example/feed"),
            ("News:Sources:0:SiteUrl", "https://a.example/"), ("News:Sources:0:Host", "a.example"),
            ("News:Sources:0:TitleFilter", "D&D"),
            ("News:Sources:1:Name", "B"), ("News:Sources:1:FeedUrl", "https://b.example/feed"),
            ("News:Sources:1:SiteUrl", "https://b.example/"), ("News:Sources:1:Host", "b.example"));

        var sources = NewsExtensions.ResolveSources(config, []);

        sources.Select(s => s.Name).Should().Equal("A", "B");
        sources[0].TitleFilter.Should().Be("D&D");
        sources[0].Host.Should().Be("a.example");
        sources[1].TitleFilter.Should().BeNull();
    }

    [Fact]
    public void Invalid_and_duplicate_entries_are_dropped_with_a_warning_each()
    {
        var config = Config(
            ("News:Sources:0:Name", "A"), ("News:Sources:0:FeedUrl", "https://a.example/feed"), ("News:Sources:0:Host", "a.example"),
            ("News:Sources:1:Name", "NoHost"), ("News:Sources:1:FeedUrl", "https://n.example/feed"),
            ("News:Sources:2:Name", "a"), ("News:Sources:2:FeedUrl", "https://dup.example/feed"), ("News:Sources:2:Host", "dup.example"),
            ("News:Sources:3:FeedUrl", "https://x.example/feed"), ("News:Sources:3:Host", "x.example"));
        var warnings = new List<string>();

        var sources = NewsExtensions.ResolveSources(config, warnings);

        sources.Select(s => s.Name).Should().Equal("A");
        warnings.Should().HaveCount(3);
    }

    [Fact]
    public void When_nothing_valid_remains_the_defaults_are_used()
    {
        var warnings = new List<string>();

        var sources = NewsExtensions.ResolveSources(Config(("News:Sources:0:Name", "OnlyName")), warnings);

        sources.Should().HaveCount(5);
        warnings.Should().ContainSingle();
    }
}
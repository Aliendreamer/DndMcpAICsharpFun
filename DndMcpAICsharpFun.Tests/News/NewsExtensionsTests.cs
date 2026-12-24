using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;

using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.Tests.News;

public sealed class NewsExtensionsTests
{
    private static IConfiguration Config(params (string Key, string Value)[] pairs) =>
        new ConfigurationBuilder().AddInMemoryCollection(pairs.Select(p => new KeyValuePair<string, string?>(p.Key, p.Value))).Build();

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
        NewsExtensions.ResolveSources(Config(), warnings).Should().HaveCount(3, "no configuration gives the defaults");
        warnings.Should().BeEmpty();

        var sources = NewsExtensions.ResolveSources(Config(("News:Sources:0:Name", "OnlyName")), warnings);

        sources.Should().HaveCount(3);
        warnings.Should().ContainSingle();
    }
}
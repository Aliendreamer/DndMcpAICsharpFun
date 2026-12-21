using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Search;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Search;

public sealed class SearXNGOptionsValidationTests
{
    private static SearXNGOptions Bind(string url)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["SearXNG:Url"] = url })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddWebSearch(config);
        using var sp = services.BuildServiceProvider();
        return sp.GetRequiredService<IOptions<SearXNGOptions>>().Value;
    }

    [Theory]
    [InlineData("searxng.pcc.localhost:8080")]
    [InlineData("searxng")]
    [InlineData("ftp://searxng")]
    public void A_url_without_http_is_refused_at_startup(string url)
    {
        var act = () => Bind(url);

        act.Should().Throw<OptionsValidationException>();
    }

    [Theory]
    [InlineData("http://searxng.pcc.localhost:8080")]
    [InlineData("https://search.example")]
    public void An_absolute_http_url_is_accepted(string url) => Bind(url).Url.Should().Be(url);
}
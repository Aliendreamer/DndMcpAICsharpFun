using AwesomeAssertions;
using AwesomeAssertions.Execution;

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

    [Fact]
    public void Only_an_absolute_http_url_is_accepted_at_startup()
    {
        using var _ = new AssertionScope();
        foreach (var url in new[] { "searxng.pcc.localhost:8080", "searxng", "ftp://searxng" })
        {
            var act = () => Bind(url);
            act.Should().Throw<OptionsValidationException>(url);
        }
        foreach (var url in new[] { "http://searxng.pcc.localhost:8080", "https://search.example" })
            Bind(url).Url.Should().Be(url);
    }
}

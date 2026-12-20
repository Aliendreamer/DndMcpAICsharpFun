using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.DependencyInjection;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class LangfuseDatasetIdsTests
{
    private static LangfuseDatasetIds Build(ILangfuseApi api)
    {
        var services = new ServiceCollection();
        services.AddFusionCache(LangfuseDatasetIds.CacheName);
        var provider = services.BuildServiceProvider().GetRequiredService<IFusionCacheProvider>();
        return new LangfuseDatasetIds(api, provider);
    }

    [Fact]
    public async Task Resolve_returns_the_api_id_and_caches_it()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("dnd-eval-reference", Arg.Any<CancellationToken>()).Returns("id-1");
        var ids = Build(api);

        (await ids.ResolveAsync("dnd-eval-reference", CancellationToken.None)).Should().Be("id-1");
        (await ids.ResolveAsync("dnd-eval-reference", CancellationToken.None)).Should().Be("id-1");

        await api.Received(1).GetDatasetIdAsync("dnd-eval-reference", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Resolve_returns_the_name_when_the_dataset_is_not_found()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>()).Returns((string?)null);

        (await Build(api).ResolveAsync("ds", CancellationToken.None)).Should().Be("ds");
    }

    [Fact]
    public async Task Resolve_returns_the_name_when_the_api_throws()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>()).Returns<string?>(_ => throw new HttpRequestException("down"));

        (await Build(api).ResolveAsync("ds", CancellationToken.None)).Should().Be("ds");
    }
}

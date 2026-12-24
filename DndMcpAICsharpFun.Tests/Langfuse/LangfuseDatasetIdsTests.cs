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
    public async Task A_dataset_id_is_cached_and_a_dead_or_hung_server_gives_the_name_instead()
    {
        await Resolve_returns_the_api_id_and_caches_it();
        await Resolve_returns_the_name_when_the_api_throws();
        await Resolve_gives_up_on_a_hung_lookup_and_returns_the_name();
        await Resolve_propagates_the_callers_cancellation();
        await Resolve_caches_a_miss_for_a_minute();
    }

    private static async Task Resolve_returns_the_api_id_and_caches_it()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("dnd-eval-reference", Arg.Any<CancellationToken>()).Returns("id-1");
        var ids = Build(api);

        (await ids.ResolveAsync("dnd-eval-reference", CancellationToken.None)).Should().Be("id-1");
        (await ids.ResolveAsync("dnd-eval-reference", CancellationToken.None)).Should().Be("id-1");

        await api.Received(1).GetDatasetIdAsync("dnd-eval-reference", Arg.Any<CancellationToken>());
    }

    private static async Task Resolve_returns_the_name_when_the_api_throws()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>()).Returns<string?>(_ => throw new HttpRequestException("down"));

        (await Build(api).ResolveAsync("ds", CancellationToken.None)).Should().Be("ds");
    }

    private static async Task Resolve_gives_up_on_a_hung_lookup_and_returns_the_name()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>())
            .Returns(async call => { await Task.Delay(Timeout.Infinite, call.Arg<CancellationToken>()); return (string?)"never"; });

        (await Build(api).ResolveAsync("ds", CancellationToken.None)).Should().Be("ds");
    }

    private static async Task Resolve_propagates_the_callers_cancellation()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>())
            .Returns(async call => { await Task.Delay(Timeout.Infinite, call.Arg<CancellationToken>()); return (string?)"never"; });
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        var act = () => Build(api).ResolveAsync("ds", cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    private static async Task Resolve_caches_a_miss_for_a_minute()
    {
        var api = Substitute.For<ILangfuseApi>();
        api.GetDatasetIdAsync("ds", Arg.Any<CancellationToken>()).Returns((string?)null);
        var ids = Build(api);

        await ids.ResolveAsync("ds", CancellationToken.None);
        await ids.ResolveAsync("ds", CancellationToken.None);

        await api.Received(1).GetDatasetIdAsync("ds", Arg.Any<CancellationToken>());
    }
}

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Tests.Persistence;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Lore;

[Collection("postgres")]
public sealed class SettingLoreServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static RetrievalResult CannedResult() => new(
        "The Dragonmarked Houses are twelve noble bloodlines of Khorvaire.",
        new ChunkMetadata(
            SourceBook: "ERLW",
            Version: DndVersion.Edition2014,
            Category: ContentCategory.Lore,
            EntityName: null,
            Chapter: "Chapter 1",
            PageNumber: 12,
            ChunkIndex: 0,
            SectionTitle: "Dragonmarked Houses"),
        Score: 0.87f);

    [Fact]
    public async Task Scopes_to_the_campaigns_setting_books_and_to_nothing_for_a_generic_campaign()
    {
        using var _ = pg.Session.RunAsUser(1);
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns([CannedResult()]);
        var id = await _campaigns.CreateAsync(1, "Eberron", "d", setting: "Eberron");
        var svc = new SettingLoreService(_campaigns, rag);

        await svc.AskForUserAsync(1, id, "Dragonmarked Houses", version: null, CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys != null
                && q.SourceKeys.Contains("ERLW") && q.SourceKeys.Contains("PHB")),
            Arg.Any<CancellationToken>());

        // a campaign without a setting is not scoped
        rag.ClearReceivedCalls();
        id = await _campaigns.CreateAsync(1, "Generic", "d"); // no setting

        await svc.AskForUserAsync(1, id, "fireball", version: null, CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys == null || q.SourceKeys.Count == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Foreign_campaign_throws_and_does_not_query()
    {
        using var _ = pg.Session.RunAsUser(1);
        var rag = Substitute.For<IRagRetrievalService>();
        long id;
        using (pg.Session.RunAsUser(2))
            id = await _campaigns.CreateAsync(2, "Other", "d", setting: "Eberron"); // owned by user 2
        var svc = new SettingLoreService(_campaigns, rag);

        var act = () => svc.AskForUserAsync(1, id, "q", version: null, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await rag.DidNotReceive().SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>());
    }
}
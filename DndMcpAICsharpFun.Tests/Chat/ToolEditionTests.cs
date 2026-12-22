using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

[Collection("postgres")]
public sealed class ToolEditionTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task AskRules_UsesChatEdition()
    {
        using var _ = pg.Session.RunAsUser(1);
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns([]);
        using var tests = new DndChatServiceTests();
        var svc = tests.CreateService(new FakeChatClient(), rulesAdjudicationService: new RulesAdjudicationService(rag));

        await svc.RunToolAsync("ask_rules", new Dictionary<string, object?> { ["question"] = "grapple" },
            42, CancellationToken.None, DndVersion.Edition2024);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys!.Contains("XPHB")), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CampaignTools_UseCampaignEdition()
    {
        using var _ = pg.Session.RunAsUser(42);
        var id = await _campaigns.CreateAsync(42, "Revised", "d", edition: DndVersion.Edition2024);

        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2014), id))
            .Should().Be(DndVersion.Edition2024);
    }

    [Fact]
    public async Task NoCampaign_UsesChatEdition()
    {
        using var _ = pg.Session.RunAsUser(42);
        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2024), null))
            .Should().Be(DndVersion.Edition2024);
        (await new ToolEditions().ForAsync(Chat(DndVersion.Edition2024), 5))
            .Should().Be(DndVersion.Edition2024);
    }

    [Fact]
    public async Task CampaignNotOwned_UsesChatEdition()
    {
        long id;
        using (pg.Session.RunAsUser(7))
            id = await _campaigns.CreateAsync(7, "Theirs", "d", edition: DndVersion.Edition2024);
        using var _ = pg.Session.RunAsUser(42);

        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2014), id))
            .Should().Be(DndVersion.Edition2014);
    }

    [Fact]
    public async Task An_edition_named_by_the_caller_wins_without_reading_the_campaign()
    {
        // The database factory throws on use, so a lookup would fail here.
        var editions = new ToolEditions(new CampaignRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate));

        (await editions.ForAsync(new CompanionToolContext(42, DndVersion.Edition2014, ExplicitEdition: true), 5))
            .Should().Be(DndVersion.Edition2014);
    }

    private static CompanionToolContext Chat(DndVersion edition) => new(42, edition, ExplicitEdition: false);
}

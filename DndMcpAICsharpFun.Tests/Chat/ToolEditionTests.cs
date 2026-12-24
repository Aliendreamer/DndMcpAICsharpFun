using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Tests.Persistence;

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
    public async Task A_tool_uses_the_campaigns_edition_only_for_a_campaign_the_caller_can_open()
    {
        long theirs;
        using (pg.Session.RunAsUser(7))
            theirs = await _campaigns.CreateAsync(7, "Theirs", "d", edition: DndVersion.Edition2024);
        using var _ = pg.Session.RunAsUser(42);
        var mine = await _campaigns.CreateAsync(42, "Revised", "d", edition: DndVersion.Edition2024);

        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2014), mine))
            .Should().Be(DndVersion.Edition2024);
        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2014), theirs))
            .Should().Be(DndVersion.Edition2014);
        (await new ToolEditions(_campaigns).ForAsync(Chat(DndVersion.Edition2024), null))
            .Should().Be(DndVersion.Edition2024);
        (await new ToolEditions().ForAsync(Chat(DndVersion.Edition2024), 5))
            .Should().Be(DndVersion.Edition2024);
    }

    private static CompanionToolContext Chat(DndVersion edition) => new(42, edition, ExplicitEdition: false);
}

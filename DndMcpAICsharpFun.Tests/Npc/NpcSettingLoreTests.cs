using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Persistence;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Npc;

[Collection("postgres")]
public sealed class NpcSettingLoreTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static IEntityRetrievalService EchoSearch()
    {
        var s = Substitute.For<IEntityRetrievalService>();
        s.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var name = ci.Arg<EntitySearchQuery>().QueryText;
                var id = "mm.monster." + name.ToLowerInvariant().Replace(' ', '-');
                return new List<EntityDiagnosticResult> { new(id, EntityType.Monster, name, "MM",
                    "Edition2014", null, [], "pt",
                    JsonDocument.Parse("""{"cr":"1","hp":{"average":11},"dex":14}""").RootElement, 0.9f) };
            });
        s.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var id = ci.Arg<string>();
                var name = id.Replace("mm.monster.", "").Replace('-', ' ');
                return new EntityFullResult(new EntityEnvelope(id, EntityType.Monster, name, "MM",
                    "Edition2014", null, new FirstAppearance("MM", "Edition2014"), [], [],
                    $"{name}\nAC 12",
                    JsonDocument.Parse("""{"cr":"1","hp":{"average":27}}""").RootElement));
            });
        return s;
    }

    private static IRagRetrievalService Rag()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns([new RetrievalResult("Sharn is the City of Towers.",
                new ChunkMetadata("ERLW", DndVersion.Edition2014, ContentCategory.Lore, null, "Chapter 1", 12, 0, SectionTitle: "Sharn"),
                0.8f)]);
        return rag;
    }

    [Fact]
    public async Task No_setting_or_campaign_returns_no_lore_and_does_not_query()
    {
        var rag = Rag();
        var svc = new NpcGenerationService(EchoSearch(), new SettingLoreService(_campaigns, rag));

        var npc = await svc.GenerateWithSettingAsync(1, null, null, "a dockworker", "Spy", null,
            DndVersion.Edition2014, CancellationToken.None);

        npc.SettingLore.Should().BeNull();
        npc.StatBlock.Should().NotBeNull();
        await rag.DidNotReceive().SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Setting_only_queries_that_setting_and_returns_passages()
    {
        var rag = Rag();
        var svc = new NpcGenerationService(EchoSearch(), new SettingLoreService(_campaigns, rag));

        var npc = await svc.GenerateWithSettingAsync(1, "Eberron", null, "a dockworker", "Spy", null,
            DndVersion.Edition2014, CancellationToken.None);

        npc.SettingLore.Should().NotBeNull();
        npc.SettingLore!.Setting.Should().Be("Eberron");
        npc.SettingLore.Passages.Should().HaveCount(1);
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.QueryText.Contains("a dockworker")
                && q.SourceKeys != null && q.SourceKeys.Contains("ERLW")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Unavailable_campaign_falls_back_to_the_books_without_throwing()
    {
        using var _ = pg.Session.RunAsUser(1);
        long foreign;
        using (pg.Session.RunAsUser(2))
            foreign = await _campaigns.CreateAsync(2, "Other", "d", setting: "Ravenloft");
        var rag = Rag();
        var svc = new NpcGenerationService(EchoSearch(), new SettingLoreService(_campaigns, rag));

        var npc = await svc.GenerateWithSettingAsync(1, "Eberron", foreign, "a dockworker", "Spy", null,
            DndVersion.Edition2014, CancellationToken.None);

        npc.SettingLore.Should().NotBeNull();
        npc.SettingLore!.Passages.Should().HaveCount(1);
        // The passed setting's books were used; nothing of the foreign campaign (Ravenloft) was read.
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys != null
                && q.SourceKeys.Contains("ERLW") && !q.SourceKeys.Contains("VRGR")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Owned_campaign_without_a_setting_argument_uses_the_campaigns_setting()
    {
        using var _ = pg.Session.RunAsUser(1);
        var own = await _campaigns.CreateAsync(1, "Mine", "d", setting: "Ravenloft");
        var rag = Rag();
        var svc = new NpcGenerationService(EchoSearch(), new SettingLoreService(_campaigns, rag));

        var npc = await svc.GenerateWithSettingAsync(1, null, own, "a dockworker", "Spy", null,
            DndVersion.Edition2014, CancellationToken.None);

        npc.SettingLore.Should().NotBeNull();
        npc.SettingLore!.Setting.Should().Be("Ravenloft");
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys != null
                && q.SourceKeys.Contains("VRGR") && !q.SourceKeys.Contains("ERLW")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Party_fetches_lore_once_on_the_party()
    {
        var rag = Rag();
        var svc = new NpcGenerationService(EchoSearch(), new SettingLoreService(_campaigns, rag));

        var party = await svc.GeneratePartyWithSettingAsync(1, "Eberron", null, "a Sharn heist",
            DndVersion.Edition2014, CancellationToken.None);

        party.Members.Should().HaveCountGreaterThan(1);
        party.SettingLore.Should().NotBeNull();
        party.Members.Should().OnlyContain(m => m.Npc.SettingLore == null);
        await rag.Received(1).SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>());
    }
}

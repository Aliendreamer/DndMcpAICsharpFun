using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The dice of a Cosmere Game table as its page shows them, over the made-up handbook.</summary>
[Collection("postgres")]
public sealed class CosmereDiceBoxTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private readonly SessionWorld _w = new(pg);
    private long _campaign;
    private BunitJSModuleInterop _draw = default!;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        var repo = new CosmereHeroRepository(new TestDb(pg), TimeProvider.System);
        await _w.AsAsync(PlayerId, async () =>
        {
            var id = await repo.CreateAsync(PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new(9, 2, 0, 0), Ct);
            await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(_campaign, id, Ct);
            return id;
        });
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _draw = _ctx.JSInterop.SetupModule("./dice-box.js");
        _draw.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        // The d20 shows 12; the plot die 2 (a Complication with 3) and 4 (an Opportunity).
        _ctx.Services.AddSingleton(new CosmereRollService(
            new TestDb(pg), pg.Gate, pg.Session, _w.Log, repo, _book.Heroes(repo), new TableStakes(), new ScriptedRandom(12, 2, 4),
            TimeProvider.System));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<CosmereDiceBox> Page(long user)
    {
        var page = _ctx.Render<CosmereDiceBox>(p => p.Add(c => c.CampaignId, _campaign).Add(c => c.UserId, user));
        page.WaitForAssertion(() => page.Find(".dice-idle").TextContent.Should().Be("No rolls yet."));
        return page;
    }

    private static void Press(IRenderedComponent<CosmereDiceBox> page, string text) => page.Do(() =>
        page.FindAll("button").First(b => b.TextContent.Trim().StartsWith(text, StringComparison.Ordinal)).Click());

    [Fact]
    public async Task A_player_picks_a_skill_chooses_the_face_and_spends_the_Opportunity()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var page = Page(PlayerId);

        page.Do(() => page.FindAll("select").Single().Change("Climbing"));
        page.Do(() => page.Find("input[type=checkbox]").Change(true));
        Press(page, "Plot die: advantage");
        // Someone else's roll arrives meanwhile.
        await page.InvokeAsync(page.Instance.ReloadFromLiveAsync);
        Press(page, "Roll Climbing");
        page.WaitForAssertion(() => page.Find(".dice-total").TextContent.Should().Be("?"));
        page.WaitForAssertion(() => _draw.Invocations["play"].Should().ContainSingle("the d20 and both plot dice land once"));

        Press(page, "Keep plot die: Opportunity");
        page.WaitForAssertion(() => page.Find(".dice-total").TextContent.Should().Be("16"));
        page.WaitForAssertion(() => _draw.Invocations["play"].Should().HaveCount(2, "the face that doesn't count is dimmed now"));
        Press(page, "Breathe");
        page.WaitForAssertion(() => page.Find(".dice-allowed").TextContent.Should().Contain("Breathe"));
        page.FindAll(".dice-spend").Should().BeEmpty();
    }

    [Fact]
    public void A_viewer_only_watches()
    {
        using var _ = pg.Session.RunAsUser(ViewerId);
        Page(ViewerId).FindAll("button, input, select").Should().BeEmpty();
    }
}
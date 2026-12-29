using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Cosmere.Fights;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Fight area of a Cosmere Game table: a DM runs a fight, a player sees and does their own part.</summary>
[Collection("postgres")]
public sealed class CosmereFightPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly CosmereEncounterRepository _encounters = new(new TestDb(pg), TimeProvider.System);
    private CosmereFightService _fights = default!;
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        await _w.AsAsync(PlayerId, async () =>
        {
            var id = await _heroes.CreateAsync(PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(9, 2, 0, 0), Ct);
            return await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(_campaign, id, Ct);
        });
        await _w.AsAsync(OwnerId, () => _encounters.AddAsync(_campaign, "At the ford", [new("wolf", "Wolf", 1), new("rat", "Rat", 1)], Ct));
        var catalog = new AdversaryBookTests.Catalog(AdversaryBookTests.Block("wolf", "Wolf"), AdversaryBookTests.Block("rat", "Rat"));
        _fights = new(new TestDb(pg), pg.Gate, pg.Session, _heroes, _book.Heroes(_heroes), catalog, new AttendanceRepository(new TestDb(pg)), TimeProvider.System);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_heroes);
        _ctx.Services.AddSingleton(_encounters);
        _ctx.Services.AddSingleton(_fights);
        _ctx.Services.AddSingleton<ICosmereCatalog>(catalog);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<CosmereFightPanel> Page(long user) => _ctx.Render<CosmereFightPanel>(p => p
        .Add(c => c.CampaignId, _campaign).Add(c => c.UserId, user).Add(c => c.Rules, new CosmereRules(CosmereWorld.Stormlight, null, [])));

    /// <summary>Presses the button with this text, or with this name for a screen reader.</summary>
    private static void Press(IRenderedComponent<CosmereFightPanel> page, string text)
    {
        bool Is(AngleSharp.Dom.IElement b) => (b.TextContent.Trim() == text || b.GetAttribute("aria-label") == text) && !b.HasAttribute("disabled");
        page.WaitForAssertion(() => page.FindAll("button").Any(Is).Should().BeTrue("there is a button {0}", text));
        page.Do(() => page.FindAll("button").First(Is).Click());
    }

    private async Task<CosmereFight?> StoredAsync() => (await _fights.GetAsync(_campaign, OwnerId, Ct))!.Fight;

    [Fact]
    public async Task A_DM_starts_a_prepared_fight_runs_a_phase_and_ends_it()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var page = Page(OwnerId);
        page.WaitForAssertion(() => page.FindAll("select option").Should().HaveCount(2));
        page.Do(() => page.Find("select").Change((page.FindAll("select option")[1].GetAttribute("value"))));
        Press(page, "Start fight");
        page.WaitForAssertion(() => page.FindAll(".cf-row").Should().HaveCount(3));
        (await StoredAsync())!.Name.Should().Be("At the ford", "the encounter's name is offered");

        Press(page, "Fast turn: 2 actions for Tarn");
        Press(page, "Next: fast enemies");
        Press(page, "Take health from Wolf");
        page.WaitForAssertion(() => page.Markup.Should().Contain("Health 11 of 12"));
        var state = (await StoredAsync())!.State;
        (state.Phase, state.Acting, state.Fighters.Single(f => f.Name == "Tarn").Took!.Count).Should().Be((FightPhase.FastEnemies, null, 1));

        Press(page, "End fight…");
        (await StoredAsync()).Should().NotBeNull("it is only asked");
        Press(page, "End fight");
        page.WaitForAssertion(() => page.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Start fight"));
        (await StoredAsync()).Should().BeNull();
    }

    [Fact]
    public async Task A_player_takes_their_turn_and_the_page_holds_no_number_of_an_enemy()
    {
        await _w.AsAsync(OwnerId, async () => await _fights.StartAsync(
            _campaign, OwnerId, "At the ford", (await _encounters.InCampaignAsync(_campaign, Ct)).Single().Id, false, Ct));
        using var _ = pg.Session.RunAsUser(PlayerId);

        var page = Page(PlayerId);
        Press(page, "Fast turn: 2 actions for Tarn");
        Press(page, "Use an action of Tarn");

        page.WaitForAssertion(() => page.Find(".cf-row.current").TextContent.Should().Contain("Actions left: 1"));
        using var scope = new AssertionScope();
        page.FindAll(".cf-row").Should().HaveCount(3);
        page.FindAll(".cf-row").Skip(1).Should().OnlyContain(r => !r.TextContent.Contains("ealth") && r.QuerySelector("button") == null);
        page.FindAll("button").Should().NotContain(b => b.TextContent.Contains("Next") || b.TextContent.Contains("End fight"));
    }
}
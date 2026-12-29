using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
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

/// <summary>The tab Encounters of a Cosmere campaign, over the made-up rules (a rival counts 2, Calm is 1 for each hero).</summary>
[Collection("postgres")]
public sealed class CosmereEncountersTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly CosmereEncounterRepository _repo = new(new TestDb(pg), TimeProvider.System);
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
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_heroes);
        _ctx.Services.AddSingleton(_repo);
        _ctx.Services.AddSingleton(_book.Heroes(_heroes));
        _ctx.Services.AddSingleton<ICosmereCatalog>(new AdversaryBookTests.Catalog(
            AdversaryBookTests.Block("hound", "Hound"), AdversaryBookTests.Block("keeper", "Keeper", role: "Boss")));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<CosmereEncountersTab> Page(bool canWrite = true) => _ctx.Render<CosmereEncountersTab>(p => p
        .Add(c => c.CampaignId, _campaign).Add(c => c.Rules, new CosmereRules(CosmereWorld.Stormlight, null, [])).Add(c => c.CanWrite, canWrite));

    private static void Press(IRenderedComponent<CosmereEncountersTab> page, string text)
    {
        page.WaitForAssertion(() => page.FindAll("button").Should().Contain(b => b.TextContent.Trim() == text && !b.HasAttribute("disabled")));
        page.Do(() => page.FindAll("button").First(b => b.TextContent.Trim() == text).Click());
    }

    [Fact]
    public async Task A_DM_builds_a_fight_sees_how_hard_it_is_and_keeps_what_is_typed_while_others_save()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var page = Page();
        Press(page, "+ New encounter");
        page.WaitForElement(".encounter-name input").Change("At the ford");
        page.Find(".fight-search input").Input("houn");
        Press(page, "Add");

        // One hero of the party: a rival comes to 2, which the made-up rules call Rough.
        page.WaitForAssertion(() => page.Find(".fight-rating").TextContent.Should().Contain("Rough"));
        page.FindAll(".fight-search li").Should().ContainSingle("only the hound fits the search");

        await _w.AsAsync(CoDmId, () => _repo.AddAsync(_campaign, "At the gate", [new("keeper", "Keeper", 1)], Ct));
        await page.InvokeAsync(page.Instance.ReloadFromLiveAsync);
        page.Find(".encounter-name input").GetAttribute("value").Should().Be("At the ford");

        Press(page, "Save");
        page.WaitForAssertion(() => page.FindAll(".camp-enc-row").Should().HaveCount(2));
        (await _repo.InCampaignAsync(_campaign, Ct)).Single(e => e.Name == "At the ford").Foes
            .Should().Equal(new EncounterFoe("hound", "Hound", 1));
    }

    [Fact]
    public async Task An_archived_campaign_shows_its_fights_without_buttons_and_names_an_adversary_it_can_not_count()
    {
        await _w.AsAsync(CoDmId, () => _repo.AddAsync(_campaign, "At the gate", [new("hidden", "Someone", 2), new("hound", "Hound", 1)], Ct));
        using var _ = pg.Session.RunAsUser(OwnerId);

        var page = Page(canWrite: false);

        page.WaitForElement(".camp-enc-row").TextContent.Should().Contain("Not counted: Someone");
        page.FindAll("button").Should().BeEmpty();
    }
}
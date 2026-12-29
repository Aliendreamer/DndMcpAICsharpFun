using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Days;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The tab Hero of a Cosmere Game table: what play does to a hero, and the party's rest, over the made-up handbook.</summary>
[Collection("postgres")]
public sealed class CosmereTableHeroTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private long _campaign, _tarn, _mira;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _tarn = await HeroAsync("Tarn", PlayerId);
        _mira = await HeroAsync("Mira", CoDmId);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_repo);
        _ctx.Services.AddSingleton(_book.Heroes(_repo));
        _ctx.Services.AddSingleton<HeroDesk>();
        _ctx.Services.AddSingleton<HeroCare>();
        _ctx.Services.AddSingleton(new AttendanceRepository(new TestDb(pg)));
        _ctx.Services.AddSingleton(new CampaignDayRepository(new TestDb(pg)));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task<long> HeroAsync(string name, long owner) => _w.AsAsync(owner, async () =>
    {
        var id = await _repo.CreateAsync(owner, name, CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(0, 2, 0, 0), Ct);
        await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(_campaign, id, Ct);
        return id;
    });

    private IRenderedComponent<CosmereTableHero> Page(long user, bool runs, params int[] faces)
    {
        _ctx.Services.AddSingleton<IRandomSource>(new ScriptedRandom(faces));
        var page = _ctx.Render<CosmereTableHero>(p => p.Add(c => c.CampaignId, _campaign).Add(c => c.UserId, user).Add(c => c.Runs, runs));
        page.WaitForElement(".cosmere-pool");
        return page;
    }

    // The button appears, or is free again, when the step before it is done.
    private static void Press(IRenderedComponent<CosmereTableHero> page, string text)
    {
        AngleSharp.Dom.IElement? Button() => page.FindAll("button")
            .FirstOrDefault(b => !b.HasAttribute("disabled") && b.TextContent.Trim().StartsWith(text, StringComparison.Ordinal));
        page.WaitForAssertion(() => Button().Should().NotBeNull(text));
        page.Do(() => Button()!.Click());
    }

    private async Task<CosmereHeroState> StateAsync(long hero) => (await _repo.GetAsync(hero, Ct))!.State;

    [Fact]
    public async Task A_player_rolls_an_injury_at_no_health_chooses_its_effect_and_gives_out_a_rest()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        // 6 on the d20 is the row "Deep" with 1 + 2 days; the recovery die shows 5.
        var page = Page(PlayerId, runs: false, 6, 1, 2, 5);
        page.FindAll("option").Select(o => o.TextContent).Should().NotContain("Mira", "a player has only their own heroes here");

        Press(page, "Roll an injury");
        page.WaitForElement("select[name=effect]").Change("0");
        Press(page, "Use this effect");
        page.WaitForAssertion(() => page.Find(".cosmere-conditions").TextContent.Should().Contain("Weary [−2]"));

        Press(page, "Short rest");
        page.WaitForElement("select[name=helper]");
        Press(page, "Roll the recovery die");
        page.WaitForElement("input[name=rest-focus]").Change("2");
        // Someone else's save arrives while the split is being typed.
        await page.InvokeAsync(page.Instance.ReloadFromLiveAsync);
        Press(page, "Finish the short rest");
        page.WaitForAssertion(() => page.FindAll("input[name=rest-focus]").Should().BeEmpty());
        var state = await StateAsync(_tarn);
        (state.Health, state.Focus).Should().Be((3, 4), "what is not given to focus goes to health");
    }

    [Fact]
    public async Task The_next_time_at_no_health_asks_for_an_injury_again_also_when_someone_else_changed_it()
    {
        const string reminder = "Health is 0";
        using var _ = pg.Session.RunAsUser(PlayerId);
        var page = Page(PlayerId, runs: false, 20);
        page.Markup.Should().Contain(reminder);
        Press(page, "Roll an injury");
        page.WaitForAssertion(() => page.Markup.Should().NotContain(reminder));

        foreach (var health in new[] { 5, 0 })
        {
            await _w.AsAsync(OwnerId, () => _repo.ChangeAsync(_tarn, v => v with { Health = health }, Ct));
            await page.InvokeAsync(page.Instance.ReloadFromLiveAsync);
        }

        page.WaitForAssertion(() => page.Markup.Should().Contain(reminder));
    }

    [Fact]
    public async Task The_DM_rests_the_party_but_who_is_unticked_and_is_asked_about_the_day()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var page = Page(OwnerId, runs: true);

        Press(page, "Long rest"); // the party's stands before the hero's own
        page.WaitForElement(".party-rest-heroes");
        page.Do(() => page.FindAll(".party-rest-heroes label").First(l => l.TextContent.Contains("Mira")).QuerySelector("input")!.Change(false));
        Press(page, "Take the long rest");
        Press(page, "+1 day");
        page.WaitForAssertion(() => page.Find(".party-rest").TextContent.Should().Contain("Day 2"));

        ((await StateAsync(_tarn)).Focus, (await StateAsync(_mira)).Focus).Should().Be((5, 2));
    }
}
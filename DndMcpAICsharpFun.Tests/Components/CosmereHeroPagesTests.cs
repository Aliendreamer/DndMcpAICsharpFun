using System.Security.Claims;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Making a Cosmere hero on its page, and the list of the user's Cosmere heroes, over the made-up handbook.</summary>
[Collection("postgres")]
public sealed class CosmereHeroPagesTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MadeUpHandbook _book = new();
    private BunitAuthorizationContext _auth = null!;
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _auth = _ctx.AddAuthorization();
        _auth.SetAuthorized("player");
        _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, PlayerId.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_repo);
        _ctx.Services.AddSingleton(_book.Heroes(_repo));
        _ctx.Services.AddSingleton<HeroDesk>();
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new HeroPlaceRepository(new TestDb(pg)));
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
    }

    private static void Choose(NewHeroModel model)
    {
        model.SetAncestry(MadeUpRulebook.HillFolk);
        model.SetPath("Walker");
        model.SetBonus(MadeUpRulebook.Sail);
        foreach (var (attribute, points) in MadeUpRulebook.Hero().Attributes) model.SetPoints(attribute, points);
        model.SetRanks("Climbing", 2);
        model.SetRanks("Riddles", 2);
        model.AddExpertise(ExpertiseKind.Cultural, "Islands");
        model.AddExpertise(ExpertiseKind.Weapon, "Oars");
        model.SetKit(MadeUpRulebook.TravelKit);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private static void Press(IRenderedComponent<NewCosmereHero> page, string text) => page.Do(() =>
        page.FindAll("button").First(b => b.TextContent.Trim() == text).Click());

    [Fact]
    public async Task A_hero_with_open_choices_stays_on_the_page_and_a_finished_one_opens()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var page = _ctx.Render<NewCosmereHero>();
        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        page.WaitForElement(".cosmere-steps");
        var start = nav.Uri;

        Press(page, "Create hero");
        page.WaitForAssertion(() => page.FindAll("p.error[role=alert]").Should().NotBeEmpty());
        nav.Uri.Should().Be(start);
        (await _repo.MineAsync(PlayerId, Ct)).Should().BeEmpty();

        await page.InvokeAsync(() =>
        {
            page.Find("input[type=text]").Input("Tarn");
            Choose(page.FindComponent<NewHeroSteps>().Instance.Model);
        });
        Press(page, "Create hero");

        page.WaitForAssertion(() => nav.Uri.Should().NotBe(start));
        var hero = (await _repo.MineAsync(PlayerId, Ct)).Should().ContainSingle().Which;
        nav.Uri.Should().EndWith(CosmereHeroText.Href(hero.Hero.Id));
    }

    [Fact]
    public async Task A_hero_made_for_a_campaign_is_of_its_world_and_joins_it()
    {
        var campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        using var _ = pg.Session.RunAsUser(PlayerId);
        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        nav.NavigateTo($"{CosmereHeroText.NewHref}?campaign={campaign}");
        var page = _ctx.Render<NewCosmereHero>();
        page.WaitForElement(".cosmere-steps");
        page.FindAll("label").Should().NotContain(l => l.TextContent.Trim().StartsWith("World"));

        await page.InvokeAsync(() =>
        {
            page.Find("input[type=text]").Input("Tarn");
            Choose(page.FindComponent<NewHeroSteps>().Instance.Model);
        });
        Press(page, "Create hero");

        page.WaitForAssertion(() => nav.Uri.Should().NotContain("/new/"));
        var hero = (await _repo.InCampaignAsync(campaign, Ct)).Should().ContainSingle().Which.Hero;
        (hero.Name, hero.Standing).Should().Be(("Tarn", HeroStanding.Active));
        nav.Uri.Should().EndWith(CosmereHeroText.Href(hero.Id));
    }

    [Fact]
    public async Task On_a_campaign_heros_page_each_person_has_only_their_buttons()
    {
        var campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        long id;
        using (pg.Session.RunAsUser(PlayerId))
        {
            id = await _repo.CreateAsync(
                PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(4, 2, 0, 0), Ct);
            await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(campaign, id, Ct);
        }

        (long User, bool Edit, bool Spend, bool Mark)[] rows =
            [(PlayerId, true, true, false), (CoDmId, false, true, true), (ViewerId, false, false, false)];
        foreach (var dead in new[] { false, true })
        {
            if (dead)
            {
                using var dm = pg.Session.RunAsUser(OwnerId);
                await new HeroPlaceRepository(new TestDb(pg)).MarkAsync(campaign, id, alive: false, Ct);
            }

            foreach (var row in rows)
            {
                using var _ = pg.Session.RunAsUser(row.User);
                _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, row.User.ToString()));
                var page = _ctx.Render<CosmereHeroPage>(p => p.Add(x => x.HeroId, id));
                page.WaitForAssertion(() => page.FindAll("h1").Should().ContainSingle(h => h.TextContent == "Tarn"));
                bool Has(string text) => page.FindAll("button").Any(b => b.TextContent.Trim() == text);

                (Has("Edit"), Has("Add money"), Has("Mark dead"), Has("Mark alive"), Has("Take out of the campaign"))
                    .Should().Be((row.Edit && !dead, row.Spend && !dead, row.Mark && !dead, row.Mark && dead, row.Edit && !dead),
                        "user {0}, dead {1}", row.User, dead);
            }
        }
    }

    [Fact]
    public async Task The_list_shows_the_users_heroes_also_without_the_handbook()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        await _repo.CreateAsync(PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Hero(), new HeroValues(4, 2, 0, 0), Ct);
        await _repo.CreateAsync(PlayerId, "Senn", CosmereWorld.Mistborn, 1, MadeUpRulebook.Hero(), new HeroValues(5, 2, 0, 0), Ct);

        var list = _ctx.Render<CosmereHeroList>(p => p.Add(l => l.UserId, PlayerId));

        list.WaitForAssertion(() => list.FindAll(".entity-card").Should().HaveCount(2));
        using var scope = new AssertionScope();
        // Only the first world has its handbook here, so only that hero's most is known.
        list.Markup.Should().Contain("Health 4/9").And.Contain("Health 5 ");
    }

    [Fact]
    public async Task A_mark_shows_its_plan_at_once_and_is_saved_only_with_the_button()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = await _repo.CreateAsync(
            PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(4, 2, 0, 0), Ct);
        var page = _ctx.Render<CosmereHeroPage>(p => p.Add(x => x.HeroId, id));
        void Press(string text) => page.Do(() => page.FindAll("button").First(b => b.TextContent.Trim() == text).Click());
        page.WaitForAssertion(() => page.FindAll("details summary").Should().Contain(s => s.TextContent == "All talent trees"));

        void Mark()
        {
            Press("Mark for later");
            page.WaitForAssertion(() => page.FindComponents<CosmereBuildPlan>().Should().ContainSingle()
                .Which.Instance.Plan.Levels.Should().HaveCount(2));
        }

        page.Do(() => page.FindAll("details").First(d => d.TextContent.Contains("All talent trees")).TriggerEvent("ontoggle", EventArgs.Empty));
        page.WaitForAssertion(() => page.FindAll(".talent-card").Should().NotBeEmpty());
        page.Do(() => page.FindAll(".talent-card").First(c => c.TextContent.Contains("Calm")).Click());
        Mark();
        Press("Cancel");
        page.WaitForAssertion(() => page.FindComponents<CosmereBuildPlan>().Should().BeEmpty());
        (await _repo.VersionsAsync(id, Ct)).Should().HaveCount(1);

        // The talent is still open.
        Mark();
        Press("Save plan");
        page.WaitForAssertion(() => page.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Save plan"));
        (await _repo.GetAsync(id, Ct))!.Version.Sheet.Marked.Should().Equal(MadeUpRulebook.Calm);
    }

    [Fact]
    public async Task A_level_is_taken_on_the_page_once_nothing_is_open()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var sheet = MadeUpRulebook.Whole() with { SkillRanks = new Dictionary<string, int> { ["Climbing"] = 1, ["Riddles"] = 1 } };
        var id = await _repo.CreateAsync(PlayerId, "Tarn", CosmereWorld.Stormlight, null, sheet, new HeroValues(4, 2, 0, 0), Ct);
        var page = _ctx.Render<CosmereHeroPage>(p => p.Add(x => x.HeroId, id));
        void Press(string text) => page.Do(() => page.FindAll("button").First(b => b.TextContent.Trim() == text).Click());
        page.WaitForAssertion(() => page.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Level up"));

        Press("Level up");
        Press("Take level");
        page.WaitForAssertion(() => page.FindAll("[role=alert]").Should().NotBeEmpty());
        (await _repo.VersionsAsync(id, Ct)).Should().HaveCount(1);

        page.Do(() =>
        {
            var model = page.FindComponent<CosmereLevelUp>().Instance.Model;
            model.SetRanks("Climbing", 2);
            model.SetRanks("Riddles", 2);
            model.Toggle(MadeUpRulebook.Sturdy);
        });
        Press("Take level");
        page.WaitForAssertion(() => page.FindComponents<CosmereLevelUp>().Should().BeEmpty());
        (await _repo.GetAsync(id, Ct))!.Version.Level.Should().Be(2);
    }
}
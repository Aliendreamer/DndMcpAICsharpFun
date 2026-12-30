using System.Security.Claims;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Campaign;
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
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Cosmere.Play.HeroCare>();
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Tests.Combat.Live.ScriptedRandom());
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new HeroPlaceRepository(new TestDb(pg)));
        _ctx.Services.AddSingleton(new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(TimeProvider.System);
        _ctx.Services.AddSingleton(new CosmereItemRepository(new TestDb(pg)));
        _ctx.Services.AddSingleton(new HeroGiftRepository(new TestDb(pg), null!, TimeProvider.System));
        _ctx.Services.AddSingleton(new SessionRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        _ctx.Services.AddSingleton(new CosmereFightService(
            new TestDb(pg), pg.Gate, pg.Session, _repo, _book.Heroes(_repo), _book, new AttendanceRepository(new TestDb(pg)),
            TimeProvider.System));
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
    public async Task A_new_hero_page_says_to_wait_while_a_fight_runs()
    {
        var campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        using (pg.Session.RunAsUser(PlayerId))
        {
            var id = await _repo.CreateAsync(
                PlayerId, "Tarn", CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(4, 2, 0, 0), Ct);
            await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(campaign, id, Ct);
        }

        await using (var db = pg.NewContext())
        {
            db.CosmereFights.Add(new CosmereFight { CampaignId = campaign, Name = "At the ford", StartedAt = DateTime.UtcNow });
            await db.SaveChangesAsync(Ct);
        }

        using var _ = pg.Session.RunAsUser(PlayerId);
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"/heroes/new/cosmere?campaign={campaign}");
        var page = _ctx.Render<NewCosmereHero>();

        page.WaitForAssertion(() => page.Markup.Should().Contain(
            System.Net.WebUtility.HtmlEncode(HeroPlaceTexts.NewHeroLine(HeroPlace.AfterFight, runsCampaign: false, fightRuns: true))));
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
                if (row.User == PlayerId)
                {
                    page.Do(() => page.FindAll("button").First(b => b.TextContent.Trim() == "Delete hero").Click());
                    page.Find("[aria-label='Delete this hero?']").TextContent.Contains(HeroPlaceTexts.DeleteNeedsYesText)
                        .Should().Be(!dead, "only an active hero's player then needs the DM's yes");
                }
                (Has("Give an item"), Has("Correct hero"), Has("Give to…"))
                    .Should().Be((row.Mark && !dead, row.Mark && !dead, row.Mark || row.Edit && !dead), "user {0}, dead {1}", row.User, dead);
            }
        }
    }

    [Fact]
    public async Task The_DM_corrects_a_hero_and_hands_over_what_it_has_and_another_player_never_sees_its_money()
    {
        await new SessionWorld(pg).SeedUsersAsync();
        var campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        async Task<long> HeroAsync(string name, long owner)
        {
            using var _ = pg.Session.RunAsUser(owner);
            var id = await _repo.CreateAsync(owner, name, CosmereWorld.Stormlight, null,
                MadeUpRulebook.Whole() with { Equipment = [new("Rope", 3)] }, new HeroValues(4, 2, 0, 77.25m), Ct);
            await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(campaign, id, Ct);
            return id;
        }

        IRenderedComponent<CosmereHeroPage> Open(long hero, long user)
        {
            _auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
            var page = _ctx.Render<CosmereHeroPage>(p => p.Add(x => x.HeroId, hero));
            page.WaitForAssertion(() => page.FindAll("h1").Should().ContainSingle());
            return page;
        }

        static void Press(IRenderedComponent<CosmereHeroPage> page, string text) => page.Do(() =>
            page.FindAll("button").First(b => b.TextContent.Trim() == text).Click());

        var (tarn, mira) = (await HeroAsync("Tarn", PlayerId), await HeroAsync("Mira", CoDmId));
        using (pg.Session.RunAsUser(PlayerId)) Open(mira, PlayerId).Markup.Should().NotContain("77.25");

        using var dm = pg.Session.RunAsUser(OwnerId);
        var page = Open(tarn, OwnerId);
        page.Markup.Should().Contain("77.25");

        Press(page, "Give to…");
        page.WaitForAssertion(() => page.FindAll(".gift-form select").Should().HaveCount(2));
        page.Do(() => page.FindAll(".gift-form select")[0].Change("0"));
        page.Do(() => page.FindAll(".gift-form select")[1].Change(mira.ToString()));
        page.Do(() => page.Find(".gift-form input[type=number]").Input("2"));
        Press(page, "Give");
        page.WaitForAssertion(() => page.FindAll(".gift-form").Should().BeEmpty());
        (await _repo.GetAsync(mira, Ct))!.Version.Sheet.Equipment.Should().Equal(new CosmereItem("Rope", 5));

        // The page goes on from the version the hand-over made.
        Press(page, "Correct hero");
        page.WaitForAssertion(() => page.FindAll("textarea").Should().NotBeEmpty());
        page.Do(() => page.FindAll("textarea").Last().Change("Owes a favour"));
        Press(page, "Save correction");
        page.WaitForAssertion(() => page.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Correct hero"));
        var after = (await _repo.GetAsync(tarn, Ct))!;
        (after.Version.Label, after.Version.Sheet.Notes).Should().Be(("Correction", "Owes a favour"));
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
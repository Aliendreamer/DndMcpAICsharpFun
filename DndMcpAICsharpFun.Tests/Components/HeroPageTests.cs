using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page over the real repositories and row-level security: what it offers to whom.</summary>
[Collection("postgres")]
public sealed class HeroPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static TimeSpan Wait => TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly ISpellInfoService _spells = Substitute.For<ISpellInfoService>();
    private GatedDbFactory _db = null!; // the page's hero reads and writes

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private static CharacterSheet Sheet()
    {
        var sheet = ComponentWorld.PlainSheet();
        sheet.Features.Add(new CharacterFeature { Name = "Sneak Attack" });
        sheet.SpellsKnown = ["Alpha", "Beta"];
        sheet.SpellcastingAbility = "Intelligence";
        return sheet;
    }

    private IRenderedComponent<HeroDetail> Render(long campaign, long hero, long user, bool edit = false)
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new TestDb(pg);
        var heroes = new HeroRepository(_db, TimeProvider.System, pg.Gate);
        var data = new MulticlassEngineTests.FakeClassData();
        var engine = new LevelUpEngine(data, new LevelUpPlanner());
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton(new CampaignRepository(db, TimeProvider.System, pg.Gate, pg.Session));
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(new CampaignMemberService(db, pg.Gate, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(new BastionService(null!, null!, null!, null!, TimeProvider.System, null!)); // 2024 only
        _ctx.Services.AddSingleton(new BuildFollowService(heroes, new PopularBuildRepository(db)));
        _ctx.Services.AddSingleton<IClassDataSource>(data);
        _ctx.Services.AddSingleton(engine);
        _ctx.Services.AddSingleton(new HeroLevelUpService(engine, data, heroes));
        _ctx.Services.AddSingleton(Substitute.For<IEquipmentCatalog>());
        _ctx.Services.AddSingleton(_spells);
        _ctx.Services.AddSingleton(Substitute.For<ILanguageCatalog>());
        _ctx.Services.AddSingleton(new BuildCritiqueService(heroes, Substitute.For<IEntityRetrievalService>()));
        _ctx.Services.AddSingleton(new HeroSpellLoadoutRepository(db, TimeProvider.System, new RecordingAnnouncer()));
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new HeroSummaryService(new PopularBuildRepository(db), data));
        var query = edit ? "?edit=true" : "";
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"/campaigns/{campaign}/heroes/{hero}{query}");
        var cut = _ctx.Render<HeroDetail>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.HeroId, hero));
        cut.WaitForAssertion(() => cut.Find(".hero-detail .hero-toolbar"), Wait);
        return cut;
    }

    // The page renders again after its own reads; an element found before one is stale, so the click is tried again.
    private static void Press(IRenderedComponent<HeroDetail> cut, string selector, string text) =>
        cut.WaitForAssertion(() => cut.FindAll(selector).Single(b => b.TextContent.Trim() == text).Click(), Wait);

    private static void OpenTab(IRenderedComponent<HeroDetail> cut, string tab) => Press(cut, "button.page-tab", tab);

    private static bool Offers(IRenderedComponent<HeroDetail> cut, string button) =>
        cut.FindAll("button").Any(b => b.TextContent.Trim() == button);

    private async Task<(long Campaign, long Hero)> SeedAsync(long heroOwner = OwnerId)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        return (c, await ComponentWorld.HeroAsync(pg, c, heroOwner, "Mira", Sheet()));
    }

    [Theory]
    [InlineData(PlayerId, OwnerId, false)]
    [InlineData(ViewerId, OwnerId, false)]
    [InlineData(CoDmId, OwnerId, true)]
    [InlineData(PlayerId, PlayerId, true)]
    public async Task Old_sheets_and_the_review_are_offered_only_to_who_can_open_them(long who, long heroOwner, bool offered)
    {
        var (c, hero) = await SeedAsync(heroOwner);
        using var user = pg.Session.RunAsUser(who);
        var cut = Render(c, hero, who);

        OpenTab(cut, "History");
        cut.WaitForAssertion(() => cut.FindAll(".history-item").Should().ContainSingle("the list itself stays"), Wait);
        cut.FindAll("button.history-item").Should().HaveCount(offered ? 1 : 0);

        OpenTab(cut, "Summary");
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Strengths"), Wait);
        Offers(cut, "Review this build").Should().Be(offered);
    }

    [Fact]
    public async Task The_edit_address_opens_no_editor_for_someone_who_may_not_edit()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(ViewerId);

        var cut = Render(c, hero, ViewerId, edit: true);

        Offers(cut, "Save Character").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_click_while_the_sheet_is_saving_adds_one_snapshot()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId, edit: true);
        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);
        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save Character").Click();
        AngleSharp.Dom.IElement Save() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save Snapshot");

        var gate = _db.Hold();
        Save().Click();
        Save().Click();
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".save-prompt").Should().BeEmpty(), Wait);
        await using var db = pg.NewContext();
        (await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(2);
    }

    [Fact]
    public async Task A_late_spell_answer_does_not_fill_another_spells_popup()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var alpha = new TaskCompletionSource<SpellInfo?>();
        _spells.GetAsync("Alpha", Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(alpha.Task);
        _spells.GetAsync("Beta", Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(Info("Beta text"));
        var cut = Render(c, hero, OwnerId);
        void Open(string spell) => Press(cut, "button.chip-text--button", spell);

        Open("Alpha");
        cut.WaitForAssertion(() => cut.Find("button.spell-close").Click(), Wait);
        Open("Beta");
        cut.WaitForAssertion(() => cut.Find(".spell-dialog").TextContent.Should().Contain("Beta text"), Wait);
        await cut.InvokeAsync(() => alpha.SetResult(Info("Alpha text")));
        cut.Render();

        cut.Find(".spell-dialog").TextContent.Should().Contain("Beta text").And.NotContain("Alpha text");

        static SpellInfo Info(string text) => new("Spell", 1, "Evocation", "1 action", "60 feet", "V", "Instantaneous", text, "PHB");
    }

    [Fact]
    public async Task The_class_and_feature_fields_of_the_editor_have_names()
    {
        var (c, hero) = await SeedAsync();
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c, hero, OwnerId, edit: true);
        cut.WaitForAssertion(() => Offers(cut, "Save Character").Should().BeTrue(), Wait);

        cut.FindAll(".class-edit-row select, .class-edit-row input, .feature-edit input").Should().HaveCount(5)
            .And.OnlyContain(f => f.HasAttribute("aria-label"));
    }
}
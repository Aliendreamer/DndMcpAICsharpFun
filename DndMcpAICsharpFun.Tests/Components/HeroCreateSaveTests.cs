using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The "Create hero" button of the new-hero page, over the real creation service and repositories.</summary>
[Collection("postgres")]
public sealed class HeroCreateSaveTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private sealed class Origins : IOriginData
    {
        public Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null) =>
            Task.FromResult<SpeciesInfo?>(new SpeciesInfo(name, new Dictionary<string, int>(), [], [], ["Common"], [], []));

        public Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct) =>
            Task.FromResult<SpeciesInfo?>(null);

        public Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null) =>
            Task.FromResult<BackgroundInfo?>(new BackgroundInfo(name, ["Athletics", "Intimidation"], [], [], "Military Rank"));
    }

    /// <summary>A 2014 Fighter filled in far enough that only the name and the level-1 picks are left to the test.</summary>
    private async Task<IRenderedComponent<HeroCreate>> FormAsync()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("player");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, PlayerId.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _db = new GatedDbFactory(new TestDb(pg));
        var data = new MulticlassEngineTests.FakeClassData();
        var engine = new LevelUpEngine(data, new LevelUpPlanner());
        var origins = new Origins();
        var heroes = new HeroRepository(_db, TimeProvider.System, pg.Gate);
        var builds = new PopularBuildRepository(new TestDb(pg));
        var needs = new BuildRequirementService(data);
        var languages = Substitute.For<ILanguageCatalog>();
        languages.Names(Arg.Any<DndVersion>()).Returns(["Common"]);
        languages.StandardNames(Arg.Any<DndVersion>()).Returns(["Common"]);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroCreationService(engine, data, origins, heroes, builds, needs, languages));
        _ctx.Services.AddSingleton(builds);
        _ctx.Services.AddSingleton(needs);
        _ctx.Services.AddSingleton(engine);
        _ctx.Services.AddSingleton<IClassDataSource>(data);
        _ctx.Services.AddSingleton<IOriginData>(origins);
        _ctx.Services.AddSingleton(Substitute.For<DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog>());
        _ctx.Services.AddSingleton(languages);
        _ctx.Services.AddSingleton(new CampaignAccess(new TestDb(pg), pg.Session, NullLogger<CampaignAccess>.Instance));
        _ctx.Services.AddSingleton(new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate, pg.Session));
        _ctx.Services.AddSingleton(heroes);

        var cut = _ctx.Render<HeroCreate>();
        cut.WaitForAssertion(() => cut.Find("select option[value=Fighter]"), TimeSpan.FromSeconds(10));
        await Labelled(cut, "Edition", "select").ChangeAsync(new() { Value = "2014" });
        await Labelled(cut, "Class", "select").ChangeAsync(new() { Value = "Fighter" });
        await Labelled(cut, "Species", "input").ChangeAsync(new() { Value = "Human" });
        await Labelled(cut, "Background", "input").ChangeAsync(new() { Value = "Soldier" });
        await Labelled(cut, "Alignment", "select").ChangeAsync(new() { Value = DndMcpAICsharpFun.Domain.Alignments.All[0] });
        cut.WaitForAssertion(() => CreateButton(cut).HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static AngleSharp.Dom.IElement Labelled(IRenderedComponent<HeroCreate> cut, string label, string element) =>
        cut.FindAll(".hero-create-form label")
            .First(l => l.TextContent.TrimStart().StartsWith(label, StringComparison.Ordinal))
            .QuerySelector(element)!;

    private static AngleSharp.Dom.IElement CreateButton(IRenderedComponent<HeroCreate> cut) =>
        cut.Find(".hero-create-actions button");

    private static async Task FillAsync(IRenderedComponent<HeroCreate> cut)
    {
        await cut.Find(".hero-create-form input[maxlength='80']").InputAsync(new() { Value = "Mira" });
        var answers = (Dictionary<string, string>)cut.FindComponent<LevelStepPanel>().Instance.Answers;
        answers[ChoiceKeys.Skills] = "Perception,Survival";
        answers["fightingStyle"] = "Defense";
    }

    private async Task<int> HeroCountAsync()
    {
        await using var db = pg.NewContext();
        return await db.Heroes.CountAsync(h => h.UserId == PlayerId, Ct);
    }

    private NavigationManager Nav => _ctx.Services.GetRequiredService<NavigationManager>();

    [Fact]
    public async Task A_second_press_creates_one_hero_and_the_button_stays_locked()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = await FormAsync();
        await FillAsync(cut);
        var gate = _db.Hold();

        var first = CreateButton(cut).ClickAsync(new());
        var second = CreateButton(cut).ClickAsync(new());
        await cut.InvokeAsync(() => { });
        CreateButton(cut).HasAttribute("disabled").Should().BeTrue();
        gate.SetResult();
        await Task.WhenAll(first, second);

        (await HeroCountAsync()).Should().Be(1);
        Nav.Uri.Should().MatchRegex("/heroes/[0-9]+$");
        // The page is leaving; a press in that gap must not make a second hero.
        CreateButton(cut).HasAttribute("disabled").Should().BeTrue();
        await CreateButton(cut).ClickAsync(new());
        (await HeroCountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task A_refused_create_is_said_and_the_button_is_free_again()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = await FormAsync();

        await CreateButton(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be("Give the hero a name");
        CreateButton(cut).HasAttribute("disabled").Should().BeFalse();
        (await HeroCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_failed_create_is_said_and_the_next_press_creates_the_hero()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = await FormAsync();
        await FillAsync(cut);
        _db.Fail();

        await CreateButton(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be("The hero couldn't be created. Nothing was saved. Try again.");
        CreateButton(cut).HasAttribute("disabled").Should().BeFalse();

        _db.Before = null;
        await CreateButton(cut).ClickAsync(new());

        cut.FindAll("p.error").Should().BeEmpty();
        (await HeroCountAsync()).Should().Be(1);
    }
}

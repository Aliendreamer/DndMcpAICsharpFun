using System.Security.Claims;
using System.Text;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Heroes page: export a hero of your own to a file and import a file as a practice hero.</summary>
[Collection("postgres")]
public sealed class HeroesPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private HeroRepository _heroes = null!;
    private readonly FakeFightHp _fightHp = new();

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private static CharacterSheet Sheet()
    {
        var s = new CharacterSheet
        {
            Strength = 10, Dexterity = 14, Constitution = 12, Intelligence = 8, Wisdom = 13, Charisma = 15,
            MaxHitPoints = 20, CurrentHitPoints = 20, ArmorClass = 15,
        };
        s.SetSingleClass("Wizard", "", 3);
        return s;
    }

    private async Task<long> UserAsync(string name) => await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync(name, Ct);

    private IRenderedComponent<Heroes> Render(long user)
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized($"user{user}");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new TestDb(pg);
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        var builds = new PopularBuildRepository(db);
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton(builds);
        _ctx.Services.AddSingleton(new BuildFollowService(heroes, builds));
        _ctx.Services.AddSingleton(new HeroTransferService(heroes));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp>(_fightHp);
        var cut = _ctx.Render<Heroes>();
        cut.WaitForAssertion(() => cut.Find(".heroes-page"), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static void Upload(IRenderedComponent<Heroes> cut, byte[] bytes) =>
        cut.FindComponent<Microsoft.AspNetCore.Components.Forms.InputFile>()
            .UploadFiles(InputFileContent.CreateFromBinary(bytes, "hero.json"));

    [Fact]
    public async Task Export_shows_on_the_users_own_heroes_only_and_downloads_the_file()
    {
        var me = await UserAsync("me");
        var other = await UserAsync("other");
        using (pg.Session.RunAsUser(other)) await _heroes.CreatePracticeAsync(other, "Not Mine", DndVersion.Edition2014, Sheet());
        long mine;
        using (pg.Session.RunAsUser(me)) mine = await _heroes.CreatePracticeAsync(me, "Aria the Bold", DndVersion.Edition2024, Sheet());
        using var _ = pg.Session.RunAsUser(me);

        var cut = Render(me);

        cut.WaitForAssertion(() => cut.FindAll("button.hero-export").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        cut.Markup.Should().NotContain("Not Mine");
        cut.Do(() => cut.Find("button.hero-export").Click());

        var export = await new HeroTransferService(_heroes).ExportAsync(me, mine);
        cut.WaitForAssertion(
            () => _ctx.JSInterop.Invocations.Should().ContainSingle(i => i.Identifier == Heroes.DownloadFunction), TimeSpan.FromSeconds(10));
        var call = _ctx.JSInterop.Invocations.Single(i => i.Identifier == Heroes.DownloadFunction);
        call.Arguments[0].Should().Be("aria-the-bold.hero.json");
        call.Arguments[1].Should().Be(export!.Json);
    }

    [Theory]
    [InlineData(7, "HP 7 / 20")]
    [InlineData(35, "HP 20 / 20")]
    public async Task A_card_shows_the_current_hit_points_at_most_the_maximum(int stored, string expected)
    {
        var me = await UserAsync("me");
        using var _ = pg.Session.RunAsUser(me);
        var hero = await _heroes.CreatePracticeAsync(me, "Aria", DndVersion.Edition2024, Sheet());
        await pg.SetHeroHpAsync(hero, stored);

        var cut = Render(me);

        cut.WaitForAssertion(() => cut.Find(".entity-card-stats").TextContent.Should().Contain(expected), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Importing_a_good_file_adds_the_hero_to_the_list()
    {
        var me = await UserAsync("me");
        using var _ = pg.Session.RunAsUser(me);
        var json = HeroJson.Write("Brand New", DndVersion.Edition2014, Sheet());

        var cut = Render(me);
        cut.Markup.Should().NotContain("Brand New");
        Upload(cut, Encoding.UTF8.GetBytes(json));

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Brand New"), TimeSpan.FromSeconds(10));
        cut.FindAll(".error").Should().BeEmpty();
        (await _heroes.GetAllByUserAsync(me)).Should().ContainSingle(h => h.Hero.Name == "Brand New" && h.Hero.CampaignId == null);
    }

    [Fact]
    public async Task A_bad_file_shows_the_message_and_adds_nothing()
    {
        var me = await UserAsync("me");
        using var _ = pg.Session.RunAsUser(me);

        var cut = Render(me);
        Upload(cut, Encoding.UTF8.GetBytes("{ not json"));

        cut.WaitForAssertion(() => cut.Find(".error").TextContent.Should().Contain(HeroJson.NotJsonError), TimeSpan.FromSeconds(10));
        (await _heroes.GetAllByUserAsync(me)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_file_over_the_limit_shows_the_size_message_and_adds_nothing()
    {
        var me = await UserAsync("me");
        using var _ = pg.Session.RunAsUser(me);

        var cut = Render(me);
        Upload(cut, new byte[HeroJson.MaxFileBytes + 1]);

        cut.WaitForAssertion(() => cut.Find(".error").TextContent.Should().Contain(HeroJson.TooBigError), TimeSpan.FromSeconds(10));
        (await _heroes.GetAllByUserAsync(me)).Should().BeEmpty();
    }
}

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The "link a build" panel of the hero page, over the real repositories.</summary>
[Collection("postgres")]
public sealed class BuildLinkPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Failed = "The build link couldn't be changed. Try again.";

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private int _linked;
    private int _cancelled;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private async Task<(IRenderedComponent<BuildLinkPanel> Cut, GatedDbFactory Db, long Hero, int Build)> ChosenAsync()
    {
        var build = await new PopularBuildRepository(new TestDb(pg)).AddAsync(new PopularBuild
        {
            Slug = "sneak", Name = "Sneak", Edition = "2014", Classes = ["Rogue"], Tags = [], Summary = "s",
            HowItWorks = "h", SourceTitle = "t", SourceUrl = "https://example.com/x", Progression = [],
        }, Ct);
        var db = new GatedDbFactory(new TestDb(pg));
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        var hero = await heroes.CreatePracticeAsync(PlayerId, "Mira", DndVersion.Edition2014, PlainSheet());
        var builds = new PopularBuildRepository(db);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(builds);
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton(new BuildFollowService(heroes, builds));
        _ctx.Services.AddSingleton(new BuildRequirementService(Substitute.For<IClassDataSource>()));
        var cut = _ctx.Render<BuildLinkPanel>(p => p
            .Add(c => c.HeroId, hero)
            .Add(c => c.UserId, PlayerId)
            .Add(c => c.Edition, DndVersion.Edition2014)
            .Add(c => c.OnLinked, () => _linked++)
            .Add(c => c.OnCancel, () => _cancelled++));
        cut.WaitForAssertion(() => cut.Find("select"), TimeSpan.FromSeconds(10));
        cut.Do(() => cut.Find("select").Change(build.ToString()));
        cut.WaitForAssertion(() => Link(cut).HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));
        return (cut, db, hero, build);
    }

    private static AngleSharp.Dom.IElement Link(IRenderedComponent<BuildLinkPanel> cut) => cut.Find("button.btn--primary");

    private async Task<int?> BuildOfAsync(long hero) =>
        (await new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate).GetForUserAsync(hero, PlayerId))!.Value.Hero.BuildId;

    [Fact]
    public async Task Linking_saves_the_link_and_tells_the_page_once()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var (cut, _, hero, build) = await ChosenAsync();

        await Link(cut).ClickAsync(new());

        _linked.Should().Be(1);
        _cancelled.Should().Be(0);
        (await BuildOfAsync(hero)).Should().Be(build);
    }

    [Fact]
    public async Task A_second_press_while_linking_does_nothing()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var (cut, db, _, _) = await ChosenAsync();
        var gate = db.Hold();

        var first = Link(cut).ClickAsync(new());
        var second = Link(cut).ClickAsync(new());
        await cut.InvokeAsync(() => { });
        Link(cut).HasAttribute("disabled").Should().BeTrue();
        cut.Find("select").HasAttribute("disabled").Should().BeTrue();
        gate.SetResult();
        await Task.WhenAll(first, second);

        _linked.Should().Be(1);
    }

    [Fact]
    public async Task A_refused_link_is_said_and_the_panel_is_free_again()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var (cut, _, hero, build) = await ChosenAsync();
        await using (var ctx = pg.NewContext())
        {
            ctx.PopularBuilds.Remove((await ctx.PopularBuilds.FindAsync([build], Ct))!);
            await ctx.SaveChangesAsync(Ct);
        }

        await Link(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be("Build not found.");
        Link(cut).HasAttribute("disabled").Should().BeFalse();
        _linked.Should().Be(0);
        (await BuildOfAsync(hero)).Should().BeNull();
    }

    [Fact]
    public async Task A_failed_link_is_said_and_a_new_pick_removes_the_line()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var (cut, db, _, _) = await ChosenAsync();
        db.Fail();

        await Link(cut).ClickAsync(new());

        cut.Find("p.error[role=alert]").TextContent.Should().Be(Failed);
        Link(cut).HasAttribute("disabled").Should().BeFalse();
        _linked.Should().Be(0);

        db.Before = null;
        await cut.Find("select").ChangeAsync(new() { Value = "0" });
        cut.FindAll("p.error").Should().BeEmpty();
    }
}

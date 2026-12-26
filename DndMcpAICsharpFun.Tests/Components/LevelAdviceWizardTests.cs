using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.LevelUp.Advice;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The picks from the chat on the level-up page: reading them, "Take these levels" and what gets filled in.</summary>
[Collection("postgres")]
public sealed class LevelAdviceWizardTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Owner = 1;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MulticlassEngineTests.FakeClassData _data = new();
    private readonly FakeChatClient _model = new() { Reply = "{}" };
    private HeroRepository _heroes = null!;
    private LevelUpEngine _engine = null!;
    private ChatRepository _chat = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        _engine = new LevelUpEngine(_data, new LevelUpPlanner());
        _chat = new ChatRepository(new TestDb(pg), TimeProvider.System);
        var levelUp = new HeroLevelUpService(_engine, _data, _heroes);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(levelUp);
        _ctx.Services.AddSingleton(new BuildFollowService(_heroes, new PopularBuildRepository(new TestDb(pg))));
        _ctx.Services.AddSingleton(new LevelAdviceService(
            _heroes, levelUp, _engine, _chat, new ChatRateLimiter(10, TimeProvider.System), pg.Session, _model,
            NullLogger<LevelAdviceService>.Instance));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>A human fighter of level 2 who could also become a cleric, and a chat about it.</summary>
    private async Task<(long Hero, CharacterSheet Sheet)> HeroAsync()
    {
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 10, 14, 8),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        foreach (var choices in new Dictionary<string, string>[]
                 {
                     new() { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" }, new(),
                 })
        {
            sheet = (await _engine.ApplyStepAsync(
                sheet, new LevelStep { Class = "Fighter", Choices = choices }, DndVersion.Edition2014, Ct)).Sheet;
        }

        await _chat.AddAsync(new ChatTurn { UserId = Owner, Role = "user", Content = "Level up Mira" });
        await _chat.AddAsync(new ChatTurn { UserId = Owner, Role = "assistant", Content = "Champion, later Tough." });
        return (await _heroes.CreatePracticeAsync(Owner, "Mira", DndVersion.Edition2014, sheet, "Level 2"), sheet);
    }

    private IRenderedComponent<LevelUpWizard> Render(long hero, CharacterSheet sheet, int? readTarget = null)
    {
        var cut = _ctx.Render<LevelUpWizard>(p => p
            .Add(c => c.HeroId, hero).Add(c => c.UserId, Owner).Add(c => c.Sheet, sheet)
            .Add(c => c.Edition, DndVersion.Edition2014).Add(c => c.HeroName, "Mira").Add(c => c.OwnHero, true)
            .Add(c => c.ReadTarget, readTarget));
        cut.WaitForAssertion(() => cut.Instance.Locked.Should().BeFalse(), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<LevelUpWizard> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static IReadOnlyDictionary<string, string> Answers(IRenderedComponent<LevelUpWizard> cut) =>
        cut.FindComponent<LevelStepPanel>().Instance.Answers;

    private static List<string> Listed(IRenderedComponent<LevelUpWizard> cut) =>
        [.. cut.FindAll(".level-advice li b").Select(b => b.TextContent)];

    private async Task<(int Snapshots, int Level)> SavedAsync(long hero)
    {
        await using var db = pg.NewContext();
        var versions = await db.HeroSnapshots.Where(s => s.HeroId == hero).ToListAsync(Ct);
        return (versions.Count, versions.Max(v => v.Level));
    }

    [Fact]
    public async Task The_way_back_reads_the_picks_saves_nothing_and_taking_stops_at_an_open_choice_and_goes_on()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (hero, sheet) = await HeroAsync();
        _model.Replies = new Queue<string>(
            ["""{"picks":{"subclass":["Champion"]}}""", "{}", """{"picks":{"asi":["Tough"]}}"""]);
        var nav = _ctx.Services.GetRequiredService<NavigationManager>();
        nav.NavigateTo($"/heroes/{hero}?picks=1&target=6");

        var cut = Render(hero, sheet, readTarget: 6);

        cut.WaitForAssertion(() => Listed(cut).Should().HaveCount(4), Wait);
        nav.Uri.Should().EndWith($"/heroes/{hero}", "a reload must not ask the model again");
        (await SavedAsync(hero)).Should().Be((1, 2));

        await Button(cut, "Take these levels").ClickAsync(new());

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Level 4 still needs"), Wait);
        (await SavedAsync(hero)).Should().Be((2, 3));
        Listed(cut).Should().HaveCount(3, "level 3 is taken");

        await cut.Find("select[aria-label$=': first ability']").ChangeAsync(new() { Value = "STR" });
        Button(cut, "Take these levels").HasAttribute("disabled").Should().BeTrue("it would throw the player's answer away");
        await Button(cut, "Take level 4").ClickAsync(new());

        cut.WaitForAssertion(() => Answers(cut).GetValueOrDefault(ChoiceKeys.Asi).Should().Be("feat:Tough"), Wait);
        (await SavedAsync(hero)).Level.Should().Be(5, "level 5 asks nothing");
        Listed(cut).Should().Equal("Level 6 · Fighter");
    }

    [Fact]
    public async Task A_level_planned_in_another_class_than_advised_is_not_filled_in()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (hero, sheet) = await HeroAsync();
        _model.Replies = new Queue<string>(["""{"picks":{"subclass":["Champion"]}}"""]);
        var cut = Render(hero, sheet);
        await Button(cut, "Use the picks from the chat").ClickAsync(new());
        cut.WaitForAssertion(() => Listed(cut).Should().Equal("Level 3 · Fighter"), Wait);

        await cut.FindAll(".levelup-class-option")
            .Single(o => o.TextContent.Trim() == "Cleric").QuerySelector("input")!.ChangeAsync(new() { Value = "on" });
        Button(cut, "Take these levels").HasAttribute("disabled").Should().BeTrue("the class picked by hand wins");
        await Button(cut, "Plan level 3").ClickAsync(new());

        cut.WaitForAssertion(() => cut.FindComponent<LevelStepPanel>().Instance.Plan.Class.Should().Be("Cleric"), Wait);
        cut.FindComponent<LevelStepPanel>().Instance.Plan.Choices.Should().Contain(c => c.Key == ChoiceKeys.Subclass);
        Answers(cut).Should().BeEmpty();
    }
}
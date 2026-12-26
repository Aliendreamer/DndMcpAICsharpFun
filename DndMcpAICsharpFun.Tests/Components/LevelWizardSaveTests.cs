using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>What the level-up planner saves: the lock around each save, the line of a refusal or failure, and when the
/// hero page is told.</summary>
[Collection("postgres")]
public sealed class LevelWizardSaveTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Owner = 1;

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();
    private readonly MulticlassEngineTests.FakeClassData _data = new();
    private GatedDbFactory _db = null!;
    private HeroRepository _heroes = null!;
    private LevelUpEngine _engine = null!;
    // Whether the wizard was locked each time the page was told.
    private readonly List<bool> _told = [];

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _heroes = new HeroRepository(_db, TimeProvider.System, pg.Gate);
        _engine = new LevelUpEngine(_data, new LevelUpPlanner());
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroLevelUpService(_engine, _data, _heroes));
        _ctx.Services.AddSingleton(new BuildFollowService(_heroes, new PopularBuildRepository(new TestDb(pg))));
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>A human fighter of the given level (1 to 3), as the app would have built it.</summary>
    private async Task<CharacterSheet> FighterAsync(int level)
    {
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 10, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        for (var i = 1; i <= level; i++)
        {
            var step = new LevelStep { Class = "Fighter" };
            if (i == 1) step.Choices = new() { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" };
            else
                foreach (var c in (await _engine.PlanStepAsync(sheet, "Fighter", DndVersion.Edition2014, Ct)).Choices)
                    step.Choices[c.Key] = "Champion";
            sheet = (await _engine.ApplyStepAsync(sheet, step, DndVersion.Edition2014, Ct)).Sheet;
        }
        return sheet;
    }

    private async Task<(IRenderedComponent<LevelUpWizard> Cut, long Hero)> RenderAsync(CharacterSheet sheet)
    {
        var id = await _heroes.CreatePracticeAsync(Owner, "Wiz", DndVersion.Edition2014, sheet, "Start");
        IRenderedComponent<LevelUpWizard> cut = null!;
        cut = _ctx.Render<LevelUpWizard>(p => p
            .Add(c => c.HeroId, id).Add(c => c.UserId, Owner).Add(c => c.Sheet, sheet).Add(c => c.Edition, DndVersion.Edition2014)
            .Add(c => c.OnLevelTaken, () => _told.Add(cut.Instance.Locked)));
        cut.WaitForAssertion(() => cut.Instance.Locked.Should().BeFalse(), TimeSpan.FromSeconds(10));
        return (cut, id);
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<LevelUpWizard> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static void Ready(IRenderedComponent<LevelUpWizard> cut, string button) =>
        cut.WaitForAssertion(() => Button(cut, button).HasAttribute("disabled").Should().BeFalse(), TimeSpan.FromSeconds(10));

    /// <summary>Opens level 3, which asks for a subclass, and answers it.</summary>
    private async Task PlanLevelThreeAsync(IRenderedComponent<LevelUpWizard> cut)
    {
        await Button(cut, "Plan level 3").ClickAsync(new());
        Ready(cut, "Take level 3");
        ((Dictionary<string, string>)cut.FindComponent<LevelStepPanel>().Instance.Answers)[ChoiceKeys.Subclass] = "Champion";
    }

    private async Task<int> SnapshotsAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct);
    }

    private async Task<CharacterSheet> SavedAsync(long hero) =>
        (await new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate).GetForUserAsync(hero, Owner))!.Value.Hero.LatestSnapshot!.Sheet;

    private static string Alert(IRenderedComponent<LevelUpWizard> cut) => cut.Find("p.error[role=alert]").TextContent;

    [Fact]
    public async Task A_second_press_on_next_saves_one_level_and_the_page_is_told_while_locked()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (cut, hero) = await RenderAsync(await FighterAsync(2));
        await PlanLevelThreeAsync(cut);
        var gate = _db.Hold();

        var first = Button(cut, "Take level 3").ClickAsync(new());
        var second = Button(cut, "Take level 3").ClickAsync(new());
        await cut.InvokeAsync(() => { });
        cut.Instance.Locked.Should().BeTrue();
        Button(cut, "Take level 3").HasAttribute("disabled").Should().BeTrue();
        gate.SetResult();
        await Task.WhenAll(first, second);

        (await SnapshotsAsync(hero)).Should().Be(2);
        (await SavedAsync(hero)).Level.Should().Be(3);
        _told.Should().Equal(true);
        cut.Instance.Locked.Should().BeFalse();
    }

    [Fact]
    public async Task A_refused_level_is_said_the_wizard_is_free_and_the_page_is_not_told()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (cut, hero) = await RenderAsync(await FighterAsync(2));
        await PlanLevelThreeAsync(cut);
        await _heroes.SaveSnapshotAsync(Owner, hero, 0, "Elsewhere", await FighterAsync(3));

        await Button(cut, "Take level 3").ClickAsync(new());

        Alert(cut).Should().StartWith("The hero is now level 3, not 2");
        cut.Instance.Locked.Should().BeFalse();
        _told.Should().BeEmpty();
        (await SnapshotsAsync(hero)).Should().Be(2);
    }

    private static AngleSharp.Dom.IElement HpSelect(IRenderedComponent<LevelUpWizard> cut, int level) =>
        cut.Find($"select[aria-label='HP of level {level}']");

    [Fact]
    public async Task A_planned_level_is_not_saved_before_its_die_is_rolled_and_keeps_that_one_roll()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (cut, hero) = await RenderAsync(await FighterAsync(2));
        await PlanLevelThreeAsync(cut);
        Task ModeAsync(string mode) => cut.Find("select[aria-label='HP this level']").ChangeAsync(new() { Value = mode });
        string? Face() => cut.FindComponent<LevelStepPanel>().Instance.Answers.GetValueOrDefault(ChoiceKeys.HpRoll);

        await ModeAsync("rolled");
        await Button(cut, "Take level 3").ClickAsync(new());
        (await SnapshotsAsync(hero)).Should().Be(1, "the die was not rolled yet, and the fixed value is not taken instead");

        await Button(cut, "Roll d10").ClickAsync(new());
        var face = int.Parse(Face()!);
        face.Should().BeInRange(1, 10);
        await ModeAsync("fixed");
        await ModeAsync("rolled");
        Face().Should().Be(face.ToString());
        cut.FindAll("button").Should().NotContain(b => b.TextContent.Trim() == "Roll d10");

        await Button(cut, "Take level 3").ClickAsync(new());
        (await SavedAsync(hero)).LevelHistory.Single(s => s.Level == 3).HpRoll.Should().Be(face);
    }

    [Fact]
    public async Task A_second_hp_change_while_the_first_is_saving_waits_and_is_saved_too()
    {
        using var _ = pg.Session.RunAsUser(Owner);
        var (cut, hero) = await RenderAsync(await FighterAsync(3));
        var gate = _db.Hold();

        var first = HpSelect(cut, 2).ChangeAsync(new() { Value = "rolled" });
        var second = HpSelect(cut, 3).ChangeAsync(new() { Value = "rolled" });
        await cut.InvokeAsync(() => { });
        HpSelect(cut, 2).HasAttribute("disabled").Should().BeTrue();
        gate.SetResult();
        await Task.WhenAll(first, second);

        var saved = await SavedAsync(hero);
        saved.LevelHistory.Single(s => s.Level == 2).HpRoll.Should().NotBeNull();
        saved.LevelHistory.Single(s => s.Level == 3).HpRoll.Should().NotBeNull();
        (await SnapshotsAsync(hero)).Should().Be(3);
        _told.Should().Equal(true, true);
        cut.Instance.Locked.Should().BeFalse();
    }
}
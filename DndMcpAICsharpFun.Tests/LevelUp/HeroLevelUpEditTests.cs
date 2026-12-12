using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>The class-mix edits on a saved hero: one "Edited classes" snapshot each, scoped by the owner, and
/// nothing saved when the engine refuses.</summary>
[Collection("postgres")]
public sealed class HeroLevelUpEditTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly MulticlassEngineTests.FakeClassData _data = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private const long Owner = 1;
    private const long Stranger = 2;

    private HeroLevelUpService Service() => new(new LevelUpEngine(_data, new LevelUpPlanner()), _data, _heroes);

    /// <summary>A practice hero: Fighter 1, then a Rogue level taken as a multiclass.</summary>
    private async Task<long> FighterRogueAsync()
    {
        var engine = new LevelUpEngine(_data, new LevelUpPlanner());
        var start = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 10, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        var one = (await engine.ApplyStepAsync(start,
            new LevelStep { Class = "Fighter", Choices = new() { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" } },
            DndVersion.Edition2014, Ct)).Sheet;
        var plan = await engine.PlanStepAsync(one, "Rogue", DndVersion.Edition2014, Ct);
        var step = new LevelStep { Class = "Rogue" };
        foreach (var c in plan.Choices)
            step.Choices[c.Key] = c.Key == "multiclassSkills" ? "Stealth" : c.Key == "expertise" ? "Athletics,Perception" : "x";
        var two = (await engine.ApplyStepAsync(one, step, DndVersion.Edition2014, Ct)).Sheet;
        var id = await _heroes.CreatePracticeAsync(Owner, "Mixed", DndVersion.Edition2014, one, "Level 1 (Fighter 1)");
        await _heroes.SaveSnapshotAsync(id, 0, "Level 2 (Rogue 1)", two);
        return id;
    }

    private async Task<CharacterSheet> LatestAsync(long id, long user = Owner) =>
        (await _heroes.GetForUserAsync(id, user))!.Value.Hero.LatestSnapshot!.Sheet;

    [Fact]
    public async Task ClassOptions_ListsTheEditionsClassesWithReasons()
    {
        var id = await FighterRogueAsync();

        var options = await Service().ClassOptionsAsync(id, Owner, Ct);

        options.Select(o => o.Class).Should().Equal(DndMcpAICsharpFun.Features.Resolution.MulticlassRules.KnownClassesFor(DndVersion.Edition2014));
        options.Single(o => o.Class == "Rogue").Allowed.Should().BeTrue();
        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue();
        var sorcerer = options.Single(o => o.Class == "Sorcerer");
        sorcerer.Allowed.Should().BeFalse();
        sorcerer.Reason.Should().Be("needs Charisma 13");
    }

    [Fact]
    public async Task ChangeStepClass_SavesOneEditedClassesSnapshot()
    {
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(id)).Count;

        var result = await Service().ChangeStepClassAsync(id, Owner, 2, "Fighter", Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 2));
        var snaps = await _heroes.GetSnapshotsAsync(id);
        snaps.Should().HaveCount(before + 1);
        snaps.Select(s => s.SessionLabel).Should().Contain("Edited classes");
        (await LatestAsync(id)).Classes.Should().ContainSingle().Which.Level.Should().Be(2);
    }

    [Fact]
    public async Task HandEdits_SurviveAnEditedClassesReplay()
    {
        var plain = await FighterRogueAsync();
        var edited = await FighterRogueAsync();
        var sheet = System.Text.Json.JsonSerializer.Deserialize<CharacterSheet>(System.Text.Json.JsonSerializer.Serialize(await LatestAsync(edited)))!;
        sheet.Strength += 1;
        sheet.MaxHitPoints += 5;
        sheet.Features.Add(new CharacterFeature { Name = "Custom Feature", Description = "typed in" });
        sheet.Languages.Add("Elvish");
        await _heroes.SaveSnapshotAsync(edited, 9, "Hand edit", sheet);

        var a = await Service().ChangeStepClassAsync(plain, Owner, 2, "Fighter", Ct);
        var b = await Service().ChangeStepClassAsync(edited, Owner, 2, "Fighter", Ct);

        b.Sheet.Strength.Should().Be(a.Sheet.Strength + 1);
        b.Sheet.MaxHitPoints.Should().Be(a.Sheet.MaxHitPoints + 5);
        b.Sheet.Features.Should().Contain(f => f.Name == "Custom Feature");
        b.Sheet.Languages.Should().Contain("Elvish");
        a.Sheet.Features.Should().NotContain(f => f.Name == "Custom Feature");
        (await LatestAsync(edited)).Strength.Should().Be(b.Sheet.Strength);
    }

    [Fact]
    public async Task RemoveClass_GivesItsLevelsToAnotherClassAndSavesOneSnapshot()
    {
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(id)).Count;

        var result = await Service().RemoveClassAsync(id, Owner, "Rogue", "Fighter", Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 2));
        result.Dropped.Should().Contain(d => d.Key == "multiclassSkills" && d.Reason == "Rogue level removed");
        (await _heroes.GetSnapshotsAsync(id)).Select(s => s.SessionLabel).Should().Contain("Edited classes")
            .And.HaveCount(before + 1);
    }

    [Fact]
    public async Task SavedEdit_ForgetsDroppedAnswers_SoTheNextLevelReportsNone()
    {
        var id = await FighterRogueAsync();

        var edit = await Service().RemoveClassAsync(id, Owner, "Rogue", "Fighter", Ct);

        edit.Dropped.Should().Contain(d => d.Key == "multiclassSkills");
        (await LatestAsync(id)).LevelHistory.Single(s => s.Level == 2).Choices.Should().NotContainKey("multiclassSkills");
        var plan = (await Service().NextAsync(id, Owner, Ct))!;
        var step = new LevelStep { Class = "Fighter" };
        foreach (var c in plan.Choices) step.Choices[c.Key] = c.Options.FirstOrDefault()?.Name ?? "x";
        var next = await Service().CommitStepAsync(id, Owner, 2, step, Ct);
        next.Dropped.Should().BeEmpty();
        next.Sheet.Level.Should().Be(3);
    }

    [Fact]
    public async Task RefusedEdit_SavesNothing()
    {
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(id)).Count;

        var level = () => Service().ChangeStepClassAsync(id, Owner, 9, "Fighter", Ct);
        var unknown = () => Service().ChangeStepClassAsync(id, Owner, 2, "Artificer", Ct);
        var same = () => Service().RemoveClassAsync(id, Owner, "Rogue", "Rogue", Ct);
        var missing = () => Service().RemoveClassAsync(id, Owner, "Wizard", "Fighter", Ct);

        await level.Should().ThrowAsync<ArgumentException>();
        await unknown.Should().ThrowAsync<ArgumentException>();
        await same.Should().ThrowAsync<ArgumentException>();
        await missing.Should().ThrowAsync<ArgumentException>();
        (await _heroes.GetSnapshotsAsync(id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task AnotherUsersHero_BehavesAsNotFound_AndIsNeverWritten()
    {
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(id)).Count;

        var options = () => Service().ClassOptionsAsync(id, Stranger, Ct);
        var change = () => Service().ChangeStepClassAsync(id, Stranger, 2, "Fighter", Ct);
        var remove = () => Service().RemoveClassAsync(id, Stranger, "Rogue", "Fighter", Ct);

        await options.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await change.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await remove.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        (await _heroes.GetSnapshotsAsync(id)).Should().HaveCount(before);
        (await LatestAsync(id)).Classes.Should().HaveCount(2);
    }
}

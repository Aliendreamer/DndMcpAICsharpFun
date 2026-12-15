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
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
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
        await _heroes.SaveSnapshotAsync(1, id, 0, "Level 2 (Rogue 1)", two);
        return id;
    }

    private async Task<CharacterSheet> LatestAsync(long id, long user = Owner) =>
        (await _heroes.GetForUserAsync(id, user))!.Value.Hero.LatestSnapshot!.Sheet;

    [Fact]
    public async Task ClassOptions_ListsTheEditionsClassesWithReasons()
    {
        using var _ = pg.Session.RunAsUser(1);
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
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var result = await Service().ChangeStepClassAsync(id, Owner, 2, "Fighter", 2, Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 2));
        var snaps = await _heroes.GetSnapshotsAsync(1, id);
        snaps.Should().HaveCount(before + 1);
        snaps.Select(s => s.SessionLabel).Should().Contain("Edited classes");
        (await LatestAsync(id)).Classes.Should().ContainSingle().Which.Level.Should().Be(2);
    }

    [Fact]
    public async Task HandEdits_SurviveAnEditedClassesReplay()
    {
        using var _ = pg.Session.RunAsUser(1);
        var plain = await FighterRogueAsync();
        var edited = await FighterRogueAsync();
        var sheet = System.Text.Json.JsonSerializer.Deserialize<CharacterSheet>(System.Text.Json.JsonSerializer.Serialize(await LatestAsync(edited)))!;
        sheet.Strength += 1;
        sheet.MaxHitPoints += 5;
        sheet.Features.Add(new CharacterFeature { Name = "Custom Feature", Description = "typed in" });
        sheet.Languages.Add("Elvish");
        await _heroes.SaveSnapshotAsync(1, edited, 9, "Hand edit", sheet);

        var a = await Service().ChangeStepClassAsync(plain, Owner, 2, "Fighter", 2, Ct);
        var b = await Service().ChangeStepClassAsync(edited, Owner, 2, "Fighter", 2, Ct);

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
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var result = await Service().RemoveClassAsync(id, Owner, "Rogue", "Fighter", 2, Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 2));
        result.Dropped.Should().Contain(d => d.Key == "multiclassSkills" && d.Reason == "Rogue level removed");
        (await _heroes.GetSnapshotsAsync(1, id)).Select(s => s.SessionLabel).Should().Contain("Edited classes")
            .And.HaveCount(before + 1);
    }

    [Fact]
    public async Task SavedEdit_ForgetsDroppedAnswers_SoTheNextLevelReportsNone()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();

        var edit = await Service().RemoveClassAsync(id, Owner, "Rogue", "Fighter", 2, Ct);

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
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var level = () => Service().ChangeStepClassAsync(id, Owner, 9, "Fighter", 2, Ct);
        var unknown = () => Service().ChangeStepClassAsync(id, Owner, 2, "Artificer", 2, Ct);
        var same = () => Service().RemoveClassAsync(id, Owner, "Rogue", "Rogue", 2, Ct);
        var missing = () => Service().RemoveClassAsync(id, Owner, "Wizard", "Fighter", 2, Ct);

        await level.Should().ThrowAsync<ArgumentException>();
        await unknown.Should().ThrowAsync<ArgumentException>();
        await same.Should().ThrowAsync<ArgumentException>();
        await missing.Should().ThrowAsync<ArgumentException>();
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    /// <summary>The Fighter/Rogue hero whose Rogue level has lost its skill answer (it owes one).</summary>
    private async Task<long> OwingAsync()
    {
        var id = await FighterRogueAsync();
        var sheet = System.Text.Json.JsonSerializer.Deserialize<CharacterSheet>(System.Text.Json.JsonSerializer.Serialize(await LatestAsync(id)))!;
        sheet.LevelHistory.Single(s => s.Level == 2).Choices.Remove("multiclassSkills");
        await _heroes.SaveSnapshotAsync(1, id, 0, "Owing", sheet);
        return id;
    }

    private static Dictionary<string, string> Answer(string skill) => new() { ["multiclassSkills"] = skill };

    [Fact]
    public async Task OwedChoices_AreListed_AnsweredWithOneSnapshot_AndThenGone()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await OwingAsync();
        (await Service().PendingAsync(id, Owner, Ct)).Should().Contain(new PendingChoice(2, "multiclassSkills"));
        var plan = await Service().PlanPendingAsync(id, Owner, 2, Ct);
        plan.Choices.Select(c => c.Key).Should().Equal("multiclassSkills");
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var result = await Service().AnswerStepAsync(id, Owner, 2, Answer("Stealth"), 2, Ct);

        result.Sheet.SkillProficiencies.Should().Contain("Stealth");
        var snaps = await _heroes.GetSnapshotsAsync(1, id);
        snaps.Should().HaveCount(before + 1);
        snaps.Select(s => s.SessionLabel).Should().Contain("Answered level 2");
        (await Service().PendingAsync(id, Owner, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task AnswerStep_MissingRefusedOrUnlistedAnswers_SaveNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await OwingAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var missing = () => Service().AnswerStepAsync(id, Owner, 2, new Dictionary<string, string>(), 2, Ct);
        var refused = () => Service().AnswerStepAsync(id, Owner, 2, Answer("Arcana"), 2, Ct);
        var unlisted = () => Service().AnswerStepAsync(id, Owner, 2,
            new Dictionary<string, string> { ["multiclassSkills"] = "Stealth", ["nonsense"] = "x" }, 2, Ct);
        var unknownLevel = () => Service().AnswerStepAsync(id, Owner, 9, Answer("Stealth"), 2, Ct);

        // The page shows this text as it is: labels, no internal keys or parameter names.
        (await missing.Should().ThrowAsync<ArgumentException>().WithMessage("*Missing choice*"))
            .Which.Message.Should().NotContain("Parameter").And.NotContain("multiclassSkills");
        await refused.Should().ThrowAsync<ArgumentException>();
        await unlisted.Should().ThrowAsync<ArgumentException>().WithMessage("*nonsense*");
        await unknownLevel.Should().ThrowAsync<ArgumentException>();
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task StaleExpectedLevel_IsRefused_ForAnswerChangeAndRemove()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await OwingAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var answer = () => Service().AnswerStepAsync(id, Owner, 2, Answer("Stealth"), 5, Ct);
        var change = () => Service().ChangeStepClassAsync(id, Owner, 2, "Fighter", 5, Ct);
        var remove = () => Service().RemoveClassAsync(id, Owner, "Rogue", "Fighter", 5, Ct);

        await answer.Should().ThrowAsync<ArgumentException>().WithMessage("*another tab*");
        await change.Should().ThrowAsync<ArgumentException>().WithMessage("*another tab*");
        await remove.Should().ThrowAsync<ArgumentException>().WithMessage("*another tab*");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task ChangeOrRemove_ToAClassWhosePrerequisitesFail_IsRefusedAndSavesNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var options = await Service().ClassOptionsAtAsync(id, Owner, 2, Ct);
        var change = () => Service().ChangeStepClassAsync(id, Owner, 2, "Wizard", 2, Ct);
        var remove = () => Service().RemoveClassAsync(id, Owner, "Rogue", "Wizard", 2, Ct);

        options.Single(o => o.Class == "Wizard").Reason.Should().Be("needs Intelligence 13");
        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue();
        await change.Should().ThrowAsync<ArgumentException>().WithMessage("*Intelligence 13*");
        await remove.Should().ThrowAsync<ArgumentException>().WithMessage("*Intelligence 13*");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task AfterRemovingAClass_TheNewLevelOwesItsChoice()
    {
        using var _ = pg.Session.RunAsUser(1);
        var engine = new LevelUpEngine(_data, new LevelUpPlanner());
        var start = new CharacterSheet { BaseScores = new AbilityScores(15, 10, 14, 10, 10, 13), Origin = new HeroOrigin { Species = "Human", Background = "Soldier" } };
        static LevelStep S(int level, string cls, params (string, string)[] choices)
        {
            var step = new LevelStep { Level = level, Class = cls };
            foreach (var (k, v) in choices) step.Choices[k] = v;
            return step;
        }
        start.LevelHistory.AddRange([
            S(1, "Paladin", ("skills", "Athletics,Insight")), S(2, "Paladin", ("fightingStyle", "Defense")),
            S(3, "Paladin", ("subclass", "Oath of Devotion")), S(4, "Paladin", ("asi", "STR+2")),
            S(5, "Paladin"), S(6, "Paladin"),
            S(7, "Sorcerer", ("subclass", "Draconic Bloodline"), ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3,Cantrip 4"), ("spells", "Spell 1.1,Spell 1.2")),
            S(8, "Sorcerer", ("spells", "Spell 1.3"))]);
        var id = await _heroes.CreatePracticeAsync(Owner, "PS", DndVersion.Edition2014,
            (await engine.ReplayAsync(start, DndVersion.Edition2014, Ct)).Sheet, "Level 8");

        var result = await Service().RemoveClassAsync(id, Owner, "Sorcerer", "Paladin", 8, Ct);

        result.Sheet.Classes.Should().ContainSingle().Which.Level.Should().Be(8);
        (await Service().PendingAsync(id, Owner, Ct)).Should().Contain(new PendingChoice(8, "asi"));
    }

    [Fact]
    public async Task AnotherUsersHero_OwedChoicesBehaveAsNotFound()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await OwingAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var pending = () => Service().PendingAsync(id, Stranger, Ct);
        var plan = () => Service().PlanPendingAsync(id, Stranger, 2, Ct);
        var answer = () => Service().AnswerStepAsync(id, Stranger, 2, Answer("Stealth"), 2, Ct);
        var at = () => Service().ClassOptionsAtAsync(id, Stranger, 2, Ct);

        await pending.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await plan.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await answer.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await at.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task AnotherUsersHero_BehavesAsNotFound_AndIsNeverWritten()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await FighterRogueAsync();
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var options = () => Service().ClassOptionsAsync(id, Stranger, Ct);
        var change = () => Service().ChangeStepClassAsync(id, Stranger, 2, "Fighter", 2, Ct);
        var remove = () => Service().RemoveClassAsync(id, Stranger, "Rogue", "Fighter", 2, Ct);

        await options.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await change.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        await remove.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
        (await LatestAsync(id)).Classes.Should().HaveCount(2);
    }
}
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class MulticlassEngineTests
{
    /// <summary>Class fields from the real 2014 canonical book; progression rows are hand-written.</summary>
    private sealed class FakeClassData : IClassDataSource
    {
        private static readonly string[] Names = ["Fighter", "Wizard", "Sorcerer", "Cleric", "Paladin", "Warlock", "Rogue"];
        private readonly Dictionary<string, ClassData> _classes = [];

        public FakeClassData()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "books", "canonical", "phb14.json")));
            foreach (var e in doc.RootElement.GetProperty("entities").EnumerateArray())
            {
                if (e.GetProperty("type").GetString() != "Class") continue;
                var name = e.GetProperty("name").GetString()!;
                if (!Names.Contains(name)) continue;
                _classes[name] = new ClassData(name, DndVersion.Edition2014, e.GetProperty("fields").Deserialize<ClassFields>()!, Table(name));
            }
        }

        private static IReadOnlyList<ProgressionRow> Table(string name) => name switch
        {
            "Wizard" or "Cleric" => [new(1, 3, null, null, null), new(2, 3, null, null, null)],
            "Sorcerer" => [new(1, 4, 2, null, null), new(2, 4, 3, null, null)],
            "Warlock" => [new(1, 2, 2, null, null), new(2, 2, 3, null, 2)],
            _ => [],
        };

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(edition == DndVersion.Edition2014 ? _classes.GetValueOrDefault(className) : null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            IReadOnlyList<CitedOption> list = kind switch
            {
                ChoiceListKind.Feat => [new("feat.alert", "Alert", "PHB p.165")],
                ChoiceListKind.Subclass => [new("sub.champion", "Champion", "PHB"), new("sub.draconic", "Draconic Bloodline", "PHB"),
                    new("sub.devotion", "Oath of Devotion", "PHB")],
                ChoiceListKind.FightingStyle => [new("fs.defense", "Defense", "PHB")],
                ChoiceListKind.Invocation => [new("inv.1", "Agonizing Blast", "PHB"), new("inv.2", "Devil's Sight", "PHB")],
                ChoiceListKind.Cantrip => [.. Enumerable.Range(1, 5).Select(i => new CitedOption($"c{i}", $"Cantrip {i}", "PHB"))],
                ChoiceListKind.Spell => [.. Enumerable.Range(1, 4).Select(i => new CitedOption($"s{spellLevel}-{i}", $"Spell {spellLevel}.{i}", "PHB"))],
                _ => [],
            };
            return Task.FromResult(list);
        }
    }

    private static LevelUpEngine Engine() => new(new FakeClassData(), new LevelUpPlanner());

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static LevelStep Step(int level, string cls, params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Level = level, Class = cls };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return step;
    }

    private static CharacterSheet Practice(AbilityScores scores, params LevelStep[] history)
    {
        var s = new CharacterSheet
        {
            BaseScores = scores,
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        s.LevelHistory.AddRange(history);
        return s;
    }

    [Fact]
    public void Charisma12_SorcererNotOffered_NeedsCharisma13()
    {
        var sheet = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 12 };
        sheet.SetSingleClass("Fighter", "Champion", 3);

        var options = Engine().ClassOptions(sheet, DndVersion.Edition2014);

        var sorcerer = options.Single(o => o.Class == "Sorcerer");
        sorcerer.Allowed.Should().BeFalse();
        sorcerer.Reason.Should().Be("needs Charisma 13");
        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue();
        options.Single(o => o.Class == "Rogue").Allowed.Should().BeFalse();
    }

    [Fact]
    public void Multiclass2014_RequiresCurrentClassPrereq()
    {
        var sheet = new CharacterSheet { Strength = 12, Dexterity = 14, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        sheet.SetSingleClass("Barbarian", "", 3);

        var rogue = Engine().ClassOptions(sheet, DndVersion.Edition2014).Single(o => o.Class == "Rogue");

        rogue.Allowed.Should().BeFalse();
        rogue.Reason.Should().Contain("Strength 13").And.Contain("Barbarian");
    }

    private static CharacterSheet Paladin6Sorcerer2() => Practice(new AbilityScores(15, 10, 14, 10, 10, 13),
        Step(1, "Paladin", ("skills", "Athletics,Insight")),
        Step(2, "Paladin", ("fightingStyle", "Defense")),
        Step(3, "Paladin", ("subclass", "Oath of Devotion")),
        Step(4, "Paladin", ("asi", "STR+2")),
        Step(5, "Paladin"),
        Step(6, "Paladin"),
        Step(7, "Sorcerer", ("subclass", "Draconic Bloodline"), ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3,Cantrip 4"), ("spells", "Spell 1.1,Spell 1.2")),
        Step(8, "Sorcerer", ("spells", "Spell 1.3")));

    [Fact]
    public async Task RemovePaladin6Sorcerer2_ToPaladin_IsPaladin8_SorcererSpellsDropped_PaladinChoicesKept()
    {
        var engine = Engine();
        var before = await engine.ReplayAsync(Paladin6Sorcerer2(), DndVersion.Edition2014, Ct);
        before.Dropped.Should().BeEmpty();
        before.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Paladin", 6), ("Sorcerer", 2));
        before.Sheet.SpellsKnown.Should().Contain("Spell 1.3");

        var result = await engine.RemoveClassAsync(Paladin6Sorcerer2(), "Sorcerer", "Paladin", DndVersion.Edition2014, Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Paladin", 8));
        result.Sheet.SpellsKnown.Should().BeEmpty();
        result.Dropped.Where(d => d.Key is "cantrips" or "spells").Should().NotBeEmpty()
            .And.OnlyContain(d => d.Reason == "Sorcerer level removed");
        result.Dropped.Should().Contain(d => d.Level == 7 && d.Key == "subclass");
        // Every Paladin pick survives: skills, fighting style, oath, and the +2 Strength.
        result.Sheet.SkillProficiencies.Should().Contain(["Athletics", "Insight"]);
        result.Sheet.Features.Should().Contain(f => f.Name == "Defense");
        result.Sheet.Features.Should().Contain(f => f.Name == "Oath of Devotion");
        result.Sheet.Strength.Should().Be(17);
        // The new Paladin 8 owes an ability score improvement.
        result.Pending.Should().Contain(new PendingChoice(8, "asi"));
        result.Sheet.LevelHistory.Select(s => (s.Level, s.ClassLevel)).Should()
            .Equal(Enumerable.Range(1, 8).Select(i => (i, i)));
    }

    [Fact]
    public async Task ChangeLevel4ToWarlock_AsiDroppedAndInvocationsPending()
    {
        var sheet = Practice(new AbilityScores(15, 10, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Fighter"),
            Step(3, "Fighter", ("subclass", "Champion")),
            Step(4, "Fighter", ("asi", "STR+2")),
            Step(5, "Warlock"));

        var result = await Engine().ChangeStepClassAsync(sheet, 4, "Warlock", DndVersion.Edition2014, Ct);

        result.Dropped.Should().Contain(new DroppedChoice(4, "asi", "STR+2", "Fighter level removed"));
        result.Pending.Should().Contain(new PendingChoice(5, "invocations"));
        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 3), ("Warlock", 2));
        result.Sheet.Strength.Should().Be(15);
        // Charisma 10 does not meet Warlock's prerequisite: a warning, the level stays.
        result.Warnings.Should().Contain(w => w.Contains("Warlock") && w.Contains("prerequisites") && w.Contains("Charisma 13"));
        // The input sheet is never touched.
        sheet.LevelHistory[3].Class.Should().Be("Fighter");
    }

    [Fact]
    public async Task TwoFullCasters_UseCombinedSlots()
    {
        var sheet = Practice(new AbilityScores(10, 10, 14, 13, 13, 10),
            Step(1, "Wizard"), Step(2, "Wizard"), Step(3, "Wizard"), Step(4, "Cleric"), Step(5, "Cleric"));

        var result = await Engine().ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        // Caster level 3 + 2 = 5: 4 / 3 / 2 slots (PHB multiclass spellcaster table).
        result.Sheet.SpellSlots.Take(3).Should().Equal(4, 3, 2);
        result.Sheet.SpellSlots.Skip(3).Should().OnlyContain(n => n == 0);
        result.Warnings.Should().NotContain(w => w.Contains("prerequisites"));
        // The second class only brings the reduced multiclass proficiencies.
        result.Sheet.ArmorProficiencies.Should().BeEquivalentTo("Light armor", "Medium armor", "Shields");
    }

    [Fact]
    public async Task BaselineLevels_NotEditable()
    {
        var start = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 13 };
        start.SetSingleClass("Fighter", "Champion", 5);
        var sheet = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(start))!;
        sheet.Baseline = start;
        sheet.LevelHistory.Add(Step(6, "Fighter"));
        var engine = Engine();

        var baseline = async () => await engine.ChangeStepClassAsync(sheet, 3, "Wizard", DndVersion.Edition2014, Ct);
        var removeAll = async () => await engine.RemoveClassAsync(sheet, "Fighter", "Rogue", DndVersion.Edition2014, Ct);
        var unknown = async () => await engine.ChangeStepClassAsync(sheet, 6, "Artificer", DndVersion.Edition2014, Ct);

        await baseline.Should().ThrowAsync<ArgumentException>().WithMessage("*Level 3*");
        await removeAll.Should().ThrowAsync<ArgumentException>().WithMessage("*Fighter can't be removed*");
        await unknown.Should().ThrowAsync<ArgumentException>().WithMessage("*not in the 2014 books on file*");
        // The step the app did take can change.
        var ok = await engine.ChangeStepClassAsync(sheet, 6, "Rogue", DndVersion.Edition2014, Ct);
        ok.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Fighter", 5), ("Rogue", 1));
    }
}

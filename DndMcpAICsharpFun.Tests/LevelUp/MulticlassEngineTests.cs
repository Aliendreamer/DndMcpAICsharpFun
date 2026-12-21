using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Resolution;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class MulticlassEngineTests
{
    /// <summary>Class fields from the real 2014 canonical book; progression rows are hand-written.</summary>
    internal sealed class FakeClassData : IClassDataSource
    {
        private static readonly string[] Names = ["Fighter", "Wizard", "Sorcerer", "Cleric", "Paladin", "Warlock", "Rogue", "Bard", "Barbarian", "Monk"];
        private readonly Dictionary<(string, DndVersion), ClassData> _classes = [];

        /// <param name="withoutRules">A class whose multiclass fields are left out, like a class the books don't carry them for.</param>
        public FakeClassData(string? withoutRules = null)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
            foreach (var (book, edition) in new[] { ("phb14", DndVersion.Edition2014), ("phb24", DndVersion.Edition2024) })
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "books", "canonical", $"{book}.json")));
                foreach (var e in doc.RootElement.GetProperty("entities").EnumerateArray())
                {
                    if (e.GetProperty("type").GetString() != "Class") continue;
                    var name = e.GetProperty("name").GetString()!;
                    if (!Names.Contains(name)) continue;
                    var fields = e.GetProperty("fields").Deserialize<ClassFields>()!;
                    // The multiclass rules exactly as 5etools has them (what the field-fill puts on the canonical class).
                    var rules = name == withoutRules ? null : MulticlassFixtures.Fields(name, edition);
                    fields = fields with { Multiclassing = rules?.Multiclassing, PrimaryAbility = rules?.PrimaryAbility };
                    _classes[(name, edition)] = new ClassData(name, edition, fields, Table(name));
                }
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
            Task.FromResult(_classes.GetValueOrDefault((className, edition)));

        /// <summary>Subclasses on file, by name; empty = none.</summary>
        public Dictionary<string, SubclassFields> Subclasses { get; } = [];

        /// <summary>Option lists that replace the built-in ones of a kind.</summary>
        public Dictionary<ChoiceListKind, IReadOnlyList<CitedOption>> Options { get; } = [];

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(Subclasses.GetValueOrDefault(subclass));

        /// <summary>The books' hand-added hpPerLevel fields, by (type, name); empty = none on file.</summary>
        public Dictionary<(DndMcpAICsharpFun.Domain.Entities.EntityType, string), HpPerLevel> HpBonuses { get; } = [];

        public Task<HpPerLevel?> GetHpPerLevelAsync(
            DndMcpAICsharpFun.Domain.Entities.EntityType type, string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(HpBonuses.GetValueOrDefault((type, name)));

        /// <summary>Magic items on file, by (edition, name); an item missing from an edition is looked up in the other one.</summary>
        public Dictionary<(DndVersion, string), MagicItemBonuses> MagicItems { get; } = [];

        public Task<MagicItemBonuses?> GetMagicItemAsync(string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(MagicItems.GetValueOrDefault((edition, name.Trim())));

        /// <summary>The advancement table per edition; an edition without an entry has no table on file.</summary>
        public Dictionary<DndVersion, IReadOnlyDictionary<int, int>> Advancement { get; } = [];

        public Task<IReadOnlyDictionary<int, int>?> GetAdvancementAsync(DndVersion edition, CancellationToken ct) =>
            Task.FromResult(Advancement.GetValueOrDefault(edition));

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            IReadOnlyList<CitedOption> list = kind switch
            {
                ChoiceListKind.Feat => [new("feat.alert", "Alert", "PHB p.165"), new("feat.tough", "Tough", "PHB p.170")],
                ChoiceListKind.Subclass => [new("sub.champion", "Champion", "PHB"), new("sub.draconic", "Draconic Bloodline", "PHB"),
                    new("sub.ek", "Eldritch Knight", "PHB"),
                    new("sub.devotion", "Oath of Devotion", "PHB")],
                ChoiceListKind.FightingStyle => [new("fs.defense", "Defense", "PHB")],
                ChoiceListKind.Invocation => [new("inv.1", "Agonizing Blast", "PHB"), new("inv.2", "Devil's Sight", "PHB")],
                ChoiceListKind.Cantrip => [.. Enumerable.Range(1, 5).Select(i => new CitedOption($"c{i}", $"Cantrip {i}", "PHB"))],
                ChoiceListKind.Spell => [.. Enumerable.Range(1, 4).Select(i => new CitedOption($"s{spellLevel}-{i}", $"Spell {spellLevel}.{i}", "PHB"))],
                _ => [],
            };
            return Task.FromResult(Options.GetValueOrDefault(kind) ?? list);
        }
    }

    private static LevelUpEngine Engine(string? withoutRules = null) => new(new FakeClassData(withoutRules), new LevelUpPlanner());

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
    public async Task Charisma12_SorcererNotOffered_NeedsCharisma13()
    {
        var sheet = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 12 };
        sheet.SetSingleClass("Fighter", "Champion", 3);

        var options = await Engine().ClassOptionsAsync(sheet, DndVersion.Edition2014, Ct);

        var sorcerer = options.Single(o => o.Class == "Sorcerer");
        sorcerer.Allowed.Should().BeFalse();
        sorcerer.Reason.Should().Be("needs Charisma 13");
        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue();
        options.Single(o => o.Class == "Rogue").Allowed.Should().BeFalse();
    }

    [Fact]
    public async Task Multiclass2014_RequiresCurrentClassPrereq()
    {
        var sheet = new CharacterSheet { Strength = 12, Dexterity = 14, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        sheet.SetSingleClass("Barbarian", "", 3);

        var rogue = (await Engine().ClassOptionsAsync(sheet, DndVersion.Edition2014, Ct)).Single(o => o.Class == "Rogue");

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
        var sheet = Practice(new AbilityScores(15, 10, 14, 10, 10, 13),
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
        result.Warnings.Should().NotContain(w => w.Contains("prerequisites"));
        // The input sheet is never touched.
        sheet.LevelHistory[3].Class.Should().Be("Fighter");
    }

    [Fact]
    public async Task ChangeAndRemove_ToAClassWhosePrerequisitesFail_AreRefusedWithTheReason()
    {
        var engine = Engine();
        var sheet = Practice(new AbilityScores(15, 10, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Fighter"), Step(3, "Fighter"));

        // Charisma 10: Warlock is closed at level 3, judged on the hero as it stood before that level.
        var change = async () => await engine.ChangeStepClassAsync(sheet, 3, "Warlock", DndVersion.Edition2014, Ct);
        await change.Should().ThrowAsync<ArgumentException>().WithMessage("*Warlock*level 3*needs Charisma 13*");
        var options = await engine.ClassOptionsAtAsync(sheet, 3, DndVersion.Edition2014, Ct);
        options.Single(o => o.Class == "Warlock").Allowed.Should().BeFalse();
        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue();

        var withSecond = Practice(new AbilityScores(15, 10, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Fighter"), Step(3, "Fighter"), Step(4, "Rogue"));
        // Wizard needs Intelligence 13 (the hero has 10): the reassign target is checked at the first removed level.
        var remove = async () => await engine.RemoveClassAsync(withSecond, "Rogue", "Wizard", DndVersion.Edition2014, Ct);
        await remove.Should().ThrowAsync<ArgumentException>().WithMessage("*Wizard*level 4*Intelligence 13*");
        // A class the hero already had before the step is never re-checked.
        var same = await engine.ChangeStepClassAsync(sheet, 3, "Fighter", DndVersion.Edition2014, Ct);
        same.Sheet.Classes.Should().ContainSingle().Which.Level.Should().Be(3);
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

    private static async Task<CharacterSheet> Fighter1Async(LevelUpEngine engine, AbilityScores scores)
    {
        var start = Practice(scores);
        var made = await engine.ApplyStepAsync(start,
            Step(0, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), DndVersion.Edition2014, Ct);
        return made.Sheet;
    }

    /// <summary>A step answering every due choice of the plan (first options), with the given overrides.</summary>
    private static async Task<LevelStep> AnsweredAsync(
        LevelUpEngine engine, CharacterSheet sheet, string cls, params (string Key, string Value)[] overrides)
    {
        var plan = await engine.PlanStepAsync(sheet, cls, DndVersion.Edition2014, Ct);
        var step = new LevelStep { Class = cls };
        foreach (var c in plan.Choices)
            step.Choices[c.Key] = c.Key == "expertise" ? "Athletics,Perception"
                : string.Join(",", c.Options.Take(c.Count).Select(o => o.Name).DefaultIfEmpty("Typed pick"));
        foreach (var (k, v) in overrides) step.Choices[k] = v;
        return step;
    }

    [Fact]
    public async Task MulticlassIntoRogue_SkillPickFromTheBook_RequiredAndValidated()
    {
        var engine = Engine();
        var fighter = await Fighter1Async(engine, new AbilityScores(15, 13, 14, 10, 10, 10));

        var plan = await engine.PlanStepAsync(fighter, "Rogue", DndVersion.Edition2014, Ct);
        var pick = plan.Choices.Single(c => c.Key == "multiclassSkills");
        pick.Count.Should().Be(1);
        pick.Options.Select(o => o.Name).Should().Contain(["Stealth", "Acrobatics"]).And.HaveCount(11);
        pick.Taken.Should().Contain("Athletics");
        // Thieves' tools are fixed, so no tool pick.
        plan.Choices.Should().NotContain(c => c.Key == "multiclassTools");

        // Unanswered: the replay lists it as pending.
        var pending = await engine.ReplayAsync(Practice(new AbilityScores(15, 13, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), Step(2, "Rogue")),
            DndVersion.Edition2014, Ct);
        pending.Pending.Should().Contain(new PendingChoice(2, "multiclassSkills"));

        var ok = await engine.ApplyStepAsync(fighter, await AnsweredAsync(engine, fighter, "Rogue", ("multiclassSkills", "Stealth")), DndVersion.Edition2014, Ct);
        ok.Sheet.SkillProficiencies.Should().Contain("Stealth");
        ok.Sheet.ToolProficiencies.Should().Contain("Thieves' Tools");
        ok.Sheet.ArmorProficiencies.Should().Contain("Light armor");
        ok.Pending.Should().BeEmpty();

        // Server-side checks: a skill the hero has, one the class does not offer, the wrong number, none at all.
        var owned = async () => await engine.ApplyStepAsync(fighter, await AnsweredAsync(engine, fighter, "Rogue", ("multiclassSkills", "Athletics")), DndVersion.Edition2014, Ct);
        var foreign = async () => await engine.ApplyStepAsync(fighter, await AnsweredAsync(engine, fighter, "Rogue", ("multiclassSkills", "Arcana")), DndVersion.Edition2014, Ct);
        var tooMany = async () => await engine.ApplyStepAsync(fighter, await AnsweredAsync(engine, fighter, "Rogue", ("multiclassSkills", "Stealth,Acrobatics")), DndVersion.Edition2014, Ct);
        var none = async () => await engine.ApplyStepAsync(fighter, await AnsweredAsync(engine, fighter, "Rogue", ("multiclassSkills", "")), DndVersion.Edition2014, Ct);
        await owned.Should().ThrowAsync<ArgumentException>();
        await foreign.Should().ThrowAsync<ArgumentException>().WithMessage("*Arcana*");
        await tooMany.Should().ThrowAsync<ArgumentException>().WithMessage("*needs 1 pick*");
        await none.Should().ThrowAsync<ArgumentException>().WithMessage("*Missing choice*");
    }

    [Fact]
    public async Task MulticlassIntoBard_InstrumentIsAFreeTextPick()
    {
        var engine = Engine();
        var fighter = await Fighter1Async(engine, new AbilityScores(15, 13, 14, 10, 10, 13));

        var plan = await engine.PlanStepAsync(fighter, "Bard", DndVersion.Edition2014, Ct);
        var tools = plan.Choices.Single(c => c.Key == "multiclassTools");
        tools.FreeText.Should().BeTrue();
        tools.Count.Should().Be(1);
        tools.Options.Should().BeEmpty();
        plan.Choices.Should().Contain(c => c.Key == "multiclassSkills");

        var ok = await engine.ApplyStepAsync(fighter,
            await AnsweredAsync(engine, fighter, "Bard", ("multiclassTools", "Lute"), ("multiclassSkills", "Stealth")), DndVersion.Edition2014, Ct);
        ok.Sheet.ToolProficiencies.Should().Contain("Lute");
        ok.Sheet.SkillProficiencies.Should().Contain("Stealth");

        var two = async () => await engine.ApplyStepAsync(fighter,
            await AnsweredAsync(engine, fighter, "Bard", ("multiclassTools", "Lute,Flute"), ("multiclassSkills", "Stealth")), DndVersion.Edition2014, Ct);
        await two.Should().ThrowAsync<ArgumentException>().WithMessage("*needs 1 pick*");
    }

    [Fact]
    public async Task ClassWithoutRulesInTheBooks_IsClosedAndWarned()
    {
        var engine = Engine(withoutRules: "Rogue");
        var sheet = Practice(new AbilityScores(15, 18, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), Step(2, "Rogue", ("multiclassSkills", "Stealth")));

        var replay = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);
        replay.Warnings.Should().Contain(w => w.Contains("rules for Rogue aren't in the books on file"));

        var options = await engine.ClassOptionsAsync(replay.Sheet, DndVersion.Edition2014, Ct);
        options.Single(o => o.Class == "Rogue").Allowed.Should().BeTrue("the hero already has Rogue");
        var fighterOnly = await engine.ClassOptionsAsync(
            (await Fighter1Async(engine, new AbilityScores(15, 18, 14, 10, 10, 10))), DndVersion.Edition2014, Ct);
        var closed = fighterOnly.Single(o => o.Class == "Rogue");
        closed.Allowed.Should().BeFalse();
        closed.Reason.Should().Contain("aren't in the books on file");
    }

    /// <summary>Level steps of one class with no answers (replay lists the due choices as pending).</summary>
    private static IEnumerable<LevelStep> Levels(string cls, int count, ref int level)
    {
        var steps = new List<LevelStep>();
        for (var i = 0; i < count; i++) steps.Add(Step(level++, cls));
        return steps;
    }

    private static async Task<ReplayResult> ReplayMixAsync(
        DndVersion edition, AbilityScores scores, params (string Class, int Count)[] mix)
    {
        var level = 1;
        var steps = mix.SelectMany(m => Levels(m.Class, m.Count, ref level)).ToArray();
        return await Engine().ReplayAsync(Practice(scores, steps), edition, Ct);
    }

    [Fact]
    public async Task Paladin5Sorcerer3_2014_CombinedCasterLevel5()
    {
        // 2014: half of Paladin 5 rounds down (2) + Sorcerer 3 = caster level 5 -> 4/3/2.
        var result = await ReplayMixAsync(DndVersion.Edition2014, new AbilityScores(13, 10, 14, 10, 10, 13), ("Paladin", 5), ("Sorcerer", 3));

        result.Sheet.SpellSlots.Take(4).Should().Equal(4, 3, 2, 0);
        result.Warnings.Should().NotContain(w => w.Contains("prerequisites"));
    }

    [Fact]
    public async Task Paladin5Sorcerer3_2024_PaladinRoundsUp_CasterLevel6()
    {
        // 2024: half of Paladin 5 rounds up (3) + Sorcerer 3 = caster level 6 -> 4/3/3.
        var result = await ReplayMixAsync(DndVersion.Edition2024, new AbilityScores(13, 10, 14, 10, 10, 13), ("Paladin", 5), ("Sorcerer", 3));

        result.Sheet.SpellSlots.Take(4).Should().Equal(4, 3, 3, 0);
    }

    [Fact]
    public async Task EldritchKnight3Wizard1_ThirdCasterPlusFullCaster_CasterLevel2()
    {
        var level = 1;
        var steps = new List<LevelStep>
        {
            Step(level++, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(level++, "Fighter"),
            Step(level++, "Fighter", ("subclass", "Eldritch Knight")),
            Step(level++, "Wizard"),
        };

        var result = await Engine().ReplayAsync(Practice(new AbilityScores(13, 10, 14, 13, 10, 10), [.. steps]), DndVersion.Edition2014, Ct);

        result.Sheet.Classes.Single(c => c.Class == "Fighter").Subclass.Should().Be("Eldritch Knight");
        // Fighter 3 as an Eldritch Knight is caster level 1, Wizard 1 adds 1: caster level 2 -> three 1st-level slots.
        result.Sheet.SpellSlots.Take(3).Should().Equal(3, 0, 0);
    }

    [Fact]
    public async Task Warlock2Sorcerer3_PactSlotsAreAddedToTheSorcererSlots()
    {
        var result = await ReplayMixAsync(DndVersion.Edition2014, new AbilityScores(10, 10, 14, 10, 10, 13), ("Warlock", 2), ("Sorcerer", 3));

        // Sorcerer 3 alone is 4/2; the Warlock's two pact slots (1st level) are added into the same array
        // (existing behaviour: there is no separate pact field).
        result.Sheet.SpellSlots.Take(3).Should().Equal(6, 2, 0);
    }

    [Fact]
    public async Task Edition2024_ClassOptions_ReadPrimaryAbility()
    {
        var engine = Engine();
        var rogueDex14 = new CharacterSheet { Strength = 10, Dexterity = 14, Constitution = 12, Intelligence = 10, Wisdom = 8, Charisma = 10 };
        rogueDex14.SetSingleClass("Rogue", "", 3);

        var options = await engine.ClassOptionsAsync(rogueDex14, DndVersion.Edition2024, Ct);

        options.Single(o => o.Class == "Fighter").Allowed.Should().BeTrue("Fighter takes Strength 13 or Dexterity 13");
        var monk = options.Single(o => o.Class == "Monk");
        monk.Allowed.Should().BeFalse();
        monk.Reason.Should().Be("needs Dexterity 13 and Wisdom 13");
        options.Should().NotContain(o => o.Class == "Artificer");

        rogueDex14.Wisdom = 13;
        (await engine.ClassOptionsAsync(rogueDex14, DndVersion.Edition2024, Ct)).Single(o => o.Class == "Monk").Allowed.Should().BeTrue();
    }

    [Fact]
    public async Task RemovingTheFirstClass_TheOldSecondClassBecomesLevel1_AndGetsTheMaxHitDie()
    {
        // Rule (PHB: the hero's first level takes the full hit die): replay gives the max die + CON to whichever
        // class holds hero level 1, and the average (faces/2 + 1) + CON to every other level.
        var scores = new AbilityScores(15, 10, 14, 13, 10, 10);
        var sheet = Practice(scores,
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), Step(2, "Fighter"),
            Step(3, "Wizard"), Step(4, "Wizard"));
        var engine = Engine();
        var before = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);
        before.Sheet.MaxHitPoints.Should().Be(10 + 2 + (5 + 1 + 2) + 2 * (3 + 1 + 2));   // d10 first level, d6 later

        var result = await engine.RemoveClassAsync(sheet, "Fighter", "Wizard", DndVersion.Edition2014, Ct);

        result.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Wizard", 4));
        result.Sheet.MaxHitPoints.Should().Be((6 + 2) + 3 * (3 + 1 + 2));                // d6 max at level 1, then three averages
        result.Dropped.Should().Contain(d => d.Key == "fightingStyle" && d.Reason == "Fighter level removed");
    }

    [Fact]
    public async Task RemovingASecondClass_DropsItsMulticlassProficiencies()
    {
        var sheet = Practice(new AbilityScores(15, 10, 14, 13, 10, 10), Step(1, "Wizard"), Step(2, "Wizard"), Step(3, "Fighter"));
        var engine = Engine();
        var before = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);
        before.Sheet.ArmorProficiencies.Should().Contain(["Light armor", "Medium armor", "Shields"]);
        before.Sheet.WeaponProficiencies.Should().Contain("Martial weapons");

        var result = await engine.RemoveClassAsync(sheet, "Fighter", "Wizard", DndVersion.Edition2014, Ct);

        result.Sheet.ArmorProficiencies.Should().BeEmpty();
        result.Sheet.WeaponProficiencies.Should().NotContain("Martial weapons");
    }

    [Fact]
    public async Task ReplayTwice_GivesTheIdenticalSheet()
    {
        var engine = Engine();
        var removed = await engine.RemoveClassAsync(Paladin6Sorcerer2(), "Sorcerer", "Paladin", DndVersion.Edition2014, Ct);

        var again = await engine.ReplayAsync(removed.Sheet, DndVersion.Edition2014, Ct);
        var thrice = await engine.ReplayAsync(again.Sheet, DndVersion.Edition2014, Ct);

        JsonSerializer.Serialize(again.Sheet).Should().Be(JsonSerializer.Serialize(removed.Sheet));
        JsonSerializer.Serialize(thrice.Sheet).Should().Be(JsonSerializer.Serialize(removed.Sheet));
        removed.Dropped.Should().NotBeEmpty();   // the edit reports them once ...
        again.Dropped.Should().BeEmpty();        // ... and a later replay does not
        thrice.Dropped.Should().BeEmpty();
        again.Pending.Should().Equal(removed.Pending);
    }

    [Fact]
    public async Task DroppedAnswers_AreListedOnceAndForgotten_SoReAddingTheClassStartsFresh()
    {
        var engine = Engine();
        var removed = await engine.RemoveClassAsync(Paladin6Sorcerer2(), "Sorcerer", "Paladin", DndVersion.Edition2014, Ct);
        removed.Dropped.Select(d => d.Key).Should().Contain(["subclass", "cantrips", "spells"]);
        removed.Sheet.LevelHistory.Single(s => s.Level == 7).Choices.Should().BeEmpty();
        removed.Sheet.LevelHistory.Single(s => s.Level == 8).Choices.Should().BeEmpty();

        // The next level (a plain step) and a plain replay report nothing.
        var next = await engine.ApplyStepAsync(removed.Sheet, Step(0, "Paladin"), DndVersion.Edition2014, Ct);
        next.Dropped.Should().BeEmpty();
        (await engine.ReplayAsync(removed.Sheet, DndVersion.Edition2014, Ct)).Dropped.Should().BeEmpty();

        // Taking Sorcerer again at level 8 does not bring the old Sorcerer answers back.
        var back = await engine.ChangeStepClassAsync(removed.Sheet, 8, "Sorcerer", DndVersion.Edition2014, Ct);
        back.Sheet.Classes.Select(c => (c.Class, c.Level)).Should().Equal(("Paladin", 7), ("Sorcerer", 1));
        back.Sheet.SpellsKnown.Should().BeEmpty();
        back.Pending.Select(p => (p.Level, p.Key)).Should().Contain([(8, "subclass"), (8, "cantrips"), (8, "spells")]);
        back.Dropped.Should().BeEmpty();
    }

    [Fact]
    public async Task Forgetting_RemovesOnlyTheDroppedValue_NotTheValidPicks()
    {
        var sheet = Practice(new AbilityScores(15, 13, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            // Arcana is not one of the Rogue's multiclass skills; Stealth is.
            Step(2, "Rogue", ("multiclassSkills", "Stealth,Arcana"), ("expertise", "Athletics,Perception")),
            Step(3, "Fighter"));

        var result = await Engine().ChangeStepClassAsync(sheet, 3, "Fighter", DndVersion.Edition2014, Ct);

        result.Dropped.Should().Contain(d => d.Level == 2 && d.Key == "multiclassSkills" && d.Value == "Arcana");
        result.Sheet.LevelHistory.Single(s => s.Level == 2).Choices["multiclassSkills"].Should().Be("Stealth");
        result.Sheet.SkillProficiencies.Should().Contain("Stealth");
        // Nothing valid left: the key goes, and the answer is pending again.
        var none = await Engine().ChangeStepClassAsync(Practice(new AbilityScores(15, 13, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Rogue", ("multiclassSkills", "Arcana"), ("expertise", "Athletics,Perception")), Step(3, "Fighter")),
            3, "Fighter", DndVersion.Edition2014, Ct);
        none.Sheet.LevelHistory.Single(s => s.Level == 2).Choices.Should().NotContainKey("multiclassSkills");
        (await Engine().ReplayAsync(none.Sheet, DndVersion.Edition2014, Ct)).Pending.Should().Contain(new PendingChoice(2, "multiclassSkills"));
    }

    [Fact]
    public async Task Forgetting_ADroppedSwapOut_AlsoForgetsItsSwapIn()
    {
        var sheet = Practice(new AbilityScores(10, 10, 14, 10, 10, 13),
            Step(1, "Sorcerer"),
            Step(2, "Sorcerer", ("swapOut", "Not A Known Spell"), ("swapIn", "Spell 1.4")));

        var result = await Engine().ChangeStepClassAsync(sheet, 1, "Sorcerer", DndVersion.Edition2014, Ct);

        result.Dropped.Should().Contain(d => d.Level == 2 && d.Key == "swapOut");
        var kept = result.Sheet.LevelHistory.Single(s => s.Level == 2).Choices;
        kept.Should().NotContainKey("swapOut").And.NotContainKey("swapIn");
        (await Engine().ReplayAsync(result.Sheet, DndVersion.Edition2014, Ct)).Dropped.Should().BeEmpty();
    }

    [Fact]
    public async Task BaselineLevels_NotEditable()
    {
        var start = new CharacterSheet { Strength = 15, Dexterity = 13, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 13 };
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

    [Fact]
    public async Task PendingStep_PlansOnlyWhatIsOwed_AndAnsweringItClearsIt()
    {
        var engine = Engine();
        var sheet = Practice(new AbilityScores(15, 13, 14, 10, 10, 10),
            Step(1, "Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            Step(2, "Rogue"), Step(3, "Fighter"));

        var plan = await engine.PlanExistingStepAsync(sheet, 2, DndVersion.Edition2014, Ct);
        plan.Choices.Select(c => c.Key).Should().Contain("multiclassSkills");
        plan.Choices.Should().OnlyContain(c => c.Key != "skills");

        var ok = await engine.AnswerStepAsync(sheet, 2,
            new Dictionary<string, string> { ["multiclassSkills"] = "Stealth", ["expertise"] = "Athletics,Perception" }, DndVersion.Edition2014, Ct);
        ok.Sheet.SkillProficiencies.Should().Contain("Stealth");
        ok.Pending.Should().NotContain(p => p.Level == 2 && p.Key == "multiclassSkills");
        // The input sheet is never touched.
        sheet.LevelHistory[1].Choices.Should().BeEmpty();

        var missing = async () => await engine.AnswerStepAsync(sheet, 2, new Dictionary<string, string>(), DndVersion.Edition2014, Ct);
        var refused = async () => await engine.AnswerStepAsync(sheet, 2,
            new Dictionary<string, string> { ["multiclassSkills"] = "Arcana", ["expertise"] = "Athletics,Perception" }, DndVersion.Edition2014, Ct);
        var unknown = async () => await engine.PlanExistingStepAsync(sheet, 9, DndVersion.Edition2014, Ct);
        await missing.Should().ThrowAsync<ArgumentException>().WithMessage("*Missing choice*");
        await refused.Should().ThrowAsync<ArgumentException>().WithMessage("*Arcana*");
        await unknown.Should().ThrowAsync<ArgumentException>().WithMessage("*Level 9*");
    }
}

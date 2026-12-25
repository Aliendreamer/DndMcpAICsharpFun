using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class LevelUpEngineTests
{
    /// <summary>Class fields come from the real canonical books; progression rows are hand-written.</summary>
    private sealed class FakeClassData : IClassDataSource
    {
        private readonly Dictionary<(string, DndVersion), ClassData> _classes = new();

        public FakeClassData()
        {
            Load("phb14", DndVersion.Edition2014);
            Load("phb24", DndVersion.Edition2024);
        }

        private static string Root()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
            return dir?.FullName ?? throw new InvalidOperationException("books/canonical not found");
        }

        private void Load(string book, DndVersion edition)
        {
            foreach (var (name, fields) in CanonicalBooks.ClassesOf(book))
            {
                if (name is not ("Fighter" or "Wizard" or "Sorcerer" or "Rogue" or "Cleric" or "Warlock" or "Monk" or "Bard")) continue;
                _classes[(name, edition)] = new ClassData(name, edition, fields, Table(name, edition));
            }
        }

        private static IReadOnlyList<ProgressionRow> Table(string name, DndVersion edition) => (name, edition) switch
        {
            ("Wizard", DndVersion.Edition2014) => [new(1, 3, null, null, null), new(2, 3, null, null, null)],
            ("Sorcerer", DndVersion.Edition2014) => [new(1, 4, 2, null, null), new(2, 4, 3, null, null)],
            ("Sorcerer", DndVersion.Edition2024) => [new(1, 4, null, 2, null), new(2, 4, null, 4, null)],
            ("Cleric", DndVersion.Edition2014) => [new(1, 3, null, null, null), new(2, 3, null, null, null)],
            ("Fighter", DndVersion.Edition2024) =>
                [new(1, null, null, null, null, 3), new(2, null, null, null, null, 3), new(3, null, null, null, null, 3), new(4, null, null, null, null, 4)],
            _ => [],
        };

        public bool NoClassTables { get; init; }

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            var found = _classes.GetValueOrDefault((className, edition));
            return Task.FromResult(found is null || !NoClassTables
                ? found : found with { Fields = found.Fields with { ClassTableGroups = null } });
        }

        public static readonly Dictionary<(string, DndVersion), SubclassFields> Subclasses = LoadSubclasses();

        // The third-caster subclasses exactly as 5etools has them (class-fighter.json / class-rogue.json). Like the
        // real data source, the entity fields carry no "source": it is set from the entity's book (PHB / XPHB).
        private static Dictionary<(string, DndVersion), SubclassFields> LoadSubclasses()
        {
            var result = new Dictionary<(string, DndVersion), SubclassFields>();
            foreach (var file in new[] { "class-fighter", "class-rogue" })
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "5etools", "class", file + ".json")));
                foreach (var s in doc.RootElement.GetProperty("subclass").EnumerateArray())
                {
                    var name = s.GetProperty("name").GetString()!;
                    var source = s.GetProperty("source").GetString()!;
                    if (name is not ("Eldritch Knight" or "Arcane Trickster") || source is not ("PHB" or "XPHB")) continue;
                    // 5etools also lists a PHB-sourced stub under the 2024 class; only the entry with spell data counts.
                    if (!s.TryGetProperty("cantripProgression", out _)) continue;
                    var node = System.Text.Json.Nodes.JsonNode.Parse(s.GetRawText())!.AsObject();
                    node.Remove("source");
                    var fields = node.Deserialize<SubclassFields>()! with { Source = source };
                    result[(name, source == "PHB" ? DndVersion.Edition2014 : DndVersion.Edition2024)] = fields;
                }
            }
            return result;
        }

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(Subclasses.GetValueOrDefault((subclass, edition)));

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            IReadOnlyList<CitedOption> list = kind switch
            {
                ChoiceListKind.Feat => [new("feat.alert", "Alert", "PHB p.165"), new("feat.lucky", "Lucky", "PHB p.167")],
                ChoiceListKind.EpicBoon => [new("feat.fate", "Boon of Fate", "XPHB p.200")],
                ChoiceListKind.Subclass => [new("sub.champion", "Champion", "PHB p.72"), new("sub.draconic", "Draconic Bloodline", "PHB p.102"),
                    new("sub.ek", "Eldritch Knight", "PHB p.74"), new("sub.at", "Arcane Trickster", "PHB p.97")],
                ChoiceListKind.FightingStyle => [new("fs.defense", "Defense", "PHB p.72")],
                ChoiceListKind.Cantrip => [.. Enumerable.Range(1, 5).Select(i => new CitedOption($"c{i}", $"Cantrip {i}", "PHB"))],
                ChoiceListKind.Spell => [.. Enumerable.Range(1, 4).Select(i => new CitedOption($"s{spellLevel}-{i}", $"Spell {spellLevel}.{i}", "PHB"))],
                _ => [],
            };
            return Task.FromResult(list);
        }
    }

    private static LevelUpEngine Engine() => new(new FakeClassData(), new LevelUpPlanner());

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static CharacterSheet Sheet(string cls, string subclass, int level, int con = 14)
    {
        var s = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = con, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        s.SetSingleClass(cls, subclass, level);
        return s;
    }

    private static CharacterSheet Practice(int con = 14, int conBonus = 0)
    {
        var s = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 10, con, 10, 10, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        if (conBonus != 0) s.Origin.Increases["CON"] = conBonus;
        return s;
    }

    private static LevelStep Step(string cls, params (string Key, string Value)[] choices)
    {
        var step = new LevelStep { Class = cls };
        foreach (var (k, v) in choices) step.Choices[k] = v;
        return step;
    }

    private static async Task<CharacterSheet> Fighter2Async(LevelUpEngine engine, CharacterSheet start)
    {
        var r = await engine.ApplyStepAsync(start, Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            DndVersion.Edition2014, Ct);
        r = await engine.ApplyStepAsync(r.Sheet, Step("Fighter"), DndVersion.Edition2014, Ct);
        return r.Sheet;
    }

    [Fact]
    public async Task RaisingCon_RecomputesHpForAllLevels()
    {
        var engine = Engine();
        var sheet = await Fighter2Async(engine, Practice());
        sheet.MaxHitPoints.Should().Be(20);

        sheet.Origin!.Increases["CON"] = 2; // CON 16, modifier +3
        var replay = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        replay.Sheet.Constitution.Should().Be(16);
        replay.Sheet.MaxHitPoints.Should().Be(13 + 9);
    }

    private static async Task<CharacterSheet> Fighter2WithRollAsync(LevelUpEngine engine, int? level1Roll, int? level2Roll)
    {
        var first = Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense"));
        first.HpRoll = level1Roll;
        var r = await engine.ApplyStepAsync(Practice(), first, DndVersion.Edition2014, Ct);
        var second = Step("Fighter");
        second.HpRoll = level2Roll;
        return (await engine.ApplyStepAsync(r.Sheet, second, DndVersion.Edition2014, Ct)).Sheet;
    }

    [Fact]
    public async Task Hp_uses_the_fixed_value_unless_a_roll_within_the_die_is_given_above_level_1()
    {
        var engine = Engine();
        var r1 = await engine.ApplyStepAsync(Practice(),
            Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), DndVersion.Edition2014, Ct);
        r1.Sheet.MaxHitPoints.Should().Be(12);

        var fixedValue = await Fighter2WithRollAsync(engine, null, null);
        fixedValue.MaxHitPoints.Should().Be(20); // faces/2 + 1 + CON mod = 6 + 2 on top of 12
        fixedValue.LevelHistory[1].HpGain.Should().Be(6);

        var rolledAtTwo = await Fighter2WithRollAsync(engine, null, 9);
        rolledAtTwo.MaxHitPoints.Should().Be(12 + 9 + 2);   // d10 + CON +2 at level 1, then the roll + CON
        rolledAtTwo.LevelHistory[1].HpGain.Should().Be(9);

        var rolledAtOne = await Fighter2WithRollAsync(engine, 1, null);
        rolledAtOne.MaxHitPoints.Should().Be(20);
        rolledAtOne.LevelHistory[0].HpGain.Should().Be(10);

        foreach (var roll in new[] { 0, 11 })
        {
            var step = Step("Fighter");
            step.HpRoll = roll;
            await engine.Invoking(e => e.ApplyStepAsync(r1.Sheet, step, DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
        }
    }

    [Fact]
    public async Task SetHpRoll_RollsALevelOnce_AndKeepsTheBreakdownAddingUp()
    {
        var engine = Engine();
        var sheet = await Fighter2Async(engine, Practice());
        var dice = new List<int>();
        Func<int, int> Roll(int face) => die => { dice.Add(die); return face; };
        async Task<CharacterSheet> SetAsync(CharacterSheet s, Func<int, int>? roll) =>
            (await engine.SetHpRollAsync(s, 2, roll, DndVersion.Edition2014, Ct)).Sheet;

        var rolled = await SetAsync(sheet, Roll(3));
        rolled.MaxHitPoints.Should().Be(12 + 3 + 2);
        rolled.Derived!.Breakdowns["maxHp"].Should().StartWith("Max HP 17 = Fighter d10: 10 (level 1) + 3");

        var cleared = await SetAsync(rolled, null);
        cleared.MaxHitPoints.Should().Be(20);

        (await SetAsync(cleared, Roll(10))).MaxHitPoints.Should().Be(17, "a level is rolled once");
        dice.Should().Equal(10);

        // A hero saved before rolls were kept: its roll is the kept one.
        rolled.LevelHistory[1].HpRolled = null;
        (await SetAsync(await SetAsync(rolled, null), Roll(10))).MaxHitPoints.Should().Be(17);

        // A kept roll that no longer fits the die (the level's class was changed) is rolled again.
        cleared.LevelHistory[1].HpRolled = 12;
        (await SetAsync(cleared, Roll(4))).MaxHitPoints.Should().Be(12 + 4 + 2);

        await engine.Invoking(e => e.SetHpRollAsync(sheet, 1, Roll(5), DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Replay_DoesNotTouchCurrentHpOrEquipment()
    {
        var engine = Engine();
        var sheet = await Fighter2Async(engine, Practice());
        sheet.CurrentHitPoints = 5;
        sheet.Equipment = ["Rope"];
        sheet.WornArmor = new WornArmor { ArmorName = "Chain Mail" };
        var before = JsonSerializer.Serialize(sheet);

        var replay = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        replay.Sheet.CurrentHitPoints.Should().Be(5);
        replay.Sheet.Equipment.Should().Equal("Rope");
        replay.Sheet.ArmorClass.Should().Be(17, "armour class is worked out from the worn armour and the Defense style");
        JsonSerializer.Serialize(sheet).Should().Be(before, "replay never mutates its input");
    }

    [Fact]
    public async Task A_step_that_is_too_high_or_has_a_missing_or_wrong_answer_is_refused()
    {
        var engine = Engine();
        var twenty = Sheet("Fighter", "Champion", 20);
        await engine.Invoking(e => e.PlanStepAsync(twenty, "Fighter", DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
        await engine.Invoking(e => e.ApplyStepAsync(twenty, Step("Fighter"), DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();

        await engine.Invoking(e => e.ApplyStepAsync(Sheet("Fighter", "Champion", 3), Step("Fighter"), DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>().WithMessage("*Ability Score Improvement*");

        var fighter2 = await Fighter2Async(engine, Practice());
        await engine.Invoking(e => e.ApplyStepAsync(fighter2,
                Step("Fighter", ("subclass", "Homebrew Lord")), DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>();

        await engine.Invoking(e => e.ApplyStepAsync(Practice(),
                Step("Wizard", ("skills", "Arcana,History"), ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3"), ("spells", "Spell 1.1,Spell 1.2")),
                DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>().WithMessage("*spells*");

        // Expertise must be a chosen skill.
        await engine.Invoking(e => e.ApplyStepAsync(Practice(),
                Step("Rogue", ("skills", "Stealth,Acrobatics,Insight,Perception"), ("expertise", "Athletics,Stealth")),
                DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>();

        // A replay needs a starting point.
        var orphan = new CharacterSheet();
        orphan.LevelHistory.Add(Step("Fighter"));
        await engine.Invoking(e => e.ReplayAsync(orphan, DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task UnknownClass_NoteAndNoOptions()
    {
        var engine = Engine();
        var plan = await engine.PlanStepAsync(Practice(), "Artificer", DndVersion.Edition2024, Ct);

        plan.Choices.Should().BeEmpty();
        plan.Notes.Should().ContainSingle().Which.Should().Contain("not in the 2024 books on file");

        var applied = await engine.ApplyStepAsync(Practice(), Step("Artificer"), DndVersion.Edition2024, Ct);
        applied.Warnings.Should().Contain(w => w.Contains("not in the 2024 books"));

        var sheet = Practice();
        sheet.LevelHistory.Add(Step("Artificer"));
        var replayed = await engine.ReplayAsync(sheet, DndVersion.Edition2024, Ct);
        replayed.Warnings.Should().Contain(w => w.Contains("not in the 2024 books"));
        replayed.Sheet.MaxHitPoints.Should().Be(0);
    }

    [Fact]
    public async Task Replay_PracticeHero_AlwaysWorksOutSpeedInitiativeAc()
    {
        var engine = Engine();
        var origin = Practice();
        origin.Origin!.Speed = 35;
        var first = (await engine.ApplyStepAsync(origin, Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")),
            DndVersion.Edition2014, Ct)).Sheet;

        first.Speed.Should().Be(35);
        first.Initiative.Should().Be(0);   // DEX 10
        first.ArmorClass.Should().Be(10);

        first.ArmorClass = 3;              // a typed value is replaced by the worked-out one
        first.WornArmor = new WornArmor { ArmorName = "Plate" };
        var second = (await engine.ApplyStepAsync(first, Step("Fighter"), DndVersion.Edition2014, Ct)).Sheet;

        second.ArmorClass.Should().Be(19); // Plate and the Defense style
        second.Speed.Should().Be(35);
    }

    [Fact]
    public async Task Replay_CountsTheFeaturesAndFeats_ThatChangeArmorClassSpeedAndInitiative()
    {
        static CharacterSheet Hero(string cls, int levels, string armor = "", bool shield = false, string? feat = null,
            params (string Key, string Value)[] first)
        {
            var s = Practice();
            s.Origin!.OriginFeat = feat;
            s.WornArmor = new WornArmor { ArmorName = armor, Shield = shield };
            for (var i = 0; i < levels; i++) s.LevelHistory.Add(Step(cls, i == 0 ? first : []));
            return s;
        }
        const DndVersion E14 = DndVersion.Edition2014, E24 = DndVersion.Edition2024;
        var defense = ("fightingStyle", "Defense");
        // Dexterity 10, Human speed 30.
        var rows = new (string Name, CharacterSheet Sheet, DndVersion Edition, bool Tables, int Ac, int Speed, int Initiative, string? Named)[]
        {
            ("monk", Hero("Monk", 6), E14, true, 10, 45, 0, "Unarmored Movement"),
            ("2024 monk", Hero("Monk", 2), E24, true, 10, 40, 0, "Unarmored Movement"),
            ("monk in armour", Hero("Monk", 6, armor: "Leather"), E14, true, 11, 30, 0, null),
            ("monk with only a shield", Hero("Monk", 6, shield: true), E14, true, 12, 30, 0, null),
            ("monk without the class table", Hero("Monk", 6), E14, false, 10, 30, 0, null),
            ("Defense in armour", Hero("Fighter", 1, armor: "Chain Mail", first: defense), E14, true, 17, 30, 0, "Defense"),
            ("Defense with only a shield", Hero("Fighter", 1, shield: true, first: defense), E14, true, 12, 30, 0, null),
            ("2014 Alert", Hero("Fighter", 5, feat: "Alert"), E14, true, 10, 30, 5, "Alert"),
            ("2024 Alert adds the proficiency bonus", Hero("Fighter", 5, feat: "Alert"), E24, true, 10, 30, 3, "Alert"),
            ("2014 Bard before Jack of All Trades", Hero("Bard", 1), E14, true, 10, 30, 0, null),
            ("2014 Bard with Jack of All Trades", Hero("Bard", 2), E14, true, 10, 30, 1, "Jack of All Trades +1"),
            ("2014 Bard with Alert too", Hero("Bard", 5, feat: "Alert"), E14, true, 10, 30, 6, "Jack of All Trades +1 + Alert +5"),
            ("2024 Jack of All Trades is for skills only", Hero("Bard", 2), E24, true, 10, 30, 0, null),
            ("draconic resilience", Hero("Sorcerer", 1, first: ("subclass", "Draconic Bloodline")), E14, true, 13, 30, 0, "Draconic Resilience"),
        };

        using var _ = new AssertionScope();
        foreach (var (name, hero, edition, tables, ac, speed, initiative, named) in rows)
        {
            var engine = new LevelUpEngine(new FakeClassData { NoClassTables = !tables }, new LevelUpPlanner());
            var sheet = (await engine.ReplayAsync(hero, edition, Ct)).Sheet;

            (sheet.ArmorClass, sheet.Speed, sheet.Initiative).Should().Be((ac, speed, initiative), name);
            if (named is not null)
                string.Join(' ', ValueBreakdown.ArmorClassText(sheet), ValueBreakdown.SpeedText(sheet), ValueBreakdown.InitiativeText(sheet))
                    .Should().Contain(named, name);
        }
    }

    [Fact]
    public async Task Replay_BaselineHero_NeverGetsSpeedOrAcFilledIn()
    {
        var baseline = Sheet("Fighter", "Champion", 3);
        baseline.Speed = 0;
        baseline.ArmorClass = 0;
        var hero = new CharacterSheet { Baseline = baseline, Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        hero.Classes = [.. baseline.Classes];

        var r = await Engine().ReplayAsync(hero, DndVersion.Edition2014, Ct);

        r.Sheet.Speed.Should().Be(0);
        r.Sheet.ArmorClass.Should().Be(0);
    }

    [Fact]
    public async Task CampaignBaseline_Fighter5_NextStepIsLevel6_BaselineFeaturesKept()
    {
        var engine = Engine();
        var hero = Sheet("Fighter", "Champion", 5);
        hero.MaxHitPoints = 44;
        hero.Features = [new CharacterFeature { Name = "Extra Attack", Description = "PHB" }];
        hero.Baseline = Sheet("Fighter", "Champion", 5);
        hero.Baseline.MaxHitPoints = 44;
        hero.Baseline.Features = [new CharacterFeature { Name = "Extra Attack", Description = "PHB" }];

        var plan = await engine.PlanStepAsync(hero, "Fighter", DndVersion.Edition2014, Ct);
        plan.Level.Should().Be(6);
        plan.ClassLevel.Should().Be(6);

        var applied = await engine.ApplyStepAsync(hero, Step("Fighter", ("asi", "STR+2")), DndVersion.Edition2014, Ct);

        applied.Sheet.Level.Should().Be(6);
        applied.Sheet.Strength.Should().Be(17);
        applied.Sheet.Features.Select(f => f.Name).Should().Contain("Extra Attack");
        applied.Sheet.MaxHitPoints.Should().Be(44 + 8);
        applied.Sheet.Baseline.Should().NotBeNull();
        applied.Sheet.Baseline!.Baseline.Should().BeNull();
        applied.Sheet.Baseline.LevelHistory.Should().BeEmpty();
        applied.Sheet.LevelHistory.Should().ContainSingle();

        // The baseline is not aliased or changed by the replay, and a replay is idempotent.
        applied.Sheet.Baseline!.Level.Should().Be(5);
        applied.Sheet.Baseline.Classes.Should().ContainSingle().Which.Level.Should().Be(5);
        applied.Sheet.Baseline.Features.Should().ContainSingle();
        applied.Sheet.Baseline.MaxHitPoints.Should().Be(44);

        var again = await engine.ReplayAsync(applied.Sheet, DndVersion.Edition2014, Ct);
        JsonSerializer.Serialize(again.Sheet).Should().Be(JsonSerializer.Serialize(applied.Sheet));

        var practice = await Fighter2Async(engine, Practice());
        var p1 = await engine.ReplayAsync(practice, DndVersion.Edition2014, Ct);
        var p2 = await engine.ReplayAsync(p1.Sheet, DndVersion.Edition2014, Ct);
        JsonSerializer.Serialize(p2.Sheet).Should().Be(JsonSerializer.Serialize(p1.Sheet));
    }

    private static CharacterSheet CampaignFighter5()
    {
        var hero = Sheet("Fighter", "Champion", 5);
        hero.MaxHitPoints = 44;
        hero.Features = [new CharacterFeature { Name = "Extra Attack", Description = "PHB" }];
        hero.Baseline = Sheet("Fighter", "Champion", 5);
        hero.Baseline.MaxHitPoints = 44;
        hero.Baseline.Features = [new CharacterFeature { Name = "Extra Attack", Description = "PHB" }];
        return hero;
    }

    [Fact]
    public async Task OriginGrants_AreSeededAndLanguagesRebuilt()
    {
        var engine = Engine();
        var start = Practice();
        start.Origin!.Skills = ["Insight"];
        start.Origin.Languages = ["Elvish"];
        start.Origin.Tools = ["Dice set"];
        start.Origin.Features = [new CharacterFeature { Name = "Darkvision", Description = "Elf" }];
        start.Languages = ["Stale"];

        var r = await engine.ApplyStepAsync(start,
            Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), DndVersion.Edition2014, Ct);

        r.Sheet.Languages.Should().Equal("Elvish");
        r.Sheet.SkillProficiencies.Should().Contain(["Insight", "Athletics", "Perception"]);
        r.Sheet.ToolProficiencies.Should().Contain("Dice set");
        r.Sheet.Features.Select(f => f.Name).Should().Contain("Darkvision");
    }

    [Fact]
    public async Task ArcaneTrickster2014_MageHandIsGrantedNotPicked_AndNoteIsNotAReplayWarning()
    {
        var engine = Engine();
        var at3 = await engine.PlanStepAsync(Sheet("Rogue", "", 2), "Rogue", DndVersion.Edition2014, Ct, "Arcane Trickster");
        at3.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(2); // the 5etools count excludes Mage Hand, which is granted

        var sheet = Sheet("Rogue", "", 2);
        sheet.Baseline = Sheet("Rogue", "", 2);
        sheet.LevelHistory.Add(Step("Rogue", ("subclass", "Arcane Trickster"), ("cantrips", "Cantrip 1,Cantrip 2"),
            ("spells", "Spell 1.1,Spell 1.2,Spell 1.3")));
        var result = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        result.Dropped.Should().BeEmpty();
        result.Sheet.SpellsKnown.Should().Contain("Mage Hand").And.Contain("Cantrip 1");
        result.Warnings.Should().NotContain(w => w.Contains("Counts from") || w.Contains("except at levels"));
    }

    [Fact]
    public async Task ArcaneTrickster_RealFivetoolsData_Rogue3IsTwoPicks_Rogue10IsOneMore()
    {
        var engine = Engine();
        using var _ = new AssertionScope();
        foreach (var edition in new[] { DndVersion.Edition2014, DndVersion.Edition2024 })
        {
            var r3 = await engine.PlanStepAsync(Sheet("Rogue", "", 2), "Rogue", edition, Ct, "Arcane Trickster");
            r3.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(2, $"{edition}");
            r3.Choices.Single(c => c.Key == "spells").Count.Should().Be(3, $"{edition}");
            r3.Notes.Should().Contain(n => n.Contains(edition == DndVersion.Edition2014 ? "PHB Arcane" : "XPHB Arcane"), $"{edition}");
            if (edition == DndVersion.Edition2024)
            {
                r3.Notes.Should().Contain(n => n.Contains("XPHB Arcane Trickster table"));
                r3.Notes.Should().NotContain(n => n.Contains("except at levels"));
            }

            var r10 = await engine.PlanStepAsync(Sheet("Rogue", "Arcane Trickster", 9), "Rogue", edition, Ct);
            r10.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(1, $"{edition}");
        }
    }

    [Fact]
    public async Task AbilityCap_20ForAsi_30ForEpicBoon()
    {
        var engine = Engine();
        var hero = CampaignFighter5();
        hero.Strength = 19; hero.Baseline!.Strength = 19;
        var capped = await engine.ApplyStepAsync(hero, Step("Fighter", ("asi", "STR+2")), DndVersion.Edition2014, Ct);
        capped.Sheet.Strength.Should().Be(20);
        capped.Warnings.Should().Contain(w => w.Contains("capped at 20"));

        var epic = Sheet("Fighter", "Champion", 18);
        epic.Strength = 20;
        epic.Baseline = Sheet("Fighter", "Champion", 18);
        epic.Baseline.Strength = 20;
        var boon = await engine.ApplyStepAsync(epic, Step("Fighter", ("epicBoon", "Boon of Fate|STR+1")), DndVersion.Edition2024, Ct);
        boon.Sheet.Strength.Should().Be(21);
        boon.Sheet.Features.Select(f => f.Name).Should().Contain("Boon of Fate");
    }

    [Fact]
    public async Task EpicBoonLevel_OffersBoonsThenFeats_AndOnlyABoonPassesTwenty()
    {
        var engine = Engine();
        static CharacterSheet Fighter18(params string[] held)
        {
            var s = Sheet("Fighter", "Champion", 18);
            s.Strength = 20;
            foreach (var name in held) s.Features.Add(new CharacterFeature { Name = name });
            s.Baseline = Sheet("Fighter", "Champion", 18);
            s.Baseline.Strength = 20;
            s.Baseline.Features.AddRange(s.Features);
            return s;
        }

        var choice = (await engine.PlanStepAsync(Fighter18(), "Fighter", DndVersion.Edition2024, Ct))
            .Choices.Should().ContainSingle(c => c.Key == "epicBoon").Subject;
        choice.Options.Select(o => o.Name).Should().Equal("Boon of Fate", "Alert", "Lucky");

        using var _ = new AssertionScope();
        foreach (var (answer, strength, dexterity, feature) in new (string, int, int, string?)[]
        {
            ("Boon of Fate|STR+1", 21, 10, "Boon of Fate"),
            ("Alert|STR+1", 20, 10, "Alert"),
            ("STR+2", 20, 10, null),
            ("STR+1,DEX+1", 20, 11, null),
        })
        {
            var sheet = (await engine.ApplyStepAsync(Fighter18(), Step("Fighter", ("epicBoon", answer)), DndVersion.Edition2024, Ct)).Sheet;

            (sheet.Strength, sheet.Dexterity).Should().Be((strength, dexterity), answer);
            if (feature is not null) sheet.Features.Select(f => f.Name).Should().Contain(feature, answer);
        }

        var again = () => engine.ApplyStepAsync(Fighter18("Alert"), Step("Fighter", ("epicBoon", "Alert")), DndVersion.Edition2024, Ct);
        await again.Should().ThrowAsync<ArgumentException>().WithMessage("*already on the hero*");
    }

    [Fact]
    public async Task SpellsAlreadyKnown_AreMarkedTaken_AndRefused()
    {
        var engine = Engine();
        var hero = Practice();
        hero.SpellsKnown = ["Spell 1.1"];

        var plan = await engine.PlanStepAsync(hero, "Wizard", DndVersion.Edition2014, Ct);
        plan.Choices.Single(c => c.Key == "spells").Taken.Should().BeEquivalentTo(["Spell 1.1"]);

        var act = () => engine.ApplyStepAsync(hero,
            Step("Wizard", ("skills", "Arcana,History"), ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3"),
                ("spells", "Spell 1.1,Spell 1.2,Spell 1.3,Spell 1.4,Spell 1.5,Spell 1.6")),
            DndVersion.Edition2014, Ct);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("Spell 1.1 is already known");

        var warlock = Sheet("Warlock", "Fiend", 10);
        warlock.SpellsKnown = ["Spell 6.2"];
        var arcanum = () => Engine().ApplyStepAsync(warlock, Step("Warlock", ("mysticArcanum", "Spell 6.2")), DndVersion.Edition2014, Ct);
        (await arcanum.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("Spell 6.2 is already known");
    }

    [Fact]
    public async Task ChoosingASubclass_ListsItOnce_AndDropsTheGenericPlaceholder()
    {
        var hero = Sheet("Fighter", "", 2);
        hero.MaxHitPoints = 20;
        hero.Baseline = Sheet("Fighter", "", 2);
        hero.Baseline.MaxHitPoints = 20;
        hero.Baseline.Features = [new CharacterFeature { Name = "Fighter Subclass", Description = "Fighter 3" }];
        hero.Features = [new CharacterFeature { Name = "Fighter Subclass", Description = "Fighter 3" }];

        var applied = await Engine().ApplyStepAsync(hero, Step("Fighter", ("subclass", "Eldritch Knight"),
            ("cantrips", "Fire Bolt,Light"), ("spells", "Shield,Magic Missile,Burning Hands")), DndVersion.Edition2014, Ct);

        var names = applied.Sheet.Features.Select(f => f.Name).ToList();
        names.Count(n => n == "Eldritch Knight").Should().Be(1);
        names.Should().NotContain("Fighter Subclass");
        applied.Sheet.Features.Should().NotContain(f => f.Description.Contains("Choose your"));
    }
}

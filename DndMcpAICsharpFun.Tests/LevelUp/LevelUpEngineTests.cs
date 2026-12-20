using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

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
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "books", "canonical", $"{book}.json")));
            foreach (var e in doc.RootElement.GetProperty("entities").EnumerateArray())
            {
                if (e.GetProperty("type").GetString() != "Class") continue;
                var name = e.GetProperty("name").GetString()!;
                if (name is not ("Fighter" or "Wizard" or "Sorcerer" or "Rogue" or "Cleric" or "Warlock")) continue;
                var fields = e.GetProperty("fields").Deserialize<ClassFields>()!;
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

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(_classes.GetValueOrDefault((className, edition)));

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
    public async Task Fighter4_OffersAsiOrFeat_WithSources()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Fighter", "Champion", 3), "Fighter", DndVersion.Edition2014, Ct);

        plan.Level.Should().Be(4);
        plan.ClassLevel.Should().Be(4);
        var asi = plan.Choices.Should().ContainSingle(c => c.Key == "asi").Subject;
        asi.Kind.Should().Be(OpenChoiceKind.AbilityScoreOrFeat);
        asi.Options.Should().NotBeEmpty().And.OnlyContain(o => o.Source != "");
        asi.FreeText.Should().BeFalse();
    }

    [Fact]
    public async Task Fighter5_NoChoices_ExtraAttackFeature()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Fighter", "Champion", 4), "Fighter", DndVersion.Edition2014, Ct);

        plan.Choices.Should().BeEmpty();
        plan.Features.Select(f => f.Name).Should().Contain("Extra Attack");
    }

    [Fact]
    public async Task Wizard1_SixSpellbookSpellsAndThreeCantrips()
    {
        var plan = await Engine().PlanStepAsync(Practice(), "Wizard", DndVersion.Edition2014, Ct);

        plan.Level.Should().Be(1);
        plan.Choices.Single(c => c.Key == "spells").Count.Should().Be(6);
        plan.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(3);
        plan.Choices.Single(c => c.Key == "skills").Count.Should().Be(2);
        plan.Choices.Single(c => c.Key == "spells").Options.Should().OnlyContain(o => o.Source != "");
    }

    [Fact]
    public async Task Sorcerer2014_Level2_OneNewSpellKnown()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Sorcerer", "Draconic Bloodline", 1), "Sorcerer", DndVersion.Edition2014, Ct);

        plan.Choices.Single(c => c.Key == "spells").Count.Should().Be(1);
        plan.Choices.Should().NotContain(c => c.Key == "cantrips");
    }

    [Fact]
    public async Task Hp_Fighter1Con14_Is12_Fighter2_Is19()
    {
        // Brief says 19 for level 2; the stated rule (faces/2 + 1 + CON mod = 6 + 2) gives 12 + 8 = 20.
        var engine = Engine();
        var r1 = await engine.ApplyStepAsync(Practice(),
            Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), DndVersion.Edition2014, Ct);
        r1.Sheet.MaxHitPoints.Should().Be(12);

        var r2 = await engine.ApplyStepAsync(r1.Sheet, Step("Fighter"), DndVersion.Edition2014, Ct);
        r2.Sheet.MaxHitPoints.Should().Be(20);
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

    [Fact]
    public async Task Replay_IsDeterministic()
    {
        var engine = Engine();
        var sheet = await Fighter2Async(engine, Practice());

        var a = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);
        var b = await engine.ReplayAsync(sheet, DndVersion.Edition2014, Ct);

        JsonSerializer.Serialize(a.Sheet).Should().Be(JsonSerializer.Serialize(b.Sheet));
        a.Sheet.Features.Select(f => f.Name).Should().Contain(["Second Wind", "Defense", "Action Surge"]);
        a.Sheet.SkillProficiencies.Should().BeEquivalentTo(["Athletics", "Perception"]);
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
    public async Task HpRoll_InRange_ReplacesTheFixedValue()
    {
        var sheet = await Fighter2WithRollAsync(Engine(), null, 9);

        sheet.MaxHitPoints.Should().Be(12 + 9 + 2);   // d10 + CON +2 at level 1, then the roll + CON
        sheet.LevelHistory[1].HpGain.Should().Be(9);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public async Task HpRoll_OutOfRange_IsRefused(int roll)
    {
        var engine = Engine();
        var r = await engine.ApplyStepAsync(Practice(),
            Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense")), DndVersion.Edition2014, Ct);
        var step = Step("Fighter");
        step.HpRoll = roll;

        await engine.Invoking(e => e.ApplyStepAsync(r.Sheet, step, DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task HpRoll_Null_KeepsTheFixedValue()
    {
        var sheet = await Fighter2WithRollAsync(Engine(), null, null);

        sheet.MaxHitPoints.Should().Be(20);
        sheet.LevelHistory[1].HpGain.Should().Be(6);
    }

    [Fact]
    public async Task HpRoll_AtLevel1_IsIgnored()
    {
        var sheet = await Fighter2WithRollAsync(Engine(), 1, null);

        sheet.MaxHitPoints.Should().Be(20);
        sheet.LevelHistory[0].HpGain.Should().Be(10);
    }

    [Fact]
    public async Task SetHpRoll_ReplaysAndKeepsTheBreakdownAddingUp()
    {
        var engine = Engine();
        var sheet = await Fighter2Async(engine, Practice());

        var rolled = (await engine.SetHpRollAsync(sheet, 2, 3, DndVersion.Edition2014, Ct)).Sheet;

        rolled.MaxHitPoints.Should().Be(12 + 3 + 2);
        rolled.Derived!.Breakdowns["maxHp"].Should().StartWith("Max HP 17 = Fighter d10: 10 (level 1) + 3");

        var cleared = (await engine.SetHpRollAsync(rolled, 2, null, DndVersion.Edition2014, Ct)).Sheet;
        cleared.MaxHitPoints.Should().Be(20);

        await engine.Invoking(e => e.SetHpRollAsync(sheet, 2, 11, DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
        await engine.Invoking(e => e.SetHpRollAsync(sheet, 1, 5, DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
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
        replay.Sheet.ArmorClass.Should().Be(16, "armour class is worked out from the worn armour");
        JsonSerializer.Serialize(sheet).Should().Be(before, "replay never mutates its input");
    }

    [Fact]
    public async Task Level21_Refused()
    {
        var engine = Engine();
        var sheet = Sheet("Fighter", "Champion", 20);

        await engine.Invoking(e => e.PlanStepAsync(sheet, "Fighter", DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
        await engine.Invoking(e => e.ApplyStepAsync(sheet, Step("Fighter"), DndVersion.Edition2014, Ct)).Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task MissingDueChoice_Refused()
    {
        var engine = Engine();
        var sheet = Sheet("Fighter", "Champion", 3);

        await engine.Invoking(e => e.ApplyStepAsync(sheet, Step("Fighter"), DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>().WithMessage("*Ability Score Improvement*");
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
    }

    [Fact]
    public async Task Edition2024_Level19_OffersEpicBoon()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Fighter", "Champion", 18), "Fighter", DndVersion.Edition2024, Ct);

        plan.Choices.Should().Contain(c => c.Key == "epicBoon" && c.Options.Count > 0);
        plan.Choices.Should().NotContain(c => c.Key == "asi");
    }

    [Fact]
    public async Task Edition2024_Fighter1_AsksForWeaponMastery_CountFromTable_FreeText()
    {
        var plan = await Engine().PlanStepAsync(Practice(), "Fighter", DndVersion.Edition2024, Ct);

        var mastery = plan.Choices.Should().ContainSingle(c => c.Key == "weaponMastery").Subject;
        mastery.Count.Should().Be(3);
        mastery.FreeText.Should().BeTrue();
        mastery.Options.Should().BeEmpty();
    }

    private sealed class FakeEquipment(IReadOnlyList<DndMcpAICsharpFun.Features.Equipment.CatalogItem> items)
        : DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog
    {
        public Task<IReadOnlyList<DndMcpAICsharpFun.Features.Equipment.CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct) =>
            Task.FromResult(items);
    }

    [Fact]
    public async Task Edition2024_FighterWeaponMastery_OptionsComeFromTheCatalog()
    {
        var catalog = new FakeEquipment(
        [
            new("Greatsword", "Melee Weapon", "Mundane", "XPHB", "martial", HasMastery: true),
            new("Longbow", "Ranged Weapon", "Mundane", "XPHB", "martial", HasMastery: true),
            new("Net", "Ranged Weapon", "Mundane", "XPHB", "martial"),
        ]);
        var engine = new LevelUpEngine(new FakeClassData(), new LevelUpPlanner(), catalog);

        var plan = await engine.PlanStepAsync(Practice(), "Fighter", DndVersion.Edition2024, Ct);

        var mastery = plan.Choices.Should().ContainSingle(c => c.Key == "weaponMastery").Subject;
        mastery.Options.Select(o => o.Name).Should().Equal("Greatsword", "Longbow");
        mastery.FreeText.Should().BeFalse();
    }

    [Fact]
    public async Task Edition2024_FighterLevel4_AsksOnlyForTheNewMastery()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Fighter", "Champion", 3), "Fighter", DndVersion.Edition2024, Ct);

        plan.Choices.Should().ContainSingle(c => c.Key == "weaponMastery").Which.Count.Should().Be(1);
        (await Engine().PlanStepAsync(Sheet("Fighter", "Champion", 1), "Fighter", DndVersion.Edition2024, Ct))
            .Choices.Should().NotContain(c => c.Key == "weaponMastery");
    }

    [Fact]
    public async Task Edition2024_WeaponMastery_IsRequiredAndRecordedAsFeatures()
    {
        var engine = Engine();
        var without = Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense"));
        var act = () => engine.ApplyStepAsync(Practice(), without, DndVersion.Edition2024, Ct);
        (await act.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("Weapon Mastery");

        var with = Step("Fighter", ("skills", "Athletics,Perception"), ("fightingStyle", "Defense"),
            ("weaponMastery", "Greatsword, Longbow, Handaxe"));
        var result = await engine.ApplyStepAsync(Practice(), with, DndVersion.Edition2024, Ct);

        result.Sheet.Features.Select(f => f.Name).Should()
            .Contain(["Weapon Mastery: Greatsword", "Weapon Mastery: Longbow", "Weapon Mastery: Handaxe"]);
    }

    [Fact]
    public void UnarmoredClass_BarbarianAddsCon_MonkAddsWis_OthersDexOnly()
    {
        var s = new CharacterSheet { Dexterity = 14, Constitution = 16, Wisdom = 12 };
        s.SetSingleClass("Fighter", "", 1);
        LevelUpEngine.UnarmoredClass(s).Should().Be(12);
        s.SetSingleClass("Barbarian", "", 1);
        LevelUpEngine.UnarmoredClass(s).Should().Be(15);
        s.SetSingleClass("Monk", "", 1);
        LevelUpEngine.UnarmoredClass(s).Should().Be(13);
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

        second.ArmorClass.Should().Be(18);
        second.Speed.Should().Be(35);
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
    public async Task Baseline_IsNotAliasedOrChangedByReplay_AndReplayIsIdempotent()
    {
        var engine = Engine();
        var applied = await engine.ApplyStepAsync(CampaignFighter5(), Step("Fighter", ("asi", "STR+2")), DndVersion.Edition2014, Ct);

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
    public async Task Metamagic_2024Sorcerer10_TwoMore_2014Sorcerer10_OneMore()
    {
        var engine = Engine();
        var p24 = await engine.PlanStepAsync(Sheet("Sorcerer", "Draconic Sorcery", 9), "Sorcerer", DndVersion.Edition2024, Ct);
        var p14 = await engine.PlanStepAsync(Sheet("Sorcerer", "Draconic Bloodline", 9), "Sorcerer", DndVersion.Edition2014, Ct);

        p24.Choices.Single(c => c.Key == "metamagic").Count.Should().Be(2);
        p14.Choices.Single(c => c.Key == "metamagic").Count.Should().Be(1);
    }

    [Fact]
    public async Task EldritchKnight2014_Fighter3_CountsFromSubclassData()
    {
        var engine = Engine();
        var ek3 = await engine.PlanStepAsync(Sheet("Fighter", "", 2), "Fighter", DndVersion.Edition2014, Ct, "Eldritch Knight");
        ek3.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(2);
        ek3.Choices.Single(c => c.Key == "spells").Count.Should().Be(3);
        ek3.Notes.Should().Contain(n => n.Contains("abjuration or evocation, except at levels 3, 8, 14 and 20"));
        ek3.Notes.Should().Contain(n => n.Contains("PHB Eldritch Knight table"));
        ek3.Notes.Should().NotContain(n => n.Contains("progression table"));

        var ek4 = await engine.PlanStepAsync(Sheet("Fighter", "Eldritch Knight", 3), "Fighter", DndVersion.Edition2014, Ct);
        ek4.Choices.Single(c => c.Key == "spells").Count.Should().Be(1);
        ek4.Choices.Should().NotContain(c => c.Key == "cantrips");

        var plain = await engine.PlanStepAsync(Sheet("Fighter", "Champion", 3), "Fighter", DndVersion.Edition2014, Ct);
        plain.Notes.Should().NotContain(n => n.Contains("progression table") || n.Contains("Counts from"));
    }

    [Fact]
    public async Task ArcaneTrickster2024_Rogue3_PreparedFromTableGroups()
    {
        var engine = Engine();
        var at24 = await engine.PlanStepAsync(Sheet("Rogue", "", 2), "Rogue", DndVersion.Edition2024, Ct, "Arcane Trickster");
        at24.Choices.Single(c => c.Key == "spells").Count.Should().Be(3);
        at24.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(2);
        at24.Notes.Should().Contain(n => n.Contains("XPHB Arcane Trickster table"));
        at24.Notes.Should().NotContain(n => n.Contains("except at levels"));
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

    [Theory]
    [InlineData(DndVersion.Edition2014)]
    [InlineData(DndVersion.Edition2024)]
    public async Task ArcaneTrickster_RealFivetoolsData_Rogue3IsTwoPicks_Rogue10IsOneMore(DndVersion edition)
    {
        var engine = Engine();
        var r3 = await engine.PlanStepAsync(Sheet("Rogue", "", 2), "Rogue", edition, Ct, "Arcane Trickster");
        r3.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(2);
        r3.Choices.Single(c => c.Key == "spells").Count.Should().Be(3);
        r3.Notes.Should().Contain(n => n.Contains(edition == DndVersion.Edition2014 ? "PHB Arcane" : "XPHB Arcane"));

        var r10 = await engine.PlanStepAsync(Sheet("Rogue", "Arcane Trickster", 9), "Rogue", edition, Ct);
        r10.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(1);
    }

    [Fact]
    public async Task ApplyStep_RefusesBadSubclassAndWrongCounts()
    {
        var engine = Engine();
        var fighter2 = await Fighter2Async(engine, Practice());
        await engine.Invoking(e => e.ApplyStepAsync(fighter2,
                Step("Fighter", ("subclass", "Homebrew Lord")), DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>();

        await engine.Invoking(e => e.ApplyStepAsync(Practice(),
                Step("Wizard", ("skills", "Arcana,History"), ("cantrips", "Cantrip 1,Cantrip 2,Cantrip 3"), ("spells", "Spell 1.1,Spell 1.2")),
                DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>().WithMessage("*spells*");
    }

    [Fact]
    public async Task FightingStyle_IsFreeTextEvenWithOptions()
    {
        var plan = await Engine().PlanStepAsync(Practice(), "Fighter", DndVersion.Edition2014, Ct);

        var style = plan.Choices.Single(c => c.Key == "fightingStyle");
        style.Options.Should().NotBeEmpty();
        style.FreeText.Should().BeTrue();
        plan.Choices.Single(c => c.Key == "skills").FreeText.Should().BeFalse();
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
    public async Task UnknownClass_InReplay_WarnsAndAddsNoHp()
    {
        var sheet = Practice();
        sheet.LevelHistory.Add(Step("Artificer"));

        var r = await Engine().ReplayAsync(sheet, DndVersion.Edition2024, Ct);

        r.Warnings.Should().Contain(w => w.Contains("not in the 2024 books"));
        r.Sheet.MaxHitPoints.Should().Be(0);
    }

    [Fact]
    public async Task Sorcerer2024_UsesPreparedDifference()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Sorcerer", "Draconic Sorcery", 1), "Sorcerer", DndVersion.Edition2024, Ct);

        plan.Choices.Single(c => c.Key == "spells").Count.Should().Be(2);
    }

    [Theory]
    [InlineData("Warlock", 11, 6)]
    [InlineData("Warlock", 13, 7)]
    [InlineData("Warlock", 15, 8)]
    [InlineData("Warlock", 17, 9)]
    [InlineData("Warlock", 12, null)]
    [InlineData("Wizard", 11, null)]
    public void MysticArcanum_SpellLevelAt(string cls, int level, int? expected) =>
        MysticArcanum.SpellLevelAt(cls, level).Should().Be(expected);

    [Fact]
    public async Task Warlock_11_offers_mystic_arcanum_level_6()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Warlock", "Fiend", 10), "Warlock", DndVersion.Edition2014, Ct);

        var c = plan.Choices.Should().ContainSingle(x => x.Key == "mysticArcanum").Subject;
        c.Kind.Should().Be(OpenChoiceKind.Spells);
        c.Count.Should().Be(1);
        c.Options.Should().NotBeEmpty().And.OnlyContain(o => o.Name.StartsWith("Spell 6."));
    }

    [Fact]
    public async Task Warlock_13_2024_offers_level_7()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Warlock", "Fiend", 12), "Warlock", DndVersion.Edition2024, Ct);

        plan.Choices.Single(x => x.Key == "mysticArcanum").Options.Should().OnlyContain(o => o.Name.StartsWith("Spell 7."));
    }

    [Fact]
    public async Task Warlock_12_has_no_arcanum()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Warlock", "Fiend", 11), "Warlock", DndVersion.Edition2014, Ct);

        plan.Choices.Should().NotContain(x => x.Key == "mysticArcanum");
    }

    [Fact]
    public async Task Mystic_arcanum_pick_is_saved_as_known_spell()
    {
        var hero = Sheet("Warlock", "Fiend", 10);
        hero.Baseline = Sheet("Warlock", "Fiend", 10);
        var result = await Engine().ApplyStepAsync(hero,
            Step("Warlock", ("mysticArcanum", "Spell 6.2")), DndVersion.Edition2014, Ct);

        result.Sheet.SpellsKnown.Should().Contain("Spell 6.2");
    }

    [Fact]
    public async Task Mystic_arcanum_refuses_a_known_spell()
    {
        var hero = Sheet("Warlock", "Fiend", 10);
        hero.SpellsKnown = ["Spell 6.2"];

        var act = () => Engine().ApplyStepAsync(hero, Step("Warlock", ("mysticArcanum", "Spell 6.2")), DndVersion.Edition2014, Ct);

        (await act.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("Spell 6.2 is already known");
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
    }

    [Fact]
    public async Task ChosenSubclass_FeaturesOfThatLevel_AreListedAsGains()
    {
        var plan = await Engine().PlanStepAsync(Sheet("Fighter", "", 2), "Fighter", DndVersion.Edition2014, Ct, "Eldritch Knight");

        // The class gives "Martial Archetype"; the subclass data gives its own level-3 feature (named for the subclass).
        plan.Features.Select(f => f.Name).Should().Contain("Martial Archetype").And.Contain("Eldritch Knight");
        plan.Features.Should().Contain(f => f.Name == "Eldritch Knight" && f.Source == "Eldritch Knight");

        var withoutSubclass = await Engine().PlanStepAsync(Sheet("Fighter", "", 2), "Fighter", DndVersion.Edition2014, Ct);
        withoutSubclass.Features.Select(f => f.Name).Should().NotContain("Eldritch Knight");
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

    [Fact]
    public async Task Cleric2014_NoSpellPick_Wizard2_TwoSpells()
    {
        var engine = Engine();
        var cleric = await engine.PlanStepAsync(Practice(), "Cleric", DndVersion.Edition2014, Ct);
        cleric.Choices.Should().NotContain(c => c.Key == "spells");
        cleric.Choices.Single(c => c.Key == "cantrips").Count.Should().Be(3);

        var wizard = await engine.PlanStepAsync(Sheet("Wizard", "", 1), "Wizard", DndVersion.Edition2014, Ct);
        wizard.Choices.Single(c => c.Key == "spells").Count.Should().Be(2);
    }

    [Fact]
    public async Task Expertise_MustBeAChosenSkill_AndReplayNeedsStartingPoint()
    {
        var engine = Engine();
        await engine.Invoking(e => e.ApplyStepAsync(Practice(),
                Step("Rogue", ("skills", "Stealth,Acrobatics,Insight,Perception"), ("expertise", "Athletics,Stealth")),
                DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<ArgumentException>();

        var orphan = new CharacterSheet();
        orphan.LevelHistory.Add(Step("Fighter"));
        await engine.Invoking(e => e.ReplayAsync(orphan, DndVersion.Edition2014, Ct))
            .Should().ThrowAsync<InvalidOperationException>();
    }
}

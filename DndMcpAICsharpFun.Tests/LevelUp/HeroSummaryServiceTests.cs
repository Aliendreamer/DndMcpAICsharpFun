using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.LevelUp;

[Collection("postgres")]
public sealed class HeroSummaryServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private PopularBuildRepository _repo = null!;
    private HeroSummaryService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new PopularBuildRepository(new TestDb(pg));
        _svc = new HeroSummaryService(_repo, new FakeClasses(SneakTable));
    }

    // Rogue table: Sneak Attack is ceil(level/2) d6, as 5etools dice cells.
    private static readonly string SneakTable = """
        [ { "colLabels": ["Level", "Sneak Attack"],
            "rows": [ [1,{"type":"dice","toRoll":[{"number":1,"faces":6}]}], [2,{"type":"dice","toRoll":[{"number":1,"faces":6}]}],
                      [3,{"type":"dice","toRoll":[{"number":2,"faces":6}]}], [4,{"type":"dice","toRoll":[{"number":2,"faces":6}]}],
                      [5,{"type":"dice","toRoll":[{"number":3,"faces":6}]}], [6,{"type":"dice","toRoll":[{"number":3,"faces":6}]}],
                      [7,{"type":"dice","toRoll":[{"number":4,"faces":6}]}], [8,{"type":"dice","toRoll":[{"number":4,"faces":6}]}],
                      [9,{"type":"dice","toRoll":[{"number":5,"faces":6}]}] ] } ]
        """;

    private sealed class FakeClasses(string? tableJson) : IClassDataSource
    {
        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            System.Text.Json.JsonElement? groups = tableJson is null ? null : System.Text.Json.JsonDocument.Parse(tableJson).RootElement.Clone();
            var fields = new DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields(null, null, null, null, null, null, null, ClassTableGroups: groups);
            return Task.FromResult<ClassData?>(new ClassData(className, edition, fields, []));
        }

        public Task<DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields?>(null);

        public Task<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption>>([]);
    }

    [Fact]
    public async Task Rogue_WithoutSneakColumn_OmitsTheFact()
    {
        var svc = new HeroSummaryService(_repo, new FakeClasses(null));
        var summary = await svc.BuildAsync(Sheet(14, ("Rogue", "Thief", 9)), DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().NotContain(f => f.StartsWith("Sneak Attack"));
        summary.Strengths.Should().NotContain(s => s.StartsWith("Big single hits"));
    }

    [Theory]
    [InlineData(2014, 5, "Extra Attack", 2)]
    [InlineData(2014, 11, "Extra Attack (2)", 3)]
    [InlineData(2014, 20, "Extra Attack (3)", 4)]
    [InlineData(2024, 5, "Extra Attack", 2)]
    [InlineData(2024, 11, "Two Extra Attacks", 3)]
    [InlineData(2024, 20, "Three Extra Attacks", 4)]
    public async Task Fighter_AttacksPerTurn_ByEditionAndLevel(int edition, int level, string feature, int expected)
    {
        var sheet = Sheet(14, ("Fighter", "Champion", level));
        sheet.Features = [new() { Name = feature }];

        var summary = await _svc.BuildAsync(sheet, edition == 2024 ? DndVersion.Edition2024 : DndVersion.Edition2014,
            TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain($"Attacks per turn: {expected}");
    }

    [Fact]
    public async Task TopSlots_MulticlassSheet_ShowsHighestLevelSlots()
    {
        var sheet = Sheet(14, ("Wizard", "Evocation", 9), ("Cleric", "Life", 2));
        sheet.SpellSlots = [4, 3, 3, 3, 2, 0, 0, 0, 0];
        sheet.SpellSaveDC = 15;

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Top spell slots: 2 at level 5");
        summary.Facts.Should().Contain("Spell save DC: 15");
        summary.Strengths.Should().Contain(s => s.StartsWith("Strong spellcaster"));
    }

    [Fact]
    public async Task Warlock_ShowsPactMagic()
    {
        var sheet = Sheet(14, ("Warlock", "Fiend", 5));
        sheet.SpellSlots = [0, 0, 2, 0, 0, 0, 0, 0, 0];

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Pact Magic: 2 slots at level 3");
    }

    [Fact]
    public async Task SkillExpert_ByCountOrByExpertise()
    {
        var many = Sheet(14, ("Bard", "Lore", 5));
        many.SkillProficiencies = ["a", "b", "c", "d", "e", "f", "g"];
        var expert = Sheet(14, ("Rogue", "Thief", 1));
        expert.SkillProficiencies = ["a", "b", "c", "d"];
        expert.Features = [new() { Name = "Expertise" }];
        var few = Sheet(14, ("Rogue", "Thief", 1));
        few.SkillProficiencies = ["a", "b", "c", "d"];
        var ct = TestContext.Current.CancellationToken;

        (await _svc.BuildAsync(many, DndVersion.Edition2014, ct)).Strengths.Should().Contain(s => s.StartsWith("Skill expert"));
        (await _svc.BuildAsync(expert, DndVersion.Edition2014, ct)).Strengths.Should().Contain(s => s.StartsWith("Skill expert"));
        (await _svc.BuildAsync(few, DndVersion.Edition2014, ct)).Strengths.Should().NotContain(s => s.StartsWith("Skill expert"));
    }

    [Fact]
    public async Task FewRangedOptions_FiresOnlyWithoutRangedCapableTrainingOrSpells()
    {
        var ct = TestContext.Current.CancellationToken;
        var bare = Sheet(14, ("Monk", "Open Hand", 3));
        bare.WeaponProficiencies = ["shortswords"];
        var martial = Sheet(14, ("Fighter", "Champion", 3));
        martial.WeaponProficiencies = ["simple weapons", "martial weapons"];
        var caster = Sheet(14, ("Wizard", "Evocation", 3));
        caster.SpellsKnown = ["Fire Bolt"];

        (await _svc.BuildAsync(bare, DndVersion.Edition2014, ct)).WeakSpots.Should().Contain(s => s.StartsWith("Few ranged options"));
        (await _svc.BuildAsync(martial, DndVersion.Edition2014, ct)).WeakSpots.Should().NotContain(s => s.StartsWith("Few ranged options"));
        (await _svc.BuildAsync(caster, DndVersion.Edition2014, ct)).WeakSpots.Should().NotContain(s => s.StartsWith("Few ranged options"));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet(int con = 14, params (string Class, string Sub, int Level)[] classes)
    {
        var s = new CharacterSheet { Constitution = con, Charisma = 16, MaxHitPoints = 50 };
        s.Classes = [.. classes.Select(c => new ClassLevel { Class = c.Class, Subclass = c.Sub, Level = c.Level })];
        return s;
    }

    private static PopularBuild Build(string slug, string name, string edition, string[] classes, string how = "h") => new()
    {
        Slug = slug, Name = name, Edition = edition, Classes = [.. classes], Summary = "s", HowItWorks = how,
        SourceTitle = "t", SourceUrl = "https://example.com/x",
        CreatedAt = DateTimeOffset.UnixEpoch, UpdatedAt = DateTimeOffset.UnixEpoch,
    };

    [Fact]
    public async Task Fighter11_ThreeAttacks()
    {
        var sheet = Sheet(14, ("Fighter", "Champion", 11));
        sheet.Features = [new() { Name = "Extra Attack" }, new() { Name = "Extra Attack (2)" }];
        sheet.ArmorProficiencies = ["Light armor", "Medium armor", "Heavy armor", "Shields"];

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Attacks per turn: 3");
        summary.Strengths.Should().Contain(s => s.StartsWith("Front-line fighter"));
    }

    [Fact]
    public async Task Paladin18_AuraBonus_PlusChaMod_NoRangeConstant()
    {
        var sheet = Sheet(14, ("Paladin", "Devotion", 18));
        sheet.Features = [new() { Name = "Aura of Protection" }];

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Aura of Protection: +3 to saving throws for nearby allies");
        summary.Strengths.Should().Contain(s => s.StartsWith("Protects allies nearby"));
    }

    [Fact]
    public async Task Rogue9_Sneak5d6()
    {
        var sheet = Sheet(14, ("Rogue", "Thief", 9));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.Facts.Should().Contain("Sneak Attack: 5d6");
        summary.Strengths.Should().Contain(s => s.StartsWith("Big single hits"));
    }

    [Fact]
    public async Task LowCon_FragileWeakSpot()
    {
        var sheet = Sheet(8, ("Wizard", "Evocation", 3));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        summary.WeakSpots.Should().Contain(s => s.StartsWith("Fragile: low Constitution"));
        summary.WeakSpots.Should().Contain(s => s.StartsWith("Needs protection"));
    }

    [Fact]
    public async Task Paladin6Warlock1Hexblade2014_MatchesHexadin()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repo.AddAsync(Build("a-pal-lock", "Aaa Paladin Warlock", "2014", ["Paladin", "Warlock"]), ct);
        await _repo.AddAsync(Build("hexadin", "Hexadin", "2014", ["warlock", "paladin"], "Hexblade's Curse pairs with smites."), ct);
        await _repo.AddAsync(Build("hexadin24", "Hexadin 2024", "2024", ["Paladin", "Warlock"], "Hexblade"), ct);
        var sheet = Sheet(14, ("Paladin", "Devotion", 6), ("Warlock", "Hexblade", 1));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, ct);

        summary.MatchingBuild.Should().NotBeNull();
        summary.MatchingBuild!.Slug.Should().Be("hexadin");
    }

    [Fact]
    public async Task NoMatch_NullBuild()
    {
        var ct = TestContext.Current.CancellationToken;
        await _repo.AddAsync(Build("sorlock", "Sorlock", "2014", ["Sorcerer", "Warlock"]), ct);
        var sheet = Sheet(14, ("Fighter", "Champion", 5));

        var summary = await _svc.BuildAsync(sheet, DndVersion.Edition2014, ct);

        summary.MatchingBuild.Should().BeNull();
    }
}

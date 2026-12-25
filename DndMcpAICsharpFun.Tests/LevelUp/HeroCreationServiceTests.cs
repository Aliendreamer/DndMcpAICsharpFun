using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.StartingGear;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.PopularBuilds;
using DndMcpAICsharpFun.Tests.StartingGear;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

[Collection("postgres")]
public sealed class HeroCreationServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Fighter from the real canonical books; the options lists are hand-written.</summary>
    private sealed class FakeClassData : IClassDataSource
    {
        private readonly Dictionary<DndVersion, ClassData> _fighters = new()
        {
            [DndVersion.Edition2014] = CanonicalBooks.LoadFighter("phb14", DndVersion.Edition2014),
            [DndVersion.Edition2024] = CanonicalBooks.LoadFighter("phb24", DndVersion.Edition2024),
        };

        private readonly ClassData _warlock = new("Warlock", DndVersion.Edition2014,
            JsonSerializer.Deserialize<ClassFields>("""{"multiclassing":{"requirements":{"cha":13}}}""")!, []);

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(className == "Fighter" ? _fighters[edition]
                : className == "Warlock" && edition == DndVersion.Edition2014 ? _warlock : null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>(kind == ChoiceListKind.FightingStyle
                ? [new("fs.defense", "Defense", "PHB")]
                : []);
    }

    private sealed class FakeOrigins : IOriginData
    {
        public Task<SpeciesInfo?> GetSpeciesAsync(string name, DndVersion edition, CancellationToken ct, string? source = null) =>
            Task.FromResult<SpeciesInfo?>(name == "Aarakocra"
                ? new SpeciesInfo(name, new Dictionary<string, int>(), [], [], ["common", "auran", "Other"], [], [],
                    [new OpenGrant("Language", 1, "")])
                : name == "Half-Elf"
                ? new SpeciesInfo(name, new Dictionary<string, int> { ["CHA"] = 2 }, [1, 1], ["STR", "DEX", "CON", "INT", "WIS"],
                    ["Common"], [], ["Darkvision"])
                : new SpeciesInfo(name, new Dictionary<string, int>(), [], [], ["Common"], [], ["Darkvision"],
                    [new OpenGrant("Language", 1, ""), new OpenGrant("Skill", 1, "", RetrievalOriginData.AllSkills),
                        new OpenGrant("Feat", 1, "category O", null, "O")],
                    name == "Wood Elf" ? 35 : null));

        public Task<IReadOnlyList<string>> SubraceNamesAsync(string species, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<SpeciesInfo?> GetSubraceAsync(string name, string species, CancellationToken ct) =>
            Task.FromResult<SpeciesInfo?>(null);

        public Task<BackgroundInfo?> GetBackgroundAsync(string name, DndVersion edition, CancellationToken ct, string? source = null) =>
            Task.FromResult<BackgroundInfo?>(name == "Nowhere" ? null
                : edition == DndVersion.Edition2024
                    ? RetrievalOriginData.ParseBackground(name, JsonDocument.Parse(
                        """{"ability":[{"choose":{"weighted":{"from":["str","dex","con"],"weights":[2,1]}}},{"choose":{"weighted":{"from":["str","dex","con"],"weights":[1,1,1]}}}],"feats":[{"savage attacker|xphb":true}]}""").RootElement)
                    : new BackgroundInfo(name, ["Athletics", "Intimidation"], ["Gaming Set"], [], "Military Rank"));
    }

    private static readonly CanonicalStartingEquipment FighterGear = new("Fighter",
    [
        new([new PackageOption("A", [new PackageItem("Chain mail", 1), new PackageItem("Shield", 1)]),
            new PackageOption("B", [new PackageItem("Leather", 1)], null, 500)]),
    ]);

    private static GearChoice Gear(string? option, params PackageItem[] basket) => new(
        GearMode.Package,
        option is null ? new Dictionary<OptionSlot, string>() : new Dictionary<OptionSlot, string> { [new(GearPart.Class, 0)] = option },
        new Dictionary<PickSlot, IReadOnlyList<string>>(), null, basket);

    [Fact]
    public async Task Create_SavesTheChosenEquipment_WornAndPaid()
    {
        using var _ = pg.Session.RunAsUser(1);

        var heavy = await Service().CreateAsync(1, Input() with { Gear = Gear("A") }, Ct);
        var bought = await Service().CreateAsync(1, Input() with { Gear = Gear("B", new PackageItem("Torch", 7)) }, Ct);

        using var scope = new AssertionScope();
        var hero = (await _heroes.GetForUserAsync(heavy.HeroId!.Value, 1))!.Value.Hero;
        var sheet = hero.LatestSnapshot!.Sheet;
        sheet.EquipmentNames.Should().Equal("Chain mail", "Shield");
        (sheet.WornArmor.ArmorName, sheet.WornArmor.Shield).Should().Be(("Chain Mail", true));
        sheet.ArmorClass.Should().Be(19, "chain mail 16, shield 2, Defense 1");
        hero.State!.CurrentHp.Should().Be(sheet.MaxHitPoints);

        var buyer = (await _heroes.GetForUserAsync(bought.HeroId!.Value, 1))!.Value.Hero;
        buyer.LatestSnapshot!.Sheet.Equipment.Should().Equal(new EquipmentLine("Leather"), new EquipmentLine("Torch", 7));
        buyer.State!.Coins.Should().Be(new Coins(Gold: 4, Silver: 9, Copper: 3));
    }

    [Fact]
    public async Task Create_WithEquipmentStillOpenOrNotPaid_SavesNoHero()
    {
        using var _ = pg.Session.RunAsUser(1);
        foreach (var gear in new[] { Gear(null), Gear("A", new PackageItem("Torch", 1)), Gear("B", new PackageItem("Cloak of Protection", 1)) })
            (await Service().CreateAsync(1, Input() with { Gear = gear }, Ct)).Error.Should().NotBeNull();

        await using var db = pg.NewContext();
        (await db.Heroes.CountAsync(Ct)).Should().Be(0);
    }

    private HeroCreationService Service(IOriginData? origins = null)
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
        [
            new CatalogItem("Torch", "Adventuring Gear", "Mundane", "PHB", Price: 1),
            new CatalogItem("Cloak of Protection", "Wondrous Item", "Uncommon", "DMG", Magic: true, Price: 1),
        ]);
        var data = new FakeClassData();
        return new HeroCreationService(
            new LevelUpEngine(data, new LevelUpPlanner()), data, origins ?? new FakeOrigins(), _heroes, new PopularBuildRepository(new TestDb(pg)),
            new BuildRequirementService(data), Languages(),
            new FixedStartingGear(FixedStartingGear.Row(EntityType.Class, FighterGear)), catalog);
    }

    private static readonly string LanguageDir = Directory.CreateTempSubdirectory("hero-lang-").FullName;

    // A small book list: Common, Auran (2014), Elvish, Dwarvish.
    private static LanguageCatalog Languages()
    {
        File.WriteAllText(Path.Combine(LanguageDir, "languages.json"), """
            {"language":[{"name":"Common","source":"PHB"},{"name":"Auran","source":"MM"},
                         {"name":"Elvish","source":"PHB"},{"name":"Dwarvish","source":"PHB"}]}
            """);
        return new LanguageCatalog(LanguageDir);
    }

    [Fact]
    public async Task Create_PickedFromTheSecondBook_GetsThatEntrysLanguages()
    {
        using var _ = pg.Session.RunAsUser(1);
        // The MPMM-like entry (first in the store) has no languages; the DMG-like one the player picked has them.
        var store = new FakeLevelUpRetrieval();
        store.Add(EntityType.Race, "Aarakocra", "Edition2014", "{}", "MPMM");
        store.Add(EntityType.Race, "Aarakocra", "Edition2014", """{"languageProficiencies":[{"common":true,"auran":true}]}""", "DMG");
        store.Add(EntityType.Background, "Hermit", "Edition2014", "{}", "PHB");
        var origins = new RetrievalOriginData(store);

        var result = await Service(origins).CreateAsync(
            1, Input() with { Species = "Aarakocra", Background = "Hermit", SpeciesSource = "DMG", BackgroundSource = "PHB" }, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Languages.Should().Equal("Common", "Auran");
    }

    [Fact]
    public async Task Create_GrantedLanguages_AddedByBookName_OpenGrantsNotFilled()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { Species = "Aarakocra" }, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Languages.Should().Equal("Common", "Auran");
    }

    private async Task<int> AddMulticlassBuildAsync() => await new PopularBuildRepository(new TestDb(pg)).AddAsync(
        new PopularBuild
        {
            Slug = "fighter-lock",
            Name = "Fighter Lock",
            Edition = BuildEdition.Text(DndVersion.Edition2014),
            Classes = ["Fighter", "Warlock"],
            Summary = "s",
            HowItWorks = "h",
            SourceTitle = "t",
            SourceUrl = "https://example.com/x",
            Progression = [new(1, "Fighter", 1, "g"), new(2, "Warlock", 1, "g")],
        }, Ct);

    [Fact]
    public async Task Create_HalfElf_FixedPlusChoosePicks_LiftCharismaToWhatTheBuildNeeds()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddMulticlassBuildAsync();

        var result = await Service().CreateAsync(
            1, Input(method: "manual", scores: new AbilityScores(15, 13, 14, 8, 12, 11),
                increases: new Dictionary<string, int> { ["STR"] = 1, ["DEX"] = 1 })
                with
            { Species = "Half-Elf", BuildId = buildId }, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Charisma.Should().Be(13);

        var picked = await Service().CreateAsync(1, Input() with { Species = "Half-Elf", Increases = new() { ["dex"] = 1, ["con"] = 1 } }, Ct);

        picked.Error.Should().BeNull();
        var lower = (await _heroes.GetForUserAsync(picked.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        lower.Charisma.Should().Be(12);
        lower.Dexterity.Should().Be(14);
        lower.Constitution.Should().Be(15);
    }

    [Fact]
    public async Task LevelOneTotals_MatchEngineSheet_FixedSpeciesAndCustomOrigin()
    {
        using var _ = pg.Session.RunAsUser(1);
        var scores = new AbilityScores(15, 13, 14, 8, 12, 11);
        var fixedPicks = new Dictionary<string, int> { ["STR"] = 1, ["DEX"] = 1 };
        var fixedResult = await Service().CreateAsync(
            1, Input(method: "manual", scores: scores, increases: fixedPicks) with { Species = "Half-Elf" }, Ct);
        var custom = new Dictionary<string, int> { ["CHA"] = 2, ["STR"] = 1 };
        var customResult = await Service().CreateAsync(
            1, Input(method: "manual", scores: scores, increases: custom) with { CustomOrigin = true }, Ct);

        foreach (var (result, increases) in new[]
        {
            (fixedResult, new Dictionary<string, int> { ["CHA"] = 2, ["STR"] = 1, ["DEX"] = 1 }), (customResult, custom),
        })
        {
            result.Error.Should().BeNull();
            var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
            var t = AbilityScoreRules.LevelOneTotals(scores, increases);
            new[] { sheet.Strength, sheet.Dexterity, sheet.Constitution, sheet.Intelligence, sheet.Wisdom, sheet.Charisma }
                .Should().Equal(t["STR"], t["DEX"], t["CON"], t["INT"], t["WIS"], t["CHA"]);
        }

        AbilityScoreRules.LevelOneTotals(new AbilityScores(19, 8, 8, 8, 8, 8), new Dictionary<string, int> { ["str"] = 2 })["STR"]
            .Should().Be(20, "a total stops at twenty");
    }

    private async Task<int> AddBuildAsync(string slug, string edition) => await new PopularBuildRepository(new TestDb(pg)).AddAsync(
        new PopularBuild
        {
            Slug = slug,
            Name = slug,
            Edition = edition,
            Classes = ["Fighter"],
            Summary = "s",
            HowItWorks = "h",
            SourceTitle = "t",
            SourceUrl = "https://example.com/x",
            Progression = [new(1, "Fighter", 1, "g")],
        }, Ct);

    private static NewHeroInput Input(
        DndVersion edition = DndVersion.Edition2014, string name = "Brienne", string background = "Soldier",
        string method = "array", AbilityScores? scores = null, Dictionary<string, int>? increases = null)
        => new(name, edition, "Human", background, "Fighter", method,
            scores ?? new AbilityScores(15, 13, 14, 8, 12, 10), increases ?? [], false,
            edition == DndVersion.Edition2024
                ? new Dictionary<string, string>
                {
                    ["skills"] = "Acrobatics,Perception",
                    ["fightingStyle"] = "Defense",
                    ["weaponMastery"] = "Greatsword",
                }
                : new Dictionary<string, string> { ["skills"] = "Acrobatics,Perception", ["fightingStyle"] = "Defense" },
            Alignment: "Lawful Good");

    [Fact]
    public async Task A_refused_hero_gives_the_reason_and_saves_nothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var otherEdition = await AddBuildAsync("other", BuildEdition.Text(DndVersion.Edition2024));
        var needsCharisma = await AddMulticlassBuildAsync();
        var store = new FakeLevelUpRetrieval();
        store.Add(EntityType.Race, "Aarakocra", "Edition2014", "{}", "MPMM");
        var books = new RetrievalOriginData(store);
        static Dictionary<string, int> HalfElf(string first, string second)
        {
            var picks = new Dictionary<string, int> { [first] = 1 };
            if (second.Length > 0 && second != first) picks[second] = 1;
            if (second == first) picks[first] = 2;
            return picks;
        }

        var rows = new (string Name, NewHeroInput Input, string Error, IOriginData? Origins)[]
        {
            ("no entry of that source", Input() with { Species = "Aarakocra", SpeciesSource = "DMG" }, "*Aarakocra*", books),
            ("build needs Charisma", Input(method: "manual", scores: new AbilityScores(15, 13, 14, 8, 12, 10)) with { BuildId = needsCharisma },
                "*Charisma 13*", null),
            ("build of the other edition", Input(DndVersion.Edition2014) with { BuildId = otherEdition },
                $"That build is for {BuildEdition.Text(DndVersion.Edition2024)}", null),
            ("missing build", Input() with { BuildId = 9999 }, "That build no longer exists", null),
            ("blank alignment", Input() with { Alignment = "   " }, "Pick an alignment", null),
            ("unknown alignment", Input() with { Alignment = "Lawful Awesome" }, "Pick an alignment", null),
            ("point buy over budget", Input(method: "pointbuy", scores: new AbilityScores(15, 15, 15, 15, 8, 8)), "*over*", null),
            ("unknown background", Input(background: "Nowhere"), "*Nowhere*", null),
            ("missing name", Input(name: "  "), "?*", null),
            ("the engine refuses the step", Input() with { Level1Choices = new Dictionary<string, string> { ["skills"] = "Acrobatics,Perception" } },
                "*Fighting Style*", null),
            ("a client bonus over the fixed increases", Input() with { Increases = new() { ["str"] = 9 } }, "?*", null),
            ("Half-Elf same ability twice", Input() with { Species = "Half-Elf", Increases = HalfElf("dex", "dex") },
                "*Choose 2 different abilities*", null),
            ("Half-Elf not in the choose list", Input() with { Species = "Half-Elf", Increases = HalfElf("dex", "cha") },
                "*Choose 2 different abilities*", null),
            ("Half-Elf only one pick", Input() with { Species = "Half-Elf", Increases = HalfElf("dex", "") },
                "*Choose 2 different abilities*", null),
            ("open skill already granted", Input() with { ExtraGrants = new() { ["Skill"] = "Athletics" } }, "?*", null),
            ("open skill not on the list", Input() with { ExtraGrants = new() { ["Skill"] = "Basket Weaving" } }, "?*", null),
            ("more languages than the books allow", Input() with { ExtraGrants = new() { ["Language"] = "Elvish, Dwarvish" } }, "*", null),
            ("class skill the background already grants", Input() with
            {
                Level1Choices = new Dictionary<string, string> { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" },
            }, "*Athletics*", null),
            ("class not in the books", Input() with { Class = "Blood Hunter" }, "*not in the 2014 books on file*", null),
        };

        using var scope = new AssertionScope();
        foreach (var (name, input, error, origins) in rows)
        {
            var result = await Service(origins).CreateAsync(1, input, Ct);

            result.HeroId.Should().BeNull(name);
            result.Error.Should().Match(error, name);
            if (name == "the engine refuses the step")
                result.Error.Should().NotContain("Parameter", name);
        }
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_links_the_build_saves_the_canonical_alignment_and_works_out_speed_initiative_and_ac()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddBuildAsync("same", BuildEdition.Text(DndVersion.Edition2014));

        var plain = await Service().CreateAsync(1, Input() with { BuildId = buildId, Alignment = "lawful good" }, Ct);
        var woodElf = await Service().CreateAsync(1, Input() with { Species = "Wood Elf", Alignment = "True Neutral" }, Ct);

        plain.Error.Should().BeNull();
        var hero = (await _heroes.GetForUserAsync(plain.HeroId!.Value, 1))!.Value.Hero;
        hero.BuildId.Should().Be(buildId);
        var sheet = hero.LatestSnapshot!.Sheet;
        sheet.Alignment.Should().Be("Lawful Good");
        sheet.Speed.Should().Be(30);
        sheet.Initiative.Should().Be(1);   // DEX 13
        sheet.ArmorClass.Should().Be(11);
        var elf = (await _heroes.GetForUserAsync(woodElf.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        elf.Speed.Should().Be(35);
        elf.Alignment.Should().Be("Neutral");
    }

    [Fact]
    public async Task Create_2024Background_AppliesIncreases_KeepsBaseScores()
    {
        using var _ = pg.Session.RunAsUser(1);
        var scores = new AbilityScores(15, 13, 14, 8, 12, 10);
        var input = Input(DndVersion.Edition2024, background: "Soldier", scores: scores,
            increases: new() { ["str"] = 2, ["dex"] = 1 });

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().BeNull();
        var hero = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value;
        hero.Edition.Should().Be(DndVersion.Edition2024);
        var sheet = hero.Hero.LatestSnapshot!.Sheet;
        sheet.BaseScores.Should().Be(scores);
        sheet.Strength.Should().Be(17);
        sheet.Dexterity.Should().Be(14);
        sheet.Origin!.Increases.Should().ContainKey("STR").WhoseValue.Should().Be(2);
        sheet.Origin.OriginFeat.Should().Be("Savage Attacker");
    }

    [Fact]
    public async Task Create_2014CustomOrigin_KeepsSpeciesAndBackgroundGrants()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with { CustomOrigin = true, Increases = new() { ["STR"] = 2, ["CON"] = 1 } };

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Languages.Should().Contain("Common");
        sheet.ToolProficiencies.Should().Contain("Gaming Set");
        sheet.Features.Should().Contain(f => f.Name == "Military Rank");
        sheet.Features.Should().Contain(f => f.Name == "Darkvision");
        sheet.Strength.Should().Be(17);
    }

    [Fact]
    public async Task Create_OpenGrantPicks_LandOnTheSheet_FeatLabelledOriginFeat()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with { ExtraGrants = new() { ["Language"] = "Elvish", ["Skill"] = "History", ["Feat"] = "Alert" } };

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Languages.Should().Contain("Elvish");
        sheet.SkillProficiencies.Should().Contain("History");
        sheet.Features.Should().Contain(f => f.Name == "Alert" && f.Description == "Origin feat");
    }
}
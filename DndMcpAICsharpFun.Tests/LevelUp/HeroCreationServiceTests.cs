using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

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
            [DndVersion.Edition2014] = Load("phb14", DndVersion.Edition2014),
            [DndVersion.Edition2024] = Load("phb24", DndVersion.Edition2024),
        };

        private static ClassData Load(string book, DndVersion edition)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "books", "canonical"))) dir = dir.Parent;
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "books", "canonical", $"{book}.json")));
            var e = doc.RootElement.GetProperty("entities").EnumerateArray()
                .First(x => x.GetProperty("type").GetString() == "Class" && x.GetProperty("name").GetString() == "Fighter");
            return new ClassData("Fighter", edition, e.GetProperty("fields").Deserialize<ClassFields>()!, []);
        }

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

    private HeroCreationService Service(IOriginData? origins = null)
    {
        var data = new FakeClassData();
        return new HeroCreationService(
            new LevelUpEngine(data, new LevelUpPlanner()), data, origins ?? new FakeOrigins(), _heroes, new PopularBuildRepository(new TestDb(pg)),
            new BuildRequirementService(data), Languages());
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
    public async Task Create_SourceMatchesNoEntry_Refused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var store = new FakeLevelUpRetrieval();
        store.Add(EntityType.Race, "Aarakocra", "Edition2014", "{}", "MPMM");

        var result = await Service(new RetrievalOriginData(store)).CreateAsync(
            1, Input() with { Species = "Aarakocra", SpeciesSource = "DMG" }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Aarakocra");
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
    public async Task Create_BuildNeedsCharismaHeroLacks_RefusedNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddMulticlassBuildAsync();

        var result = await Service().CreateAsync(
            1, Input(method: "manual", scores: new AbilityScores(15, 13, 14, 8, 12, 10)) with { BuildId = buildId }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Charisma 13");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_OriginIncreaseLiftsCharismaToNeed_Allowed()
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
    }

    [Fact]
    public void LevelOneTotals_ClampsAtTwenty()
    {
        using var _ = pg.Session.RunAsUser(1);
        AbilityScoreRules.LevelOneTotals(new AbilityScores(19, 8, 8, 8, 8, 8), new Dictionary<string, int> { ["str"] = 2 })["STR"]
            .Should().Be(20);
    }

    [Fact]
    public async Task Create_BuildNeedsCharismaHeroHas_Allowed()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddMulticlassBuildAsync();

        var result = await Service().CreateAsync(
            1, Input(method: "manual", scores: new AbilityScores(15, 13, 14, 8, 12, 15)) with { BuildId = buildId }, Ct);

        result.Error.Should().BeNull();
        result.HeroId.Should().NotBeNull();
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

    [Fact]
    public async Task Create_WithSameEditionBuild_LinksHero()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddBuildAsync("same", BuildEdition.Text(DndVersion.Edition2014));

        var result = await Service().CreateAsync(1, Input() with { BuildId = buildId }, Ct);

        result.Error.Should().BeNull();
        (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.BuildId.Should().Be(buildId);
    }

    [Fact]
    public async Task Create_WithOtherEditionBuild_RefusedNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var buildId = await AddBuildAsync("other", BuildEdition.Text(DndVersion.Edition2024));

        var result = await Service().CreateAsync(1, Input(DndVersion.Edition2014) with { BuildId = buildId }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Be($"That build is for {BuildEdition.Text(DndVersion.Edition2024)}");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_WithMissingBuild_RefusedNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { BuildId = 9999 }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Be("That build no longer exists");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_WithoutBuild_BuildIdNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input(), Ct);

        result.Error.Should().BeNull();
        (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.BuildId.Should().BeNull();
    }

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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Lawful Awesome")]
    public async Task Create_WithoutValidAlignment_ReturnsErrorAndSavesNothing(string alignment)
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { Alignment = alignment }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Be("Pick an alignment");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("lawful good", "Lawful Good")]
    [InlineData("True Neutral", "Neutral")]
    [InlineData("Chaotic Evil", "Chaotic Evil")]
    public async Task Create_SavesCanonicalAlignment(string typed, string saved)
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { Alignment = typed }, Ct);

        result.Error.Should().BeNull();
        var hero = (await _heroes.GetAllByUserAsync(1)).Single();
        hero.Hero.LatestSnapshot!.Sheet.Alignment.Should().Be(saved);
    }

    [Fact]
    public async Task Create_PointBuyOverBudget_ReturnsErrorAndSavesNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input(method: "pointbuy", scores: new AbilityScores(15, 15, 15, 15, 8, 8)), Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("over");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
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
    public async Task Create_UnknownBackground_ReturnsError()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input(background: "Nowhere"), Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Nowhere");
    }

    [Fact]
    public async Task Create_Fighter_SavesLevel1WithHp()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input(), Ct);

        result.Error.Should().BeNull();
        var hero = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value;
        hero.Hero.CampaignId.Should().BeNull();
        var sheet = hero.Hero.LatestSnapshot!.Sheet;
        sheet.Level.Should().Be(1);
        sheet.MaxHitPoints.Should().Be(12); // d10 + CON 14 (+2)
        sheet.CurrentHitPoints.Should().Be(12);
        sheet.LevelHistory.Should().ContainSingle();
        sheet.Origin!.Skills.Should().Contain("Athletics");
        (await _heroes.GetSnapshotsAsync(1, result.HeroId.Value)).Should().ContainSingle()
            .Which.SessionLabel.Should().Be("Level 1 (Fighter 1)");
    }

    [Fact]
    public async Task Create_MissingName_Error()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input(name: "  "), Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().NotBeNullOrEmpty();
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_EngineRefusesStep_ErrorAndNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with { Level1Choices = new Dictionary<string, string> { ["skills"] = "Acrobatics,Perception" } };

        var result = await Service().CreateAsync(1, input, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Fighting Style").And.NotContain("Parameter");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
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
    public async Task Create_2014FixedIncreasesComeFromCorpus_ClientBonusRefused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { Increases = new() { ["str"] = 9 } }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().NotBeNullOrEmpty();
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_2014HalfElf_FixedPlusValidatedChoosePicks()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ok = Input() with { Species = "Half-Elf", Increases = new() { ["dex"] = 1, ["con"] = 1 } };

        var result = await Service().CreateAsync(1, ok, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Charisma.Should().Be(12);
        sheet.Dexterity.Should().Be(14);
        sheet.Constitution.Should().Be(15);
    }

    [Theory]
    [InlineData("dex", "dex")]   // same ability twice collapses to one pick
    [InlineData("dex", "cha")]   // not in the choose list
    [InlineData("dex", "")]      // only one pick
    public async Task Create_2014HalfElf_BadChoosePicks_Refused(string first, string second)
    {
        using var _ = pg.Session.RunAsUser(1);
        var picks = new Dictionary<string, int> { [first] = 1 };
        if (second.Length > 0 && second != first) picks[second] = 1;
        if (second == first) picks[first] = 2;

        var result = await Service().CreateAsync(1, Input() with { Species = "Half-Elf", Increases = picks }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Choose 2 different abilities");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_OpenGrantPicks_StoredButNotBeyondWhatBooksAllow()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ok = Input() with { ExtraGrants = new() { ["Language"] = "Elvish" } };
        var tooMany = Input() with { ExtraGrants = new() { ["Language"] = "Elvish, Dwarvish" } };

        var good = await Service().CreateAsync(1, ok, Ct);
        var bad = await Service().CreateAsync(1, tooMany, Ct);

        good.Error.Should().BeNull();
        (await _heroes.GetForUserAsync(good.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet.Languages.Should().Contain("Elvish");
        bad.HeroId.Should().BeNull();
    }

    [Fact]
    public async Task Create_OpenSkillAndFeatPicks_LandOnTheSheet_FeatLabelledOriginFeat()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with { ExtraGrants = new() { ["Skill"] = "History", ["Feat"] = "Alert" } };

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().BeNull();
        var sheet = (await _heroes.GetForUserAsync(result.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.SkillProficiencies.Should().Contain("History");
        sheet.Features.Should().Contain(f => f.Name == "Alert" && f.Description == "Origin feat");
    }

    [Theory]
    [InlineData("Athletics")]    // already granted by the background
    [InlineData("Basket Weaving")] // not one of the 18 skills
    public async Task Create_OpenSkillPick_MustBeNewAndOnTheList(string skill)
    {
        using var _ = pg.Session.RunAsUser(1);
        var result = await Service().CreateAsync(1, Input() with { ExtraGrants = new() { ["Skill"] = skill } }, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().NotBeNullOrEmpty();
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ClassSkillAlreadyGrantedByBackground_Refused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with
        {
            Level1Choices = new Dictionary<string, string> { ["skills"] = "Athletics,Perception", ["fightingStyle"] = "Defense" },
        };

        var result = await Service().CreateAsync(1, input, Ct);

        result.HeroId.Should().BeNull();
        result.Error.Should().Contain("Athletics");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Create_SetsSpeedInitiativeAndUnarmoredAc()
    {
        using var _ = pg.Session.RunAsUser(1);
        var plain = await Service().CreateAsync(1, Input(), Ct);
        var woodElf = await Service().CreateAsync(1, Input() with { Species = "Wood Elf" }, Ct);

        var sheet = (await _heroes.GetForUserAsync(plain.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet;
        sheet.Speed.Should().Be(30);
        sheet.Initiative.Should().Be(1);   // DEX 13
        sheet.ArmorClass.Should().Be(11);
        (await _heroes.GetForUserAsync(woodElf.HeroId!.Value, 1))!.Value.Hero.LatestSnapshot!.Sheet.Speed.Should().Be(35);
    }

    [Fact]
    public async Task Create_ClassNotInCorpus_ErrorAndNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var input = Input() with { Class = "Blood Hunter" };

        var result = await Service().CreateAsync(1, input, Ct);

        result.Error.Should().Contain("not in the 2014 books on file");
        (await _heroes.GetAllByUserAsync(1)).Should().BeEmpty();
    }
}
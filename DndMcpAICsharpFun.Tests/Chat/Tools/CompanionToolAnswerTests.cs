using System.Text.Encodings.Web;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.CharacterAdvice;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

/// <summary>
/// What the companion tools answer today, called the way a model calls them. These tests stay as they are when the
/// tools are moved; a few answers are pinned because they are today's, not because they are the best ones.
/// </summary>
[Collection("postgres")]
public sealed class CompanionToolAnswerTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Caller = 42, Other = 7;
    private const string NoCampaignAccess = "Campaign not found or not available to the caller.";
    private const string NoHeroAccess = "Hero snapshot not found or not owned by the caller.";

    private static readonly JsonSerializerOptions Plain = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly IRagRetrievalService _rag = Substitute.For<IRagRetrievalService>();
    private readonly List<RetrievalQuery> _queries = [];
    private ServiceProvider _services = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _rag.SearchAsync(Arg.Do<RetrievalQuery>(_queries.Add), Arg.Any<CancellationToken>()).Returns([]);
        _services = CompanionSet.Services(
            new TestDb(pg), pg.Gate, new LevelUpHerolessTests.FighterRetrieval(), _rag, new Goblins());

        await using var db = pg.NewContext();
        db.Users.Add(new User(Caller, "caller"));
        db.Users.Add(new User(Other, "other"));
        await db.SaveChangesAsync(Ct);
    }

    public async ValueTask DisposeAsync() => await _services.DisposeAsync();

    // ---------------------------------------------------------------- calculate_crafting

    private const string Xge = "\"citation\":\"Xanathar's Guide to Everything / PHB — Crafting (downtime)\"}";
    private const string XgeMagic = "\"citation\":\"Xanathar's Guide to Everything — Crafting Magic Items\"}";
    private const string Phb24 = "\"citation\":\"Player's Handbook (2024) — Crafting Nonmagical Items\"";
    private const string Dmg24 =
        "\"citation\":\"Dungeon Master's Guide (2024) — Crafting Magic Items\"," +
        "\"note\":\"Consumable items other than Spell Scrolls take half the time and cost (DMG 2024).\"}";
    private const string MoreHelpers = ",\"note\":\"Normally only one other character can assist (PHB 2024); the DM may allow more.\"}";

    [Fact]
    public async Task Crafting_is_counted_by_each_editions_rules()
    {
        using var _ = new AssertionScope();

        // A nonmagical item is counted in workweeks in 2014.
        foreach (var (crafters, start) in new (int?, string)[]
        {
            (null, "{\"kind\":\"nonmagical\",\"materialsGp\":750,\"totalWorkweeks\":30,\"perCrafterWorkweeks\":30,\"days\":150,\"crafters\":1,"),
            (3, "{\"kind\":\"nonmagical\",\"materialsGp\":750,\"totalWorkweeks\":30,\"perCrafterWorkweeks\":10,\"days\":50,\"crafters\":3,"),
        })
        {
            (await Craft(DndVersion.Edition2014, 1500, null, crafters)).Should().Be(start + Xge, $"2014, {crafters} crafters");
        }

        // A nonmagical item is counted in days in 2024.
        foreach (var (crafters, start, end) in new (int?, string, string)[]
        {
            (null, "{\"kind\":\"nonmagical\",\"materialsGp\":750,\"days\":150,\"crafters\":1,", "}"),
            (2, "{\"kind\":\"nonmagical\",\"materialsGp\":750,\"days\":75,\"crafters\":2,", "}"),
            // Three crafters are counted as two, and the note says why.
            (3, "{\"kind\":\"nonmagical\",\"materialsGp\":750,\"days\":75,\"crafters\":2,", MoreHelpers),
        })
        {
            (await Craft(DndVersion.Edition2024, 1500, null, crafters)).Should().Be(start + Phb24 + end, $"2024, {crafters} crafters");
        }

        (await Craft(DndVersion.Edition2024, int.MaxValue, null, null)).Should().Be(
            "{\"kind\":\"nonmagical\",\"materialsGp\":1073741823,\"days\":214748365,\"crafters\":1," + Phb24 + "}",
            "the largest market value");
        (await Craft(DndVersion.Edition2024, 100, " ", null)).Should().Be(
            "{\"kind\":\"nonmagical\",\"materialsGp\":50,\"days\":10,\"crafters\":1," + Phb24 + "}",
            "a blank rarity beside a market value is ignored");

        // A magic item is priced by its rarity in both editions.
        foreach (var (given, rarity, workweeks, days, gold) in new[]
        {
            ("common", "Common", 1, 5, 50),
            ("Uncommon", "Uncommon", 2, 10, 200),
            ("rare", "Rare", 10, 50, 2000),
            (" Very Rare ", "VeryRare", 25, 125, 20000),
            ("veryrare", "VeryRare", 25, 125, 20000),
            ("very-rare", "VeryRare", 25, 125, 20000),
            ("LEGENDARY", "Legendary", 50, 250, 100000),
        })
        {
            // Crafters make no difference to a magic item.
            (await Craft(DndVersion.Edition2014, null, given, 3)).Should().Be(
                $"{{\"kind\":\"magic-item\",\"rarity\":\"{rarity}\",\"workweeks\":{workweeks},\"goldCostGp\":{gold}," + XgeMagic,
                $"rarity '{given}' in 2014");
            (await Craft(DndVersion.Edition2024, null, given, 3)).Should().Be(
                $"{{\"kind\":\"magic-item\",\"rarity\":\"{rarity}\",\"days\":{days},\"goldCostGp\":{gold}," + Dmg24,
                $"rarity '{given}' in 2024");
        }
    }

    [Fact]
    public async Task Crafting_says_what_is_wrong_with_its_input()
    {
        const string one = "Supply exactly ONE of marketValue (nonmagical item) or rarity (magic item).";
        const string positive = "marketValue must be a positive gold amount.";
        using var _ = new AssertionScope();
        foreach (var (value, rarity, error) in new (int?, string?, string)[]
        {
            (null, null, one), (null, "  ", one), (100, "rare", one), (0, "rare", one),
            (0, null, positive), (-5, null, positive),
            (null, "artifact", "Unknown rarity. Use common, uncommon, rare, very rare, or legendary."),
        })
        {
            foreach (var edition in new[] { DndVersion.Edition2014, DndVersion.Edition2024 })
                (await Craft(edition, value, rarity, null)).Should().Be(
                    $"{{\"error\":\"{error}\"}}", $"value {value}, rarity '{rarity}', {edition}");
        }
    }

    private Task<string> Craft(DndVersion edition, int? value, string? rarity, int? crafters) =>
        Call("calculate_crafting", new() { ["marketValue"] = value, ["rarity"] = rarity, ["crafters"] = crafters }, edition);

    // ---------------------------------------------------------------- plan_level_up

    private const string Missing = "plan_level_up needs a heroSnapshotId, or both className and currentLevel. Missing: ";

    [Fact]
    public async Task Level_up_without_a_hero_names_what_is_missing()
    {
        using var _ = new AssertionScope();
        foreach (var (className, level, missing) in new (string?, int?, string)[]
        {
            (null, null, "className, currentLevel."),
            ("Fighter", null, "currentLevel."),
            (null, 4, "className."),
        })
        {
            (await Call("plan_level_up", new() { ["className"] = className, ["currentLevel"] = level }))
                .Should().Be(Missing + missing, $"class {className}, level {level}");
        }
    }

    [Fact]
    public async Task Levels_1_to_19_are_planned_and_others_refused()
    {
        using var _ = new AssertionScope();
        foreach (var level in new[] { 0, 20 })
        {
            (await Call("plan_level_up", new() { ["className"] = "Fighter", ["currentLevel"] = level }))
                .Should().Be("currentLevel must be between 1 and 19.", $"level {level}");
        }

        foreach (var level in new[] { 1, 19 })
        {
            var plan = Json(await Call("plan_level_up", new() { ["className"] = "Fighter", ["currentLevel"] = level }));
            plan.GetProperty("candidates")[0].GetProperty("delta").GetProperty("newClassLevel").GetInt32()
                .Should().Be(level + 1, $"level {level}");
        }
    }

    [Fact]
    public async Task A_target_class_alone_is_the_class_being_levelled()
    {
        var byTarget = await Call("plan_level_up", new() { ["targetClass"] = "Fighter", ["currentLevel"] = 4 });
        var byName = await Call("plan_level_up", new() { ["className"] = "Fighter", ["currentLevel"] = 4 });

        Json(byTarget).GetProperty("candidates")[0].GetProperty("className").GetString().Should().Be("Fighter");
        Json(byTarget).GetProperty("candidates").GetRawText().Should().Be(Json(byName).GetProperty("candidates").GetRawText());
    }

    [Fact]
    public async Task Another_users_hero_without_class_and_level_is_answered_with_what_to_supply()
    {
        var hero = await SeedHeroAsync(Other);

        using var _ = new AssertionScope();
        foreach (var (className, level) in new (string?, int?)[] { (null, null), ("Fighter", null), (null, 4) })
        {
            (await Call("plan_level_up", new() { ["heroSnapshotId"] = hero, ["className"] = className, ["currentLevel"] = level }))
                .Should().Be($"No saved hero with id {hero}. Call plan_level_up again with className and currentLevel " +
                    "(and subclass if known), without heroSnapshotId.", $"class {className}, level {level}");
        }
    }

    [Fact]
    public async Task Another_users_hero_with_class_and_level_gives_the_plan_of_the_class_alone_and_says_so()
    {
        var hero = await SeedHeroAsync(Other);
        var args = new Dictionary<string, object?> { ["className"] = "Fighter", ["currentLevel"] = 4 };
        var alone = Json(await Call("plan_level_up", args));

        var answer = await Call("plan_level_up", new(args) { ["heroSnapshotId"] = hero });

        var plan = Json(answer);
        plan.GetProperty("candidates").GetRawText().Should().Be(alone.GetProperty("candidates").GetRawText());
        plan.GetProperty("heroName").GetString().Should().BeEmpty();
        plan.TryGetProperty("heroSnapshotId", out _).Should().BeFalse();
        plan.GetProperty("notes").EnumerateArray().Select(n => n.GetString()).Should().Equal(
            "HP gain shown without your Constitution modifier: add it.",
            $"Hero snapshot {hero} was not found among your heroes, so this plan uses only the class and level.");
        answer.Should().NotContain("Secret");
    }

    [Fact]
    public async Task Another_users_hero_with_a_level_outside_the_range_is_refused_without_a_word_about_the_hero()
    {
        var hero = await SeedHeroAsync(Other);

        (await Call("plan_level_up", new() { ["heroSnapshotId"] = hero, ["className"] = "Fighter", ["currentLevel"] = 20 }))
            .Should().Be("currentLevel must be between 1 and 19.");
    }

    [Fact]
    public async Task The_callers_own_hero_is_planned_from_its_sheet()
    {
        var hero = await SeedHeroAsync(Caller);

        var plan = Json(await Call("plan_level_up",
            new() { ["heroSnapshotId"] = hero, ["className"] = "Barbarian", ["currentLevel"] = 9 }));

        plan.GetProperty("heroName").GetString().Should().Be("Secret");
        plan.GetProperty("heroSnapshotId").GetInt64().Should().Be(hero);
        plan.GetProperty("candidates")[0].GetProperty("className").GetString().Should().Be("Fighter");
    }

    // ---------------------------------------------------------------- ask_setting_lore

    [Fact]
    public async Task Another_users_campaign_is_answered_from_the_books_alone()
    {
        var theirs = await SeedCampaignAsync(Other, "Eberron");

        using var _ = new AssertionScope();
        foreach (var setting in new[] { null, "Ravenloft" })
        {
            _queries.Clear();
            var args = new Dictionary<string, object?> { ["question"] = "Who rules?", ["setting"] = setting };
            var withoutCampaign = await Call("ask_setting_lore", args);

            var answer = await Call("ask_setting_lore", new(args) { ["campaignId"] = theirs });

            answer.Should().Be(withoutCampaign, $"setting {setting}");
            _queries.Should().HaveCount(2, $"setting {setting}");
            _queries[1].Should().BeEquivalentTo(_queries[0], $"setting {setting}");
            (_queries[1].SourceKeys ?? []).Should().NotContain("ERLW", $"setting {setting}");
            _queries[1].Version.Should().BeNull($"setting {setting}");
        }
    }

    [Fact]
    public async Task A_named_setting_without_a_campaign_reads_its_books()
    {
        var answer = Json(await Call("ask_setting_lore", new() { ["question"] = "Who rules?", ["setting"] = "Eberron" }));

        answer.GetProperty("setting").GetString().Should().Be("Eberron");
        answer.GetProperty("passages").GetArrayLength().Should().Be(0);
        _queries.Should().ContainSingle().Which.SourceKeys.Should().Equal("ERLW", "PHB", "DMG", "MM");
    }

    [Fact]
    public async Task The_callers_campaign_decides_the_setting()
    {
        var mine = await SeedCampaignAsync(Caller, "Eberron");

        var answer = Json(await Call("ask_setting_lore",
            new() { ["question"] = "Who rules?", ["setting"] = "Ravenloft", ["campaignId"] = mine }));

        answer.GetProperty("setting").GetString().Should().Be("Eberron");
        _queries.Should().ContainSingle().Which.SourceKeys.Should().Equal("ERLW", "PHB", "DMG", "MM");
    }

    // ---------------------------------------------------------------- build_encounter

    [Fact]
    public async Task A_built_encounter_groups_the_same_monster()
    {
        var mine = await SeedCampaignAsync(Caller, null, heroes: 4);

        var answer = await Call("build_encounter", new() { ["difficulty"] = "Medium", ["campaignId"] = mine });

        var built = Json(answer);
        built.EnumerateObject().Select(p => p.Name).Should().Equal(
            "difficulty", "totalMonsterXp", "adjustedXp", "fullyMatched", "partyLevels", "groups");
        built.GetProperty("partyLevels").EnumerateArray().Select(l => l.GetInt32()).Should().Equal(3, 3, 3, 3);
        var groups = built.GetProperty("groups").EnumerateArray().ToList();
        groups.Should().ContainSingle();
        groups[0].GetProperty("monster").GetProperty("name").GetString().Should().Be("Goblin");
        groups[0].GetProperty("count").GetInt32().Should().BeGreaterThan(1);
    }

    [Fact]
    public async Task An_owned_campaigns_edition_wins_unless_the_caller_named_one()
    {
        var mine = await SeedCampaignAsync(Caller, null, heroes: 4, DndVersion.Edition2024);
        var args = new Dictionary<string, object?>
        {
            ["campaignId"] = mine,
            ["difficulty"] = "Medium",
            ["monsters"] = new[] { new { name = "goblin", quantity = 8 } },
        };
        // The same party with no campaign edition to read: what each edition answers by itself.
        var as2014 = await SeedCampaignAsync(Caller, null, heroes: 4, DndVersion.Edition2014);
        var other = new Dictionary<string, object?>(args) { ["campaignId"] = as2014 };
        await UseSearchAsync(GoblinSearch());

        using var _ = new AssertionScope();
        foreach (var tool in new[] { "build_encounter", "rate_encounter" })
        {
            var chat = await Call(tool, args, DndVersion.Edition2014);
            var named = await Call(tool, args, DndVersion.Edition2014, explicitEdition: true);

            chat.Should().Be(await Call(tool, other, DndVersion.Edition2024, explicitEdition: true), tool);
            named.Should().Be(await Call(tool, other, DndVersion.Edition2014), tool);
            chat.Should().NotBe(named, tool);
        }
    }

    [Fact]
    public async Task An_encounter_without_a_campaign_is_refused()
    {
        var act = () => Call("build_encounter", new() { ["difficulty"] = "Hard" });

        await act.Should().ThrowExactlyAsync<ArgumentException>().WithMessage("supply campaignId or partyLevels");
    }

    // ---------------------------------------------------------------- foreign ids

    [Fact]
    public async Task Another_users_hero_is_refused()
    {
        var hero = await SeedHeroAsync(Other);

        using var _ = new AssertionScope();
        foreach (var tool in new[] { "resolve_character_feature", "multiclass_prerequisites", "critique_build" })
        {
            var act = () => Call(tool, new() { ["heroSnapshotId"] = hero, ["feature"] = "spell slots", ["targetClass"] = "Rogue" });

            await act.Should().ThrowExactlyAsync<UnauthorizedAccessException>(tool).WithMessage(NoHeroAccess, tool);
        }
    }

    [Fact]
    public async Task Another_users_campaign_is_refused()
    {
        var theirs = await SeedCampaignAsync(Other, "Eberron", heroes: 4);

        using var _ = new AssertionScope();
        foreach (var tool in new[] { "rate_encounter", "build_encounter", "prep_session" })
        {
            var act = () => Call(tool, new()
            {
                ["campaignId"] = theirs,
                ["difficulty"] = "Hard",
                ["theme"] = "intrigue",
                ["npcArchetype"] = "Spy",
                ["monsters"] = Array.Empty<object>(),
            });

            await act.Should().ThrowExactlyAsync<UnauthorizedAccessException>(tool).WithMessage(NoCampaignAccess, tool);
            _queries.Should().BeEmpty(tool);
        }
    }

    [Fact]
    public async Task An_npc_for_another_users_campaign_uses_the_books_alone()
    {
        var theirs = await SeedCampaignAsync(Other, "Eberron");
        await UseSearchAsync(GoblinSearch());
        var args = new Dictionary<string, object?> { ["concept"] = "a spy", ["archetype"] = "Spy", ["theme"] = "a heist crew" };

        using var _ = new AssertionScope();
        foreach (var tool in new[] { "generate_npc", "generate_npc_party" })
        {
            _queries.Clear();
            var without = await Call(tool, args);
            _queries.Should().BeEmpty(tool);   // no setting and no campaign: no lore is read

            var answer = await Call(tool, new(args) { ["campaignId"] = theirs });

            _queries.Should().ContainSingle(tool).Which.SourceKeys.Should().BeNull(tool);
            Json(answer).GetProperty("settingLore").GetProperty("passages").GetArrayLength().Should().Be(0, tool);
            Json(without).TryGetProperty("settingLore", out var _).Should().BeFalse(tool);
        }
    }

    // ---------------------------------------------------------------- other answers the move could change

    [Fact]
    public async Task Rules_passages_are_sent_once_without_the_topic_groups()
    {
        var answer = Json(await Call("ask_rules",
            new() { ["question"] = "Can I grapple?", ["ruleTopics"] = new[] { "grappling", "prone" } }));

        answer.GetProperty("topics").GetArrayLength().Should().Be(0);
        _queries.Should().HaveCount(3);
    }

    [Fact]
    public async Task Downtime_is_planned_from_both_editions_books_whatever_the_chats_edition()
    {
        await Call("plan_downtime", new() { ["activity"] = "carousing" }, DndVersion.Edition2024);

        _queries.Should().ContainSingle().Which.Version.Should().BeNull();
    }

    [Fact]
    public async Task Multiclass_without_a_saved_hero_gives_the_general_rule()
    {
        var answer = Json(await Call("multiclass_prerequisites", new() { ["heroSnapshotId"] = 0, ["targetClass"] = "Rogue" }));

        answer.GetRawText().Should().Contain("Dexterity").And.Contain("13");
    }

    // ---------------------------------------------------------------- calling

    /// <summary>Calls a tool with arguments bound from JSON, as a model's are; a null argument is left out.
    /// A text answer is returned as it is, an object as compact JSON.</summary>
    private async Task<string> Call(
        string tool, Dictionary<string, object?> args, DndVersion edition = DndVersion.Edition2014,
        bool explicitEdition = false)
    {
        using var _ = pg.Session.RunAsUser(Caller);
        using var scope = _services.CreateScope();
        var function = scope.ServiceProvider.GetRequiredService<CompanionToolset>()
            .CompanionTools(Caller, edition, explicitEdition).Cast<AIFunction>().Single(f => f.Name == tool);

        var bound = new AIFunctionArguments();
        foreach (var (name, value) in args)
        {
            if (value is not null) bound[name] = JsonSerializer.SerializeToElement(value);
        }

        var result = (JsonElement)(await function.InvokeAsync(bound, Ct))!;
        return result.ValueKind == JsonValueKind.String ? result.GetString()! : JsonSerializer.Serialize(result, Plain);
    }

    private static JsonElement Json(string answer) => JsonDocument.Parse(answer).RootElement;

    /// <summary>The set again, over another entity search.</summary>
    private async Task UseSearchAsync(IEntityRetrievalService search)
    {
        await _services.DisposeAsync();
        _services = CompanionSet.Services(new TestDb(pg), pg.Gate, search, _rag, new Goblins());
    }

    // ---------------------------------------------------------------- data

    /// <summary>A campaign of <paramref name="owner"/> with heroes of level 3.</summary>
    private async Task<long> SeedCampaignAsync(
        long owner, string? setting, int heroes = 0, DndVersion edition = DndVersion.Edition2014)
    {
        var campaign = await pg.CampaignAsync(owner, "Table", edition);
        await using var db = pg.NewContext();
        var row = await db.Campaigns.FindAsync([campaign], Ct);
        db.Entry(row!).Property(c => c.Setting).CurrentValue = setting;
        await db.SaveChangesAsync(Ct);
        for (var i = 0; i < heroes; i++) await AddHeroAsync(campaign, owner);
        return campaign;
    }

    /// <summary>The snapshot id of a level 3 Fighter named "Secret".</summary>
    private async Task<long> SeedHeroAsync(long owner) => await AddHeroAsync(await SeedCampaignAsync(owner, null), owner);

    private async Task<long> AddHeroAsync(long campaign, long owner)
    {
        var user = await pg.FreePlayerAsync(campaign, owner);
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Secret", DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Fighter", "", 3);
        var snapshot = new HeroSnapshot(0, hero.Id, 1, "L3", 3, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync(Ct);
        return snapshot.Id;
    }

    private sealed class Goblins : IEncounterMonsterSource
    {
        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct,
            string? environment = null) =>
            Task.FromResult<IReadOnlyList<MonsterRef>>([new MonsterRef("mm.monster.goblin", "Goblin", 0.25, 50)]);
    }

    /// <summary>A search that finds a monster of whatever name is asked for.</summary>
    private static IEntityRetrievalService GoblinSearch()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(call => new List<EntityDiagnosticResult>
            {
                new("mm.monster.goblin", EntityType.Monster, call.Arg<EntitySearchQuery>().QueryText, "MM",
                    "Edition2014", null, [], "pt", Json("""{"cr":"1/4"}"""), 0.9f),
            });
        return search;
    }
}
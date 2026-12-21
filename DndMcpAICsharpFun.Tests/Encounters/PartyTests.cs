using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.AI;

using ZiggyCreatures.Caching.Fusion;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>A weapon store that knows a Longsword (martial, 1d8).</summary>
internal sealed class LongswordStore : IEntityRetrievalService
{
    public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse("""{"type":"M","weaponCategory":"martial","dmg1":"1d8","property":["V"]}""");
        IReadOnlyList<EntityEnvelope> list = query.Type == EntityType.Weapon
            ? [new EntityEnvelope("PHB.weapon.Longsword", EntityType.Weapon, "Longsword", "PHB", query.Edition ?? "", 1,
                new FirstAppearance("PHB", query.Edition ?? "", 1), [], [], "", doc.RootElement.Clone())]
            : [];
        return Task.FromResult(list);
    }

    public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
    public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) => Task.FromResult<IList<EntitySearchResult>>([]);
    public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) => Task.FromResult(new EntitySetResult(0, 0, []));
    public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
        Task.FromResult<IList<EntityDiagnosticResult>>([]);
}

internal static class SheetTestExtensions
{
    public static CharacterSheet WithFeature(this CharacterSheet sheet, string name)
    {
        sheet.Features.Add(new CharacterFeature { Name = name });
        return sheet;
    }
}

/// <summary>The party of the Encounter builder: real levels, hero lines from the sheet, and what row-level security shows.</summary>
[Collection("postgres")]
public sealed class PartyTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    internal static CharacterSheet Fighter(int level = 5)
    {
        var sheet = new CharacterSheet
        {
            Strength = 16, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10,
            ArmorClass = 18, MaxHitPoints = 44, Equipment = ["Longsword", "Shield"], AttunedItems = ["Ring of Protection"],
            WeaponProficiencies = ["Simple weapons", "Martial weapons"],
        };
        sheet.SetSingleClass("Fighter", "", level);
        return sheet;
    }

    internal static CharacterSheet Cleric()
    {
        var sheet = new CharacterSheet
        {
            Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 16, Charisma = 10,
            ArmorClass = 16, MaxHitPoints = 30, SpellcastingAbility = "Wisdom", SpellSaveDC = 14, SpellAttackBonus = 6,
        };
        sheet.SetSingleClass("Cleric", "", 3);
        return sheet;
    }

    private PartyService Service() => ServiceFor(pg);

    internal static PartyService ServiceFor(PostgresFixture pg)
    {
        var db = new TestDb(pg);
        return new PartyService(
            new HeroRepository(db, TimeProvider.System, pg.Gate),
            new CampaignRepository(db, TimeProvider.System, pg.Gate, pg.Session),
            new WeaponLookup(new LongswordStore(), new FusionCache(new FusionCacheOptions())));
    }

    internal static async Task<long> PracticeHeroAsync(PostgresFixture pg, long userId, string name, CharacterSheet sheet)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, null, name, DateTime.UtcNow) { UserId = userId, PracticeEdition = DndVersion.Edition2014 };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", sheet.Level, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return hero.Id;
    }

    // ---- pure: levels, thresholds, lines ----

    [Fact]
    public void The_party_levels_are_the_total_levels_of_the_picked_heroes_and_drive_the_thresholds()
    {
        var multi = Fighter(3);
        multi.Classes = [new ClassLevel { Class = "Fighter", Level = 3 }, new ClassLevel { Class = "Rogue", Level = 2 }];
        static PartyHero Hero(long id, CharacterSheet s) =>
            new(id, "H" + id, "Fighter", s.Level, 18, 40, null, null, [], null, DndVersion.Edition2014);
        PartyEntry[] party = [new(Hero(1, multi)), new(Hero(2, Cleric()))];

        var levels = PartyRules.Levels(party);

        levels.Should().Equal(5, 3);
        var rating = LiveRating.Compute(levels, [], DndVersion.Edition2014, Difficulty.Medium);
        rating.Boundaries.Select(b => b.MinXp).Should().Equal(EncounterMath.PartyBudget([5, 3], DndVersion.Edition2014));
        LiveRating.Compute(levels, [], DndVersion.Edition2024, Difficulty.Medium).Boundaries.Select(b => b.MinXp)
            .Should().Equal(EncounterMath.PartyBudget([5, 3], DndVersion.Edition2024));
    }

    [Fact]
    public async Task A_fighter_line_shows_level_ac_hp_the_longsword_attack_and_damage_and_the_attuned_items()
    {
        var s = Service();
        var hero = new Hero(9, null, "Brann", DateTime.UtcNow) { UserId = OwnerId, LatestSnapshot = new HeroSnapshot(1, 9, 0, "", 5, DateTime.UtcNow, Fighter()) };

        var line = await s.BuildAsync(hero, "World", DndVersion.Edition2014, Ct);

        line.Level.Should().Be(5);
        line.Ac.Should().Be(18);
        line.MaxHp.Should().Be(44);
        line.Weapon.Should().Be("Longsword: +6 to hit, 1d8+3");
        line.Caster.Should().BeNull();
        line.Items.Should().Equal("Ring of Protection");
        line.Label.Should().Be("Brann — Fighter 5 (World)");
        line.Summary.Should().Contain("AC 18").And.Contain("HP 44").And.Contain("Longsword: +6 to hit, 1d8+3").And.Contain("Ring of Protection");
    }

    [Fact]
    public async Task A_hero_carries_the_numbers_the_fight_estimate_reads()
    {
        var hero = new Hero(9, null, "Brann", DateTime.UtcNow) { UserId = OwnerId, LatestSnapshot = new HeroSnapshot(1, 9, 0, "", 5, DateTime.UtcNow, Fighter()) };
        var line = await Service().BuildAsync(hero, "World", DndVersion.Edition2014, Ct);

        line.WeaponToHit.Should().Be(6);
        line.WeaponDamageAverage.Should().Be(7.5);
        line.WeaponDamageDice.Should().Be("1d8+3");
        line.AttacksPerRound.Should().Be(1, "the sheet lists no Extra Attack");
        line.SpellSaveDc.Should().BeNull();
        line.SpellAttack.Should().BeNull();

        var caster = new Hero(10, null, "Sela", DateTime.UtcNow) { UserId = OwnerId, LatestSnapshot = new HeroSnapshot(1, 10, 0, "", 3, DateTime.UtcNow, Cleric()) };
        var c = await Service().BuildAsync(caster, null, DndVersion.Edition2014, Ct);
        c.SpellSaveDc.Should().Be(14);
        c.SpellAttack.Should().Be(6);
        c.WeaponToHit.Should().BeNull("no weapon is known: never guessed");
        c.WeaponDamageAverage.Should().BeNull();
    }

    [Fact]
    public void Extra_attack_on_the_sheet_gives_more_attacks_and_a_fighter_gets_a_third_at_11()
    {
        var sheet = Fighter(11);
        PartyService.AttacksFor(sheet).Should().Be(1);
        sheet.Features.Add(new CharacterFeature { Name = "Extra Attack" });
        PartyService.AttacksFor(sheet).Should().Be(3);
        PartyService.AttacksFor(Fighter(5).WithFeature("Extra Attack")).Should().Be(2);
    }

    [Fact]
    public async Task A_caster_line_shows_the_spell_dc_and_attack()
    {
        var hero = new Hero(9, null, "Mira", DateTime.UtcNow) { UserId = OwnerId, LatestSnapshot = new HeroSnapshot(1, 9, 0, "", 3, DateTime.UtcNow, Cleric()) };

        var line = await Service().BuildAsync(hero, null, DndVersion.Edition2014, Ct);

        line.Caster.Should().Be("spell DC 14, spell attack +6");
        line.Weapon.Should().BeNull();
        line.Summary.Should().Contain("no known weapon");
    }

    [Fact]
    public void A_weapon_the_sheet_cannot_rate_says_bonus_unknown_instead_of_guessing()
    {
        var sheet = Fighter();
        sheet.WeaponProficiencies = ["{@filter martial weapons|items}"]; // markup it cannot read: proficiency unknown
        var text = PartyService.WeaponText(sheet, DndVersion.Edition2014, new WeaponInfo("Longsword", "martial", "1d8", false, false));

        text.Should().Be("Longsword: to-hit bonus unknown, 1d8+3");

        var dueling = Fighter();
        dueling.Features.Add(new CharacterFeature { Name = "Dueling" });
        PartyService.WeaponText(dueling, DndVersion.Edition2014, new WeaponInfo("Longsword", "martial", "1d8", false, false))
            .Should().Be("Longsword: +6 to hit, 1d8 + bonus unknown");
    }

    [Fact]
    public void The_advisor_lines_carry_the_page_only_switches()
    {
        var hero = new PartyHero(1, "Brann", "Fighter", 5, 18, 44, "Longsword: +6 to hit, 1d8+3", null, [], null, DndVersion.Edition2014);

        var lines = PartyRules.AdvisorLines([new PartyEntry(hero, true, "  Bless ")]);

        lines.Should().ContainSingle().Which.Should().Contain("AC 18").And.Contain("blessed").And.Contain("concentrating on Bless");
    }

    // ---- row-level security ----

    [Fact]
    public async Task All_of_my_heroes_are_offered_with_a_label_and_nobody_elses()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        await Components.ComponentWorld.HeroAsync(pg, c, PlayerId, "Pip", Fighter(4));
        await PracticeHeroAsync(pg, PlayerId, "Solo", Cleric());
        await Components.ComponentWorld.HeroAsync(pg, c, OwnerId, "Dm hero", Fighter());
        await PracticeHeroAsync(pg, StrangerId, "Secret", Fighter());

        using var user = pg.Session.RunAsUser(PlayerId);
        var mine = await Service().MyHeroesAsync(PlayerId);

        mine.Select(m => m.Label).Should().BeEquivalentTo("Pip — Fighter 4 (World)", "Solo — Cleric 3 (no campaign)");
        mine.Select(m => m.Level).Should().BeEquivalentTo([4, 3]);
    }

    [Fact]
    public async Task A_hero_the_user_cannot_read_is_not_returned_by_id()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        var mine = await Components.ComponentWorld.HeroAsync(pg, c, PlayerId, "Pip", Fighter());
        var secret = await PracticeHeroAsync(pg, StrangerId, "Secret", Fighter());

        using var user = pg.Session.RunAsUser(PlayerId);
        var found = await Service().ByIdsAsync(PlayerId, [secret, mine], Ct);

        found.Select(h => h.Name).Should().Equal("Pip");
    }

    [Fact]
    public async Task All_heroes_of_a_campaign_follow_the_users_role_in_it()
    {
        var c = await SeedCampaignAsync(pg, false, false);
        await Components.ComponentWorld.HeroAsync(pg, c, OwnerId, "Owner hero", Fighter());
        await Components.ComponentWorld.HeroAsync(pg, c, PlayerId, "Player hero", Cleric());

        using (pg.Session.RunAsUser(PlayerId))
        {
            var s = Service();
            (await s.CampaignsAsync(PlayerId)).Select(x => x.Name).Should().Equal("World");
            (await s.CampaignHeroesAsync(c, PlayerId, Ct)).Select(h => h.Name).Should().BeEquivalentTo("Owner hero", "Player hero");
        }

        using (pg.Session.RunAsUser(StrangerId))
        {
            var s = Service();
            (await s.CampaignsAsync(StrangerId)).Should().BeEmpty();
            (await s.CampaignHeroesAsync(c, StrangerId, Ct)).Should().BeEmpty();
        }
    }

    // ---- saving the party with the encounter ----

    [Fact]
    public async Task A_saved_encounter_keeps_the_hero_ids_and_a_quick_party_keeps_none()
    {
        var repo = new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System, new RecordingAnnouncer());
        static EncounterDraft Draft(string name, IReadOnlyList<long>? ids) => new(
            name, DndVersion.Edition2014, [new EncounterMonster("goblin", "Goblin", 2, 0.25, 50)], Difficulty.Hard, Difficulty.Medium,
            100, 200, null, null, [5, 3], ids);
        using var user = pg.Session.RunAsUser(OwnerId);

        await repo.SaveAsync(OwnerId, Draft("Real", [11, 12, 11]), Ct);
        await repo.SaveAsync(OwnerId, Draft("Quick", null), Ct);
        var page = await repo.ListPageAsync(OwnerId, null, 1, 20, Ct);

        page.Items.Single(e => e.Name == "Real").PartyHeroIds.Should().Equal(11, 12);
        page.Items.Single(e => e.Name == "Real").PartyLevels.Should().Equal(5, 3);
        page.Items.Single(e => e.Name == "Quick").PartyHeroIds.Should().BeEmpty();
    }

    // ---- themes from the monster data ----

    private static MonsterRef Typed(string name, double cr, string? type) =>
        new(name.ToLowerInvariant(), name, cr, 50, 0, 10, null, 12, ["forest"], type);

    [Fact]
    public void The_theme_choices_are_the_creature_types_in_the_data_and_filter_the_list()
    {
        MonsterRef[] pool = [Typed("Zombie", 0.25, "undead"), Typed("Ghoul", 1, "undead"), Typed("Wolf", 0.25, "beast"), Typed("Mystery", 1, null)];

        MonsterFilter.Types(pool).Should().Equal("beast", "undead");
        MonsterFilter.Apply(pool, null, null, null, null, "Undead").Select(m => m.Name).Should().Equal("Zombie", "Ghoul");
        MonsterFilter.Apply(pool, null, null, null, null, "").Should().HaveCount(4);
    }

    [Theory]
    [InlineData("""{"type":"undead","cr":"1"}""", "undead")]
    [InlineData("""{"type":{"type":"Humanoid","tags":["goblinoid"]}}""", "humanoid")]
    [InlineData("""{"type":{"choose":["fiend","undead"]}}""", null)]
    [InlineData("""{"cr":"1"}""", null)]
    public void The_creature_type_is_read_from_the_entity_fields(string json, string? expected)
    {
        using var doc = JsonDocument.Parse(json);
        MonsterTypes.Read(doc.RootElement).Should().Be(expected);
    }

    // ---- the advisor ----

    private sealed class CapturingChat(string answer) : IChatClient
    {
        public List<string> Prompts { get; } = [];

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Prompts.Add(string.Join("\n", messages.Select(m => m.Text)));
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, answer)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    [Fact]
    public async Task Suggest_on_an_empty_list_adds_resolved_monsters_and_the_prompt_names_the_party()
    {
        MonsterRef[] pool = [Typed("Zombie", 0.25, "undead"), Typed("Ghoul", 1, "undead")];
        var chat = new CapturingChat("""{"proposals":[{"title":"Ambush","note":"x","changes":[{"op":"add","monster":"Ghoul","count":2},{"op":"add","monster":"Zombie","count":3},{"op":"add","monster":"Lich","count":1}]}]}""");
        var party = new[] { 5, 5 };
        var hero = new PartyHero(1, "Brann", "Fighter", 5, 18, 44, "Longsword: +6 to hit, 1d8+3", null, ["Ring of Protection"], null, DndVersion.Edition2014);
        var rating = LiveRating.Compute(party, [], DndVersion.Edition2014, Difficulty.Hard);
        var ctx = new AdvisorContext(party, DndVersion.Edition2014, null, "undead", Difficulty.Hard, [], rating,
            PartyRules.AdvisorLines([new PartyEntry(hero, true, "Bless")]));

        var result = await new EncounterAdvisor(chat).SuggestAsync(ctx, "deadly undead ambush", pool, Ct);

        result.Error.Should().BeNull();
        var proposal = result.Proposals.Should().ContainSingle().Which;
        // TargetFit then raises the strongest monster until the party's Hard band is reached.
        proposal.Monsters.Select(m => (m.Name, m.Count)).Should().Equal(("Ghoul", 7), ("Zombie", 3));
        proposal.Dropped.Should().Be(1);
        proposal.Rating.TotalXp.Should().Be(7 * 50 + 3 * 50);
        var prompt = chat.Prompts.Single();
        prompt.Should().Contain("Monsters: none yet").And.Contain("Brann").And.Contain("AC 18").And.Contain("HP 44")
            .And.Contain("Longsword: +6 to hit, 1d8+3").And.Contain("blessed").And.Contain("concentrating on Bless")
            .And.Contain("deadly undead ambush");
    }

    [Fact]
    public async Task Comment_needs_a_monster()
    {
        var rating = LiveRating.Compute([5], [], DndVersion.Edition2014, Difficulty.Hard);
        var ctx = new AdvisorContext([5], DndVersion.Edition2014, null, null, Difficulty.Hard, [], rating);

        var result = await new EncounterAdvisor(new CapturingChat("x")).CommentAsync(ctx, Ct);

        result.Text.Should().BeNull();
        result.Error.Should().Be(EncounterAdvisor.NeedMonsters);
    }
}

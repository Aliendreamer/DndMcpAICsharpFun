using System.Collections.Concurrent;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Gives the dice the faces the test wants, one per call; once they are used up every die shows 1.</summary>
public sealed class ScriptedRandom(params int[] faces) : IRandomSource
{
    private readonly ConcurrentQueue<int> _faces = new(faces);

    public int Next(int minInclusive, int maxExclusive) => _faces.TryDequeue(out var face) ? face : minInclusive;
}

/// <summary>Rolls and rerolls through the table's rolls actor: who may roll, who may reroll, and what is written.</summary>
[Collection("postgres")]
public sealed class RollsActorTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly long Owner = CampaignAccessWorld.OwnerId;
    private static readonly long Player = CampaignAccessWorld.PlayerId;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> CampaignAsync() => await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);

    private static RollRequest D20(long? heroId = null, RollPurpose? purpose = null) => new(
        new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, purpose ?? new RollPurpose(RollPurposeKind.Free, null), heroId);

    private static RollRequest DmRoll(string text = "Wandering monster") => new(
        new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, new RollPurpose(RollPurposeKind.Dm, text), null);

    private static RollLogPayload PayloadOf(CampaignLogEntry entry) => JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;

    private static async Task<long> RollAsPlayerAsync(FightHarness fight, long campaign, RollRequest? request = null)
    {
        using var _ = fight.AsUser(Player);
        var outcome = await fight.Rolls.RollAsync(campaign, Player, request ?? D20());
        outcome.Refusal.Should().Be(RollRefusal.None);
        return outcome.EntryId!.Value;
    }

    private static async Task<RollRefusal> AllowAsync(FightHarness fight, long campaign, long entry)
    {
        using var _ = fight.AsUser(Owner);
        return await fight.Rolls.AllowRerollAsync(campaign, Owner, entry);
    }

    private static async Task<CampaignLogEntry> EntryAsync(FightHarness fight, long campaign, long entry)
    {
        using var _ = fight.AsUser(Owner);
        var rolls = await fight.Rolls.GetAsync(campaign, Owner);
        return rolls!.History.Single(e => e.Id == entry);
    }

    private Task<long> RowCountAsync(FightHarness fight, long campaign) =>
        fight.ExecuteScalarAsync($"SELECT count(*) FROM \"CampaignLogEntries\" WHERE \"CampaignId\" = {campaign}");

    [Fact]
    public async Task The_DMs_roll_as_the_DM_a_player_for_their_hero_and_nobody_else_rolls()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(14, 14, 9));
        foreach (var who in new[] { AccessViewer.Owner, AccessViewer.CoDm })
        {
            var user = CampaignAccessWorld.UserOf(who);
            using var _ = fight.AsUser(user);

            var outcome = await fight.Rolls.RollAsync(campaign, user, DmRoll());

            outcome.Refusal.Should().Be(RollRefusal.None, $"{who}");
            var dmEntry = await EntryAsync(fight, campaign, outcome.EntryId!.Value);
            dmEntry.UserId.Should().Be(user);
            PayloadOf(dmEntry).Total.Should().Be(14);
        }

        var hero = await fight.HeroAsync("Aria", 10, 10);
        var entry = await RollAsPlayerAsync(fight, campaign, D20(hero, new RollPurpose(RollPurposeKind.Skill, "Athletics")));
        var saved = PayloadOf(await EntryAsync(fight, campaign, entry));
        saved.HeroId.Should().Be(hero);
        saved.Dice.Should().Equal(9);

        var rows = await RowCountAsync(fight, campaign);
        foreach (var who in new[] { AccessViewer.ViewerMember, AccessViewer.NonMember })
        {
            var user = CampaignAccessWorld.UserOf(who);
            using var _ = fight.AsUser(user);

            var outcome = await fight.Rolls.RollAsync(campaign, user, D20());

            outcome.Should().Be(new RollOutcome(RollRefusal.NotAllowed, null), $"{who}");
        }
        (await RowCountAsync(fight, campaign)).Should().Be(rows);

        await SomeoneElsesHeroIsRefusedAsync(fight, campaign);

        // An archived campaign refuses every roll.
        await fight.ExecuteAsync($"UPDATE \"Campaigns\" SET \"ArchivedAt\" = now() WHERE \"Id\" = {campaign}");

        foreach (var who in new[] { AccessViewer.Owner, AccessViewer.CoDm, AccessViewer.Player })
        {
            var user = CampaignAccessWorld.UserOf(who);
            using var _ = fight.AsUser(user);

            var outcome = await fight.Rolls.RollAsync(campaign, user, who == AccessViewer.Player ? D20() : DmRoll());

            outcome.Refusal.Should().Be(RollRefusal.NotAllowed, $"{who}");
        }
        (await RowCountAsync(fight, campaign)).Should().Be(rows);
    }

    private async Task SomeoneElsesHeroIsRefusedAsync(FightHarness fight, long campaign)
    {
        var before = await RowCountAsync(fight, campaign);
        var others = await fight.HeroAsync("Borin", 10, 10, userId: CampaignAccessWorld.CoDmId);
        var elsewhere = await pg.CampaignAsync(CampaignAccessWorld.StrangerId, "Other");
        var foreign = await fight.ExecuteScalarAsync(
            $"INSERT INTO \"Heroes\" (\"CampaignId\", \"Name\", \"CreatedAt\", \"UserId\") VALUES ({elsewhere}, 'Far', now(), {Player}) RETURNING \"Id\"");
        using var _ = fight.AsUser(Player);

        var theirs = await fight.Rolls.RollAsync(campaign, Player, D20(others));
        var notHere = await fight.Rolls.RollAsync(campaign, Player, D20(foreign));
        var missing = await fight.Rolls.RollAsync(campaign, Player, D20(987654));

        theirs.Refusal.Should().Be(RollRefusal.NotYourHero);
        notHere.Refusal.Should().Be(RollRefusal.NotYourHero);
        missing.Refusal.Should().Be(RollRefusal.NotYourHero);
        foreach (var standing in new[] { HeroStanding.Dead, HeroStanding.Former })
        {
            var gone = await fight.ExecuteScalarAsync(
                $"INSERT INTO \"Heroes\" (\"CampaignId\", \"Name\", \"CreatedAt\", \"UserId\", \"Standing\") VALUES ({campaign}, 'Gone', now(), {Player}, '{standing}') RETURNING \"Id\"");
            (await fight.Rolls.RollAsync(campaign, Player, D20(gone))).Refusal
                .Should().Be(RollRefusal.NotYourHero, $"a {standing} hero does not roll at the table");
        }
        (await RowCountAsync(fight, campaign)).Should().Be(before);
    }

    private static CharacterSheet PlainSheet()
    {
        var sheet = new CharacterSheet { Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        sheet.SetSingleClass("Rogue", "", 5);
        return sheet;
    }

    private static CharacterSheet PaladinSheet()
    {
        var sheet = PlainSheet();
        sheet.Charisma = 16;
        sheet.Features.Add(new CharacterFeature { Name = "Aura of Protection" });
        return sheet;
    }

    private static async Task<RollLogPayload> SaveAsync(FightHarness fight, long campaign, long hero)
    {
        var entry = await RollAsPlayerAsync(fight, campaign, D20(hero, new RollPurpose(RollPurposeKind.Save, "Wisdom")));
        return PayloadOf(await EntryAsync(fight, campaign, entry));
    }

    private sealed class CloakData : IClassDataSource
    {
        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) => Task.FromResult<ClassData?>(null);
        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) => Task.FromResult<SubclassFields?>(null);
        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>([]);
        public Task<MagicItemBonuses?> GetMagicItemAsync(string name, DndVersion edition, CancellationToken ct)
        {
            if (!string.Equals(name, "Cloak of Protection", StringComparison.OrdinalIgnoreCase)) return Task.FromResult<MagicItemBonuses?>(null);
            using var doc = JsonDocument.Parse("""{ "reqAttune": true, "bonusAc": "+1", "bonusSavingThrow": "+1" }""");
            return Task.FromResult<MagicItemBonuses?>(MagicItemBonuses.From(name, doc.RootElement));
        }
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task A_save_counts_the_cloak_of_protection_only_while_attuned(bool attuned, int bonus)
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(10), classData: new CloakData());
        var sheet = new CharacterSheet { Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        sheet.SetSingleClass("Rogue", "", 5);
        sheet.Equipment.Add("Cloak of Protection");
        if (attuned) sheet.AttunedItems.Add("Cloak of Protection");
        var hero = await fight.HeroAsync("Mira", 10, 10, userId: Player, sheet: sheet);

        var payload = await SaveAsync(fight, campaign, hero);

        payload.Bonus.Should().Be(bonus);
        payload.BonusUnknown.Should().BeFalse();
    }

    [Fact]
    public async Task The_aura_and_the_dueling_choice_reach_the_bonus()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(
            pg, campaign, random: new ScriptedRandom(10, 4, 4), weapons: WeaponsWith("Longsword"));
        await fight.HeroAsync("Sir Paul", 10, 10, userId: CampaignAccessWorld.CoDmId, sheet: PaladinSheet());
        var sheet = PlainSheet();
        sheet.Features.Add(new CharacterFeature { Name = "Dueling" });
        sheet.Equipment.Add("Longsword");
        var hero = await fight.HeroAsync("Mira", 10, 10, userId: Player, sheet: sheet);
        await fight.ExecuteAsync(
            $"INSERT INTO \"HeroAuraStates\" (\"HeroId\", \"CampaignId\", \"InAura\", \"AuraOn\") VALUES ({hero}, {campaign}, true, true)");

        var payload = await SaveAsync(fight, campaign, hero);

        payload.Bonus.Should().Be(3);
        payload.BonusUnknown.Should().BeFalse();

        foreach (var (oneWeapon, bonus) in new[] { (true, 2), (false, 0) })
        {
            var request = D20(hero, new RollPurpose(RollPurposeKind.WeaponDamage, "Longsword")) with { OneWeaponInHand = oneWeapon };
            var entry = await RollAsPlayerAsync(fight, campaign, request);

            var damage = PayloadOf(await EntryAsync(fight, campaign, entry));
            damage.Bonus.Should().Be(bonus, $"one weapon: {oneWeapon}");
            damage.BonusUnknown.Should().BeFalse();
        }
    }

    [Fact]
    public async Task Aura_data_unreadable_makes_save_unknown()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(
            pg, campaign, random: new ScriptedRandom(10), auras: new HeroAuraRepository(new ThrowingDb()));
        var hero = await fight.HeroAsync("Mira", 10, 10, userId: Player, sheet: PlainSheet());

        var payload = await SaveAsync(fight, campaign, hero);

        payload.BonusUnknown.Should().BeTrue();
        payload.Dice.Should().Equal(10);
    }

    private sealed class ThrowingDb : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => throw new InvalidOperationException("database down");
    }

    private sealed class OneWeaponStore(string name) : IEntityRetrievalService
    {
        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            using var doc = JsonDocument.Parse("""{"type":"M","weaponCategory":"martial","dmg1":"1d8","property":["V"]}""");
            EntityEnvelope weapon = new($"PHB.weapon.{name}", EntityType.Weapon, name, "PHB", query.Edition ?? "Edition2014", 1,
                new FirstAppearance("PHB", query.Edition ?? "Edition2014", 1), [], [], "", doc.RootElement.Clone());
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>(query.Type == EntityType.Weapon ? [weapon] : []);
        }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private static WeaponLookup WeaponsWith(string name) => new(new OneWeaponStore(name), new FusionCache(new FusionCacheOptions()));


    [Fact]
    public async Task A_roll_needs_dice_a_short_text_and_a_real_purpose_for_who_rolls()
    {
        (RollPurposeKind Kind, string? Name)[] invalid =
        [
            (RollPurposeKind.Skill, "Stealthiness"), (RollPurposeKind.Skill, null), (RollPurposeKind.Save, "Luck"),
            (RollPurposeKind.Ability, "Sanity"), (RollPurposeKind.WeaponAttack, " "), (RollPurposeKind.WeaponDamage, null),
        ];
        (RollPurposeKind Kind, string? Name)[] valid =
        [
            (RollPurposeKind.Skill, "stealth"), (RollPurposeKind.Save, "Dexterity"), (RollPurposeKind.Ability, "Wisdom"),
            (RollPurposeKind.WeaponAttack, "Some odd blade"), (RollPurposeKind.Initiative, null),
        ];
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var hero = await fight.HeroAsync("Mira", 10, 10, userId: Player);

        using var _ = new AssertionScope();
        using (fight.AsUser(Owner))
        {
            var none = await fight.Rolls.RollAsync(campaign, Owner, DmRoll() with { Counts = new Dictionary<int, int>() });
            var tooLong = await fight.Rolls.RollAsync(campaign, Owner, DmRoll(new string('x', 101)));
            none.Refusal.Should().Be(RollRefusal.Invalid);
            tooLong.Refusal.Should().Be(RollRefusal.Invalid);
        }

        using var user = fight.AsUser(Player);
        // Without a hero there is no skill roll, and a Player never rolls as the DM.
        var skill = await fight.Rolls.RollAsync(campaign, Player, D20(null, new RollPurpose(RollPurposeKind.Skill, "Athletics")));
        var asDm = await fight.Rolls.RollAsync(campaign, Player, DmRoll());
        skill.Refusal.Should().Be(RollRefusal.Invalid);
        asDm.Refusal.Should().Be(RollRefusal.Invalid);
        foreach (var (kind, name) in invalid)
        {
            var outcome = await fight.Rolls.RollAsync(campaign, Player, D20(hero, new RollPurpose(kind, name)));

            outcome.Refusal.Should().Be(RollRefusal.Invalid, $"{kind} '{name}'");
        }
        (await RowCountAsync(fight, campaign)).Should().Be(0);

        foreach (var (kind, name) in valid)
        {
            var outcome = await fight.Rolls.RollAsync(campaign, Player, D20(hero, new RollPurpose(kind, name)));

            outcome.Refusal.Should().Be(RollRefusal.None, $"{kind} '{name}'");
        }
    }

    [Fact]
    public async Task A_reroll_needs_the_DMs_allowance_on_a_players_roll_and_one_allowance_gives_one()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(5, 11, 18));
        var entry = await RollAsPlayerAsync(fight, campaign);

        using (fight.AsUser(Player))
        {
            (await fight.Rolls.RerollAsync(campaign, Player, entry)).Refusal.Should().Be(RollRefusal.NoReroll);
            (await fight.Rolls.AllowRerollAsync(campaign, Player, entry)).Should().Be(RollRefusal.NotAllowed, "only the DM allows");
        }
        PayloadOf(await EntryAsync(fight, campaign, entry)).Total.Should().Be(5);

        long dmEntry;
        using (fight.AsUser(Owner))
            dmEntry = (await fight.Rolls.RollAsync(campaign, Owner, DmRoll())).EntryId!.Value;
        (await AllowAsync(fight, campaign, dmEntry)).Should().Be(RollRefusal.NoReroll, "DM rolls cannot be rerolled");
        using (fight.AsUser(Owner))
            (await fight.Rolls.RerollAsync(campaign, Owner, dmEntry)).Refusal.Should().Be(RollRefusal.NotAllowed, "only a Player rerolls");

        // One allowance gives one reroll.
        (await AllowAsync(fight, campaign, entry)).Should().Be(RollRefusal.None);

        RollOutcome[] outcomes;
        using (fight.AsUser(Player))
            outcomes = await Task.WhenAll(
                fight.Rolls.RerollAsync(campaign, Player, entry), fight.Rolls.RerollAsync(campaign, Player, entry));

        outcomes.Count(o => o.Refusal == RollRefusal.None).Should().Be(1);
        outcomes.Count(o => o.Refusal == RollRefusal.NoReroll).Should().Be(1);
        var saved = PayloadOf(await EntryAsync(fight, campaign, entry));
        saved.Total.Should().Be(18);
        saved.Rerolled.Should().BeTrue();
    }

    [Fact]
    public async Task Allowing_and_rerolling_at_the_same_moment()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var entry = await RollAsPlayerAsync(fight, campaign);

        var rerolls = 0;
        for (var round = 0; round < 5; round++)
        {
            Task<RollRefusal> allow;
            Task<RollOutcome> reroll;
            using (fight.AsUser(Owner)) allow = fight.Rolls.AllowRerollAsync(campaign, Owner, entry);
            using (fight.AsUser(Player)) reroll = fight.Rolls.RerollAsync(campaign, Player, entry);
            await Task.WhenAll(allow, reroll);
            if ((await reroll).Refusal == RollRefusal.None) rerolls++;
        }

        // Each allowance gave at most one reroll, whichever of the two arrived first.
        rerolls.Should().BeLessThanOrEqualTo(5);
        using var _ = fight.AsUser(Player);
        var left = (await fight.Rolls.GetAsync(campaign, Player))!.RerollAllowedFor;
        var rest = await fight.Rolls.RerollAsync(campaign, Player, entry);
        (rest.Refusal == RollRefusal.None).Should().Be(left.Contains(entry), "an allowance gives exactly one reroll");
        (await fight.Rolls.GetAsync(campaign, Player))!.RerollAllowedFor.Should().BeEmpty();
    }

    [Fact]
    public async Task Rolling_again_ends_the_allowance()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var first = await RollAsPlayerAsync(fight, campaign);
        await AllowAsync(fight, campaign, first);
        var second = await RollAsPlayerAsync(fight, campaign);

        using var _ = fight.AsUser(Player);
        var late = await fight.Rolls.RerollAsync(campaign, Player, first);
        var rolls = await fight.Rolls.GetAsync(campaign, Player);

        late.Refusal.Should().Be(RollRefusal.NoReroll);
        rolls!.RerollAllowedFor.Should().BeEmpty();
        (await AllowAsync(fight, campaign, first)).Should().Be(RollRefusal.NoReroll, "only the player's latest roll can be allowed");
        (await AllowAsync(fight, campaign, second)).Should().Be(RollRefusal.None);

        // A player who became DM and rolls loses the old allowance.
        await fight.ExecuteAsync(
            $"UPDATE \"CampaignMembers\" SET \"Role\" = {(int)CampaignRole.CoDm} WHERE \"CampaignId\" = {campaign} AND \"UserId\" = {Player}");
        (await fight.Rolls.RollAsync(campaign, Player, DmRoll())).Refusal.Should().Be(RollRefusal.None);
        var after = await fight.Rolls.GetAsync(campaign, Player);

        after!.RerollAllowedFor.Should().BeEmpty();
        after.AllowableIds.Should().BeEmpty();
    }

    [Fact]
    public async Task Reroll_is_refused_for_a_deleted_entry_a_hero_that_left_or_a_lost_player_role()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(5, 5, 18));
        var deleted = await RollAsPlayerAsync(fight, campaign);
        await AllowAsync(fight, campaign, deleted);
        var announced = fight.Announcer.Items.Count(i => i.Part == CampaignPart.Rolls);
        await fight.ExecuteAsync($"DELETE FROM \"CampaignLogEntries\" WHERE \"Id\" = {deleted}");
        using (fight.AsUser(Player))
            (await fight.Rolls.RerollAsync(campaign, Player, deleted)).Refusal.Should().Be(RollRefusal.NoReroll);
        fight.Announcer.Items.Count(i => i.Part == CampaignPart.Rolls).Should().Be(announced, "without a trace");
        var hero = await fight.HeroAsync("Aria", 10, 10);
        var entry = await RollAsPlayerAsync(fight, campaign, D20(hero));
        await AllowAsync(fight, campaign, entry);
        await fight.ExecuteAsync($"DELETE FROM \"Heroes\" WHERE \"Id\" = {hero}");

        using (fight.AsUser(Player))
            (await fight.Rolls.RerollAsync(campaign, Player, entry)).Refusal.Should().Be(RollRefusal.NotYourHero);

        await fight.ExecuteAsync(
            $"UPDATE \"CampaignMembers\" SET \"Role\" = {(int)CampaignRole.Viewer} WHERE \"CampaignId\" = {campaign} AND \"UserId\" = {Player}");

        using (fight.AsUser(Player))
            (await fight.Rolls.RerollAsync(campaign, Player, entry)).Refusal.Should().Be(RollRefusal.NotAllowed);
        PayloadOf(await EntryAsync(fight, campaign, entry)).Total.Should().Be(5);
    }

    [Fact]
    public async Task No_reroll_is_offered_for_a_hero_that_is_dead_or_former()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var hero = await fight.HeroAsync("Aria", 10, 10, userId: Player);
        var entry = await RollAsPlayerAsync(fight, campaign, D20(hero, new RollPurpose(RollPurposeKind.Skill, "Athletics")));

        async Task<TableRolls> ReadAsync(long user)
        {
            using var _ = fight.AsUser(user);
            return (await fight.Rolls.GetAsync(campaign, user))!;
        }

        (await ReadAsync(Owner)).AllowableIds.Should().Contain(entry);
        (await AllowAsync(fight, campaign, entry)).Should().Be(RollRefusal.None);
        (await ReadAsync(Player)).RerollAllowedFor.Should().Contain(entry);

        foreach (var standing in new[] { HeroStanding.Dead, HeroStanding.Former })
        {
            await fight.ExecuteAsync($"UPDATE \"Heroes\" SET \"Standing\" = '{standing}' WHERE \"Id\" = {hero}");

            (await ReadAsync(Player)).RerollAllowedFor.Should().NotContain(entry, $"the hero is {standing}");
            (await ReadAsync(Owner)).AllowableIds.Should().NotContain(entry, $"the hero is {standing}");
        }
    }

    [Fact]
    public async Task A_restart_forgets_the_allowance_and_only_the_latest_tracked_roll_can_be_allowed()
    {
        var campaign = await CampaignAsync();
        long entry;
        await using (var before = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(5)))
        {
            entry = await RollAsPlayerAsync(before, campaign);
            await AllowAsync(before, campaign, entry);
            await before.StopAsync();
        }

        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(18));
        using (fight.AsUser(Player))
        {
            var outcome = await fight.Rolls.RerollAsync(campaign, Player, entry);
            outcome.Refusal.Should().Be(RollRefusal.NoReroll);
            var after = (await fight.Rolls.GetAsync(campaign, Player))!;
            after.RerollAllowedFor.Should().BeEmpty();
            after.AllowableIds.Should().BeEmpty("a restart forgot the roll");
        }
        PayloadOf(await EntryAsync(fight, campaign, entry)).Total.Should().Be(5);

        var first = await RollAsPlayerAsync(fight, campaign);
        var second = await RollAsPlayerAsync(fight, campaign);

        using var _ = fight.AsUser(Owner);
        (await fight.Rolls.GetAsync(campaign, Owner))!.AllowableIds.Should().BeEquivalentTo(new[] { second });
        entry.Should().NotBe(first);
    }

    [Fact]
    public async Task A_viewing_caller_cannot_roll_or_allow_a_reroll()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(5, 18));
        var entry = await RollAsPlayerAsync(fight, campaign);
        await AllowAsync(fight, campaign, entry);
        var announced = fight.Announcer.Items.Count;
        var rows = await RowCountAsync(fight, campaign);

        using (pg.Session.RunAsUser(Player, readOnly: true))
        {
            (await fight.Rolls.RollAsync(campaign, Player, D20())).Refusal.Should().Be(RollRefusal.LookOnly);
            (await fight.Rolls.RerollAsync(campaign, Player, entry)).Refusal.Should().Be(RollRefusal.LookOnly);
        }
        using (pg.Session.RunAsUser(Owner, readOnly: true))
        {
            (await fight.Rolls.RollAsync(campaign, Owner, DmRoll())).Refusal.Should().Be(RollRefusal.LookOnly);
            (await fight.Rolls.AllowRerollAsync(campaign, Owner, entry)).Should().Be(RollRefusal.LookOnly);
            (await fight.Rolls.GetAsync(campaign, Owner)).Should().NotBeNull("reading is unchanged");
        }

        (await RowCountAsync(fight, campaign)).Should().Be(rows, "no log entry was written");
        fight.Announcer.Items.Should().HaveCount(announced, "nothing was announced");
        PayloadOf(await EntryAsync(fight, campaign, entry)).Total.Should().Be(5);
    }


    [Fact]
    public async Task Expired_roll_is_dropped()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        DicePool.TryCreate(new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, 0, out var pool, out _);
        var payload = new RollLogPayload("", "", 0, [], [], "Normal");

        await fight.TellAsync(new RollDice(
            campaign, FightHarness.Player, pool, payload, "Free roll", DateTimeOffset.UtcNow.AddSeconds(-1)));
        // One roll at a time: once a later one is answered, the expired one is done with.
        await RollAsPlayerAsync(fight, campaign);

        (await RowCountAsync(fight, campaign)).Should().Be(1);
        fight.Announcer.Items.Where(i => i.Part == CampaignPart.Rolls).Should().ContainSingle();
    }

    [Fact]
    public async Task A_free_roll_names_the_player_announces_after_commit_leaves_the_fight_and_logs_no_faces()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(17));
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $"""INSERT INTO "Users" ("Id", "Username", "KeycloakSubject") VALUES ({Player}, 'mira-player', 'sub-mira')""",
                TestContext.Current.CancellationToken);
        await fight.StartFightAsync();
        var before = await fight.FightAsync();
        fight.Announcer.Clear();
        fight.Announcer.AtAnnounce = () => fight.ScalarNow(
            $"SELECT count(*) FROM \"CampaignLogEntries\" WHERE \"CampaignId\" = {campaign}");

        var entry = await RollAsPlayerAsync(fight, campaign);

        var rolls = fight.Announcer.Items.Where(i => i.Part == CampaignPart.Rolls).ToList();
        rolls.Should().ContainSingle();
        rolls[0].CampaignId.Should().Be(campaign);
        rolls[0].Seen.Should().Be(1, "the entry was already saved when the page was told");
        PayloadOf(await EntryAsync(fight, campaign, entry)).Roller.Should().Be("mira-player");
        (await fight.FightAsync()).Round.Should().Be(before.Round);
        fight.Logs.Items.Select(i => i.Message).Should().NotContain(m => m.Contains("Free roll") || m.Contains("17"));
    }

    private static RollRequest Buffed(long hero, RollPurposeKind kind, string name, params RollBuff[] buffs) =>
        D20(hero, new RollPurpose(kind, name)) with { Buffs = new HashSet<RollBuff>(buffs) };

    [Fact]
    public async Task A_buff_adds_a_d4_that_a_reroll_rerolls_and_nothing_where_it_does_not_apply()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(10, 3, 12, 4, 10, 11, 14, 3));
        var hero = await fight.HeroAsync("Mira", 10, 10, userId: Player, sheet: PlainSheet());

        var entry = await RollAsPlayerAsync(fight, campaign, Buffed(hero, RollPurposeKind.Save, "Wisdom", RollBuff.Bless));

        var first = PayloadOf(await EntryAsync(fight, campaign, entry));
        first.Buffs.Should().Equal(new BuffDieLog(RollBuff.Bless, 3));
        first.Total.Should().Be(10 + 3 + first.Bonus!.Value);

        (await AllowAsync(fight, campaign, entry)).Should().Be(RollRefusal.None);
        using (fight.AsUser(Player))
            (await fight.Rolls.RerollAsync(campaign, Player, entry)).Refusal.Should().Be(RollRefusal.None);
        var again = PayloadOf(await EntryAsync(fight, campaign, entry));
        again.Buffs.Should().Equal(new BuffDieLog(RollBuff.Bless, 4));
        again.Total.Should().Be(12 + 4 + again.Bonus!.Value);
        again.Rerolled.Should().BeTrue();

        // A buff that does not apply, a free roll and the DM get nothing added.

        var save = await RollAsPlayerAsync(fight, campaign, Buffed(hero, RollPurposeKind.Save, "Wisdom", RollBuff.Hex, RollBuff.HuntersMark));
        var free = await RollAsPlayerAsync(fight, campaign, D20(hero) with { Buffs = new HashSet<RollBuff> { RollBuff.Bless } });

        PayloadOf(await EntryAsync(fight, campaign, save)).Buffs.Should().BeNullOrEmpty();
        PayloadOf(await EntryAsync(fight, campaign, free)).Buffs.Should().BeNullOrEmpty();
        PayloadOf(await EntryAsync(fight, campaign, free)).Dice.Should().Equal(11);

        using var _ = fight.AsUser(Owner);
        var outcome = await fight.Rolls.RollAsync(campaign, Owner, DmRoll() with { Buffs = new HashSet<RollBuff> { RollBuff.Bless } });
        var payload = PayloadOf(await EntryAsync(fight, campaign, outcome.EntryId!.Value));
        payload.Buffs.Should().BeNullOrEmpty();
        payload.Total.Should().Be(14);
    }
}
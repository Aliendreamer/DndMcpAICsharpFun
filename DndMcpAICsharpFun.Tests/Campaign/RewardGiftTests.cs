using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Giving an encounter's reward to the party: who gets what, all or nothing, and once.</summary>
[Collection("postgres")]
public sealed class RewardGiftTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Cloak = "Cloak of Protection";
    private const string Belt = "Belt of Fire Giant Strength";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // Items by position: 0 and 1 the cloak twice, 2 a name only the book's table has, 3 an open one.
    private static EncounterReward Reward() => new(
        RewardKind.Hoard, new Coins(Silver: 5, Gold: 101), [new("Quartz", 50, 2)],
        [new(Cloak, true), new(Cloak, true), new(Belt, true), new("+1 Weapon", false)], null);

    private RewardGiftRepository Repo(IDbContextFactory<AppDbContext>? database = null)
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
        [
            new CatalogItem(Cloak, "Wondrous Item", "Uncommon", "DMG", Magic: true),
            new CatalogItem("Longsword", "Martial Melee Weapon", "Mundane", "PHB"),
            new CatalogItem("Weapon, +1, +2, or +3", "Weapon", "Uncommon", "DMG", Magic: true, Bonuses: [1, 2, 3]),
        ]);
        var table = new CanonicalTreasureTable(
            "e", TreasureTableKind.MagicItems, "items", null, null, null, null, null, null,
            [new(1, 100, Names: [Belt, "+1 Weapon"])]);
        var treasure = Substitute.For<ITreasureSource>();
        treasure.GetAsync(Arg.Any<CancellationToken>()).Returns(new TreasureBook(
        [
            new TreasureTableDbRow
            {
                Edition = nameof(DndVersion.Edition2014), SourceBook = "b", Key = "items",
                TableJson = JsonSerializer.Serialize(table),
            },
        ]));
        return new RewardGiftRepository(database ?? new TestDb(pg), catalog, treasure, TimeProvider.System, _live);
    }

    private sealed record World(long Campaign, long Encounter, long Aria, long Bran, long Fight);

    private async Task<long> HeroAsync(long campaignId, long userId, string name, HeroStanding standing = HeroStanding.Active)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, name, DateTime.UtcNow) { UserId = userId, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 3, "Before", 5, DateTime.UtcNow, new CharacterSheet()));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task JoinsAsync(long fightId, long heroId)
    {
        await using var db = pg.NewContext();
        db.Combatants.Add(new Combatant { CombatId = fightId, HeroId = heroId, Name = "x", MaxHp = 10, CurrentHp = 10 });
        await db.SaveChangesAsync(Ct);
    }

    /// <summary>A campaign with two heroes who fought the encounter to its end.</summary>
    private async Task<World> SeedAsync(bool fought = true)
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var aria = await HeroAsync(c, PlayerId, "Aria");
        var bran = await HeroAsync(c, CoDmId, "Bran");
        var encounter = await pg.EncounterAsync(c, "Bridge ambush");
        await using (var db = pg.NewContext())
        {
            var row = await db.CampaignEncounters.SingleAsync(e => e.Id == encounter, Ct);
            row.Reward = Reward();
            await db.SaveChangesAsync(Ct);
        }

        long fight = 0;
        if (fought)
        {
            fight = await pg.FightOfAsync(c, encounter, defeated: true);
            // A fight started in the open bears its encounter's name.
            await using (var db = pg.NewContext())
                await db.Database.ExecuteSqlAsync($"""UPDATE "Combats" SET "Name" = 'Bridge ambush' WHERE "Id" = {fight}""", Ct);
            await JoinsAsync(fight, aria);
            await JoinsAsync(fight, bran);
        }

        return new World(c, encounter, aria, bran, fight);
    }

    private async Task<RewardOffer?> ReadAsync(long userId, long encounterId)
    {
        using var _ = pg.Session.RunAsUser(userId);
        return await Repo().ReadAsync(encounterId, Ct);
    }

    private async Task<RewardGiveResult> GiveAsync(
        long userId, long encounterId, IReadOnlyList<HeroShare> shares, EncounterReward? shown = null)
    {
        using var _ = pg.Session.RunAsUser(userId, isAdmin: userId == AdminId);
        return await Repo().GiveAsync(encounterId, shown ?? Reward(), shares, Ct);
    }

    private static HeroShare Share(long heroId, int gold = 0, int silver = 0, params int[] items) =>
        new(heroId, new Coins(Silver: silver, Gold: gold), items);

    private async Task<(Coins Coins, List<EquipmentLine> Items, int Versions)> OwnsAsync(long heroId)
    {
        await using var db = pg.NewContext();
        var coins = (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == heroId, Ct)).Coins;
        var versions = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderBy(s => s.CreatedAt).ToListAsync(Ct);
        var newest = versions[^1].Sheet;
        return (coins, newest.Unreadable ? [] : newest.Equipment, versions.Count);
    }

    private async Task<List<CampaignLogEntry>> LogAsync(long campaignId)
    {
        await using var db = pg.NewContext();
        return await db.CampaignLogEntries.AsNoTracking().Where(e => e.CampaignId == campaignId)
            .OrderBy(e => e.Id).ToListAsync(Ct);
    }

    private async Task<DateTime?> GivenAtAsync(long encounterId)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignEncounters.AsNoTracking().SingleAsync(e => e.Id == encounterId, Ct)).RewardGivenAt;
    }

    [Fact]
    public async Task The_offer_is_the_reward_and_an_even_split_among_the_active_heroes_of_the_newest_ended_fight()
    {
        var w = await SeedAsync();
        // A hero who was only in an older fight, and one who is no longer active, are not offered.
        var cara = await HeroAsync(w.Campaign, OwnerId, "Cara");
        var older = await pg.FightOfAsync(w.Campaign, w.Encounter);
        await JoinsAsync(older, cara);
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""UPDATE "Combats" SET "EndedAt" = "EndedAt" - interval '1 day' WHERE "Id" = {older}""", Ct);
        await JoinsAsync(w.Fight, await HeroAsync(w.Campaign, PlayerId, "Dora", HeroStanding.Former));

        var offer = (await ReadAsync(CoDmId, w.Encounter))!;

        using var _ = new AssertionScope();
        offer.Heroes.Should().Equal(new RewardHero(w.Aria, "Aria"), new RewardHero(w.Bran, "Bran"));
        offer.Split.Should().Equal(new Coins(Silver: 3, Gold: 51), new Coins(Silver: 2, Gold: 50));
        offer.Encounter.Should().Be("Bridge ambush");
        offer.Reward.Items.Should().Equal(Reward().Items);
        (await ReadAsync(PlayerId, w.Encounter)).Should().BeNull("a player sees no reward");
        (await ReadAsync(ViewerId, w.Encounter)).Should().BeNull();
    }

    [Fact]
    public async Task A_give_hands_out_coins_and_items_and_writes_the_story_into_the_open_session_once()
    {
        var w = await SeedAsync();
        long session;
        await using (var db = pg.NewContext())
        {
            var now = DateTime.UtcNow;
            var row = new CampaignSession { CampaignId = w.Campaign, StartedAt = now, CreatedAt = now, UpdatedAt = now };
            db.CampaignSessions.Add(row);
            await db.SaveChangesAsync(Ct);
            session = row.Id;
        }

        (await GiveAsync(CoDmId, w.Encounter, [Share(w.Aria, 51, 3, 0, 1), Share(w.Bran, 50, 2, 2)]))
            .Should().Be(new RewardGiveResult(RewardRefusal.None));

        using (new AssertionScope())
        {
            var aria = await OwnsAsync(w.Aria);
            aria.Coins.Should().Be(new Coins(Silver: 3, Gold: 51));
            aria.Items.Should().Equal(new EquipmentLine(Cloak, 2)); // two items, one line of two on the sheet
            var bran = await OwnsAsync(w.Bran);
            bran.Coins.Should().Be(new Coins(Silver: 2, Gold: 50));
            bran.Items.Should().Equal(new EquipmentLine(Belt));
            (await GivenAtAsync(w.Encounter)).Should().NotBeNull();
            var log = await LogAsync(w.Campaign);
            log.Should().OnlyContain(e => e.UserId == CoDmId && e.SessionId == session && !e.Hidden);
            log.Select(e => CampaignLogTexts.Read(e)!.Line).Should().BeEquivalentTo(
            [
                $"Magic item · {Cloak} for Aria from Bridge ambush",
                $"Magic item · {Cloak} for Aria from Bridge ambush",
                $"Magic item · {Belt} for Bran from Bridge ambush",
                "Reward · Bridge ambush · Aria 51 gp 3 sp · Bran 50 gp 2 sp · Quartz ×2 (50 gp each) · not handed out: +1 Weapon",
            ]);
            _live.Campaigns.Should().BeEquivalentTo(new (long, CampaignPart, long?)[]
            {
                (w.Campaign, CampaignPart.Encounters, null), (w.Campaign, CampaignPart.Party, null),
                (w.Campaign, CampaignPart.Log, null),
            });
            using (pg.Session.RunAsUser(OwnerId))
            {
                var journal = await new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(OwnerId, w.Campaign, session, Ct);
                journal!.Where(i => i.Kind == JournalKind.Reward).Should().ContainSingle();
                journal!.Where(i => i.Kind == JournalKind.Gift).Should().HaveCount(3);
            }
        }

        // "Set to not used" and another fight do not make it givable again.
        using (pg.Session.RunAsUser(OwnerId))
            await new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System).SetNotUsedAsync(w.Encounter, Ct);
        await JoinsAsync(await pg.FightOfAsync(w.Campaign, w.Encounter, defeated: true), w.Aria);
        (await GiveAsync(OwnerId, w.Encounter, [Share(w.Aria, 1)])).Refusal.Should().Be(RewardRefusal.Given);
        (await ReadAsync(OwnerId, w.Encounter)).Should().BeNull();
        (await OwnsAsync(w.Aria)).Coins.Gold.Should().Be(51);
    }

    [Fact]
    public async Task A_give_whose_commit_answer_was_lost_is_reported_as_given()
    {
        var w = await SeedAsync();

        RewardGiveResult result;
        using (pg.Session.RunAsUser(OwnerId))
            result = await Repo(new LostCommitDb(pg))
                .GiveAsync(w.Encounter, Reward(), [Share(w.Aria, 51, 3, 0)], Ct);

        using var _ = new AssertionScope();
        result.Should().Be(new RewardGiveResult(RewardRefusal.None));
        var aria = await OwnsAsync(w.Aria);
        aria.Coins.Should().Be(new Coins(Silver: 3, Gold: 51));
        aria.Items.Should().Equal(new EquipmentLine(Cloak));
        (await LogAsync(w.Campaign)).Should().HaveCount(2, "the item and the reward, once");
        _live.Campaigns.Should().HaveCount(3);
    }

    [Fact]
    public async Task A_fight_started_hidden_keeps_the_encounters_name_out_of_the_log_and_the_journal()
    {
        var w = await SeedAsync();
        long session;
        await using (var db = pg.NewContext())
        {
            await db.Database.ExecuteSqlAsync($"""UPDATE "Combats" SET "Name" = {FightNames.Default} WHERE "Id" = {w.Fight}""", Ct);
            var now = DateTime.UtcNow;
            var row = new CampaignSession { CampaignId = w.Campaign, StartedAt = now, CreatedAt = now, UpdatedAt = now };
            db.CampaignSessions.Add(row);
            await db.SaveChangesAsync(Ct);
            session = row.Id;
        }

        (await GiveAsync(OwnerId, w.Encounter, [Share(w.Aria, 10, 0, 0)])).Refusal.Should().Be(RewardRefusal.None);

        var log = await LogAsync(w.Campaign);
        using var player = pg.Session.RunAsUser(PlayerId);
        var journal = await new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(PlayerId, w.Campaign, session, Ct);
        using var _ = new AssertionScope();
        log.Select(e => e.PayloadJson).Should().HaveCount(2)
            .And.OnlyContain(p => p.Contains(FightNames.Default) && !p.Contains("Bridge ambush"));
        journal!.Where(i => i.Kind is JournalKind.Gift or JournalKind.Reward).Should().HaveCount(2);
        JsonSerializer.Serialize(journal).Should().NotContain("Bridge ambush");
    }

    [Fact]
    public async Task Any_refusal_gives_nobody_anything_and_names_the_hero()
    {
        // Each case gets a world of its own; Aria's share is good, so it would arrive if the give were not all or nothing.
        (string Why, Func<World, Task<(IReadOnlyList<HeroShare>, EncounterReward?)>> Arrange, RewardRefusal Refusal, string? Hero)[] cases =
        [
            ("an unreadable sheet", async w =>
            {
                await ExecuteAsync($$"""UPDATE "HeroSnapshots" SET "CharacterJson" = '{"Strength":"a lot"}' WHERE "HeroId" = {{w.Bran}}""");
                return ([Share(w.Aria, 10, 0, 0), Share(w.Bran, 0, 0, 2)], null);
            }, RewardRefusal.SheetUnreadable, "Bran"),
            ("a dead hero", async w =>
            {
                var dead = await HeroAsync(w.Campaign, PlayerId, "Dora", HeroStanding.Dead);
                await JoinsAsync(w.Fight, dead);
                return ([Share(w.Aria, 10), Share(dead, 10)], null);
            }, RewardRefusal.HeroNotOffered, "Dora"),
            ("a former hero", async w =>
            {
                var former = await HeroAsync(w.Campaign, PlayerId, "Fenn", HeroStanding.Former);
                await JoinsAsync(w.Fight, former);
                return ([Share(w.Aria, 10), Share(former, 0, 0, 0)], null);
            }, RewardRefusal.HeroNotOffered, "Fenn"),
            ("a hero who was not in the fight", async w =>
                ([Share(w.Aria, 10), Share(await HeroAsync(w.Campaign, OwnerId, "Cara"), 10)], null),
                RewardRefusal.HeroNotOffered, "Cara"),
            ("a hero of another campaign", async w =>
            {
                var other = await SeedCampaignAsync(pg, isPublic: false, archived: false);
                var stranger = await HeroAsync(other, PlayerId, "Elsewhere");
                await JoinsAsync(w.Fight, stranger);
                return ([Share(w.Aria, 10), Share(stranger, 10)], null);
            }, RewardRefusal.HeroNotOffered, "Elsewhere"),
            ("a hero in a new fight who gets only coins", async w =>
            {
                await JoinsAsync(await pg.FightOfAsync(w.Campaign, null, CombatStatus.Active), w.Bran);
                return ([Share(w.Aria, 10), Share(w.Bran, 10)], null);
            }, RewardRefusal.HeroInFight, "Bran"),
            ("a full purse", async w =>
            {
                await ExecuteAsync($"""UPDATE "HeroStates" SET "Coins_Gold" = {Coins.Max} WHERE "HeroId" = {w.Bran}""");
                return ([Share(w.Aria, 10, 0, 0), Share(w.Bran, 1)], null);
            }, RewardRefusal.PurseFull, "Bran"),
            ("more coins than there are", w => Ready([Share(w.Aria, 51), Share(w.Bran, 51)]), RewardRefusal.TooManyCoins, null),
            ("a negative share", w => Ready([Share(w.Aria, 102), Share(w.Bran, -1)]), RewardRefusal.BadShare, null),
            ("an item twice", w => Ready([Share(w.Aria, 10, 0, 0), Share(w.Bran, 0, 0, 0)]), RewardRefusal.BadShare, null),
            ("an item that is not there", w => Ready([Share(w.Aria, 10, 0, 4)]), RewardRefusal.BadShare, null),
            ("a hero twice", w => Ready([Share(w.Aria, 10), Share(w.Aria, 10)]), RewardRefusal.BadShare, null),
            ("an open item", w => Ready([Share(w.Aria, 10), Share(w.Bran, 0, 0, 3)]), RewardRefusal.UnknownItem, "Bran"),
            ("a reward changed since it was read", w => Task.FromResult<(IReadOnlyList<HeroShare>, EncounterReward?)>(
                ([Share(w.Aria, 10)], Reward() with { Coins = new Coins(Gold: 500) })), RewardRefusal.Changed, null),
            ("a fight of it that runs", async w =>
            {
                await pg.FightOfAsync(w.Campaign, w.Encounter, CombatStatus.Active);
                return ([Share(w.Aria, 10)], null);
            }, RewardRefusal.FightRunning, null),
        ];

        using var _ = new AssertionScope();
        RewardRefusalText.Of(GiftResult.Changed).Should()
            .Be(RewardRefusal.SheetChanged, "a sheet that changed under the give is not told as a missing right");
        foreach (var (why, arrange, refusal, hero) in cases)
        {
            await pg.ResetAsync();
            var w = await SeedAsync();
            var (shares, shown) = await arrange(w);

            (await GiveAsync(OwnerId, w.Encounter, shares, shown)).Should().Be(new RewardGiveResult(refusal, hero), why);

            var aria = await OwnsAsync(w.Aria);
            (aria.Coins, aria.Versions).Should().Be((new Coins(), 1), why);
            (await LogAsync(w.Campaign)).Should().BeEmpty(why);
            (await GivenAtAsync(w.Encounter)).Should().BeNull(why);
        }

        static Task<(IReadOnlyList<HeroShare>, EncounterReward?)> Ready(IReadOnlyList<HeroShare> shares) =>
            Task.FromResult<(IReadOnlyList<HeroShare>, EncounterReward?)>((shares, null));
    }

    private async Task ExecuteAsync(FormattableString sql)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync(sql, Ct);
    }

    [Fact]
    public async Task Only_the_DMs_of_a_live_campaign_read_and_give_and_only_what_was_fought()
    {
        var w = await SeedAsync(fought: false);

        using var _ = new AssertionScope();
        (await GiveAsync(OwnerId, w.Encounter, [])).Refusal.Should().Be(RewardRefusal.NotFought, "not fought yet");
        (await ReadAsync(OwnerId, w.Encounter)).Should().BeNull("not fought yet");

        var fight = await pg.FightOfAsync(w.Campaign, w.Encounter, defeated: true);
        await JoinsAsync(fight, w.Aria);
        await JoinsAsync(fight, w.Bran);
        foreach (var user in new[] { PlayerId, ViewerId, StrangerId, AdminId })
            (await GiveAsync(user, w.Encounter, [])).Refusal.Should().Be(RewardRefusal.NotAllowed, $"user {user}");
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            (await Repo().ReadAsync(w.Encounter, Ct)).Should().BeNull("an admin who is no member");
        (await ReadAsync(StrangerId, w.Encounter)).Should().BeNull("an outsider");

        using (pg.Session.RunAsUser(OwnerId, readOnly: true))
        {
            var give = () => Repo().GiveAsync(w.Encounter, Reward(), [Share(w.Aria, 1)], Ct);
            await give.Should().ThrowExactlyAsync<LookOnlyException>("a look-only view gives nothing");
            var edit = () => new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System)
                .SetCampaignRewardAsync(w.Encounter, Reward() with { Coins = new Coins(Gold: 1) }, Ct);
            await edit.Should().ThrowExactlyAsync<LookOnlyException>("a look-only view changes no reward");
        }

        (await GivenAtAsync(w.Encounter)).Should().BeNull("nothing was given");

        await ExecuteAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {w.Campaign}""");
        (await GiveAsync(OwnerId, w.Encounter, [])).Refusal.Should().Be(RewardRefusal.NotAllowed, "an archived campaign");
        (await GivenAtAsync(w.Encounter)).Should().BeNull("an archived campaign");
        (await ReadAsync(OwnerId, w.Encounter)).Should().BeNull("an archived campaign");
    }

    [Fact]
    public async Task A_secret_item_of_a_reward_is_not_in_the_partys_log_in_any_way()
    {
        var w = await SeedAsync();
        using var _ = new AssertionScope();
        (await GiveAsync(OwnerId, w.Encounter, [Share(w.Aria, 0, 0, 0) with { SecretItems = [2] }]))
            .Refusal.Should().Be(RewardRefusal.BadShare, "a secret item is one of the hero's");

        (await GiveAsync(OwnerId, w.Encounter, [Share(w.Aria, 1, 0, 0), Share(w.Bran, 0, 0, 2) with { SecretItems = [2] }]))
            .Refusal.Should().Be(RewardRefusal.None, "secret and open items");

        (await OwnsAsync(w.Bran)).Items.Should().Equal([new EquipmentLine(Belt, Secret: true)], "the secret item");
        var log = await LogAsync(w.Campaign);
        var secret = log.Single(e => e.Hidden);
        secret.ForHeroId.Should().Be(w.Bran, "the hidden entry is the hero's");
        CampaignLogTexts.Read(secret)!.Line.Should().Contain(Belt, "the hidden entry");
        var open = log.Where(e => !e.Hidden).ToList();
        open.Select(e => e.PayloadJson).Should().NotContain(p => p.Contains(Belt), "no open entry names it");
        CampaignLogTexts.Read(open.Single(e => e.Kind == CampaignLogKind.Reward))!.Line.Should()
            .Be($"Reward · Bridge ambush · Aria 1 gp · Quartz ×2 (50 gp each) · not handed out: {Cloak}, +1 Weapon");

        // A give of secret items only leaves no trace but the hidden gifts.
        var only = await SeedAsync();
        var reward = new EncounterReward(RewardKind.Hoard, new Coins(), [], [new(Cloak, true)], null);
        await using (var db = pg.NewContext())
        {
            var row = await db.CampaignEncounters.SingleAsync(e => e.Id == only.Encounter, Ct);
            row.Reward = reward;
            await db.SaveChangesAsync(Ct);
        }

        (await GiveAsync(OwnerId, only.Encounter, [Share(only.Aria, 0, 0, 0) with { SecretItems = [0] }], reward))
            .Refusal.Should().Be(RewardRefusal.None, "secret items only");

        (await LogAsync(only.Campaign)).Should().ContainSingle("secret items only").Which.Should()
            .Match<CampaignLogEntry>(e => e.Hidden && e.Kind == CampaignLogKind.Gift && e.ForHeroId == only.Aria);
        (await GivenAtAsync(only.Encounter)).Should().NotBeNull("secret items only");
    }

    [Fact]
    public async Task Pending_are_the_ungiven_rewards_after_a_defeated_fight_for_the_DMs_only()
    {
        var w = await SeedAsync();
        // Fought but not defeated, defeated without a reward, and one with an empty reward.
        foreach (var (name, defeated, reward) in new (string, bool, EncounterReward?)[]
                 {
                     ("Fled", false, Reward()), ("Old", true, null), ("Empty", true, EncounterReward.Empty),
                 })
        {
            var encounter = await pg.EncounterAsync(w.Campaign, name);
            await using var db = pg.NewContext();
            (await db.CampaignEncounters.SingleAsync(e => e.Id == encounter, Ct)).Reward = reward;
            await db.SaveChangesAsync(Ct);
            await pg.FightOfAsync(w.Campaign, encounter, defeated: defeated);
        }

        async Task<IEnumerable<long>> PendingAsync(long user)
        {
            using var _ = pg.Session.RunAsUser(user);
            return (await Repo().ListPendingAsync(w.Campaign, Ct)).Select(o => o.CampaignEncounterId);
        }

        using var scope = new AssertionScope();
        (await PendingAsync(CoDmId)).Should().Equal(w.Encounter);
        (await PendingAsync(PlayerId)).Should().BeEmpty();
        await GiveAsync(OwnerId, w.Encounter, []);
        (await PendingAsync(OwnerId)).Should().BeEmpty("it was given");
    }

    [Fact]
    public async Task Two_DMs_who_give_at_once_give_once()
    {
        var w = await SeedAsync();
        IReadOnlyList<HeroShare> shares = [Share(w.Aria, 51, 3, 0), Share(w.Bran, 50, 2, 2)];

        // Both gives are held at the campaign's lock until both wait there, so they really run side by side.
        await using var holder = new NpgsqlConnection(pg.OwnerConnectionString);
        await holder.OpenAsync(Ct);
        await using var hold = await holder.BeginTransactionAsync(Ct);
        await using (var take = new NpgsqlCommand($"SELECT pg_advisory_xact_lock(7007, {(int)w.Campaign})", holder))
            await take.ExecuteNonQueryAsync(Ct);

        var first = GiveAsync(OwnerId, w.Encounter, shares);
        var second = GiveAsync(CoDmId, w.Encounter, shares);
        await using (var db = pg.NewContext())
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(Ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            while (await db.Database.SqlQuery<int>($"""
                       SELECT count(*)::int AS "Value" FROM pg_locks
                        WHERE locktype = 'advisory' AND classid = 7007 AND NOT granted
                          AND database = (SELECT oid FROM pg_database WHERE datname = current_database())
                       """).SingleAsync(timeout.Token) < 2)
                await Task.Delay(20, timeout.Token);
        }

        await hold.CommitAsync(Ct);
        var results = await Task.WhenAll(first, second);

        using var _ = new AssertionScope();
        results.Select(r => r.Refusal).Should().BeEquivalentTo([RewardRefusal.None, RewardRefusal.Given]);
        (await OwnsAsync(w.Aria)).Coins.Should().Be(new Coins(Silver: 3, Gold: 51));
        (await OwnsAsync(w.Bran)).Items.Should().Equal(new EquipmentLine(Belt));
        (await LogAsync(w.Campaign)).Should().HaveCount(3);
    }
}
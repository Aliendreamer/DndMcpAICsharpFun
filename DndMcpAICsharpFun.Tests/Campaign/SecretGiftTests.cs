using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using RecordingAnnouncer = DndMcpAICsharpFun.Tests.TestDoubles.RecordingAnnouncer;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A secret magic item: who sees it on the hero, in the log and the journal, and how it is revealed.</summary>
[Collection("postgres")]
public sealed class SecretGiftTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Ring = "Ring of Mind Shielding";
    private const string Cloak = "Cloak of Protection";
    private const string Blade = "Longsword +1";
    private const long OtherPlayer = StrangerId, Watcher = 8;

    private static readonly long[] Seers = [OwnerId, CoDmId, AdminId, PlayerId];
    private static readonly long[] Others = [OtherPlayer, ViewerId, Watcher];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private sealed record World(long Campaign, long Aria, long Session);

    private async Task<World> SeedAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        await pg.MemberAsync(c, OtherPlayer, CampaignRole.Player);
        await using var db = pg.NewContext();
        var now = DateTime.UtcNow;
        var session = new CampaignSession { CampaignId = c, StartedAt = now, CreatedAt = now, UpdatedAt = now };
        db.CampaignSessions.Add(session);
        var hero = new Hero(0, c, "Aria", now) { UserId = PlayerId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet
        {
            Strength = 10,
            Dexterity = 10,
            Constitution = 10,
            Intelligence = 10,
            Wisdom = 10,
            Charisma = 10,
            MaxHitPoints = 20,
            Equipment = ["Rope"],
        };
        sheet.SetSingleClass("Rogue", "", 3);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 3, "Before", 3, now, sheet));
        await db.SaveChangesAsync(Ct);
        return new World(c, hero.Id, session.Id);
    }

    private HeroGiftRepository Gifts()
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
        [
            new CatalogItem(Ring, "Ring", "Uncommon", "DMG", Magic: true),
            new CatalogItem(Cloak, "Wondrous Item", "Uncommon", "DMG", Magic: true),
            new CatalogItem(Blade, "Weapon", "Uncommon", "DMG", Magic: true),
        ]);
        return new HeroGiftRepository(new TestDb(pg), catalog, TimeProvider.System, _live);
    }

    private HeroRepository Heroes() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private CampaignLogRepository Logs() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live, pg.Session);

    private IDisposable As(long userId) => pg.Session.RunAsUser(userId, isAdmin: userId == AdminId);

    private async Task<GiftResult> GiveAsync(long heroId, string item, bool secret)
    {
        using var _ = As(CoDmId);
        return await Gifts().GiveAsync(heroId, item, secret, Ct);
    }

    private async Task<GiftResult> RevealAsync(long userId, long heroId, string item)
    {
        using var _ = As(userId);
        return await Gifts().RevealAsync(heroId, item, Ct);
    }

    private async Task<List<HeroSnapshot>> VersionsAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId).OrderBy(s => s.CreatedAt).ToListAsync(Ct);
    }

    /// <summary>What the hero list, the hero page, the log and the session journal show this reader, as one text.</summary>
    private async Task<(string Listed, string Page, string Log, string Journal)> SeesAsync(World w, long userId)
    {
        using var _ = As(userId);
        var listed = (await Heroes().GetByCampaignAsync(w.Campaign, userId)).Single(h => h.Id == w.Aria);
        var page = (await Heroes().GetVisibleAsync(w.Aria, userId))!.Value.Hero;
        var versions = await Heroes().GetVisibleSnapshotsAsync(w.Aria, userId);
        var log = await Logs().GetByCampaignAsync(w.Campaign, userId);
        var journal = await new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(userId, w.Campaign, w.Session, Ct);
        return (
            string.Join(';', listed.LatestSnapshot!.Sheet.EquipmentNames),
            string.Join(';', page.LatestSnapshot!.Sheet.EquipmentNames) + ";" + string.Join(';', versions.Select(v => v.SessionLabel)),
            string.Join(';', log.Select(e => CampaignLogTexts.Read(e)!.Line)),
            string.Join(';', journal!.Select(i => $"{i.Title} {i.Detail}")));
    }

    [Fact]
    public async Task A_secret_item_is_seen_by_the_heros_owner_and_the_DMs_and_an_admin_and_by_nobody_else()
    {
        var w = await SeedAsync();
        (await GiveAsync(w.Aria, Cloak, secret: false)).Should().Be(GiftResult.Given);
        (await GiveAsync(w.Aria, Ring, secret: true)).Should().Be(GiftResult.Given);

        using var _ = new AssertionScope();
        var versions = await VersionsAsync(w.Aria);
        versions[^1].Sheet.Equipment.Should().Contain(new EquipmentLine(Ring, Secret: true));
        versions[^1].SessionLabel.Should().BeEmpty("the version's name tells nothing");
        foreach (var user in Seers)
        {
            var seen = await SeesAsync(w, user);
            foreach (var text in new[] { seen.Listed, seen.Page, seen.Log, seen.Journal })
                text.Should().Contain(Ring, $"user {user}").And.Contain(Cloak);
        }

        foreach (var user in Others)
        {
            var seen = await SeesAsync(w, user);
            foreach (var text in new[] { seen.Listed, seen.Page, seen.Log, seen.Journal })
                text.Should().NotContain(Ring, $"user {user}").And.Contain(Cloak);
        }
    }

    [Fact]
    public async Task Another_players_encounter_builder_does_not_name_a_secret_weapon()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Blade, secret: true);
        var party = new PartyService(
            Heroes(), new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate, pg.Session),
            new WeaponLookup(new LongswordStore(), new FusionCache(new FusionCacheOptions())));

        using var _ = new AssertionScope();
        using (As(OtherPlayer))
            (await party.CampaignHeroesAsync(w.Campaign, OtherPlayer, Ct)).Single().Weapon.Should().BeNull();
        using (As(PlayerId))
            (await party.CampaignHeroesAsync(w.Campaign, PlayerId, Ct)).Single().Weapon.Should().Contain("Longsword");
    }

    [Fact]
    public async Task A_roll_with_a_secret_weapon_does_not_name_it_unless_the_hero_also_holds_one_openly()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Blade, secret: true);
        await using var fight = await FightHarness.StartAsync(
            pg, w.Campaign, random: new ScriptedRandom(10, 4, 10),
            weapons: new WeaponLookup(new LongswordStore(), new FusionCache(new FusionCacheOptions())));
        using var _ = fight.AsUser(PlayerId);

        async Task<string> RollAsync(RollPurposeKind kind)
        {
            var die = kind == RollPurposeKind.WeaponAttack ? 20 : 8;
            var outcome = await fight.Rolls.RollAsync(w.Campaign, PlayerId, new RollRequest(
                new Dictionary<int, int> { [die] = 1 }, RollMode.Normal, new RollPurpose(kind, Blade), w.Aria));
            outcome.Refusal.Should().Be(RollRefusal.None);
            var entry = (await fight.Rolls.GetAsync(w.Campaign, PlayerId))!.History.Single(e => e.Id == outcome.EntryId);
            return entry.Label + "|" + entry.PayloadJson;
        }

        var attack = await RollAsync(RollPurposeKind.WeaponAttack);
        var damage = await RollAsync(RollPurposeKind.WeaponDamage);

        using var scope = new AssertionScope();
        attack.Should().StartWith("Weapon attack|").And.NotContain("Longsword");
        damage.Should().StartWith("Weapon damage|").And.NotContain("Longsword");

        using (pg.Session.RunAsUser(PlayerId))
        {
            var sheet = (await VersionsAsync(w.Aria))[^1].Sheet;
            sheet.Equipment.Add(new EquipmentLine(Blade));
            await Heroes().SaveSnapshotAsync(PlayerId, w.Aria, 4, "", sheet);
        }

        (await RollAsync(RollPurposeKind.WeaponAttack)).Should().StartWith($"{Blade} attack|");
    }

    [Fact]
    public async Task The_heros_owner_and_a_DM_reveal_sheet_and_log_together_and_once()
    {
        using var scope = new AssertionScope();
        foreach (var (who, name) in new[] { (PlayerId, "the hero's owner"), (CoDmId, "a co-DM") })
        {
            var w = await SeedAsync();
            await GiveAsync(w.Aria, Ring, secret: true);

            (await RevealAsync(who, w.Aria, Ring)).Should().Be(GiftResult.Given, name);
            (await RevealAsync(who, w.Aria, Ring)).Should().Be(GiftResult.Given, $"a second press changes nothing, {name}");

            var versions = await VersionsAsync(w.Aria);
            versions.Should().HaveCount(3, name);
            versions[^1].Sheet.Equipment.Should().Equal([new EquipmentLine("Rope"), new EquipmentLine(Ring)], name);
            var seen = await SeesAsync(w, ViewerId);
            seen.Listed.Should().Contain(Ring, name);
            seen.Log.Should().Contain(Ring, name);
            seen.Journal.Should().Contain(Ring, name);
        }

        // The log's own button opens the sheet too.
        var byLog = await SeedAsync();
        await GiveAsync(byLog.Aria, Ring, secret: true);
        long entry;
        await using (var db = pg.NewContext())
            entry = (await db.CampaignLogEntries.AsNoTracking().SingleAsync(e => e.CampaignId == byLog.Campaign, Ct)).Id;

        using (As(PlayerId)) await Logs().RevealAsync(entry, byLog.Campaign, PlayerId);
        (await SeesAsync(byLog, ViewerId)).Listed.Should().NotContain(Ring, "the log's button is the DMs'");
        using (As(OwnerId)) await Logs().RevealAsync(entry, byLog.Campaign, OwnerId);

        var after = await SeesAsync(byLog, ViewerId);
        after.Listed.Should().Contain(Ring, "the log's button");
        after.Log.Should().Contain(Ring, "the log's button");
    }

    [Fact]
    public async Task Nobody_else_reveals_nobody_while_the_hero_fights_and_nothing_in_an_archived_campaign()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Ring, secret: true);

        using var _ = new AssertionScope();
        foreach (var user in Others.Append(AdminId))
            (await RevealAsync(user, w.Aria, Ring)).Should().Be(GiftResult.NotAllowed, $"user {user}");
        await using (var db = pg.NewContext())
        {
            var combat = new global::DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = w.Campaign,
                Name = "Ambush",
                Status = CombatStatus.Active,
                Edition = DndVersion.Edition2014,
                CreatedAt = DateTime.UtcNow,
            };
            db.Combats.Add(combat);
            await db.SaveChangesAsync(Ct);
            db.Combatants.Add(new Combatant { CombatId = combat.Id, HeroId = w.Aria, Name = "Aria", MaxHp = 20, CurrentHp = 20 });
            await db.SaveChangesAsync(Ct);
        }

        foreach (var user in new[] { PlayerId, OwnerId })
            (await RevealAsync(user, w.Aria, Ring)).Should().Be(GiftResult.InFight, $"user {user}");
        (await VersionsAsync(w.Aria)).Should().HaveCount(2, "refused and in a fight");
        (await SeesAsync(w, ViewerId)).Log.Should().NotContain(Ring, "refused and in a fight");

        var archived = await SeedAsync();
        await GiveAsync(archived.Aria, Ring, secret: true);
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {archived.Campaign}""", Ct);

        foreach (var user in new[] { PlayerId, OwnerId, CoDmId })
            (await RevealAsync(user, archived.Aria, Ring)).Should()
                .Be(GiftResult.NotAllowed, $"archived campaign, user {user}");
        (await VersionsAsync(archived.Aria)).Should().HaveCount(2, "archived campaign");
    }

    [Fact]
    public async Task The_logs_reveal_opens_the_sheet_too()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Ring, secret: true);
        long entry;
        await using (var db = pg.NewContext())
            entry = (await db.CampaignLogEntries.AsNoTracking().SingleAsync(e => e.CampaignId == w.Campaign, Ct)).Id;

        using (As(PlayerId)) await Logs().RevealAsync(entry, w.Campaign, PlayerId);
        (await SeesAsync(w, ViewerId)).Listed.Should().NotContain(Ring, "the log's button is the DMs'");
        using (As(OwnerId)) await Logs().RevealAsync(entry, w.Campaign, OwnerId);

        using var _ = new AssertionScope();
        var seen = await SeesAsync(w, ViewerId);
        seen.Listed.Should().Contain(Ring);
        seen.Log.Should().Contain(Ring);
    }

    [Fact]
    public async Task A_secret_item_stays_secret_in_a_copied_hero_and_a_filtered_sheet_is_never_saved()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Ring, secret: true);
        var other = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var version = (await VersionsAsync(w.Aria))[^1];

        using var _ = new AssertionScope();
        using (As(PlayerId))
        {
            var copy = await Heroes().CopyToCampaignAsync(version.Id, other, "Aria too", PlayerId);
            (await VersionsAsync(copy.HeroId!.Value)).Single().Sheet.Equipment
                .Should().Contain(new EquipmentLine(Ring, Secret: true));
        }

        using (As(PlayerId))
        {
            var filtered = SecretItems.For((await VersionsAsync(w.Aria))[^1].Sheet, seesSecrets: false);
            var save = () => Heroes().SaveSnapshotAsync(PlayerId, w.Aria, 4, "", filtered);
            await save.Should().ThrowAsync<InvalidOperationException>();
        }

        (await VersionsAsync(w.Aria)).Should().HaveCount(2);
    }

    [Fact]
    public async Task The_owner_of_a_hero_that_left_the_campaign_no_longer_reads_its_secret_entry()
    {
        var w = await SeedAsync();
        await GiveAsync(w.Aria, Ring, secret: true);

        async Task<string> LogAsync()
        {
            using var _ = As(PlayerId);
            var log = await Logs().GetByCampaignAsync(w.Campaign, PlayerId);
            return string.Join(';', log.Select(e => CampaignLogTexts.Read(e)!.Line));
        }

        (await LogAsync()).Should().Contain(Ring);
        using (As(PlayerId)) (await Heroes().MoveOutAsync(w.Aria, PlayerId)).Should().Be(MoveResult.Moved);

        (await LogAsync()).Should().NotContain(Ring, "the hero is not in that campaign any more");
    }
}
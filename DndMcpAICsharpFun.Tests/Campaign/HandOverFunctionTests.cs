using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using Combatant = DndMcpAICsharpFun.Features.Combat.Combatant;
using CombatStatus = DndMcpAICsharpFun.Features.Combat.CombatStatus;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The two database functions that hand an item or coins from one hero to another.</summary>
[Collection("postgres")]
public sealed class HandOverFunctionTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long TomId = StrangerId, Stranger = 7;

    private readonly SessionWorld _w = new(pg);
    private long _campaign, _aria, _tom;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await _w.CampaignAsync();
        await pg.MemberAsync(_campaign, TomId, CampaignRole.Player);
        _aria = await HeroAsync(PlayerId, "Aria", """[{"Name":"Arrow","Quantity":100}]""", gold: 100);
        _tom = await HeroAsync(TomId, "Tom", """[{"Name":"Arrow","Quantity":100}]""", gold: 100);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(
        long user, string name, string equipment = "[]", HeroStanding standing = HeroStanding.Active,
        long? campaign = null, int gold = 0, int silver = 0, bool practice = false)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, practice ? null : campaign ?? _campaign, name, DateTime.UtcNow)
        {
            UserId = user,
            Standing = standing,
            PracticeEdition = practice ? DndVersion.Edition2014 : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var snapshot = new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, new CharacterSheet());
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync(Ct);
        await SheetAsync(hero.Id, $$"""{"MaxHitPoints":20,"Equipment":{{equipment}}}""");
        await db.HeroStates.Where(s => s.HeroId == hero.Id).ExecuteUpdateAsync(
            u => u.SetProperty(s => s.Coins.Gold, gold).SetProperty(s => s.Coins.Silver, silver), Ct);
        return hero.Id;
    }

    /// <summary>Writes the newest version's sheet as it stands, past the app's own writer.</summary>
    private async Task SheetAsync(long hero, string json)
    {
        var id = await NewestAsync(hero);
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""UPDATE "HeroSnapshots" SET "CharacterJson" = {json} WHERE "Id" = {id}""", Ct);
    }

    private async Task<long> NewestAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.Where(s => s.HeroId == hero).OrderByDescending(s => s.CreatedAt)
            .Select(s => s.Id).FirstAsync(Ct);
    }

    private async Task<string> RawAsync(long hero)
    {
        await using var db = pg.NewContext();
        return (await db.Database.SqlQuery<string>(
            $"""
             SELECT "CharacterJson" AS "Value" FROM "HeroSnapshots" WHERE "HeroId" = {hero} ORDER BY "CreatedAt" DESC LIMIT 1
             """).ToListAsync(Ct)).Single();
    }

    private async Task<CharacterSheet> NewestSheetAsync(long hero)
    {
        await using var db = pg.NewContext();
        return (await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero).OrderByDescending(s => s.CreatedAt)
            .FirstAsync(Ct)).Sheet;
    }

    private async Task<List<EquipmentLine>> LinesAsync(long hero) => (await NewestSheetAsync(hero)).Equipment;

    private async Task<HeroState> StateAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero, Ct);
    }

    private async Task<List<CampaignLogEntry>> LogAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignLogEntries.AsNoTracking().OrderBy(e => e.Id).ToListAsync(Ct);
    }

    /// <summary>Every sheet and version, every purse and the log, as one text.</summary>
    private async Task<string> EverythingAsync()
    {
        await using var db = pg.NewContext();
        var sheets = await db.Database.SqlQuery<string>(
            $"""SELECT "Id" || ':' || "CharacterJson" AS "Value" FROM "HeroSnapshots" ORDER BY "Id" """).ToListAsync(Ct);
        var purses = await db.HeroStates.AsNoTracking().OrderBy(s => s.HeroId).ToListAsync(Ct);
        return string.Join('\n', sheets)
            + JsonSerializer.Serialize(purses.Select(s => new { s.HeroId, s.Coins, s.UpdatedAt }))
            + await db.CampaignLogEntries.CountAsync(Ct);
    }

    private async Task<string> CallAsync(long user, FormattableString sql)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: user == AdminId);
        await using var db = new TestDb(pg).CreateDbContext();
        return (await db.Database.SqlQuery<string>(sql).ToListAsync(Ct)).Single();
    }

    private async Task<string> GiveAsync(
        long user, long giver, long taker, string item = "Arrow", int quantity = 1, long? seen = null,
        bool carried = true, decimal? weight = null, bool secret = false, int?[]? copies = null)
    {
        var version = seen ?? await NewestAsync(giver);
        return await CallAsync(user, $"""
            SELECT app_hero_hand_over_item({giver}, {taker}, {version}, {item}, {carried}, {weight}::numeric, {secret},
                {quantity}, {copies}::integer[]) AS "Value"
            """);
    }

    /// <summary>Writes a new version with that equipment and then what its copies have used, as play would.</summary>
    private async Task HoldsAsync(long hero, string equipment, params ItemChargeState[] items)
    {
        await using var db = pg.NewContext();
        var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero, Ct);
        row.ItemCharges = [];
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero, 0, "L", 3, DateTime.UtcNow, new CharacterSheet()));
        await db.SaveChangesAsync(Ct);
        await SheetAsync(hero, $$"""{"MaxHitPoints":20,"Equipment":{{equipment}}}""");
        row.ItemCharges = [.. items];
        await db.SaveChangesAsync(Ct);
    }

    /// <summary>Such as "Wand: 3 gone 0"; "secret " marks a secret entry.</summary>
    private async Task<string> ChargesAsync(long hero) => string.Join("; ", (await StateAsync(hero)).ItemCharges
        .OrderBy(i => i.Name).ThenBy(i => i.Secret).Select(i =>
            $"{(i.Secret ? "secret " : "")}{i.Name}: {string.Join(' ', i.Copies.Select(c => c.Gone ? "gone" : $"{c.Spent}"))}"));

    private static ItemChargeState Used(params int[] spent) =>
        new("Wand", false, [.. spent.Select(s => new CopyCharges(s))]);

    [Fact]
    public async Task The_given_copies_take_their_charges_with_them()
    {
        const string one = """["Wand"]""", two = """[{"Name":"Wand","Quantity":2}]""", none = "[]";
        var gone = new ItemChargeState("wand", false, [new(), new(7, true)]);
        var secretWand = new ItemChargeState("Wand", true, [new(5)]);

        (string Row, string Has, ItemChargeState[] Used, string Holds, ItemChargeState[] Had, int Quantity,
            int?[]? Copies, bool Secret, string Left, string Got)[] rows =
        [
            ("a used one arrives used", one, [Used(5)], none, [], 1, null, false, "", "Wand: 5"),
            ("one of two by position", two, [Used(5, 2)], one, [], 1, [0], false, "Wand: 2", "Wand: 0 5"),
            ("without positions the last", two, [Used(5, 2)], one, [Used(3)], 1, null, false, "Wand: 5", "Wand: 3 2"),
            ("a full one, the used one stays", two, [Used(5, 0)], one, [], 1, [1], false, "Wand: 5", ""),
            ("both, in any order", two, [Used(5, 2)], none, [], 2, [1, 0], false, "", "Wand: 5 2"),
            ("a destroyed one stays destroyed", two, [gone], none, [], 1, [1], false, "", "Wand: gone"),
            ("a secret one apart from the open ones",
                """["Wand",{"Name":"Wand","Secret":true}]""", [Used(2), secretWand], one, [Used(1)], 1, null, true,
                "Wand: 2", "Wand: 1; secret Wand: 5"),
            // Only 20 copies are counted: what lies beyond them is full, and the used one stays counted.
            ("beyond the counted copies", """[{"Name":"Wand","Quantity":25}]""",
                [new("Wand", false, [new(4), .. Enumerable.Repeat(new CopyCharges(), 19)])], none, [], 5, null, false,
                "Wand: 4" + string.Concat(Enumerable.Repeat(" 0", 19)), ""),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            await HoldsAsync(_aria, row.Has, row.Used);
            await HoldsAsync(_tom, row.Holds, row.Had);

            (await GiveAsync(PlayerId, _aria, _tom, "Wand", row.Quantity, secret: row.Secret, copies: row.Copies))
                .Should().Be("Given", row.Row);

            (await ChargesAsync(_aria)).Should().Be(row.Left, "that stays with the giver, {0}", row.Row);
            (await ChargesAsync(_tom)).Should().Be(row.Got, "that arrives, {0}", row.Row);
        }
    }

    [Fact]
    public async Task Positions_that_do_not_name_the_given_copies_change_nothing()
    {
        await HoldsAsync(_aria, """[{"Name":"Wand","Quantity":3}]""", Used(5, 2, 0));
        await HoldsAsync(_tom, "[]");

        (string Row, int?[] Copies)[] rows =
        [
            ("none", []), ("too few", [0]), ("too many", [0, 1, 2]), ("the same twice", [1, 1]),
            ("below", [-1, 0]), ("above", [0, 3]), ("an empty place", [0, null]),
        ];

        using var _ = new AssertionScope();
        var before = await EverythingAsync();
        foreach (var (row, copies) in rows)
            (await GiveAsync(PlayerId, _aria, _tom, "Wand", 2, copies: copies)).Should().Be("Changed", row);
        (await EverythingAsync()).Should().Be(before);
        (await ChargesAsync(_aria)).Should().Be("Wand: 5 2 0");
        (await ChargesAsync(_tom)).Should().BeEmpty();
    }



    private Task<string> CoinsAsync(long user, long giver, long taker, int amount = 1, string coin = "Gold") =>
        CallAsync(user, $"""SELECT app_hero_hand_over_coins({giver}, {taker}, {coin}, {amount}) AS "Value" """);

    private async Task<long> FightAsync(long hero)
    {
        var fight = await _w.FightAsync(_campaign, DateTime.UtcNow);
        await using var db = pg.NewContext();
        db.Combatants.Add(new Combatant { CombatId = fight, HeroId = hero, Name = "Hero", MaxHp = 20, CurrentHp = 20 });
        await db.SaveChangesAsync(Ct);
        return fight;
    }

    [Fact]
    public async Task Each_role_gives_only_what_and_to_whom_it_may()
    {
        var former = await HeroAsync(PlayerId, "Old", """["Rope","Rope","Rope","Rope"]""", HeroStanding.Former, gold: 9);
        var dead = await HeroAsync(PlayerId, "Gone", """["Rope","Rope","Rope","Rope"]""", HeroStanding.Dead, gold: 9);
        var other = await _w.CampaignAsync();
        var abroad = await HeroAsync(PlayerId, "Abroad", campaign: other);
        var practice = await HeroAsync(PlayerId, "Practice", """["Rope"]""", gold: 9, practice: true);
        var publicOne = await _w.CampaignAsync(isPublic: true);
        var shown = await HeroAsync(PlayerId, "Shown", """["Rope"]""", campaign: publicOne, gold: 9);
        var seen = await HeroAsync(CoDmId, "Seen", campaign: publicOne);

        (string Who, long User, long Giver, long Taker, bool May)[] rows =
        [
            ("the owner from an active hero", OwnerId, _aria, _tom, true),
            ("the owner from a former hero", OwnerId, former, _tom, true),
            ("the owner from a dead hero", OwnerId, dead, _tom, true),
            ("a co-DM from an active hero", CoDmId, _aria, _tom, true),
            ("a co-DM from a former hero", CoDmId, former, _tom, true),
            ("a co-DM from a dead hero", CoDmId, dead, _tom, true),
            ("a player from their own active hero", PlayerId, _aria, _tom, true),
            ("a player from their own former hero", PlayerId, former, _tom, false),
            ("a player from their own dead hero", PlayerId, dead, _tom, false),
            ("a player from another's hero", PlayerId, _tom, _aria, false),
            ("a viewer", ViewerId, _aria, _tom, false),
            ("a watcher of a public campaign", Stranger, shown, seen, false),
            ("a stranger", Stranger, _aria, _tom, false),
            ("an admin without a role", AdminId, _aria, _tom, false),
            ("to a hero of another campaign", OwnerId, _aria, abroad, false),
            ("from a practice hero", PlayerId, practice, _tom, false),
            ("to a practice hero", OwnerId, _aria, practice, false),
            ("to a former hero", OwnerId, _aria, former, false),
            ("to a dead hero", OwnerId, _aria, dead, false),
            ("to the same hero", OwnerId, _aria, _aria, false),
            ("to no hero", OwnerId, _aria, 999_999, false),
        ];

        using var scope = new AssertionScope();
        foreach (var (who, user, giver, taker, may) in rows)
        {
            var item = (await LinesAsync(giver)).Select(l => l.Name).FirstOrDefault() ?? "Rope";
            var before = await EverythingAsync();
            var expected = may ? "Given" : "NotAllowed";
            (await GiveAsync(user, giver, taker, item)).Should().Be(expected, "item, {0}", who);
            (await CoinsAsync(user, giver, taker)).Should().Be(expected, "coins, {0}", who);
            if (!may) (await EverythingAsync()).Should().Be(before, who);
        }

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == _campaign)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);
        var archived = await EverythingAsync();
        foreach (var user in new[] { OwnerId, PlayerId })
        {
            (await GiveAsync(user, _aria, _tom)).Should().Be("NotAllowed", "archived item, user {0}", user);
            (await CoinsAsync(user, _aria, _tom)).Should().Be("NotAllowed", "archived coins, user {0}", user);
        }
        (await EverythingAsync()).Should().Be(archived);
    }

    [Fact]
    public async Task What_the_DM_handed_out_stays_given_when_the_dead_hero_is_raised()
    {
        var places = new HeroPlaceRepository(new TestDb(pg), _w.Live);
        await _w.AsAsync(OwnerId, () => places.MarkAsync(_campaign, _tom, false, Ct));
        (await GiveAsync(TomId, _tom, _aria, quantity: 10)).Should().Be("NotAllowed");
        (await GiveAsync(OwnerId, _tom, _aria, quantity: 10)).Should().Be("Given");

        await _w.AsAsync(OwnerId, () => places.MarkAsync(_campaign, _tom, true, Ct));

        (await LinesAsync(_aria)).Should().Equal(new EquipmentLine("Arrow", 110));
        (await LinesAsync(_tom)).Should().Equal(new EquipmentLine("Arrow", 90));
        (await GiveAsync(TomId, _tom, _aria)).Should().Be("Given");
    }

    [Fact]
    public async Task Pieces_leave_one_hero_and_arrive_at_the_other_with_versions_and_a_log_entry()
    {
        var mira = await HeroAsync(CoDmId, "Mira", """["Rope",{"Name":"Arrow","Quantity":20}]""");
        var bo = await HeroAsync(OwnerId, "Bo", """[{"Name":"Arrow","Quantity":10}]""");
        var before = (await StateAsync(mira)).UpdatedAt;
        var takerBefore = (await StateAsync(bo)).UpdatedAt;

        (await GiveAsync(CoDmId, mira, bo, quantity: 5)).Should().Be("Given");

        using var scope = new AssertionScope();
        (await LinesAsync(mira)).Should().Equal(new EquipmentLine("Rope"), new EquipmentLine("Arrow", 15));
        (await LinesAsync(bo)).Should().Equal(new EquipmentLine("Arrow", 15));
        await using var db = pg.NewContext();
        foreach (var (hero, label, old) in new[]
                 {
                     (mira, "Gave 5 × Arrow to Bo", before), (bo, "Got 5 × Arrow from Mira", takerBefore),
                 })
        {
            var version = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero)
                .OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
            (version.SessionLabel, version.SessionNumber, version.Level).Should().Be((label, 0, 3));
            (await StateAsync(hero)).UpdatedAt.Should().Be(version.CreatedAt).And.BeAfter(old);
        }

        var entry = (await LogAsync()).Single();
        (entry.Kind, entry.UserId, entry.Hidden, entry.ForHeroId, entry.CampaignId)
            .Should().Be((CampaignLogKind.HandOver, CoDmId, false, (long?)null, _campaign));
        JsonNode.DeepEquals(JsonNode.Parse(entry.PayloadJson), JsonNode.Parse(
            $$"""
              {"FromHeroId":{{mira}},"From":"Mira","ToHeroId":{{bo}},"To":"Bo","Item":"Arrow","Quantity":5,"Coin":null}
              """)).Should().BeTrue(entry.PayloadJson);

        (await GiveAsync(CoDmId, mira, bo, "Rope")).Should().Be("Given");
        (await GiveAsync(CoDmId, mira, bo, quantity: 15)).Should().Be("Given");
        (await LinesAsync(mira)).Should().BeEmpty();
        (await LinesAsync(bo)).Should().Equal(new EquipmentLine("Arrow", 30), new EquipmentLine("Rope"));
        var rope = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == mira && s.SessionLabel == "Gave Rope to Bo")
            .CountAsync(Ct);
        rope.Should().Be(1, "one piece is named without a number");
    }

    [Fact]
    public async Task The_same_plain_name_twice_goes_together_and_every_other_entry_stays_as_it_was()
    {
        var mira = await HeroAsync(CoDmId, "Mira",
            """["Rope",{"Name":"Torch","Quantity":3,"Note":"wet"}," rope ",7,{"Odd":1},"Lantern"]""");
        var bo = await HeroAsync(OwnerId, "Bo", """["Tent",{"x":1},"Flask","Flask"]""");

        (await GiveAsync(CoDmId, mira, bo, "Rope", 2)).Should().Be("Given");

        using var scope = new AssertionScope();
        Entries(await RawAsync(mira)).Should().Equal(
            """{"Name":"Torch","Note":"wet","Quantity":3}""", "7", """{"Odd":1}""", "\"Lantern\"");
        Entries(await RawAsync(bo)).Should().Equal(
            "\"Tent\"", """{"x":1}""", "\"Flask\"", "\"Flask\"", """{"Name":"Rope","Carried":true,"Quantity":2}""");

        (await GiveAsync(CoDmId, mira, bo, "Torch")).Should().Be("Given");
        (await GiveAsync(OwnerId, bo, mira, "Flask")).Should().Be("Given");
        (await GiveAsync(CoDmId, mira, bo, "Flask")).Should().Be("Given");
        (await LinesAsync(bo)).Where(l => l.Name == "Flask").Should().Equal(
            [new EquipmentLine("Flask", 2)], "plain names are one line on the page, and stay one");

        static IEnumerable<string> Entries(string sheet) =>
            JsonNode.Parse(sheet)!["Equipment"]!.AsArray().Select(e => e!.ToJsonString());
    }

    [Fact]
    public async Task A_typed_weight_travels_and_no_line_passes_9999()
    {
        var mira = await HeroAsync(CoDmId, "Mira", """[{"Name":"Gem","Quantity":3,"Carried":false,"Weight":0.5}]""");
        var bo = await HeroAsync(OwnerId, "Bo", """["Gem",{"Name":"Gem","Quantity":9998,"Weight":0.50}]""");

        (await GiveAsync(CoDmId, mira, bo, "Gem", 2, carried: true, weight: 0.5m)).Should().Be("NotEnough");
        (await GiveAsync(CoDmId, mira, bo, "gem", 2, carried: false, weight: 0.5m)).Should().Be("Given");

        using var scope = new AssertionScope();
        (await LinesAsync(mira)).Should().Equal(new EquipmentLine("Gem", 1, false, 0.5m));
        (await LinesAsync(bo)).Should().Equal(
            new EquipmentLine("Gem"), new EquipmentLine("Gem", 9998, true, 0.5m), new EquipmentLine("Gem", 2, true, 0.5m));

        (await GiveAsync(CoDmId, mira, bo, "Gem", 1, carried: false, weight: 0.5m)).Should().Be("Given");
        (await LinesAsync(bo)).Should().Equal(
            new EquipmentLine("Gem"), new EquipmentLine("Gem", 9999, true, 0.5m), new EquipmentLine("Gem", 2, true, 0.5m));
    }

    [Fact]
    public async Task A_wrong_number_or_an_old_version_moves_nothing()
    {
        var old = await NewestAsync(_aria);
        (await GiveAsync(PlayerId, _aria, _tom)).Should().Be("Given");
        var before = await EverythingAsync();

        using var scope = new AssertionScope();
        foreach (var quantity in new[] { 0, -1, 100 })
            (await GiveAsync(PlayerId, _aria, _tom, quantity: quantity)).Should().Be("NotEnough", "{0}", quantity);
        (await GiveAsync(PlayerId, _aria, _tom, "Sword")).Should().Be("NotEnough");
        (await GiveAsync(PlayerId, _aria, _tom, " ")).Should().Be("NotAllowed");
        (await GiveAsync(PlayerId, _aria, _tom, seen: old)).Should().Be("Changed");
        foreach (var amount in new[] { 0, -1, 101 })
            (await CoinsAsync(PlayerId, _aria, _tom, amount)).Should().Be("NotEnough", "{0} gp", amount);
        (await CoinsAsync(PlayerId, _aria, _tom, coin: "Mithral")).Should().Be("NotAllowed");
        (await EverythingAsync()).Should().Be(before);
    }

    [Fact]
    public async Task An_unreadable_sheet_neither_gives_nor_takes()
    {
        var mira = await HeroAsync(CoDmId, "Mira", "[\"Rope\"]");
        var bo = await HeroAsync(OwnerId, "Bo");
        foreach (var broken in new[] { "not json", "[1]", """{"Equipment":"Rope"}""" })
        {
            await SheetAsync(bo, broken);
            var before = await EverythingAsync();
            using var scope = new AssertionScope();
            (await GiveAsync(CoDmId, mira, bo, "Rope")).Should().Be("CannotTake", broken);
            (await GiveAsync(CoDmId, bo, mira, "Rope")).Should().Be("Unreadable", broken);
            (await EverythingAsync()).Should().Be(before, broken);
        }
    }

    [Fact]
    public async Task Coins_move_whole_or_not_at_all()
    {
        var mira = await HeroAsync(CoDmId, "Mira", gold: 25);
        var poor = await HeroAsync(OwnerId, "Poor", gold: 5, silver: 100);
        var versions = await NewestAsync(mira);
        var before = (await StateAsync(mira)).UpdatedAt;

        (await CoinsAsync(CoDmId, mira, poor, 10)).Should().Be("Given");

        using var scope = new AssertionScope();
        (await StateAsync(mira)).Coins.Should().Be(new Coins(Gold: 15));
        (await StateAsync(poor)).Coins.Should().Be(new Coins(Silver: 100, Gold: 15));
        (await StateAsync(mira)).UpdatedAt.Should().BeAfter(before);
        (await NewestAsync(mira)).Should().Be(versions, "coins make no new version");
        var entry = (await LogAsync()).Single();
        (entry.Kind, entry.UserId, entry.Hidden).Should().Be((CampaignLogKind.HandOver, CoDmId, false));
        JsonNode.DeepEquals(JsonNode.Parse(entry.PayloadJson), JsonNode.Parse(
            $$"""
              {"FromHeroId":{{mira}},"From":"Mira","ToHeroId":{{poor}},"To":"Poor","Item":null,"Quantity":10,"Coin":"Gold"}
              """)).Should().BeTrue(entry.PayloadJson);

        var unmoved = await EverythingAsync();
        (await CoinsAsync(OwnerId, poor, mira, 20)).Should().Be("NotEnough");
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == mira)
                .ExecuteUpdateAsync(u => u.SetProperty(s => s.Coins.Gold, Coins.Max - 5), Ct);
        unmoved = await EverythingAsync();
        (await CoinsAsync(OwnerId, poor, mira, 6)).Should().Be("CannotTake");
        (await EverythingAsync()).Should().Be(unmoved);
        (await CoinsAsync(OwnerId, poor, mira, 5)).Should().Be("Given");
        (await StateAsync(mira)).Coins.Gold.Should().Be(Coins.Max);
    }

    [Fact]
    public async Task Nothing_is_given_while_either_hero_is_in_a_running_fight()
    {
        foreach (var fighter in new[] { _aria, _tom })
        {
            var fight = await FightAsync(fighter);
            var before = await EverythingAsync();
            using var scope = new AssertionScope();
            foreach (var user in new[] { OwnerId, PlayerId })
            {
                (await GiveAsync(user, _aria, _tom)).Should().Be("InFight", "user {0}, fighter {1}", user, fighter);
                (await CoinsAsync(user, _aria, _tom)).Should().Be("InFight", "user {0}, fighter {1}", user, fighter);
            }
            (await EverythingAsync()).Should().Be(before);
            await using var db = pg.NewContext();
            await db.Combats.Where(c => c.Id == fight)
                .ExecuteUpdateAsync(u => u.SetProperty(c => c.Status, CombatStatus.Ended), Ct);
        }
    }

    [Fact]
    public async Task A_secret_item_arrives_secret_and_names_no_version_and_no_open_entry()
    {
        var mira = await HeroAsync(CoDmId, "Mira", """[{"Name":"Ring","Quantity":2,"Secret":true}]""");
        var bo = await HeroAsync(OwnerId, "Bo", """["Ring"]""");

        (await GiveAsync(CoDmId, mira, bo, "Ring", secret: false)).Should().Be("NotEnough");
        (await GiveAsync(CoDmId, mira, bo, "Ring", secret: true)).Should().Be("Given");

        using var scope = new AssertionScope();
        (await LinesAsync(mira)).Should().Equal(new EquipmentLine("Ring", Secret: true));
        (await LinesAsync(bo)).Should().Equal(new EquipmentLine("Ring"), new EquipmentLine("Ring", Secret: true));
        await using var db = pg.NewContext();
        foreach (var hero in new[] { mira, bo })
            (await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero).OrderByDescending(s => s.CreatedAt)
                .FirstAsync(Ct)).SessionLabel.Should().BeEmpty();
        var entry = (await LogAsync()).Single();
        (entry.Hidden, entry.ForHeroId).Should().Be((true, (long?)bo));
    }

    [Fact]
    public async Task A_secret_items_name_leaves_the_givers_worked_out_texts_with_its_last_piece()
    {
        const string Tome = "Tome of Thought";
        await SheetAsync(_aria, """
            {"Equipment":[{"Name":"Tome of Thought","Quantity":2,"Secret":true},"Manual of Golems"],
             "Derived":{"Breakdowns":{"INT":"10 + 2 (TOME of thought)","STR":"10 base","CON":"10 + 2 (Manual of Golems)"}}}
            """);

        async Task<Dictionary<string, string>> TextsAsync() =>
            (await NewestSheetAsync(_aria)).Derived!.Breakdowns;

        (await GiveAsync(PlayerId, _aria, _tom, Tome, secret: true)).Should().Be("Given");
        (await TextsAsync()).Should().ContainKey("INT", "a piece is still there, and hides the text");
        (await GiveAsync(PlayerId, _aria, _tom, Tome, secret: true)).Should().Be("Given");
        (await GiveAsync(PlayerId, _aria, _tom, "Manual of Golems")).Should().Be("Given");

        using var scope = new AssertionScope();
        (await TextsAsync()).Keys.Should().BeEquivalentTo(["STR", "CON"], "an open item's text stays");
        using var _ = pg.Session.RunAsUser(ViewerId);
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        foreach (var hero in new[] { _aria, _tom })
        {
            var seen = (await heroes.GetVisibleAsync(hero, ViewerId))!.Value.Hero.LatestSnapshot!.Sheet;
            JsonSerializer.Serialize(seen).ToLowerInvariant().Should().NotContain(Tome.ToLowerInvariant());
        }
    }

    [Fact]
    public async Task The_entry_belongs_to_the_open_session_and_a_player_cannot_write_one()
    {
        await using var db = pg.NewContext();
        var now = DateTime.UtcNow;
        var session = new CampaignSession { CampaignId = _campaign, StartedAt = now, CreatedAt = now, UpdatedAt = now };
        db.CampaignSessions.Add(session);
        await db.SaveChangesAsync(Ct);

        (await GiveAsync(PlayerId, _aria, _tom)).Should().Be("Given");
        (await CoinsAsync(PlayerId, _aria, _tom)).Should().Be("Given");

        (await LogAsync()).Select(e => e.SessionId).Should().Equal(session.Id, session.Id);

        using var _ = pg.Session.RunAsUser(PlayerId);
        await using var app = new TestDb(pg).CreateDbContext();
        app.CampaignLogEntries.Add(new CampaignLogEntry
        {
            CampaignId = _campaign,
            UserId = PlayerId,
            Kind = CampaignLogKind.HandOver,
            CreatedAt = now,
            PayloadJson = "{}",
        });
        await FluentActions.Awaiting(() => app.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Calls_at_once_lose_and_double_nothing()
    {
        var aria = await NewestAsync(_aria);
        var tom = await NewestAsync(_tom);

        var items = await AtOnceAsync(
            () => GiveAsync(PlayerId, _aria, _tom, quantity: 7, seen: aria),
            () => GiveAsync(TomId, _tom, _aria, quantity: 3, seen: tom));
        var coins = await AtOnceAsync(
            () => CoinsAsync(PlayerId, _aria, _tom, 7),
            () => CoinsAsync(TomId, _tom, _aria, 3));

        // Counted before the wand below may reach Tom.
        var arrows = (await LinesAsync(_aria)).Concat(await LinesAsync(_tom)).Sum(l => l.Quantity);

        var mira = await HeroAsync(CoDmId, "Mira", "[\"Wand\"]");
        var bo = await HeroAsync(OwnerId, "Bo");
        var seen = await NewestAsync(mira);
        var answers = await AtOnceAsync(
            () => GiveAsync(CoDmId, mira, bo, "Wand", seen: seen),
            () => GiveAsync(OwnerId, mira, _tom, "Wand", seen: seen));

        using var scope = new AssertionScope();
        // The second finds its hero saved in between, by the first.
        items.Should().BeEquivalentTo(["Given", "Changed"], "two heroes give items to each other");
        coins.Should().Equal(["Given", "Given"], "two heroes give coins to each other");
        arrows.Should().Be(200, "two heroes give items to each other");
        (await StateAsync(_aria)).Coins.Gold.Should().Be(96, "Aria's coins");
        (await StateAsync(_tom)).Coins.Gold.Should().Be(104, "Tom's coins");
        answers.Should().BeEquivalentTo(["Given", "Changed"], "the same single item given twice");
        var wands = (await LinesAsync(mira)).Concat(await LinesAsync(bo)).Concat(await LinesAsync(_tom))
            .Where(l => l.Name == "Wand");
        wands.Sum(l => l.Quantity).Should().Be(1, "the same single item exists once");
    }

    /// <summary>Holds the campaign's lock until both calls wait for it, so both are under way before either finishes.</summary>
    private async Task<string[]> AtOnceAsync(Func<Task<string>> first, Func<Task<string>> second)
    {
        await using var holder = new NpgsqlConnection(pg.OwnerConnectionString);
        await holder.OpenAsync(Ct);
        await using var tx = await holder.BeginTransactionAsync(Ct);
        var campaign = _campaign.ToString(CultureInfo.InvariantCulture);
        await using (var hold = new NpgsqlCommand($"SELECT pg_advisory_xact_lock(7007, {campaign})", holder, tx))
            await hold.ExecuteNonQueryAsync(Ct);
        var calls = new[] { Task.Run(first, Ct), Task.Run(second, Ct) };

        await using var watch = new NpgsqlConnection(pg.OwnerConnectionString);
        await watch.OpenAsync(Ct);
        await using var asks = new NpgsqlCommand(
            $"""
             SELECT count(*) FROM pg_locks WHERE locktype = 'advisory' AND NOT granted AND classid = 7007
                 AND objid = {campaign} AND database = (SELECT oid FROM pg_database WHERE datname = current_database())
             """, watch);
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while ((long)(await asks.ExecuteScalarAsync(limit.Token))! < 2)
        {
            foreach (var call in calls)
                if (call.IsCompleted) (await call).Should().Be("it has to wait for the lock");
            await Task.Delay(20, limit.Token);
        }

        await tx.CommitAsync(Ct);
        return await Task.WhenAll(calls);
    }
}
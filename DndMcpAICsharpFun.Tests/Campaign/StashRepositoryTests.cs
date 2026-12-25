using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Stash;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using Combatant = DndMcpAICsharpFun.Features.Combat.Combatant;
using CombatStatus = DndMcpAICsharpFun.Features.Combat.CombatStatus;
using RecordingAnnouncer = DndMcpAICsharpFun.Tests.TestDoubles.RecordingAnnouncer;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The party's stash, and the database function that adds items and experience to a hero.</summary>
[Collection("postgres")]
public sealed class StashRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);
    private readonly RecordingAnnouncer _live = new();
    private long _campaign, _aria;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await _w.CampaignAsync();
        _aria = await HeroAsync(PlayerId, "Aria", """{"Equipment":["Rope"],"ExperiencePoints":100}""");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private StashRepository Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    private async Task<long> HeroAsync(
        long user, string name, string json = "{}", HeroStanding standing = HeroStanding.Active, long? campaign = null)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign ?? _campaign, name, DateTime.UtcNow) { UserId = user, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var snapshot = new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, new CharacterSheet());
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync(Ct);
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroSnapshots" SET "CharacterJson" = {json} WHERE "Id" = {snapshot.Id}""", Ct);
        return hero.Id;
    }

    private async Task<T> AsAsync<T>(long user, Func<StashRepository, Task<T>> act)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: user == AdminId);
        return await act(Repo());
    }

    private Task<StashResult> PutAsync(long user, Coins coins, params StashItem[] items) =>
        AsAsync(user, r => r.PutAsync(_campaign, coins, items, Ct));

    private Task<StashResult> TakeAsync(Coins coins, long? item = null, int quantity = 0, long user = OwnerId) =>
        AsAsync(user, r => r.TakeAsync(_campaign, coins, item, quantity, Ct));

    private Task<StashResult> HandOutAsync(
        Coins coins, long? item = null, int quantity = 0, long? hero = null, long user = OwnerId) =>
        AsAsync(user, r => r.HandOutAsync(_campaign, hero ?? _aria, coins, item, quantity, Ct));

    /// <summary>Such as "gp 40; Rope x3".</summary>
    private async Task<string> StashAsync(long? campaign = null)
    {
        var id = campaign ?? _campaign;
        await using var db = pg.NewContext();
        var gold = (await db.CampaignStashes.AsNoTracking().SingleOrDefaultAsync(s => s.CampaignId == id, Ct))?.Coins.Gold;
        var items = await db.CampaignStashItems.AsNoTracking().Where(i => i.CampaignId == id).OrderBy(i => i.Id)
            .ToListAsync(Ct);
        return string.Join("; ", items.Select(i => $"{i.Name} x{i.Quantity}").Prepend($"gp {gold ?? 0}"));
    }

    private async Task<long> ItemAsync(string name)
    {
        await using var db = pg.NewContext();
        return await db.CampaignStashItems.Where(i => i.Name == name).Select(i => i.Id).SingleAsync(Ct);
    }

    private async Task<(int Gold, CharacterSheet Sheet, string Label, int Versions)> HeroNowAsync(long? hero = null)
    {
        var id = hero ?? _aria;
        await using var db = pg.NewContext();
        var versions = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == id)
            .OrderByDescending(s => s.CreatedAt).ToListAsync(Ct);
        var state = await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == id, Ct);
        return (state.Coins.Gold, versions[0].Sheet, versions[0].SessionLabel, versions.Count);
    }

    private async Task<List<CampaignLogEntry>> LogAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignLogEntries.AsNoTracking().OrderBy(e => e.Id).ToListAsync(Ct);
    }

    private static string Told(CampaignLogEntry e) => CampaignLogTexts.Read(e)?.Line ?? "";

    private async Task FightAsync(long hero)
    {
        await using var db = pg.NewContext();
        var combat = new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = _campaign,
            UserId = OwnerId,
            Name = "Fight",
            Status = CombatStatus.Active,
            Edition = DndVersion.Edition2014,
            CreatedAt = DateTime.UtcNow,
        };
        db.Combats.Add(combat);
        await db.SaveChangesAsync(Ct);
        db.Combatants.Add(new Combatant { CombatId = combat.Id, HeroId = hero, Name = "Aria", MaxHp = 7, CurrentHp = 7 });
        await db.SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task Members_read_it_and_only_the_DMs_of_a_live_campaign_change_it()
    {
        await pg.MemberAsync(_campaign, AdminId, CampaignRole.Viewer);
        var open = await _w.CampaignAsync(isPublic: true);
        var archived = await _w.CampaignAsync(archived: true);
        (long Campaign, long User, string Who, bool? CanChange)[] rows =
        [
            (_campaign, OwnerId, "owner", true),
            (_campaign, CoDmId, "co-DM", true),
            (_campaign, PlayerId, "player", false),
            (_campaign, ViewerId, "viewer member", false),
            (_campaign, StrangerId, "stranger", null),
            (open, StrangerId, "watcher of a public campaign", null),
            (archived, OwnerId, "owner of an archived campaign", false),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var view = await AsAsync(row.User, r => r.ReadAsync(row.Campaign, Ct));
            (view?.CanChange).Should().Be(row.CanChange, row.Who);
            var put = await AsAsync(row.User, r => r.PutAsync(row.Campaign, new Coins(Gold: 1), [], Ct));
            put.Should().Be(row.CanChange == true ? StashResult.Done : StashResult.NotAllowed, row.Who);
        }

        (await TakeAsync(new Coins(Gold: 1), user: PlayerId)).Should().Be(StashResult.NotAllowed, "a player takes");
        (await HandOutAsync(new Coins(Gold: 1), user: PlayerId)).Should().Be(StashResult.NotAllowed, "a player hands out");
        (await StashAsync()).Should().Be("gp 2");
    }

    [Fact]
    public async Task What_is_put_in_and_taken_out_is_exactly_what_was_there()
    {
        (await PutAsync(OwnerId, new Coins(Gold: 40), new StashItem("Rope", 2))).Should().Be(StashResult.Done);
        (await PutAsync(OwnerId, new Coins(), new StashItem(" rope ", 1))).Should().Be(StashResult.Done);
        var rope = await ItemAsync("Rope");

        using var _ = new AssertionScope();
        (string What, Func<Task<StashResult>> Do, StashResult Result)[] refused =
        [
            ("more coins than there are", () => TakeAsync(new Coins(Gold: 50)), StashResult.NotEnough),
            ("more items than there are", () => TakeAsync(new Coins(Gold: 1), rope, 4), StashResult.NotEnough),
            ("an item that is gone", () => TakeAsync(new Coins(), rope + 100, 1), StashResult.NotEnough),
            ("nothing", () => TakeAsync(new Coins()), StashResult.BadAmount),
            ("a negative amount", () => PutAsync(OwnerId, new Coins(Gold: -5)), StashResult.BadAmount),
            ("none of an item", () => PutAsync(OwnerId, new Coins(), new StashItem("Rope", 0)), StashResult.BadAmount),
            ("no name", () => PutAsync(OwnerId, new Coins(), new StashItem(" ", 1)), StashResult.BadAmount),
            ("a line too full", () => PutAsync(OwnerId, new Coins(), new StashItem("Rope", 997)), StashResult.TooMany),
            ("a purse too full", () => PutAsync(OwnerId, new Coins(Gold: Coins.Max)), StashResult.TooMany),
            ("too many lines", () => PutAsync(OwnerId, new Coins(),
                [.. Enumerable.Range(0, CampaignStashItem.MaxLines).Select(i => new StashItem($"Thing {i}", 1))]),
                StashResult.TooMany),
        ];
        foreach (var row in refused) (await row.Do()).Should().Be(row.Result, row.What);
        (await StashAsync()).Should().Be("gp 40; Rope x3");
        _live.Campaigns.Clear();

        (await TakeAsync(new Coins(Gold: 15), rope, 3)).Should().Be(StashResult.Done);
        (await StashAsync()).Should().Be("gp 25");
        _live.Campaigns.Should().BeEquivalentTo(new (long, CampaignPart, long?)[]
        {
            (_campaign, CampaignPart.Stash, null), (_campaign, CampaignPart.Log, null),
        });
        (await LogAsync()).Select(Told).Should().Equal(
            "Party stash · put in 40 gp, 2 × Rope",
            "Party stash · put in rope",
            "Party stash · took out 15 gp, 3 × Rope");
    }

    [Fact]
    public async Task A_hand_out_moves_coins_and_items_to_the_hero_once_and_tells_it()
    {
        await PutAsync(OwnerId, new Coins(Gold: 40), new StashItem("Potion", 3));
        var potion = await ItemAsync("Potion");
        _live.Campaigns.Clear();

        (await HandOutAsync(new Coins(Gold: 30), potion, 2, user: CoDmId)).Should().Be(StashResult.Done);

        using var _ = new AssertionScope();
        (await StashAsync()).Should().Be("gp 10; Potion x1");
        var aria = await HeroNowAsync();
        aria.Gold.Should().Be(30);
        aria.Sheet.Equipment.Should().Equal([new EquipmentLine("Rope"), new EquipmentLine("Potion", 2)]);
        aria.Label.Should().Be("Treasure");
        _live.Campaigns.Should().BeEquivalentTo(new (long, CampaignPart, long?)[]
        {
            (_campaign, CampaignPart.Stash, null),
            (_campaign, CampaignPart.Party, _aria),
            (_campaign, CampaignPart.Log, null),
        });
        var entry = (await LogAsync())[^1];
        entry.Kind.Should().Be(CampaignLogKind.Stash);
        Told(entry).Should().Be("Party stash · Aria got 30 gp, 2 × Potion");
        JsonSerializer.Deserialize<StashLogPayload>(entry.PayloadJson)!.Move.Should().Be(StashMove.ToHero);
    }

    [Fact]
    public async Task A_hand_out_whose_commit_answer_was_lost_is_not_made_again()
    {
        await PutAsync(OwnerId, new Coins(Gold: 40), new StashItem("Potion", 3));
        var potion = await ItemAsync("Potion");
        _live.Campaigns.Clear();
        var lost = new StashRepository(new LostCommitDb(pg), TimeProvider.System, _live);

        StashResult result;
        using (pg.Session.RunAsUser(OwnerId))
            result = await lost.HandOutAsync(_campaign, _aria, new Coins(Gold: 10), potion, 1, Ct);

        using var _ = new AssertionScope();
        result.Should().Be(StashResult.Done);
        (await StashAsync()).Should().Be("gp 30; Potion x2");
        (await HeroNowAsync()).Gold.Should().Be(10);
        (await LogAsync()).Should().HaveCount(2, "what was put in and one hand-out");
        _live.Campaigns.Should().HaveCount(3);
    }

    [Fact]
    public async Task A_refused_hand_out_moves_nothing()
    {
        var former = await HeroAsync(PlayerId, "Old", standing: HeroStanding.Former);
        var broken = await HeroAsync(CoDmId, "Broken", "not json");
        var other = await _w.CampaignAsync();
        var elsewhere = await HeroAsync(OwnerId, "Elsewhere", campaign: other);
        await PutAsync(OwnerId, new Coins(Gold: 40), new StashItem("Potion", 1));
        var potion = await ItemAsync("Potion");
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == _aria)
                .ExecuteUpdateAsync(u => u.SetProperty(s => s.Coins.Gold, Coins.Max), Ct);
        _live.Campaigns.Clear();

        using var _ = new AssertionScope();
        (await HandOutAsync(new Coins(Gold: 1), potion, 1)).Should().Be(StashResult.PurseFull, "a full purse");
        (await HandOutAsync(new Coins(Gold: 50))).Should().Be(StashResult.NotEnough, "more than there is");
        (await HandOutAsync(new Coins(), potion, 2)).Should().Be(StashResult.NotEnough, "more items than there are");
        (await HandOutAsync(new Coins(), potion, 1, former)).Should().Be(StashResult.HeroNotActive, "a former hero");
        (await HandOutAsync(new Coins(), potion, 1, broken)).Should().Be(StashResult.Unreadable, "a broken sheet");
        (await HandOutAsync(new Coins(), potion, 1, elsewhere)).Should().Be(StashResult.NotAllowed, "another campaign");
        await FightAsync(_aria);
        (await HandOutAsync(new Coins(), potion, 1)).Should().Be(StashResult.InFight, "a hero in a fight");

        (await StashAsync()).Should().Be("gp 40; Potion x1");
        (await HeroNowAsync()).Versions.Should().Be(1);
        (await LogAsync()).Should().HaveCount(1, "only what was put in");
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Two_hand_outs_of_the_same_item_at_once_give_it_once()
    {
        var tom = await HeroAsync(CoDmId, "Tom");
        await PutAsync(OwnerId, new Coins(), new StashItem("Wand", 1));
        var wand = await ItemAsync("Wand");

        var both = await Task.WhenAll(
            HandOutAsync(new Coins(), wand, 1), HandOutAsync(new Coins(), wand, 1, tom, CoDmId));

        both.Should().BeEquivalentTo([StashResult.Done, StashResult.NotEnough]);
        var held = (await HeroNowAsync()).Sheet.Equipment.Concat((await HeroNowAsync(tom)).Sheet.Equipment);
        held.Count(l => l.Name == "Wand").Should().Be(1);
    }

    private async Task<string> ReceiveAsync(long user, string items, int xp = 0, long? seen = null, long? hero = null)
    {
        var id = hero ?? _aria;
        long version;
        await using (var db = pg.NewContext())
            version = seen ?? await db.HeroSnapshots.Where(s => s.HeroId == id).OrderByDescending(s => s.CreatedAt)
                .Select(s => s.Id).FirstAsync(Ct);
        using var _ = pg.Session.RunAsUser(user);
        await using var app = new TestDb(pg).CreateDbContext();
        return (await app.Database
            .SqlQuery<string>($"""SELECT app_hero_receive({id}, {version}, {items}::jsonb, {xp}) AS "Value" """)
            .ToListAsync(Ct)).Single();
    }

    private static string Line(string name, int quantity = 1, bool secret = false) =>
        JsonSerializer.Serialize(new { Name = name, Quantity = quantity, Secret = secret });

    [Fact]
    public async Task The_receive_function_adds_to_the_sheet_in_one_version_and_refuses_the_rest()
    {
        var first = (await HeroNowAsync()).Versions;
        long old;
        await using (var db = pg.NewContext())
            old = await db.HeroSnapshots.Where(s => s.HeroId == _aria).Select(s => s.Id).SingleAsync(Ct);
        var potion = $"[{Line("Potion", 2)}]";

        using var _ = new AssertionScope();
        (await ReceiveAsync(CoDmId, $"[{Line("Potion", 2)},{Line("Ring", secret: true)}]", 50))
            .Should().Be("Given", "a Co-DM");
        var aria = await HeroNowAsync();
        aria.Versions.Should().Be(first + 1);
        aria.Label.Should().Be("Treasure");
        aria.Sheet.ExperiencePoints.Should().Be(150);
        aria.Sheet.Equipment.Should().Equal(
            [new EquipmentLine("Rope"), new EquipmentLine("Potion", 2), new EquipmentLine("Ring", Secret: true)]);

        (await ReceiveAsync(OwnerId, potion, seen: old)).Should().Be("Changed", "an old version");
        (await ReceiveAsync(PlayerId, potion)).Should().Be("NotAllowed", "the hero's own player");
        (string What, string Items, int Xp)[] bad =
        [
            ("nothing", "[]", 0),
            ("none of an item", $"[{Line("Potion", 0)}]", 0),
            ("a thousand", $"[{Line("Potion", 1000)}]", 0),
            ("no name", $"[{Line(" ")}]", 0),
            ("51 lines", $"[{string.Join(',', Enumerable.Repeat(Line("Pin"), 51))}]", 0),
            ("no list", "{}", 1),
            ("not a line", "[1]", 0),
            ("less than no experience", potion, -1),
            ("too much experience", potion, 1_000_001),
        ];
        foreach (var row in bad) (await ReceiveAsync(OwnerId, row.Items, row.Xp)).Should().Be("NotAllowed", row.What);
        (await HeroNowAsync()).Versions.Should().Be(first + 1, "refusals save nothing");

        (await ReceiveAsync(OwnerId, "[]", 5)).Should().Be("Given", "experience alone");
        (await HeroNowAsync()).Label.Should().Be("Experience");
        (await ReceiveAsync(OwnerId, $"[{Line("Ring", secret: true)}]")).Should().Be("Given", "secret items alone");
        (await HeroNowAsync()).Label.Should().BeEmpty("a label everyone sees gives no hint of a secret item");

        // The copy the hero had keeps its used charges, the new one is full.
        (await ReceiveAsync(OwnerId, $"[{Line("Wand")}]")).Should().Be("Given", "a wand");
        await using (var db = pg.NewContext())
        {
            var state = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == _aria, Ct);
            state.ItemCharges = [new("Wand", false, [new(3)])];
            await db.SaveChangesAsync(Ct);
        }

        (await ReceiveAsync(OwnerId, $"[{Line("Wand")}]")).Should().Be("Given", "a second wand");
        await using (var db = pg.NewContext())
        {
            var state = await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == _aria, Ct);
            state.ItemCharges.Single().Copies.Select(c => c.Spent).Should().Equal(3, 0);
        }

        await FightAsync(_aria);
        (await ReceiveAsync(OwnerId, potion)).Should().Be("InFight", "a hero in a fight");
    }
}

/// <summary>The log's words for experience and for the stash.</summary>
public sealed class StashLogTests
{
    [Fact]
    public void Experience_is_told_by_hero_and_an_entry_that_cannot_be_read_is_left_out()
    {
        var payload = JsonSerializer.Serialize(
            new ExperienceLogPayload([new(1, "Aria", 300), new(2, "Tom", 100)]));

        using var _ = new AssertionScope();
        ExperienceLog.Read(payload)!.Line.Should().Be("Experience · Aria +300 XP · Tom +100 XP");
        ExperienceLog.Read("{}").Should().BeNull();
        StashLog.Read("{}").Should().BeNull();
    }
}
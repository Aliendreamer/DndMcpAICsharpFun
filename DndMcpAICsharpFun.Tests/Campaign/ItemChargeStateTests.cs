using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Campaign.ItemChargeRulesTests;

using Fight = DndMcpAICsharpFun.Features.Combat.Combat;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Spent charges in the database: they follow the sheet, one spend at a time, and a secret item stays secret.
/// </summary>
[Collection("postgres")]
public sealed class ItemChargeStateTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long OtherPlayer = StrangerId, Watcher = 8;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly Dice _dice = new();

    /// <summary>Every die shows 5; counts the rolls.</summary>
    private sealed class Dice : IRandomSource
    {
        private int _rolls;

        public int Rolls => _rolls;

        public void Reset() => _rolls = 0;

        public int Next(int minInclusive, int maxExclusive)
        {
            Interlocked.Increment(ref _rolls);
            return 5;
        }
    }

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static IItemChargeSource Charges()
    {
        var source = Substitute.For<IItemChargeSource>();
        source.GetAsync(Arg.Any<CancellationToken>()).Returns(Book());
        return source;
    }

    private HeroStateRepository Repo() => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), _dice, TimeProvider.System,
        charges: Charges());

    private HeroRepository Heroes() => new(new TestDb(pg), TimeProvider.System, pg.Gate);

    private IDisposable As(long userId) => pg.Session.RunAsUser(userId, isAdmin: userId == AdminId);

    private static CharacterSheet Sheet(params EquipmentLine[] lines)
    {
        var sheet = new CharacterSheet
        {
            Strength = 10,
            Dexterity = 10,
            Constitution = 10,
            Intelligence = 10,
            Wisdom = 10,
            Charisma = 10,
            ArmorClass = 10,
            CurrentHitPoints = 12,
            MaxHitPoints = 20,
            Equipment = [.. lines],
        };
        sheet.SetSingleClass("Rogue", "", 3);
        return sheet;
    }

    private async Task<(long Campaign, long Hero)> WorldAsync(params EquipmentLine[] lines)
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        await pg.MemberAsync(c, OtherPlayer, CampaignRole.Player);
        await using var db = pg.NewContext();
        var hero = new Hero(0, c, "Aria", DateTime.UtcNow) { UserId = PlayerId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        await SaveAsync(hero.Id, lines);
        return (c, hero.Id);
    }

    private async Task SaveAsync(long heroId, params EquipmentLine[] lines)
    {
        await using var db = pg.NewContext();
        db.HeroSnapshots.Add(new HeroSnapshot(0, heroId, 1, "L", 3, DateTime.UtcNow, Sheet(lines)));
        await db.SaveChangesAsync(Ct);
    }

    private async Task StoreAsync(long heroId, params ItemChargeState[] items)
    {
        await using var db = pg.NewContext();
        var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == heroId, Ct);
        row.ItemCharges = [.. items];
        await db.SaveChangesAsync(Ct);
    }

    private async Task<HeroState> StoredAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == heroId, Ct);
    }

    /// <summary>The stored entries, such as "Wand: 2 gone 0"; "secret " marks a secret one.</summary>
    private async Task<string> ChargesAsync(long heroId) => Text((await StoredAsync(heroId)).ItemCharges);

    private static string Text(IEnumerable<ItemChargeState> items) => string.Join("; ",
        items.OrderBy(i => i.Name).ThenBy(i => i.Secret).Select(i =>
            $"{(i.Secret ? "secret " : "")}{i.Name}: {string.Join(' ', i.Copies.Select(c => c.Gone ? "gone" : $"{c.Spent}"))}"));

    private static ItemChargeState Open(string name, params CopyCharges[] copies) => new(name, false, [.. copies]);

    private static ItemChargeState Secret(string name, params CopyCharges[] copies) => new(name, true, [.. copies]);

    [Fact]
    public async Task A_removed_copy_takes_the_destroyed_ones_first_then_the_last()
    {
        var (_, hero) = await WorldAsync(new EquipmentLine(Wand, 2), "Rope");

        using var _ = new AssertionScope();
        await StoreAsync(hero, Open(Wand, new CopyCharges(7, true), new CopyCharges()));
        await SaveAsync(hero, Wand, "Rope");
        (await ChargesAsync(hero)).Should().BeEmpty("the good copy stays, and it is full");

        await SaveAsync(hero, new EquipmentLine(Wand, 3));
        await StoreAsync(hero, Open(Wand, new CopyCharges(2), new CopyCharges(7, true), new CopyCharges(1)));
        // The same items packed otherwise, with another one added, keep their charges.
        await SaveAsync(hero, new("wand of testing", 2), new(Wand, 1, Carried: false), "Sword");
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2 gone 1");
        await SaveAsync(hero, new EquipmentLine(Wand, 2));
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2 1");
        await SaveAsync(hero, new EquipmentLine(Wand, 4));
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2 1 0 0");
        await SaveAsync(hero, Wand);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2");

        var before = (await StoredAsync(hero)).UpdatedAt;
        await SaveAsync(hero, "Rope");
        (await ChargesAsync(hero)).Should().BeEmpty();
        (await StoredAsync(hero)).UpdatedAt.Should().BeAfter(before);
        await SaveAsync(hero, Wand);
        (await ChargesAsync(hero)).Should().BeEmpty("an item added again starts full");
    }

    [Fact]
    public async Task A_sheet_that_cant_be_read_changes_nothing()
    {
        var (_, hero) = await WorldAsync(new EquipmentLine(Wand, 2));
        await StoreAsync(hero, Open(Wand, new CopyCharges(2), new CopyCharges(3)));

        await using (var db = pg.NewContext())
        {
            foreach (var json in new[] { "not json", "{\"Equipment\":\"broken\"}" })
                await db.Database.ExecuteSqlAsync($"""
                    INSERT INTO "HeroSnapshots"
                           ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                    VALUES ({hero}, 1, 'Broken', 3, clock_timestamp(), {json})
                    """, Ct);
        }

        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2 3");
        // The repaired version is compared with the last one that could be read.
        await SaveAsync(hero, Wand);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2");
    }

    [Fact]
    public async Task A_revealed_item_keeps_its_charges_beside_an_open_one_and_a_removed_secret_one_marks_none()
    {
        var (_, hero) = await WorldAsync(Wand, new(Wand, Secret: true), "Rope");

        using var _ = new AssertionScope();
        await StoreAsync(hero, Open(Wand, new CopyCharges(2)), Secret(Wand, new CopyCharges(5)));
        using (As(CoDmId))
        {
            var gifts = new HeroGiftRepository(
                new TestDb(pg), Substitute.For<IEquipmentCatalog>(), TimeProvider.System);
            (await gifts.RevealAsync(hero, Wand, Ct)).Should().Be(GiftResult.Given);
        }

        (await ChargesAsync(hero)).Should().Be($"{Wand}: 2 5");

        await SaveAsync(hero, Wand, new(Wand, Secret: true));
        await StoreAsync(hero, Secret(Wand, new CopyCharges(5)));
        await SaveAsync(hero, Wand);
        (await ChargesAsync(hero)).Should().BeEmpty("the open one was never used");
    }

    [Fact]
    public async Task An_item_the_DM_gives_is_full_and_the_used_one_stays_used()
    {
        var (_, hero) = await WorldAsync(Wand);
        await StoreAsync(hero, Open(Wand, new CopyCharges(4)));
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
            [new CatalogItem(Wand, "Wand", "Rare", "DMG", Magic: true)]);

        using var _ = As(CoDmId);
        var given = await new HeroGiftRepository(new TestDb(pg), catalog, TimeProvider.System)
            .GiveAsync(hero, Wand, secret: false, Ct);

        given.Should().Be(GiftResult.Given);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 4 0");
    }

    [Fact]
    public async Task The_owner_and_the_DMs_change_charges_also_in_a_fight_without_a_new_version()
    {
        var (campaign, hero) = await WorldAsync(Wand, Staff);
        await using (var db = pg.NewContext())
        {
            var fight = new Fight
            {
                CampaignId = campaign,
                UserId = OwnerId,
                Name = "Fight",
                Status = CombatStatus.Active,
                CreatedAt = DateTime.UtcNow,
            };
            db.Combats.Add(fight);
            await db.SaveChangesAsync(Ct);
            db.Combatants.Add(new Combatant { CombatId = fight.Id, HeroId = hero, Name = "Aria" });
            await db.SaveChangesAsync(Ct);
        }

        using var _ = new AssertionScope();
        foreach (var other in new[] { OtherPlayer, ViewerId, Watcher })
        {
            using var as_ = As(other);
            (await Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, false, 1), Ct)).Refusal
                .Should().Be(StepRefusal.NotAllowed, $"user {other}");
        }

        using (As(PlayerId))
        {
            var spent = await Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, false, 1, 7, Face: 1), Ct);

            spent.Refusal.Should().Be(StepRefusal.None);
            spent.Charge.Should().Be(new ChargeRoll(5, null, 0, "On a 1, the wand crumbles."), "the server rolls");
            spent.Now!.Items.Single(i => i.Name == Wand).Left.Should().Be(0);
        }

        using (As(CoDmId))
        {
            (await Repo().StepAsync(hero, new HeroStep.RestoreCharge(Wand, false, 1, 2), Ct)).Refusal
                .Should().Be(StepRefusal.None);
        }

        (await ChargesAsync(hero)).Should().Be($"{Wand}: 5");
        await using var read = pg.NewContext();
        (await read.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Two_spends_of_the_last_charge_at_once_give_one_d20_and_one_refusal()
    {
        var (_, hero) = await WorldAsync(Wand);
        await StoreAsync(hero, Open(Wand, new CopyCharges(6)));

        using var _ = As(PlayerId);
        var both = await Task.WhenAll(
            Enumerable.Range(0, 2).Select(_ => Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, false, 1), Ct)));

        both.Select(r => r.Refusal).Should().BeEquivalentTo([StepRefusal.None, StepRefusal.NothingLeft]);
        both.Count(r => r.Charge is not null).Should().Be(1);
        _dice.Rolls.Should().Be(1);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 7");

        // Of two copies with 1 and 7 charges the first went: the page that still shows 1 takes nothing of the other.
        await StoreAsync(hero, Open(Wand, new CopyCharges(0)));
        var stale = await Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, false, 1) { Left = 1 }, Ct);
        stale.Refusal.Should().Be(StepRefusal.Changed);
        (await Repo().StepAsync(hero, new HeroStep.RestoreCharge(Wand, false, 1) { Left = 1 }, Ct)).Refusal
            .Should().Be(StepRefusal.Changed);
        stale.Now!.Items.Single().Left.Should().Be(7);
        _dice.Rolls.Should().Be(1);
    }

    [Fact]
    public async Task A_secret_items_charges_are_read_by_the_heros_owner_the_DMs_and_an_admin_only()
    {
        var (campaign, hero) = await WorldAsync(new(Wand, Secret: true), "Rope", Staff);
        await StoreAsync(hero, Secret(Wand, new CopyCharges(3)), Open(Staff, new CopyCharges(1)));

        using var _ = new AssertionScope();
        foreach (var user in new[] { PlayerId, OwnerId, CoDmId, AdminId, OtherPlayer, ViewerId, Watcher })
        {
            var sees = user is PlayerId or OwnerId or CoDmId or AdminId;
            var expected = sees ? new[] { Wand, Staff } : [Staff];
            var stored = sees ? $"{Staff}: 1; secret {Wand}: 3" : $"{Staff}: 1";
            using var as_ = As(user);

            (await Repo().ReadAsync(hero, Ct))!.Now.Items.Select(i => i.Name)
                .Should().BeEquivalentTo(expected, $"user {user} reads");
            var listed = (await Heroes().GetByCampaignAsync(campaign, user)).Single(h => h.Id == hero);
            Text(listed.State!.ItemCharges).Should().Be(stored, $"user {user} lists");
            var page = (await Heroes().GetVisibleAsync(hero, user))!.Value.Hero;
            Text(page.State!.ItemCharges).Should().Be(stored, $"user {user} opens");
        }

        await using (var db = pg.NewContext())
        {
            await db.Heroes.Where(h => h.Id == hero)
                .ExecuteUpdateAsync(u => u.SetProperty(h => h.Standing, HeroStanding.Dead), Ct);
        }

        using (As(OtherPlayer))
        {
            var dead = await Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, true, 1), Ct);
            dead.Refusal.Should().Be(StepRefusal.Dead);
            dead.Now!.Items.Select(i => i.Name).Should().Equal(Staff);
        }
    }

    private RestRepository Rests() => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), _dice, TimeProvider.System,
        charges: Charges());

    [Fact]
    public async Task A_refused_long_rest_keeps_charges_spent_and_a_taken_one_rolls_them_back_on_the_server()
    {
        var (campaign, hero) = await WorldAsync(Wand);
        await StoreAsync(hero, Open(Wand, new CopyCharges(7)));

        using var _ = new AssertionScope();
        using var as_ = As(PlayerId);
        var seen = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
        seen.LongPreview.Items.Should().ContainSingle().Which.Back.Should().BeNull("a preview rolls nothing");
        _dice.Rolls.Should().Be(0);

        // Changed since the page showed it: a charge was given back and spent again.
        await Repo().StepAsync(hero, new HeroStep.RestoreCharge(Wand, false, 1), Ct);
        await Repo().StepAsync(hero, new HeroStep.SpendCharge(Wand, false, 1), Ct);
        _dice.Reset();
        (await Rests().LongAsync(hero, new LongRestOptions(), seen.StateStamp, Ct)).Refusal
            .Should().Be(RestRefusal.Changed);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 7");
        _dice.Rolls.Should().Be(0);

        var now = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
        var rested = await Rests().LongAsync(hero, new LongRestOptions(), now.StateStamp, Ct);

        rested.Gains!.Items.Should().ContainSingle().Which.Back.Should().Be(6, "the d6 shows 5");
        rested.Now!.Items.Single().Left.Should().Be(6);
        (await ChargesAsync(hero)).Should().Be($"{Wand}: 1");
        await using var read = pg.NewContext();
        RestLog.Read((await read.CampaignLogEntries.SingleAsync(e => e.CampaignId == campaign, Ct)).PayloadJson)!
            .Heroes.Single().Gains!.Charges.Should().Be(6);
    }

    [Fact]
    public async Task A_party_rest_says_nothing_of_a_secret_items_charges_and_no_other_player_reads_them()
    {
        var (campaign, hero) = await WorldAsync(new(Wand, Secret: true), "Rope");
        await StoreAsync(hero, Secret(Wand, new CopyCharges(7)));

        using var _ = new AssertionScope();
        using (As(OtherPlayer))
        {
            var theirs = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
            theirs.LongPreview.Items.Should().BeEmpty();
            (await Rests().PartyReadAsync(campaign, Ct)).Single(p => p.HeroId == hero).Rest.LongPreview.Items
                .Should().BeEmpty();
        }

        using (As(OwnerId))
        {
            var card = (await Rests().PartyReadAsync(campaign, Ct)).Single(p => p.HeroId == hero);
            card.Rest.LongPreview.Items.Should().ContainSingle();
            var rested = await Rests().PartyLongAsync(
                campaign, new Dictionary<long, DateTime> { [hero] = card.Rest.StateStamp }, Ct);
            rested.Rested.Should().Equal(hero);
        }

        (await ChargesAsync(hero)).Should().Be($"secret {Wand}: 1");
        await using var read = pg.NewContext();
        var payload = (await read.CampaignLogEntries.SingleAsync(e => e.CampaignId == campaign, Ct)).PayloadJson;
        payload.Should().NotContain(Wand);
        RestLog.Read(payload)!.Heroes.Single().Gains!.Charges.Should().Be(0);
    }

    [Fact]
    public async Task An_export_and_import_keep_the_charges_and_a_copy_to_a_campaign_starts_full()
    {
        var (campaign, hero) = await WorldAsync(new(Wand, Secret: true), new(Staff, 2));
        await StoreAsync(hero,
            Secret(Wand, new CopyCharges(3)), Open(Staff, new CopyCharges(), new CopyCharges(10, true)),
            Open("Left behind", new CopyCharges(1)));
        var kept = $"{Staff}: 0 gone; secret {Wand}: 3";
        long snapshot;
        await using (var db = pg.NewContext())
            snapshot = await db.HeroSnapshots.Where(s => s.HeroId == hero).Select(s => s.Id).SingleAsync(Ct);

        using var _ = As(PlayerId);
        var transfer = new HeroTransferService(Heroes());
        var export = await transfer.ExportAsync(PlayerId, hero);
        export!.Json.Should().NotContain("Left behind");
        var imported = await transfer.ImportAsync(PlayerId, export.Json);
        imported.Error.Should().BeNull();
        (await ChargesAsync(imported.HeroId!.Value)).Should().Be(kept);

        // The player's place in the campaign is taken, so the copy goes to another one.
        var other = await pg.CampaignAsync(PlayerId, "Second");
        var copy = await Heroes().CopyToCampaignAsync(snapshot, other, "Copy", PlayerId);
        copy.Refusal.Should().Be(HeroCopyRefusal.None);
        (await ChargesAsync(copy.HeroId!.Value)).Should().BeEmpty();
        campaign.Should().NotBe(other);
    }
}
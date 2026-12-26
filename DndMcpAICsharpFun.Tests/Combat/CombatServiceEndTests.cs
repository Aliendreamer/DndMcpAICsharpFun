using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CombatServiceEndTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignLogRepository _log = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    private CombatService NewService() =>
        new(_combats, _heroes, _log, new DiceRoller(new CryptoRandomSource()),
            new global::DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task The_log_entry_of_an_ended_fight_has_its_rounds_without_secrets()
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using var _ = pg.Session.RunAsUser(owner);
        var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
        var goblin = await _combats.AddCombatantAsync(
            combatId, c, owner, new Combatant { Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
        var assassin = await _combats.AddCombatantAsync(
            combatId, c, owner, new Combatant { Name = "Assassin", MaxHp = 9, CurrentHp = 9, Hidden = true });
        var json = FightLineJson.Write(
        [
            new FightLine(1, 2, FightLineKind.Hurt, null, new(goblin, "Goblin", null, false, false), 3),
            new FightLine(2, 2, FightLineKind.Hurt, null, new(assassin, "Assassin", null, true, false), 4),
        ]);
        await using (var db = pg.NewContext())
            await db.Combats.Where(x => x.Id == combatId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.LinesJson, json), TestContext.Current.CancellationToken);

        await NewService().EndCombatAsync(combatId, c, owner, new Dictionary<long, int>());

        await using var after = pg.NewContext();
        var entry = await after.CampaignLogEntries.SingleAsync(TestContext.Current.CancellationToken);
        var log = System.Text.Json.JsonSerializer.Deserialize<CombatLogPayload>(entry.PayloadJson)!;
        log.FromStory.Should().BeFalse();
        log.RoundLog!.Should().ContainSingle().Which.Should().BeEquivalentTo(new CombatRoundLog(2, ["Goblin is hit"]));
    }

    [Fact]
    public async Task EndCombat_saves_the_dms_hp_on_another_players_hero_and_nothing_else()
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        long pip;
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = Campaign.CampaignAccessWorld.PlayerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow,
                new CharacterSheet { MaxHitPoints = 12, CurrentHitPoints = 12, Strength = 17, Race = "Gnome" }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            pip = hero.Id;
        }
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using var _ = pg.Session.RunAsUser(owner);
        var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
        await NewService().DraftPartyAsync(combatId, c, owner);
        var combatant = (await _combats.GetCombatantsAsync(combatId, c, owner)).Single();

        var skipped = await NewService().EndCombatAsync(combatId, c, owner, new Dictionary<long, int> { [combatant.Id] = 3 });

        skipped.Should().BeEmpty();
        var saved = (await _heroes.GetByIdAsync(pip))!;
        saved.State!.CurrentHp.Should().Be(3);
        saved.LatestSnapshot!.SessionLabel.Should().Be("Created");
        saved.LatestSnapshot.Sheet.Should().BeEquivalentTo(
            new CharacterSheet { MaxHitPoints = 12, CurrentHitPoints = 12, Strength = 17, Race = "Gnome" });

        // The end is retried after a failure: the same HP again is harmless, and a negative one counts as 0.
        await using (var db = pg.NewContext())
            await db.Combats.Where(x => x.Id == combatId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Active), TestContext.Current.CancellationToken);
        (await _heroes.SaveFightHpAsync(combatant.Id, 3, 4)).Should().BeTrue();
        (await _heroes.SaveFightHpAsync(combatant.Id, 3, 4)).Should().BeTrue();
        var again = await pg.HeroStateAsync(pip);
        (again.CurrentHp, again.TempHp).Should().Be((3, 4));
        (await _heroes.SaveFightHpAsync(combatant.Id, -5, -2)).Should().BeTrue();
        var floored = await pg.HeroStateAsync(pip);
        (floored.CurrentHp, floored.TempHp).Should().Be((0, 0));
        await using (var db = pg.NewContext())
        {
            (await db.HeroSnapshots.CountAsync(TestContext.Current.CancellationToken)).Should().Be(1);
            await db.Combats.Where(x => x.Id == combatId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Ended), TestContext.Current.CancellationToken);
        }
        (await _combats.GetByIdAsync(combatId, c, owner))!.Status.Should().Be(CombatStatus.Ended);

        // The DM still can't change the sheet itself, and an ended fight can't be used to set HP again.
        var edit = () => _heroes.SaveSnapshotAsync(owner, pip, 1, "DM edit", new CharacterSheet());
        await edit.Should().ThrowAsync<UnauthorizedAccessException>();
        (await _heroes.SaveFightHpAsync(combatant.Id, 1, 0)).Should().BeFalse();
    }

    // Each hero is saved on its own: a failure on the way must not leave a hero dead in a fight that goes on.
    [Fact]
    public async Task The_heroes_who_die_are_saved_last_and_one_without_a_maximum_does_not_die()
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var ids = new List<long>();
        await using (var db = pg.NewContext())
        {
            foreach (var (user, max) in new[]
            {
                (Campaign.CampaignAccessWorld.PlayerId, 12), (Campaign.CampaignAccessWorld.OwnerId, 12),
                (Campaign.CampaignAccessWorld.CoDmId, 0),
            })
            {
                var hero = new Hero(0, c, "Hero " + user, DateTime.UtcNow) { UserId = user };
                db.Heroes.Add(hero);
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
                db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow,
                    new CharacterSheet { MaxHitPoints = max, CurrentHitPoints = max }));
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
                ids.Add(hero.Id);
            }
        }
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using var _ = pg.Session.RunAsUser(owner);
        var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
        await NewService().DraftPartyAsync(combatId, c, owner);
        var fighters = (await _combats.GetCombatantsAsync(combatId, c, owner)).ToDictionary(f => f.HeroId!.Value, f => f.Id);
        var live = new TestDoubles.RecordingAnnouncer();
        var service = new CombatService(_combats, new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate, live), _log,
            new DiceRoller(new CryptoRandomSource()),
            new global::DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)));

        await service.EndCombatAsync(combatId, c, owner,
            new Dictionary<long, int> { [fighters[ids[0]]] = 0, [fighters[ids[1]]] = 5, [fighters[ids[2]]] = 0 });

        live.Campaigns.Select(x => x.ItemId).Should().Equal(ids[1], ids[0]);
        await using (var db = pg.NewContext())
            (await db.Heroes.OrderBy(h => h.Id).Select(h => h.Standing).ToListAsync(TestContext.Current.CancellationToken))
                .Should().Equal(HeroStanding.Dead, HeroStanding.Active, HeroStanding.Active);
    }

    [Fact]
    public async Task SaveFightHp_is_for_the_owner_and_co_dm_only()
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: true, archived: false);
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = Campaign.CampaignAccessWorld.OwnerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow, new CharacterSheet { CurrentHitPoints = 12 }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
        long combatantId;
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using (pg.Session.RunAsUser(owner))
        {
            var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
            await NewService().DraftPartyAsync(combatId, c, owner);
            combatantId = (await _combats.GetCombatantsAsync(combatId, c, owner)).Single().Id;
        }

        // The refused ones come first: the fight stays the same for the Co-DM.
        foreach (var (caller, allowed) in new[]
        {
            (Campaign.CampaignAccessWorld.PlayerId, false), (Campaign.CampaignAccessWorld.ViewerId, false),
            (Campaign.CampaignAccessWorld.StrangerId, false), (Campaign.CampaignAccessWorld.CoDmId, true),
        })
        {
            using var _ = pg.Session.RunAsUser(caller);
            (await _heroes.SaveFightHpAsync(combatantId, 3, 2)).Should().Be(allowed, $"user {caller}");
        }
    }

    [Fact]
    public async Task Ended_fight_log_uses_player_names_without_monster_hp_or_hidden_fighters()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Brawl", DndVersion.Edition2014))!.Value;
        await _combats.AddCombatantAsync(combatId, campaignId, userId, new Combatant
        {
            Name = "Real Dragon",
            PlayerName = "A shape",
            InitiativeRoll = 20,
            MaxHp = 200,
            CurrentHp = 120,
            AddedOrder = 0,
        });
        await _combats.AddCombatantAsync(combatId, campaignId, userId, new Combatant
        {
            Name = "Mira",
            IsPlayer = true,
            InitiativeRoll = 15,
            MaxHp = 30,
            CurrentHp = 21,
            AddedOrder = 1,
        });
        await _combats.AddCombatantAsync(combatId, campaignId, userId, new Combatant
        {
            Name = "Secret Cultist",
            Hidden = true,
            InitiativeRoll = 18,
            MaxHp = 9,
            CurrentHp = 9,
            AddedOrder = 2,
        });
        await _combats.AddCombatantAsync(combatId, campaignId, userId, new Combatant
        {
            Name = "Goblin",
            InitiativeRoll = 5,
            MaxHp = 7,
            CurrentHp = 7,
            AddedOrder = 3,
        });
        await using (var db = pg.NewContext())
            await db.Combats.Where(c => c.Id == combatId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ShowAllToPlayers, true), TestContext.Current.CancellationToken);

        await NewService().EndCombatAsync(combatId, campaignId, userId, new Dictionary<long, int>());

        var entry = (await _log.GetByCampaignAsync(campaignId, userId)).Single(e => e.Kind == CampaignLogKind.Combat);
        var log = System.Text.Json.JsonSerializer.Deserialize<CombatLogPayload>(entry.PayloadJson)!;
        log.Combatants.Select(c => c.Name).Should().Equal("A shape", "Mira", "Goblin");
        log.Combatants.Select(c => c.CurrentHp).Should().Equal(null, 21, null);
        log.Combatants.Select(c => c.MaxHp).Should().Equal(null, 30, null);
        entry.PayloadJson.Should().NotContain("Real Dragon").And.NotContain("Secret Cultist");
    }
}
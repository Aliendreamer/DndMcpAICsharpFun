using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using CommandProbe = DndMcpAICsharpFun.Tests.Combat.Live.CommandProbe;
using Fight = DndMcpAICsharpFun.Features.Combat.Combat;
using FightHarness = DndMcpAICsharpFun.Tests.Combat.Live.FightHarness;
using ProbeDb = DndMcpAICsharpFun.Tests.Combat.Live.ProbeDb;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Rests behind row-level security: who may, what is stored, what the journal gets and what is announced.</summary>
[Collection("postgres")]
public sealed class RestRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long OtherPlayerId = 7;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly Faces _faces = new();

    private RecordingAnnouncer Live => _w.Live;

    private sealed class Faces : IRandomSource
    {
        public Queue<int> Next_ { get; } = new();

        public int Next(int minInclusive, int maxExclusive) => Next_.TryDequeue(out var face) ? face : minInclusive;
    }

    private static IClassDataSource Classes()
    {
        var source = Substitute.For<IClassDataSource>();
        source.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns(call => new ClassData(call.ArgAt<string>(0), call.ArgAt<DndVersion>(1),
                new ClassFields(new HitDice(1, 10), null, null, null, null, null, null), []));
        return source;
    }

    private RestRepository Rests(params FeatureUse[] uses) =>
        new(new TestDb(pg), Classes(), new FixedFeatureUses(uses), _faces, _w.Clock, Live);

    private HeroStateRepository States() => new(new TestDb(pg), Classes(), new FixedFeatureUses(), _faces, _w.Clock, Live);

    private CombatRepository Combats() => new(new TestDb(pg), _w.Clock, pg.Gate, Live, pg.Session);

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>A level 5 fighter with 21 of 44 hit points, Constitution +2 and one of two slots used.</summary>
    private static CharacterSheet Sheet(int current = 21, int level = 5) => new()
    {
        CurrentHitPoints = current,
        MaxHitPoints = 44,
        Constitution = 14,
        SpellSlots = [2, 0, 0, 0, 0, 0, 0, 0, 0],
        Classes = [new ClassLevel { Class = "Fighter", Level = level }],
    };

    private async Task<long> HeroAsync(
        long? campaignId, long userId = PlayerId, string name = "Alda", CharacterSheet? sheet = null)
    {
        var owner = campaignId is { } c ? await pg.FreePlayerAsync(c, userId) : userId;
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, name, _w.Now)
        {
            UserId = owner,
            PracticeEdition = campaignId is null ? DndVersion.Edition2024 : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "L", 5, _w.Now, sheet ?? Sheet()));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<(long Campaign, long Hero)> WorldAsync(bool archived = false, CharacterSheet? sheet = null)
    {
        var c = await _w.CampaignAsync(archived: archived);
        return (c, await HeroAsync(c, sheet: sheet));
    }

    private Task<HeroState> StoredAsync(long heroId) => pg.HeroStateAsync(heroId);

    private IDisposable As(long user) => pg.Session.RunAsUser(user, isAdmin: user == AdminId);

    private async Task<T> AsAsync<T>(long user, Func<Task<T>> act)
    {
        using var _ = As(user);
        return await act();
    }

    private async Task<List<(CampaignLogEntry Entry, RestLogPayload Payload)>> EntriesAsync()
    {
        await using var db = pg.NewContext();
        var rows = await db.CampaignLogEntries.AsNoTracking()
            .Where(e => e.Kind == CampaignLogKind.Rest).OrderBy(e => e.Id).ToListAsync(Ct);
        return rows.Select(e => (e, RestLog.Read(e.PayloadJson)!)).ToList();
    }

    private async Task<string> OnlyLineAsync() =>
        CampaignLogTexts.Read((await EntriesAsync()).Single().Entry)!.Line;

    private async Task<long> ActiveFightAsync(long campaignId)
    {
        await using var db = pg.NewContext();
        var fight = new Fight
        {
            CampaignId = campaignId,
            UserId = OwnerId,
            Name = "Fight",
            Status = CombatStatus.Active,
            CreatedAt = _w.Now,
        };
        db.Combats.Add(fight);
        await db.SaveChangesAsync(Ct);
        return fight.Id;
    }

    private Task<long> JoinFightAsync(long campaignId, long fightId, long heroId) => AsAsync(OwnerId,
        () => Combats().AddCombatantAsync(fightId, campaignId, OwnerId,
            new Combatant { HeroId = heroId, Name = "Alda", IsPlayer = true }));

    private async Task WaitForLockedAsync(int count)
    {
        await using var db = pg.NewContext();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        limit.CancelAfter(TimeSpan.FromSeconds(30));
        while (await db.Database.SqlQuery<int>(
                   $"""
                   SELECT count(*)::int AS "Value" FROM pg_stat_activity
                    WHERE wait_event_type = 'Lock' AND datname = current_database()
                   """).SingleAsync(limit.Token) < count)
        {
            await Task.Yield();
        }
    }

    /// <summary>Holds the hero's state row until every one of <paramref name="actions"/> is waiting for it, in turn.</summary>
    private async Task<Task[]> WhileRowHeldAsync(long heroId, params Func<Task>[] actions)
    {
        await using var holder = pg.NewContext();
        await using var tx = await holder.Database.BeginTransactionAsync(Ct);
        await holder.Database.ExecuteSqlAsync(
            $"""SELECT 1 FROM "HeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""", Ct);
        var tasks = new List<Task>();
        foreach (var action in actions)
        {
            tasks.Add(Task.Run(action, Ct));
            await WaitForLockedAsync(tasks.Count);
        }

        await tx.RollbackAsync(Ct);
        await Task.WhenAll(tasks);
        return [.. tasks];
    }

    /// <summary>The stamps a party card read now would hand back.</summary>
    private async Task<Dictionary<long, DateTime>> SeenAsync(params long[] heroIds)
    {
        var seen = new Dictionary<long, DateTime>();
        foreach (var id in heroIds) seen[id] = (await StoredAsync(id)).UpdatedAt;
        return seen;
    }

    /// <summary>A level 5 warlock with 21 of 44 hit points and one of its two Pact Magic slots used.</summary>
    private static CharacterSheet Warlock() => new()
    {
        CurrentHitPoints = 21,
        MaxHitPoints = 44,
        Constitution = 14,
        SpellSlots = [0, 0, 2, 0, 0, 0, 0, 0, 0],
        Classes = [new ClassLevel { Class = "Warlock", Level = 5 }],
    };

    // ---- who ----

    [Fact]
    public async Task The_heros_owner_and_the_dms_rest_it()
    {
        foreach (var user in new[] { PlayerId, OwnerId, CoDmId })
        {
            var (_, hero) = await WorldAsync();
            using var _ = As(user);
            _faces.Next_.Enqueue(7);

            (await Rests().StartShortAsync(hero, Ct)).Refusal.Should().Be(RestRefusal.None);
            var roll = await Rests().RollAsync(hero, 10, Ct);
            var finished = await Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct);
            var read = await Rests().ReadAsync(hero, new LongRestOptions(), Ct);
            var rested = await Rests().LongAsync(hero, new LongRestOptions(), read!.StateStamp, Ct);

            roll.Roll.Should().Be(new RolledHitDie(10, 7, 9));
            roll.Now!.CurrentHp.Should().Be(30);
            finished.Gains!.Hp.Should().Be(9);
            rested.Refusal.Should().Be(RestRefusal.None);
            rested.Now!.CurrentHp.Should().Be(44);
            (await EntriesAsync()).Where(e => e.Entry.UserId == user).Should().HaveCount(2)
                    .And.OnlyContain(e => !e.Entry.Hidden);
        }
    }

    [Fact]
    public async Task Others_and_anyone_in_an_archived_campaign_change_nothing()
    {
        (long User, bool Archived)[] rows =
        [
            (OtherPlayerId, false), (ViewerId, false), (StrangerId, false), (AdminId, false),
            (PlayerId, true), (OwnerId, true),
        ];

        foreach (var (user, archived) in rows)
        {
            var (c, hero) = await WorldAsync(archived);
            await pg.MemberAsync(c, OtherPlayerId, CampaignRole.Player);
            var before = await StoredAsync(hero);
            using var _ = As(user);

            RestResult[] results =
            [
                await Rests().StartShortAsync(hero, Ct), await Rests().RollAsync(hero, 10, Ct),
            await Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct), await Rests().CancelShortAsync(hero, Ct),
            await Rests().LongAsync(hero, new LongRestOptions(), before.UpdatedAt, Ct),
        ];
            var party = await Rests().PartyLongAsync(c, new Dictionary<long, DateTime> { [hero] = before.UpdatedAt }, Ct);

            results.Should().OnlyContain(r => r.Refusal == RestRefusal.NotAllowed && r.Now == null);
            party.Rested.Should().BeEmpty();
            var after = await StoredAsync(hero);
            after.ShortRest.Should().BeNull();
            after.LastLongRestAt.Should().BeNull();
            after.UpdatedAt.Should().Be(before.UpdatedAt);
            (await EntriesAsync()).Should().BeEmpty();
            Live.Campaigns.Should().BeEmpty($"user {user}, archived {archived}");
        }
    }

    [Fact]
    public async Task A_players_party_call_is_refused()
    {
        var (c, hero) = await WorldAsync();
        using var _ = As(PlayerId);

        PartyRestResult[] results =
        [
            await Rests().PartyLongAsync(c, await SeenAsync(hero), Ct), await Rests().PartyShortAsync(c, [hero], Ct),
        ];
        (await Rests().StartShortAsync(hero, Ct)).Refusal.Should().Be(RestRefusal.None);
        var finish = await Rests().FinishPartyShortAsync(c, Ct);

        foreach (var result in results)
        {
            result.Rested.Should().BeEmpty();
            result.NotRested.Should().Equal((hero, "Alda", RestRefusal.NotAllowed));
        }
        finish.Rested.Should().BeEmpty();
        var state = await StoredAsync(hero);
        state.LastLongRestAt.Should().BeNull();
        state.ShortRest.Should().NotBeNull();
        (await EntriesAsync()).Should().BeEmpty();
    }

    // ---- one hero ----

    [Fact]
    public async Task A_rolled_die_is_saved_at_once()
    {
        var (_, hero) = await WorldAsync();
        using var _ = As(PlayerId);
        _faces.Next_.Enqueue(7);
        await Rests().StartShortAsync(hero, Ct);
        var started = _w.Now;
        await Rests().RollAsync(hero, 10, Ct);

        var read = await Rests().ReadAsync(hero, new LongRestOptions(), Ct);
        var state = await StoredAsync(hero);

        state.CurrentHp.Should().Be(30);
        state.SpentHitDice.Should().Equal(new Dictionary<int, int> { [10] = 1 });
        read!.Open!.StartedAt.Should().Be(started);
        read.Open.Rolls.Should().Equal(new RolledHitDie(10, 7, 9));
        read.ShortPreview.Hp.Should().Be(9);
        read.ShortRefusal.Should().Be(RestRefusal.None);
        (await EntriesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Cancelling_keeps_the_rolled_hit_points_and_gives_nothing_else()
    {
        var (_, hero) = await WorldAsync(sheet: Warlock());
        using var _ = As(PlayerId);
        await States().StepAsync(hero, new HeroStep.SpendPactSlot(), Ct);

        (await Rests().RollAsync(hero, 10, Ct)).Refusal.Should().Be(RestRefusal.NotOpen);
        (await Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct)).Refusal.Should().Be(RestRefusal.NotOpen);
        (await Rests().CancelShortAsync(hero, Ct)).Refusal.Should().Be(RestRefusal.NotOpen);
        await Rests().StartShortAsync(hero, Ct);
        var again = await Rests().StartShortAsync(hero, Ct);
        again.Refusal.Should().Be(RestRefusal.AlreadyOpen);
        again.Now!.CurrentHp.Should().Be(21);

        _faces.Next_.Enqueue(7);
        await Rests().RollAsync(hero, 10, Ct);

        (await Rests().CancelShortAsync(hero, Ct)).Refusal.Should().Be(RestRefusal.None);

        var state = await StoredAsync(hero);
        state.ShortRest.Should().BeNull();
        state.CurrentHp.Should().Be(30);
        state.UsedPactSlots.Should().Be(1);
        (await EntriesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task A_long_rest_is_refused_when_the_Hit_Die_is_not_found_at_the_press()
    {
        var (_, hero) = await WorldAsync();
        using var _ = As(PlayerId);
        await States().StepAsync(hero, new HeroStep.SpendHitDie(10), Ct);
        var read = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
        var down = Substitute.For<IClassDataSource>();
        down.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns<ClassData?>(_ => throw new InvalidOperationException("down"));
        var rests = new RestRepository(new TestDb(pg), down, new FixedFeatureUses(), _faces, _w.Clock, Live);

        var result = await rests.LongAsync(
            hero, new LongRestOptions(HitDice: read.LongPreview.HitDice), read.StateStamp, Ct);

        result.Refusal.Should().Be(RestRefusal.WrongDice);
        (await StoredAsync(hero)).LastLongRestAt.Should().BeNull();
    }

    [Fact]
    public async Task A_long_rest_gives_exactly_what_the_preview_showed()
    {
        var (_, hero) = await WorldAsync();
        using var _ = As(PlayerId);
        await States().StepAsync(hero, new HeroStep.SpendSlot(1), Ct);
        await States().StepAsync(hero, new HeroStep.SpendHitDie(10), Ct);
        await Rests().StartShortAsync(hero, Ct);

        var read = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
        read.LongRefusal.Should().Be(RestRefusal.None);
        read.HitDiceBack.Should().Be(1);
        read.LastLongRestAt.Should().BeNull();
        read.Edition.Should().Be(DndVersion.Edition2014);
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        var result = await Rests().LongAsync(hero, new LongRestOptions(), read.StateStamp, Ct);

        result.Gains.Should().BeEquivalentTo(read.LongPreview);
        var state = await StoredAsync(hero);
        state.CurrentHp.Should().Be(44);
        state.UsedSlots[0].Should().Be(0);
        state.SpentHitDice[10].Should().Be(0);
        state.LastLongRestAt.Should().Be(_w.Now);
        state.UpdatedAt.Should().Be(_w.Now);
        state.ShortRest.Should().BeNull();
        (await OnlyLineAsync()).Should().Be("Long rest · Alda +23 HP, 1 spell slot, 1 Hit Die");
    }

    [Fact]
    public async Task A_long_rest_of_a_hero_that_changed_meanwhile_does_nothing()
    {
        foreach (var newVersion in new[] { false, true })
        {
            var (_, hero) = await WorldAsync();
            using var _ = As(PlayerId);
            var read = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
            _w.Clock.Advance(TimeSpan.FromMinutes(1));
            if (newVersion)
            {
                // Same hit points: only the version is new.
                await new HeroRepository(new TestDb(pg), _w.Clock, pg.Gate).SaveSnapshotAsync(
                    PlayerId, hero, 2, "M", Sheet(level: 6));
            }
            else
            {
                await States().StepAsync(hero, new HeroStep.Damage(1), Ct);
            }

            Live.Campaigns.Clear();

            var result = await Rests().LongAsync(hero, new LongRestOptions(), read.StateStamp, Ct);

            result.Refusal.Should().Be(RestRefusal.Changed);
            result.Now.Should().NotBeNull();
            (await StoredAsync(hero)).LastLongRestAt.Should().BeNull();
            (await EntriesAsync()).Should().BeEmpty();
            Live.Campaigns.Should().BeEmpty($"new version {newVersion}");
        }
    }

    [Fact]
    public async Task Two_presses_for_the_last_die_roll_it_once()
    {
        var (_, hero) = await WorldAsync(sheet: Sheet(level: 1));
        using var _ = As(PlayerId);
        await Rests().StartShortAsync(hero, Ct);
        var results = new List<RestResult>();
        async Task Roll()
        {
            var result = await Rests().RollAsync(hero, 10, Ct);
            lock (results) results.Add(result);
        }

        await WhileRowHeldAsync(hero, Roll, Roll);

        results.Select(r => r.Refusal).Should().BeEquivalentTo([RestRefusal.None, RestRefusal.NoDiceLeft]);
        var state = await StoredAsync(hero);
        state.SpentHitDice[10].Should().Be(1);
        state.ShortRest!.Rolls.Should().ContainSingle();
    }

    [Fact]
    public async Task A_practice_hero_rests_with_no_entry_and_no_announcement()
    {
        var hero = await HeroAsync(null);
        using var _ = As(PlayerId);

        await Rests().StartShortAsync(hero, Ct);
        await Rests().RollAsync(hero, 10, Ct);
        (await Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct)).Refusal.Should().Be(RestRefusal.None);
        var read = (await Rests().ReadAsync(hero, new LongRestOptions(), Ct))!;
        (await Rests().LongAsync(hero, new LongRestOptions(), read.StateStamp, Ct)).Refusal.Should().Be(RestRefusal.None);

        read.Edition.Should().Be(DndVersion.Edition2024);
        (await EntriesAsync()).Should().BeEmpty();
        Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_hidden_hero_reads_nothing_and_the_state_read_carries_the_rest()
    {
        var (_, hero) = await WorldAsync();
        using (As(StrangerId))
            (await Rests().ReadAsync(hero, new LongRestOptions(), Ct)).Should().BeNull();

        using var _ = As(PlayerId);
        await Rests().StartShortAsync(hero, Ct);
        var now = await States().ReadAsync(hero, Ct);

        now!.Rest!.Open.Should().NotBeNull();
        now.Rest.Should().BeEquivalentTo(await Rests().ReadAsync(hero, new LongRestOptions(), Ct));
    }

    // ---- fights ----

    [Fact]
    public async Task Nobody_rests_in_a_fight()
    {
        var (c, hero) = await WorldAsync();
        var fight = await ActiveFightAsync(c);
        await JoinFightAsync(c, fight, hero);
        Live.Campaigns.Clear();
        using var _ = As(OwnerId);
        var stamp = (await StoredAsync(hero)).UpdatedAt;

        RestResult[] results =
        [
            await Rests().StartShortAsync(hero, Ct), await Rests().RollAsync(hero, 10, Ct),
            await Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct), await Rests().CancelShortAsync(hero, Ct),
            await Rests().LongAsync(hero, new LongRestOptions(), stamp, Ct),
        ];
        var shortParty = await Rests().PartyShortAsync(c, [hero], Ct);
        var longParty = await Rests().PartyLongAsync(c, await SeenAsync(hero), Ct);
        var read = await Rests().ReadAsync(hero, new LongRestOptions(), Ct);

        results.Should().OnlyContain(r => r.Refusal == RestRefusal.InFight);
        shortParty.NotRested.Should().Equal((hero, "Alda", RestRefusal.InFight));
        longParty.NotRested.Should().Equal((hero, "Alda", RestRefusal.InFight));
        read!.LongRefusal.Should().Be(RestRefusal.InFight);
        read.ShortRefusal.Should().Be(RestRefusal.InFight);
        (await EntriesAsync()).Should().BeEmpty();
        Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_party_rest_is_refused_for_everyone_while_the_campaign_has_a_fight_even_an_empty_one()
    {
        var (c, hero) = await WorldAsync();
        var bren = await HeroAsync(c, OwnerId, "Bren");
        await ActiveFightAsync(c);
        var seen = await SeenAsync(hero, bren);
        var before = await StoredAsync(hero);
        Live.Campaigns.Clear();
        using var _ = As(CoDmId);

        var shortParty = await Rests().PartyShortAsync(c, [hero, bren], Ct);
        var longParty = await Rests().PartyLongAsync(c, seen, Ct);
        var party = await Rests().PartyReadAsync(c, Ct);

        foreach (var result in new[] { shortParty, longParty })
        {
            result.Rested.Should().BeEmpty();
            result.NotRested.Should().Equal((hero, "Alda", RestRefusal.InFight), (bren, "Bren", RestRefusal.InFight));
        }

        party.Select(p => (p.Rest.ShortRefusal, p.Rest.LongRefusal))
            .Should().Equal((RestRefusal.InFight, RestRefusal.InFight), (RestRefusal.InFight, RestRefusal.InFight));
        (await StoredAsync(hero)).Should().BeEquivalentTo(before);
        (await EntriesAsync()).Should().BeEmpty();
        Live.Campaigns.Should().BeEmpty();

        // A hero outside the fight still rests alone.
        using (As(PlayerId))
            (await Rests().LongAsync(hero, new LongRestOptions(), before.UpdatedAt, Ct))
                .Refusal.Should().Be(RestRefusal.None);
    }

    [Fact]
    public async Task Joining_a_fight_closes_the_open_rest_and_keeps_the_rolled_hit_points()
    {
        var (c, hero) = await WorldAsync();
        _faces.Next_.Enqueue(7);
        using (As(OwnerId))
            await Rests().PartyShortAsync(c, [hero], Ct);
        using (As(PlayerId))
            await Rests().RollAsync(hero, 10, Ct);
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        var before = await StoredAsync(hero);
        var fight = await ActiveFightAsync(c);

        await JoinFightAsync(c, fight, hero);

        var state = await StoredAsync(hero);
        state.ShortRest.Should().BeNull();
        state.CurrentHp.Should().Be(30);
        state.UpdatedAt.Should().BeAfter(before.UpdatedAt);
        using var _ = As(OwnerId);
        (await Rests().FinishPartyShortAsync(c, Ct)).Rested.Should().BeEmpty();
        (await OnlyLineAsync()).Should().Be("Short rest · Alda");
    }

    [Fact]
    public async Task A_hero_added_to_an_ended_fight_keeps_its_rest()
    {
        var (c, hero) = await WorldAsync();
        using (As(PlayerId))
            await Rests().StartShortAsync(hero, Ct);
        await using var db = pg.NewContext();
        var fight = new Fight
        {
            CampaignId = c,
            UserId = OwnerId,
            Name = "Old",
            Status = CombatStatus.Ended,
            CreatedAt = _w.Now,
        };
        db.Combats.Add(fight);
        await db.SaveChangesAsync(Ct);

        db.Combatants.Add(new Combatant { CombatId = fight.Id, HeroId = hero, Name = "Alda" });
        await db.SaveChangesAsync(Ct);

        (await StoredAsync(hero)).ShortRest.Should().NotBeNull();
    }

    [Fact]
    public async Task A_rest_that_waits_for_a_hero_joining_a_fight_is_refused()
    {
        var (c, hero) = await WorldAsync();
        var fight = await ActiveFightAsync(c);

        // The add is not committed yet when the rest asks.
        await using var adding = pg.NewContext();
        await using var tx = await adding.Database.BeginTransactionAsync(Ct);
        adding.Combatants.Add(new Combatant { CombatId = fight, HeroId = hero, Name = "Alda" });
        await adding.SaveChangesAsync(Ct);
        var rest = Task.Run(() => AsAsync(PlayerId, () => Rests().StartShortAsync(hero, Ct)), Ct);
        await WaitForLockedAsync(1);
        await tx.CommitAsync(Ct);

        (await rest).Refusal.Should().Be(RestRefusal.InFight);
        (await StoredAsync(hero)).ShortRest.Should().BeNull();
    }

    [Fact]
    public async Task A_hero_joining_a_fight_while_its_rest_is_being_saved_has_that_rest_closed()
    {
        var (c, hero) = await WorldAsync();
        var fight = await ActiveFightAsync(c);

        await WhileRowHeldAsync(hero,
            () => AsAsync(PlayerId, () => Rests().StartShortAsync(hero, Ct)),
            () => JoinFightAsync(c, fight, hero));

        (await StoredAsync(hero)).ShortRest.Should().BeNull();
    }

    [Fact]
    public async Task A_hero_that_dies_while_the_party_rest_waits_is_left_out_and_the_others_rest()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");

        // The death is not committed yet when the rest asks for Alda's row.
        await using var dying = pg.NewContext();
        await using var tx = await dying.Database.BeginTransactionAsync(Ct);
        await dying.Database.ExecuteSqlAsync(
            $"""UPDATE "Heroes" SET "Standing" = 'Dead' WHERE "Id" = {alda}""", Ct);
        await dying.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroStates" SET "UpdatedAt" = clock_timestamp() WHERE "HeroId" = {alda}""", Ct);
        var rest = Task.Run(() => AsAsync(OwnerId, () => Rests().PartyShortAsync(c, [alda, bren], Ct)), Ct);
        await WaitForLockedAsync(1);
        await tx.CommitAsync(Ct);

        var result = await rest;
        result.Rested.Should().Equal(bren);
        (await StoredAsync(bren)).ShortRest.Should().NotBeNull();
    }

    // ---- the party ----

    [Fact]
    public async Task A_party_long_rest_is_one_entry_in_the_open_session_and_names_who_did_not_rest()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren", Sheet(current: 44));
        var cole = await HeroAsync(c, PlayerId, "Cole", Sheet(current: 0));
        var elsewhere = await HeroAsync(await _w.CampaignAsync(), OwnerId, "Far");
        var session = (await _w.RunAsync(c)).Id;
        Live.Campaigns.Clear();
        using var _ = As(CoDmId);

        var result = await Rests().PartyLongAsync(c, await SeenAsync(elsewhere, cole, bren, alda), Ct);

        result.Rested.Should().Equal(alda, bren);
        result.NotRested.Should().Equal((cole, "Cole", RestRefusal.NoHitPoints));
        var (entry, payload) = (await EntriesAsync()).Single();
        entry.CampaignId.Should().Be(c);
        entry.UserId.Should().Be(CoDmId);
        entry.SessionId.Should().Be(session);
        payload.Kind.Should().Be(RestKind.Long);
        payload.Heroes.Select(h => h.Name).Should().Equal("Alda", "Bren");
        CampaignLogTexts.Read(entry)!.Line.Should().Be("Long rest · Alda +23 HP · Bren");
        (await StoredAsync(elsewhere)).LastLongRestAt.Should().BeNull();
        Live.Campaigns.Should().BeEquivalentTo(new (long, CampaignPart, long?)[]
        {
            (c, CampaignPart.Party, alda), (c, CampaignPart.Party, bren), (c, CampaignPart.Log, null),
        });
    }

    [Fact]
    public async Task A_second_party_short_rest_leaves_open_ones_in_their_entry()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");
        using var _ = As(OwnerId);
        await Rests().PartyShortAsync(c, [alda, bren], Ct);
        var first = (await EntriesAsync()).Single().Entry.Id;
        var cole = await HeroAsync(c, OwnerId, "Cole");
        var dara = await HeroAsync(c, OwnerId, "Dara");
        await Rests().StartShortAsync(dara, Ct);
        var before = await StoredAsync(alda);
        Live.Campaigns.Clear();
        _w.Clock.Advance(TimeSpan.FromMinutes(1));

        var second = await Rests().PartyShortAsync(c, [alda, bren, cole, dara], Ct);

        second.Rested.Should().Equal(alda, bren, cole, dara);
        var entries = await EntriesAsync();
        entries.Select(e => CampaignLogTexts.Read(e.Entry)!.Line)
            .Should().Equal("Short rest · Alda · Bren", "Short rest · Cole · Dara");
        (await StoredAsync(alda)).ShortRest!.LogEntryId.Should().Be(first);
        (await StoredAsync(alda)).UpdatedAt.Should().Be(before.UpdatedAt);
        (await StoredAsync(dara)).ShortRest!.LogEntryId.Should().Be(entries[1].Entry.Id);
        Live.Campaigns.Should().Equal(
            (c, CampaignPart.Party, cole), (c, CampaignPart.Party, dara), (c, CampaignPart.Log, null));

        // Nobody is new: no third entry, nothing saved.
        Live.Campaigns.Clear();
        var third = await Rests().PartyShortAsync(c, [alda, cole], Ct);

        third.Rested.Should().Equal(alda, cole);
        (await EntriesAsync()).Should().HaveCount(2);
        Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_party_long_rest_leaves_out_a_hero_that_changed_since_the_card_showed_it()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");
        using var _ = As(OwnerId);
        var seen = await SeenAsync(alda, bren);
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        await States().StepAsync(bren, new HeroStep.Damage(1), Ct);

        var result = await Rests().PartyLongAsync(c, seen, Ct);

        result.Rested.Should().Equal(alda);
        result.NotRested.Should().Equal((bren, "Bren", RestRefusal.Changed));
        (await StoredAsync(bren)).LastLongRestAt.Should().BeNull();
        (await OnlyLineAsync()).Should().Be("Long rest · Alda +23 HP");
    }

    [Fact]
    public async Task A_party_long_rest_names_a_hero_with_spent_dice_of_an_unknown_Hit_Die()
    {
        var c = await _w.CampaignAsync();
        var sheet = Sheet();
        sheet.Classes = [new ClassLevel { Class = "Artificer", Level = 5 }];
        var alda = await HeroAsync(c, sheet: sheet);
        var bren = await HeroAsync(c, OwnerId, "Bren", sheet);
        await using (var db = pg.NewContext())
        {
            var row = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == alda, Ct);
            row.SpentHitDice = new Dictionary<int, int> { [8] = 1 };
            await db.SaveChangesAsync(Ct);
        }

        var none = Substitute.For<IClassDataSource>();
        var rests = new RestRepository(new TestDb(pg), none, new FixedFeatureUses(), _faces, _w.Clock, Live);
        using var _ = As(OwnerId);

        var result = await rests.PartyLongAsync(c, await SeenAsync(alda, bren), Ct);

        result.Rested.Should().Equal(alda, bren);
        var (hero, name, classes) = result.UnknownDice.Should().ContainSingle().Subject;
        (hero, name).Should().Be((alda, "Alda"));
        classes.Should().Equal("Artificer");
    }

    [Fact]
    public async Task The_party_read_is_each_heros_own_read_in_the_same_number_of_queries()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c, sheet: Warlock());
        using var _ = As(OwnerId);
        var probe = new CommandProbe();
        var rests = new RestRepository(new ProbeDb(pg, probe), Classes(), new FixedFeatureUses(), _faces, _w.Clock, Live);
        (await rests.PartyReadAsync(c, Ct)).Should().ContainSingle();
        var forOne = probe.Count;

        var bren = await HeroAsync(c, OwnerId, "Bren");
        var cole = await HeroAsync(c, PlayerId, "Cole", Sheet(current: 0));
        await States().StepAsync(alda, new HeroStep.SpendPactSlot(), Ct);
        await Rests().StartShortAsync(bren, Ct);
        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, bren, 2, "M", 6, _w.Now.AddMinutes(1), Sheet(level: 6)));
            await db.SaveChangesAsync(Ct);
        }

        await JoinFightAsync(c, await ActiveFightAsync(c), cole);
        var before = probe.Count;

        var party = await rests.PartyReadAsync(c, Ct);

        (probe.Count - before).Should().Be(forOne);
        party.Select(p => (p.HeroId, p.Name)).Should().Equal((alda, "Alda"), (bren, "Bren"), (cole, "Cole"));
        // The one difference: while a fight runs the party rests nobody, though a hero outside it still rests alone.
        foreach (var hero in party)
        {
            hero.Rest.Should().BeEquivalentTo(await Rests().ReadAsync(hero.HeroId, new LongRestOptions(), Ct),
                o => o.Excluding(r => r!.LongRefusal).Excluding(r => r!.ShortRefusal));
        }

        party.Select(p => (p.Rest.LongRefusal, p.Rest.ShortRefusal))
            .Should().Equal(Enumerable.Repeat((RestRefusal.InFight, RestRefusal.InFight), 3));
    }

    [Fact]
    public async Task A_Hit_Die_rolled_while_the_party_joins_a_fight_counts_in_the_fight()
    {
        var (c, hero) = await WorldAsync();
        await using var fight = await FightHarness.StartAsync(pg, c);
        var combatId = (await fight.StartFightAsync()).State!.CombatId;
        using (As(PlayerId))
            await Rests().StartShortAsync(hero, Ct);
        _faces.Next_.Enqueue(7);

        // The roll is first in line for the row, so it commits after the party was read and before the fighter is stored.
        await WhileRowHeldAsync(hero,
            () => AsAsync(PlayerId, () => Rests().RollAsync(hero, 10, Ct)),
            () => fight.AskAsync<FightReply>(new AddParty(c, FightHarness.Dm)));

        (await fight.FightAsync()).Fighters.Single().CurrentHp.Should().Be(30);
        (await fight.RowsAsync(combatId)).Single().CurrentHp.Should().Be(30);
    }

    [Fact]
    public async Task A_party_rest_that_rests_nobody_has_no_entry()
    {
        var (c, hero) = await WorldAsync(sheet: Sheet(current: 0));
        await using (var db = pg.NewContext())
            await db.HeroStates.ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, HeroStateRules.MaxExhaustion), Ct);
        using var _ = As(OwnerId);

        var shortRest = await Rests().PartyShortAsync(c, [hero], Ct);
        var longRest = await Rests().PartyLongAsync(c, await SeenAsync(hero), Ct);

        shortRest.NotRested.Should().Equal((hero, "Alda", RestRefusal.Dead));
        longRest.NotRested.Should().Equal((hero, "Alda", RestRefusal.Dead));
        (await EntriesAsync()).Should().BeEmpty();
        Live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_party_short_rest_is_one_entry_that_gets_each_heros_result()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");
        var cole = await HeroAsync(c, OwnerId, "Cole");
        _faces.Next_.Enqueue(7);
        using (As(OwnerId))
            (await Rests().PartyShortAsync(c, [alda, bren, cole], Ct)).Rested.Should().Equal(alda, bren, cole);
        (await OnlyLineAsync()).Should().Be("Short rest · Alda · Bren · Cole");
        var entry = (await EntriesAsync()).Single().Entry.Id;
        (await StoredAsync(alda)).ShortRest!.LogEntryId.Should().Be(entry);

        Live.Campaigns.Clear();
        using (As(PlayerId))
        {
            await Rests().RollAsync(alda, 10, Ct);
            await Rests().FinishShortAsync(alda, new ShortRestOptions(), Ct);
        }

        Live.Campaigns.Should().Equal(
            (c, CampaignPart.Party, alda), (c, CampaignPart.Party, alda), (c, CampaignPart.Log, null));
        using var _ = As(OwnerId);
        await Rests().CancelShortAsync(cole, Ct);
        Live.Campaigns.Clear();

        var finished = await Rests().FinishPartyShortAsync(c, Ct);

        finished.Rested.Should().Equal(bren);
        finished.NotRested.Should().BeEmpty();
        (await OnlyLineAsync()).Should().Be("Short rest · Alda +9 HP · Bren · Cole");
        (await EntriesAsync()).Single().Payload.Heroes.Select(h => h.Gains is not null)
            .Should().Equal(true, true, false);
        Live.Campaigns.Should().Equal((c, CampaignPart.Party, bren), (c, CampaignPart.Log, null));
    }

    [Fact]
    public async Task An_open_rest_joins_the_partys_and_keeps_what_was_rolled()
    {
        var (c, hero) = await WorldAsync();
        _faces.Next_.Enqueue(7);
        using (As(PlayerId))
        {
            await Rests().StartShortAsync(hero, Ct);
            await Rests().RollAsync(hero, 10, Ct);
        }

        var started = (await StoredAsync(hero)).ShortRest!.StartedAt;
        _w.Clock.Advance(TimeSpan.FromMinutes(1));
        using var _ = As(OwnerId);

        (await Rests().PartyShortAsync(c, [hero], Ct)).Rested.Should().Equal(hero);

        var open = (await StoredAsync(hero)).ShortRest!;
        open.StartedAt.Should().Be(started);
        open.Rolls.Should().Equal(new RolledHitDie(10, 7, 9));
        open.LogEntryId.Should().Be((await EntriesAsync()).Single().Entry.Id);
    }

    [Fact]
    public async Task Finishing_for_everyone_puts_the_rests_of_their_own_into_one_entry_and_a_deleted_one_is_not_lost()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");
        var cole = await HeroAsync(c, OwnerId, "Cole");
        using var _ = As(OwnerId);
        await Rests().PartyShortAsync(c, [cole], Ct);
        await using (var db = pg.NewContext())
            await db.CampaignLogEntries.ExecuteDeleteAsync(Ct);
        await Rests().StartShortAsync(alda, Ct);
        await Rests().StartShortAsync(bren, Ct);

        (await Rests().FinishPartyShortAsync(c, Ct)).Rested.Should().Equal(alda, bren, cole);

        (await OnlyLineAsync()).Should().Be("Short rest · Alda · Bren · Cole");
        (await EntriesAsync()).Single().Payload.Heroes.Should().OnlyContain(h => h.Gains != null);
    }

    [Fact]
    public async Task A_player_finishing_while_the_dm_finishes_for_everyone_is_rested_once()
    {
        var (c, hero) = await WorldAsync();
        using (As(OwnerId))
            await Rests().PartyShortAsync(c, [hero], Ct);
        Live.Campaigns.Clear();
        RestResult? own = null;
        PartyRestResult? party = null;

        await WhileRowHeldAsync(hero,
            async () => own = await AsAsync(PlayerId, () => Rests().FinishShortAsync(hero, new ShortRestOptions(), Ct)),
            async () => party = await AsAsync(OwnerId, () => Rests().FinishPartyShortAsync(c, Ct)));

        own!.Refusal.Should().Be(RestRefusal.None);
        party!.Rested.Should().BeEmpty();
        (await EntriesAsync()).Single().Payload.Heroes.Should().ContainSingle(h => h.Gains != null);
        Live.Campaigns.Should().Equal((c, CampaignPart.Party, hero), (c, CampaignPart.Log, null));
    }

    // ---- counters ----

    private static readonly FeatureUse Wind = UseBuilders.Use(
        "fighter.second-wind", "Fighter", UseBuilders.Number(3), name: "Second Wind", shortRest: new(Number: 1),
        longRest: UseBuilders.All);

    private static readonly FeatureUse Arcane = Recovering(UseBuilders.Use(
        "wizard.arcane-recovery", "Wizard", UseBuilders.Number(1), name: "Arcane Recovery", longRest: UseBuilders.All));

    private static readonly FeatureUse Song = Singing(UseBuilders.Use(
        "bard.song-of-rest", "Bard", level: 2, name: "Song of Rest", kind: FeatureUseKind.ShortRestDie));

    private static FeatureUse Recovering(FeatureUse use) => use with { Use = use.Use with { RecoversSlotsUpTo = 5 } };

    private static FeatureUse Singing(FeatureUse use) =>
        use with { Use = use.Use with { Die = new Dictionary<int, int> { [2] = 6, [9] = 8 } } };

    private static CharacterSheet Classed(string name, int level) => new()
    {
        CurrentHitPoints = 21,
        MaxHitPoints = 44,
        Constitution = 14,
        SpellSlots = [4, 2, 0, 0, 0, 0, 0, 0, 0],
        Classes = [new ClassLevel { Class = name, Level = level }],
    };

    private async Task SpendAsync(long heroId, string key, int used)
    {
        await using var db = pg.NewContext();
        var row = await db.HeroStates.SingleAsync(s => s.HeroId == heroId, Ct);
        row.UsedFeatures = new() { [key] = new FeatureSpent(used) };
        await db.SaveChangesAsync(Ct);
    }

    private static ShortRestOptions Recover(int level, int number) => new(
        new Dictionary<string, IReadOnlyDictionary<int, int>>
        {
            ["wizard.arcane-recovery"] = new Dictionary<int, int> { [level] = number },
        });

    [Fact]
    public async Task A_player_rests_with_the_song_of_another_players_bard_and_the_server_rolls_it()
    {
        var (c, hero) = await WorldAsync();
        await HeroAsync(c, OwnerId, "Lyra", Classed("Bard", 9));
        using var _ = As(PlayerId);

        (await Rests(Song).ReadAsync(hero, new LongRestOptions(), Ct))!.ExtraDie
            .Should().Be(new ExtraDieChoice("Song of Rest", 8));
        (await Rests(Song).PartyReadAsync(c, Ct))[0].Rest.ExtraDie!.Size.Should().Be(8);

        _faces.Next_.Enqueue(5);
        _faces.Next_.Enqueue(6);
        await Rests(Song).StartShortAsync(hero, Ct);
        await Rests(Song).RollAsync(hero, 10, Ct);
        var finished = await Rests(Song).FinishShortAsync(hero, new ShortRestOptions(ExtraDie: true), Ct);

        finished.Gains!.ExtraHp.Should().Be(6);
        (await StoredAsync(hero)).CurrentHp.Should().Be(21 + 7 + 6);
        (await OnlyLineAsync()).Should().Be("Short rest · Alda +13 HP");
    }

    [Fact]
    public async Task Dead_and_former_heroes_are_not_of_the_party_that_rests()
    {
        var (c, hero) = await WorldAsync();
        var former = await HeroAsync(c, OwnerId, "Lyra", Classed("Bard", 9));
        var dead = await HeroAsync(c, OwnerId, "Dain");
        using (As(OwnerId))
        {
            (await Rests().StartShortAsync(former, Ct)).Refusal.Should().Be(RestRefusal.None);
        }
        await StandingAsync(former, HeroStanding.Former);
        await StandingAsync(dead, HeroStanding.Dead);
        using var _ = As(OwnerId);

        var read = await Rests(Song).PartyReadAsync(c, Ct);
        read.Select(r => r.HeroId).Should().Equal(hero);
        read[0].Rest.ExtraDie.Should().BeNull("the bard is out of the party");
        (await Rests(Song).ReadAsync(hero, new LongRestOptions(), Ct))!.ExtraDie.Should().BeNull();

        var finished = await Rests().FinishPartyShortAsync(c, Ct);
        (finished.Rested.Count, finished.NotRested.Count).Should().Be((0, 0));

        var shortRest = await Rests().PartyShortAsync(c, [hero, former, dead], Ct);
        shortRest.Rested.Should().Equal(hero);
        shortRest.NotRested.Should().BeEmpty();

        var longRest = await Rests().PartyLongAsync(c, await SeenAsync(hero, former, dead), Ct);
        longRest.Rested.Should().Equal(hero);
        longRest.NotRested.Should().BeEmpty();
        (await StoredAsync(former)).LastLongRestAt.Should().BeNull();
    }

    private async Task StandingAsync(long heroId, HeroStanding standing)
    {
        await using var db = pg.NewContext();
        await db.Heroes.Where(h => h.Id == heroId).ExecuteUpdateAsync(s => s.SetProperty(h => h.Standing, standing), Ct);
    }

    [Fact]
    public async Task A_party_rest_gives_each_heros_counters_back_and_leaves_the_choices_unused()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var wiz = await HeroAsync(c, OwnerId, "Wiz", Classed("Wizard", 4));
        await SpendAsync(alda, Wind.Use.Key, 3);
        await using (var db = pg.NewContext())
            await db.HeroStates.Where(s => s.HeroId == wiz)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UsedSlots, new[] { 2, 0, 0, 0, 0, 0, 0, 0, 0 }), Ct);
        using var _ = As(OwnerId);
        await Rests(Wind, Arcane).PartyShortAsync(c, [alda, wiz], Ct);

        (await Rests(Wind, Arcane).FinishPartyShortAsync(c, Ct)).Rested.Should().Equal(alda, wiz);

        (await StoredAsync(alda)).UsedFeatures[Wind.Use.Key].Used.Should().Be(2);
        (await StoredAsync(wiz)).UsedSlots[0].Should().Be(2);
        (await StoredAsync(wiz)).UsedFeatures.Should().BeEmpty();
        (await OnlyLineAsync()).Should().Be("Short rest · Alda 1 feature use · Wiz");

        var longRest = await Rests(Wind, Arcane).PartyLongAsync(c, await SeenAsync(alda), Ct);

        longRest.Rested.Should().Equal(alda);
        (await StoredAsync(alda)).UsedFeatures.Should().BeEmpty();
        (await EntriesAsync()).Last().Payload.Heroes.Single().Gains!.Uses.Should().Be(2);
    }

    [Fact]
    public async Task Two_finishes_at_once_take_a_recovery_once()
    {
        var (_, hero) = await WorldAsync(sheet: Classed("Wizard", 4));
        await using (var db = pg.NewContext())
            await db.HeroStates.ExecuteUpdateAsync(
                s => s.SetProperty(x => x.UsedSlots, new[] { 3, 0, 0, 0, 0, 0, 0, 0, 0 }), Ct);
        using (As(PlayerId))
            await Rests(Arcane).StartShortAsync(hero, Ct);
        var results = new List<RestResult>();

        Func<Task> finish = async () =>
        {
            var result = await AsAsync(PlayerId, () => Rests(Arcane).FinishShortAsync(hero, Recover(1, 1), Ct));
            lock (results) results.Add(result);
        };
        await WhileRowHeldAsync(hero, finish, finish);

        results.Select(r => r.Refusal).Should().BeEquivalentTo([RestRefusal.None, RestRefusal.NotOpen]);
        var state = await StoredAsync(hero);
        state.UsedSlots[0].Should().Be(2);
        state.UsedFeatures[Arcane.Use.Key].Used.Should().Be(1);
    }

    // ---- app_rest_log_add ----

    [Fact]
    public async Task The_database_adds_a_line_only_to_the_heros_own_campaigns_rest_entry_that_names_it()
    {
        var c = await _w.CampaignAsync();
        var alda = await HeroAsync(c);
        var bren = await HeroAsync(c, OwnerId, "Bren");
        var other = await _w.CampaignAsync();
        var far = await HeroAsync(other, OwnerId, "Far");
        using (As(OwnerId))
        {
            await Rests().PartyShortAsync(c, [alda], Ct);
            await Rests().PartyShortAsync(other, [far], Ct);
        }

        var entries = await EntriesAsync();
        var mine = entries.Single(e => e.Entry.CampaignId == c).Entry.Id;
        var foreign = entries.Single(e => e.Entry.CampaignId == other).Entry.Id;
        var roll = await _w.RollAsync(c);

        async Task<bool> AddAsync(long user, long hero, long entry)
        {
            using var _ = As(user);
            await using var db = new TestDb(pg).CreateDbContext();
            const string line = """{"Hp":1}""";
            return await db.Database
                .SqlQuery<bool>($"""SELECT app_rest_log_add({hero}, {entry}, {line}::jsonb) AS "Value" """)
                .SingleAsync(Ct);
        }

        (await AddAsync(OwnerId, alda, foreign)).Should().BeFalse();
        (await AddAsync(OwnerId, bren, mine)).Should().BeFalse();
        (await AddAsync(OwnerId, alda, roll)).Should().BeFalse();
        (await AddAsync(StrangerId, alda, mine)).Should().BeFalse();
        (await AddAsync(ViewerId, alda, mine)).Should().BeFalse();
        (await EntriesAsync()).Should().OnlyContain(e => e.Payload.Heroes.All(h => h.Gains == null));

        (await AddAsync(PlayerId, alda, mine)).Should().BeTrue();
        (await EntriesAsync()).Single(e => e.Entry.Id == mine).Payload.Heroes.Single().Gains!.Hp.Should().Be(1);
    }
}
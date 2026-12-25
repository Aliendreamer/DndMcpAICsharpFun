using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using Fight = DndMcpAICsharpFun.Features.Combat.Combat;
using ScriptedRandom = DndMcpAICsharpFun.Tests.Combat.Live.ScriptedRandom;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A hero's state behind row-level security: who reads, who changes, and one step at a time.</summary>
[Collection("postgres")]
public sealed class HeroStateRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    private sealed class CollectingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Message)> Items { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Items.Add((logLevel, formatter(state, exception) + exception));
    }

    private static IClassDataSource Classes()
    {
        var source = Substitute.For<IClassDataSource>();
        source.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<string>(0) == "Wizard"
                ? new ClassData("Wizard", call.ArgAt<DndVersion>(1),
                    new ClassFields(new HitDice(1, 6), null, null, null, null, null, null), [])
                : null);
        return source;
    }

    private static readonly FeatureUse[] Uses =
    [
        UseBuilders.Use("wizard.recovery", "Wizard", UseBuilders.Number(1), name: "Recovery", longRest: UseBuilders.All),
        UseBuilders.Use("wizard.intervention", "Wizard", UseBuilders.Number(1), name: "Intervention", waitDice: "2d4"),
    ];

    private readonly ScriptedRandom _faces = new(3, 4);

    private HeroStateRepository Repo() =>
        new(new TestDb(pg), Classes(), new FixedFeatureUses(Uses), _faces, TimeProvider.System, _live,
            weights: NoWeights());

    private static IItemWeightSource NoWeights()
    {
        var source = Substitute.For<IItemWeightSource>();
        source.GetAsync(Arg.Any<CancellationToken>()).Returns(new WeightBook([]));
        return source;
    }

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet(int current = 12, int max = 30, int firstSlots = 1) => new()
    {
        CurrentHitPoints = current,
        MaxHitPoints = max,
        SpellSlots = [firstSlots, 0, 0, 0, 0, 0, 0, 0, 0],
        Classes = [new ClassLevel { Class = "Wizard", Level = 2 }],
    };

    private async Task<long> HeroAsync(long? campaignId, long userId, CharacterSheet? sheet = null)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Hero", DateTime.UtcNow)
        {
            UserId = userId,
            PracticeEdition = campaignId is null ? DndVersion.Edition2024 : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "L", 2, DateTime.UtcNow, sheet ?? Sheet()));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<(long Campaign, long Hero)> WorldAsync(bool archived = false, CharacterSheet? sheet = null)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        return (c, await HeroAsync(c, PlayerId, sheet));
    }

    private async Task<HeroState> StoredAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == heroId, Ct);
    }

    private async Task<long> FightAsync(long campaignId, long heroId, CombatStatus status)
    {
        await using var db = pg.NewContext();
        var fight = new Fight
        {
            CampaignId = campaignId,
            UserId = OwnerId,
            Name = "Fight",
            Status = status,
            CreatedAt = DateTime.UtcNow,
        };
        db.Combats.Add(fight);
        await db.SaveChangesAsync(Ct);
        db.Combatants.Add(new Combatant { CombatId = fight.Id, HeroId = heroId, Name = "Hero" });
        await db.SaveChangesAsync(Ct);
        return fight.Id;
    }

    [Fact]
    public async Task A_step_that_changes_nothing_is_not_announced()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        await Repo().StepAsync(hero, new HeroStep.GainTempHp(8), Ct);
        _live.Campaigns.Clear();

        var lower = await Repo().StepAsync(hero, new HeroStep.GainTempHp(5), Ct);
        var full = await Repo().StepAsync(hero, new HeroStep.RestoreSlot(1), Ct);

        lower.Refusal.Should().Be(StepRefusal.None);
        lower.Now!.TempHp.Should().Be(8);
        full.Refusal.Should().Be(StepRefusal.AlreadyFull);
        full.Now!.TempHp.Should().Be(8);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_cancelled_class_lookup_is_not_swallowed()
    {
        var (_, hero) = await WorldAsync();
        var cancelled = Substitute.For<IClassDataSource>();
        cancelled.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns<Task<ClassData?>>(_ => throw new OperationCanceledException());
        var repo = new HeroStateRepository(
            new TestDb(pg), cancelled, new FixedFeatureUses(), _faces, TimeProvider.System, _live);
        using var _ = pg.Session.RunAsUser(PlayerId);

        await FluentActions.Awaiting(() => repo.ReadAsync(hero, Ct)).Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task A_use_is_spent_and_given_back()
    {
        var (c, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var spent = await Repo().StepAsync(hero, new HeroStep.SpendUse("wizard.recovery"), Ct);
        var again = await Repo().StepAsync(hero, new HeroStep.SpendUse("wizard.recovery"), Ct);

        spent.Refusal.Should().Be(StepRefusal.None);
        spent.Now!.Features.Counters.Single(x => x.Key == "wizard.recovery").Left.Should().Be(0);
        again.Refusal.Should().Be(StepRefusal.NothingLeft);
        (await StoredAsync(hero)).UsedFeatures.Should().BeEquivalentTo(
            new Dictionary<string, FeatureSpent> { ["wizard.recovery"] = new(1) });
        _live.Campaigns.Should().Equal((c, CampaignPart.Party, (long?)hero));

        (await Repo().StepAsync(hero, new HeroStep.RestoreUse("wizard.recovery"), Ct)).Refusal.Should().Be(StepRefusal.None);
        (await Repo().StepAsync(hero, new HeroStep.RestoreUse("wizard.recovery"), Ct)).Refusal
            .Should().Be(StepRefusal.AlreadyFull);
        (await StoredAsync(hero)).UsedFeatures.Should().BeEmpty();
    }

    [Fact]
    public async Task The_server_rolls_the_wait_and_the_counter_is_empty_until_then()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var before = (await StoredAsync(hero)).UpdatedAt;

        var result = await Repo().StepAsync(hero, new HeroStep.StartWait("wizard.intervention", 99), Ct);

        result.Refusal.Should().Be(StepRefusal.None);
        result.Now!.Features.Counters.Single(x => x.Key == "wizard.intervention")
            .Should().Match<HeroCounter>(x => x.Left == 0 && x.WaitRests == 7);
        var row = await StoredAsync(hero);
        row.UsedFeatures["wizard.intervention"].Should().Be(new FeatureSpent(1, 7));
        row.UpdatedAt.Should().BeAfter(before);
    }

    [Fact]
    public async Task Own_counters_are_stored_and_counters_change_in_a_fight()
    {
        var (c, hero) = await WorldAsync();
        await FightAsync(c, hero, CombatStatus.Active);
        using var _ = pg.Session.RunAsUser(PlayerId);

        var added = await Repo().StepAsync(
            hero, new HeroStep.AddOwnCounter("Moon Blessing", 2, new(), new(All: true)), Ct);
        var id = (await StoredAsync(hero)).OwnCounters.Should().ContainSingle().Subject.Id;
        var spent = await Repo().StepAsync(hero, new HeroStep.SpendUse(id), Ct);
        var changed = await Repo().StepAsync(
            hero, new HeroStep.ChangeOwnCounter(id, "Sun", 3, new(Number: 1), new(All: true)), Ct);

        added.Refusal.Should().Be(StepRefusal.None);
        spent.Refusal.Should().Be(StepRefusal.None);
        changed.Refusal.Should().Be(StepRefusal.None);
        (await StoredAsync(hero)).OwnCounters.Should().Equal(
            new OwnCounter(id, "Sun", 3, new(Number: 1), new(All: true), 1));
        (await Repo().StepAsync(hero, new HeroStep.RemoveOwnCounter(id), Ct)).Refusal.Should().Be(StepRefusal.None);
        (await StoredAsync(hero)).OwnCounters.Should().BeEmpty();
        _live.Campaigns.Should().HaveCount(4).And.OnlyContain(s => s.Part == CampaignPart.Party);
    }

    [Fact]
    public async Task A_later_version_leaves_the_state_alone()
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().StepAsync(hero, new HeroStep.Damage(2), Ct);

        await using (var db = pg.NewContext())
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero, 2, "M", 2, DateTime.UtcNow, Sheet(current: 30)));
            await db.SaveChangesAsync(Ct);
        }

        (await StoredAsync(hero)).CurrentHp.Should().Be(10);
    }

    [Fact]
    public async Task The_heros_owner_and_the_dms_change_it()
    {
        foreach (var user in new[] { PlayerId, OwnerId, CoDmId })
        {
            var (c, hero) = await WorldAsync();
            using var _ = pg.Session.RunAsUser(user);
            _live.Campaigns.Clear();

            var result = await Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct);

            result.Refusal.Should().Be(StepRefusal.None);
            result.Now!.Slots.Should().Equal(new SlotsLeft(1, 0, 1));
            (await StoredAsync(hero)).UsedSlots[0].Should().Be(1);
            _live.Campaigns.Should().Equal((c, CampaignPart.Party, (long?)hero));
            await using var db = pg.NewContext();
            (await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(1, "a step adds no version");
        }
    }

    [Fact]
    public async Task Others_change_nothing()
    {
        foreach (var user in new[] { ViewerId, StrangerId, AdminId })
        {
            var (_, hero) = await WorldAsync();
            using var _ = pg.Session.RunAsUser(user, isAdmin: user == AdminId);

            var result = await Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct);

            result.Refusal.Should().Be(StepRefusal.NotAllowed);
            result.Now.Should().BeNull();
            (await StoredAsync(hero)).UsedSlots[0].Should().Be(0);
            (await Repo().StepAsync(hero, new HeroStep.AddOwnCounter("x", 1, new(), new()), Ct)).Refusal
                .Should().Be(StepRefusal.NotAllowed);
            (await StoredAsync(hero)).OwnCounters.Should().BeEmpty();
            _live.Campaigns.Should().BeEmpty($"user {user}");
        }
    }

    [Fact]
    public async Task Coins_are_the_owners_and_the_dms_to_change_and_the_database_agrees()
    {
        const long otherPlayer = StrangerId;
        var (c, hero) = await WorldAsync();
        await pg.MemberAsync(c, otherPlayer, CampaignRole.Player);
        var gold = 0;

        foreach (var user in new[] { PlayerId, OwnerId, CoDmId })
        {
            using var _ = pg.Session.RunAsUser(user);
            var result = await Repo().StepAsync(hero, new HeroStep.AddCoins(Coin.Gold, 3), Ct);
            gold += 3;

            result.Refusal.Should().Be(StepRefusal.None, $"user {user}");
            result.Now!.Coins.Should().Be(new Coins(Gold: gold));
        }

        foreach (var user in new[] { otherPlayer, ViewerId, AdminId })
        {
            using var _ = pg.Session.RunAsUser(user, isAdmin: user == AdminId);
            (await Repo().StepAsync(hero, new HeroStep.TakeCoins(Coin.Gold, 1), Ct)).Refusal
                .Should().Be(StepRefusal.NotAllowed, $"user {user}");
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.ExecuteSqlAsync($"""UPDATE "HeroStates" SET "Coins_Gold" = 0 WHERE "HeroId" = {hero}""", Ct))
                .Should().Be(0, $"user {user} has no row to change");
        }

        (await StoredAsync(hero)).Coins.Should().Be(new Coins(Gold: gold));
        _live.Campaigns.Should().HaveCount(3);
        await using var check = pg.NewContext();
        (await check.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct)).Should().Be(1, "coins add no version");
    }

    [Fact]
    public async Task Coins_added_twice_at_once_both_count_also_in_a_fight()
    {
        var (c, hero) = await WorldAsync();
        await FightAsync(c, hero, CombatStatus.Active);
        using var _ = pg.Session.RunAsUser(PlayerId);

        await using var holder = pg.NewContext();
        await using var tx = await holder.Database.BeginTransactionAsync(Ct);
        await holder.Database.ExecuteSqlAsync($"""SELECT 1 FROM "HeroStates" WHERE "HeroId" = {hero} FOR UPDATE""", Ct);
        var first = Task.Run(() => Repo().StepAsync(hero, new HeroStep.AddCoins(Coin.Copper, 2), Ct), Ct);
        var second = Task.Run(() => Repo().StepAsync(hero, new HeroStep.AddCoins(Coin.Copper, 3), Ct), Ct);
        await WaitForLockedAsync(2);
        await tx.RollbackAsync(Ct);
        await Task.WhenAll(first, second);

        (await StoredAsync(hero)).Coins.Should().Be(new Coins(Copper: 5));
    }

    [Fact]
    public async Task The_read_gives_the_load_with_the_coins_and_the_campaigns_switch()
    {
        var sheet = Sheet();
        sheet.Strength = 10;
        sheet.Equipment = [new EquipmentLine("Anvil", Weight: 59m), new EquipmentLine("Broom")];
        var (c, hero) = await WorldAsync(sheet: sheet);
        using var _ = pg.Session.RunAsUser(PlayerId);
        await Repo().StepAsync(hero, new HeroStep.AddCoins(Coin.Copper, 100), Ct);

        var plain = (await Repo().ReadAsync(hero, Ct))!.Load!;
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "UsesEncumbrance" = true WHERE "Id" = {c}""", Ct);
        var variant = (await Repo().ReadAsync(hero, Ct))!.Load!;

        (plain.Pounds, plain.Limit, plain.Band).Should().Be((61m, 150, LoadBand.Free));
        plain.Unknown.Should().Equal("Broom");
        variant.Band.Should().Be(LoadBand.Encumbered);
    }

    [Fact]
    public async Task Members_read_the_state_and_a_stranger_reads_nothing()
    {
        var (_, hero) = await WorldAsync();

        foreach (var user in new[] { PlayerId, OwnerId, CoDmId, ViewerId })
        {
            using var member = pg.Session.RunAsUser(user);
            var read = await Repo().ReadAsync(hero, Ct);
            read!.Now.HitDice.Should().Equal([new HitDiceLeft(6, 2, 2)], $"user {user} is a member");
        }

        using var _ = pg.Session.RunAsUser(StrangerId);
        (await Repo().ReadAsync(hero, Ct)).Should().BeNull();
        (await Repo().ReadAsync(hero + 1000, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Nobody_changes_a_hero_of_an_archived_campaign()
    {
        var (_, hero) = await WorldAsync(archived: true);

        foreach (var user in new[] { PlayerId, OwnerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct)).Refusal
                .Should().Be(StepRefusal.NotAllowed, $"user {user} may only read");
            (await Repo().ReadAsync(hero, Ct)).Should().NotBeNull();
        }

        (await StoredAsync(hero)).UsedSlots[0].Should().Be(0);
    }

    [Fact]
    public async Task A_practice_hero_is_its_owners_alone_and_announces_nothing()
    {
        var hero = await HeroAsync(null, PlayerId);
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Repo().StepAsync(hero, new HeroStep.SpendHitDie(6), Ct)).Refusal.Should().Be(StepRefusal.None);
            (await Repo().ReadAsync(hero, Ct))!.CampaignId.Should().BeNull();
        }

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Repo().StepAsync(hero, new HeroStep.SpendHitDie(6), Ct)).Refusal.Should().Be(StepRefusal.NotAllowed);
            (await Repo().ReadAsync(hero, Ct)).Should().BeNull();
        }

        (await StoredAsync(hero)).SpentHitDice.Should().Equal(new Dictionary<int, int> { [6] = 1 });
        _live.Campaigns.Should().BeEmpty();
    }

    // Level 4 and higher halves a 2014 maximum: 44 becomes 22. The stored hit points may still be the higher number.
    [Fact]
    public async Task A_practice_hero_that_is_full_under_exhaustion_stays_full_after_a_sheet_save()
    {
        (int Stored, int NewMax, int After)[] rows =
        [
            (22, 50, 25), // full by the halved maximum, as after a long rest: full by the new one, and no more
            (30, 44, 30), // damaged before the exhaustion came: saving the sheet heals nothing
            (44, 50, 50), // full before the exhaustion came: comes back when it goes
            (10, 50, 10), // not full
        ];
        var heroes = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);

        using var _ = new AssertionScope();
        foreach (var (stored, newMax, after) in rows)
        {
            var hero = await HeroAsync(null, PlayerId, Sheet(current: 44, max: 44));
            await using (var db = pg.NewContext())
            {
                await db.Heroes.Where(h => h.Id == hero)
                    .ExecuteUpdateAsync(s => s.SetProperty(h => h.PracticeEdition, DndVersion.Edition2014), Ct);
                await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.Exhaustion, 4).SetProperty(x => x.CurrentHp, stored), Ct);
            }

            using (pg.Session.RunAsUser(PlayerId))
                await heroes.SaveSnapshotAsync(PlayerId, hero, 2, "Up", Sheet(current: 44, max: newMax));

            (await StoredAsync(hero)).CurrentHp.Should().Be(after, $"that is {stored} with a new maximum of {newMax}");
        }
    }

    [Fact]
    public async Task Two_presses_at_once_spend_the_last_slot_once()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        // The row is held by the first press until both are waiting for it.
        await using var holder = pg.NewContext();
        await using var tx = await holder.Database.BeginTransactionAsync(Ct);
        await holder.Database.ExecuteSqlAsync($"""SELECT 1 FROM "HeroStates" WHERE "HeroId" = {hero} FOR UPDATE""", Ct);
        var first = Task.Run(() => Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct), Ct);
        var second = Task.Run(() => Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct), Ct);
        await WaitForLockedAsync(2);
        await tx.RollbackAsync(Ct);

        var results = await Task.WhenAll(first, second);

        results.Select(r => r.Refusal).Should().BeEquivalentTo([StepRefusal.None, StepRefusal.NothingLeft]);
        (await StoredAsync(hero)).UsedSlots[0].Should().Be(1);
        _live.Campaigns.Should().ContainSingle();
    }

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

    [Fact]
    public async Task A_running_fight_holds_the_hit_points_and_nothing_else()
    {
        var (c, hero) = await WorldAsync();
        await FightAsync(c, hero, CombatStatus.Active);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().ReadAsync(hero, Ct))!.InFight.Should().BeTrue();
        foreach (HeroStep step in new HeroStep[] { new HeroStep.Heal(1), new HeroStep.Damage(1), new HeroStep.GainTempHp(1) })
        {
            var refused = await Repo().StepAsync(hero, step, Ct);
            refused.Refusal.Should().Be(StepRefusal.InFight);
            refused.Now!.CurrentHp.Should().Be(12);
        }

        _live.Campaigns.Should().BeEmpty();
        (await StoredAsync(hero)).Should().Match<HeroState>(s => s.CurrentHp == 12 && s.TempHp == 0);
        (await Repo().StepAsync(hero, new HeroStep.SpendSlot(1), Ct)).Refusal.Should().Be(StepRefusal.None);
    }

    [Fact]
    public async Task An_ended_fight_holds_nothing()
    {
        var (c, hero) = await WorldAsync();
        await FightAsync(c, hero, CombatStatus.Ended);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().StepAsync(hero, new HeroStep.Heal(1), Ct)).Refusal.Should().Be(StepRefusal.None);
        (await StoredAsync(hero)).CurrentHp.Should().Be(13);
    }

    [Fact]
    public async Task A_stranger_is_not_told_of_a_fight()
    {
        var (c, hero) = await WorldAsync();
        await FightAsync(c, hero, CombatStatus.Active);

        async Task<bool> InFightAsync(long user)
        {
            using var _ = pg.Session.RunAsUser(user);
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.Database.SqlQuery<bool>($"""SELECT app_hero_in_fight({hero}) AS "Value" """).SingleAsync(Ct);
        }

        (await InFightAsync(PlayerId)).Should().BeTrue();
        (await InFightAsync(ViewerId)).Should().BeTrue();
        (await InFightAsync(StrangerId)).Should().BeFalse();
    }

    [Fact]
    public async Task Books_that_cannot_be_reached_leave_the_die_unknown_and_everything_else_working()
    {
        var (_, hero) = await WorldAsync();
        var broken = Substitute.For<IClassDataSource>();
        broken.GetClassAsync(Arg.Any<string>(), Arg.Any<DndVersion>(), Arg.Any<CancellationToken>())
            .Returns<Task<ClassData?>>(_ => throw new HttpRequestException("search is down"));
        var log = new CollectingLogger<HeroStateRepository>();
        var repo = new HeroStateRepository(
            new TestDb(pg), broken, new FixedFeatureUses(), _faces, TimeProvider.System, _live, log);
        using var _ = pg.Session.RunAsUser(PlayerId);

        var read = await repo.ReadAsync(hero, Ct);
        var slot = await repo.StepAsync(hero, new HeroStep.SpendSlot(1), Ct);
        var damage = await repo.StepAsync(hero, new HeroStep.Damage(2), Ct);
        var die = await repo.StepAsync(hero, new HeroStep.SpendHitDie(6), Ct);

        read!.Now.ClassesWithoutHitDie.Should().Equal("Wizard");
        read.Now.HitDice.Should().BeEmpty();
        slot.Refusal.Should().Be(StepRefusal.None);
        damage.Now!.CurrentHp.Should().Be(10);
        die.Refusal.Should().Be(StepRefusal.NothingLeft);
        log.Items.Should().NotBeEmpty().And.OnlyContain(l =>
            l.Level == LogLevel.Warning && l.Message.Contains(hero.ToString()) && !l.Message.Contains("Wizard"));
    }

    [Fact]
    public async Task The_database_keeps_the_values_within_bounds()
    {
        var (_, hero) = await WorldAsync();
        await using var db = pg.NewContext();

        foreach (var change in new[]
                 {
                     "\"CurrentHp\" = -1", "\"TempHp\" = -1", "\"UsedPactSlots\" = -1", "\"Exhaustion\" = 7",
                     "\"Exhaustion\" = -1", "\"UsedSlots\" = '{0}'", "\"UsedSlots\" = '{0,0,0,0,0,0,0,0,-1}'",
                     "\"UsedSlots\" = '{0,0,0,0,0,0,0,0,NULL}'",
                 })
        {
#pragma warning disable EF1002, EF1003 // fixed texts above
            await FluentActions.Awaiting(() => db.Database.ExecuteSqlRawAsync(
                    "UPDATE \"HeroStates\" SET " + change.Replace("{", "{{").Replace("}", "}}"), Ct))
                .Should().ThrowAsync<Npgsql.PostgresException>(change);
#pragma warning restore EF1002, EF1003
        }

        (await StoredAsync(hero)).CurrentHp.Should().Be(12);
    }
}
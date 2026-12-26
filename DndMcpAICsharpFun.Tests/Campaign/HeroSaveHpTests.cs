using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Saving a sheet: the state decides the current hit points, and the new version keeps a copy of them.</summary>
[Collection("postgres")]
public sealed class HeroSaveHpTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet(int max, int current = 0) => new() { MaxHitPoints = max, CurrentHitPoints = current };

    private Task<long> PracticeAsync(int max, int current) =>
        _heroes.CreatePracticeAsync(PlayerId, "Solo", DndVersion.Edition2024, Sheet(max, current));

    private async Task<long> CampaignHeroAsync(int max, int current)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var db = pg.NewContext();
        var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = PlayerId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow, Sheet(max, current)));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    /// <summary>Saves a sheet of the new maximum and returns (state, copy in the new version).</summary>
    private async Task<(int State, int Copy)> SaveAsync(long hero, int max, int typed = 999)
    {
        var sheet = Sheet(max, typed);
        await _heroes.SaveSnapshotAsync(PlayerId, hero, 1, "Edit", sheet);
        sheet.CurrentHitPoints.Should().Be(typed, "the caller's sheet is left alone");
        var saved = (await _heroes.GetByIdAsync(hero))!;
        return (saved.State!.CurrentHp, saved.LatestSnapshot!.Sheet.CurrentHitPoints);
    }

    [Fact]
    public async Task A_practice_hero_at_full_health_stays_full()
    {
        (int OldMax, int Current, int NewMax, int Expected)[] rows =
        [
            (0, 0, 20, 20),
            (12, 12, 20, 20),
            (12, 9, 20, 9),
            (20, 20, 12, 12),
        ];
        using var _ = pg.Session.RunAsUser(PlayerId);

        using var scope = new AssertionScope();
        foreach (var (oldMax, current, newMax, expected) in rows)
        {
            var hero = await PracticeAsync(oldMax, current);

            (await SaveAsync(hero, newMax)).Should()
                .Be((expected, expected), $"that is {current} of {oldMax} with a new maximum of {newMax}");
        }
    }

    [Fact]
    public async Task A_campaign_heros_hit_points_stay()
    {
        (int OldMax, int Current, int NewMax, int Expected)[] rows =
        [
            (0, 0, 20, 20),
            (12, 12, 20, 12),
            (20, 15, 12, 12),
            (30, 7, 30, 7),
        ];

        using var scope = new AssertionScope();
        foreach (var (oldMax, current, newMax, expected) in rows)
        {
            var hero = await CampaignHeroAsync(oldMax, current);
            using var _ = pg.Session.RunAsUser(PlayerId);

            (await SaveAsync(hero, newMax)).Should()
                .Be((expected, expected), $"that is {current} of {oldMax} with a new maximum of {newMax}");
        }
    }

    [Fact]
    public async Task A_level_adds_its_hit_points_to_a_hurt_campaign_hero()
    {
        var hero = await CampaignHeroAsync(12, 9);
        using var _ = pg.Session.RunAsUser(PlayerId);
        var sheet = Sheet(20);
        sheet.Classes = [new ClassLevel { Class = "Fighter", Level = 2 }];

        await _heroes.SaveSnapshotAsync(PlayerId, hero, 1, "Level 2", sheet);

        var saved = (await _heroes.GetByIdAsync(hero))!;
        (saved.State!.CurrentHp, saved.LatestSnapshot!.Sheet.CurrentHitPoints).Should().Be((17, 17));
    }

    [Fact]
    public async Task A_step_pressed_while_the_sheet_is_saved_is_not_lost()
    {
        var hero = await CampaignHeroAsync(30, 30);
        using var _ = pg.Session.RunAsUser(PlayerId);

        // A step holds the row; the save has to wait for it and then read what it left.
        await using var step = pg.NewContext();
        await using var tx = await step.Database.BeginTransactionAsync(Ct);
        await step.Database.ExecuteSqlAsync($"""UPDATE "HeroStates" SET "CurrentHp" = 25 WHERE "HeroId" = {hero}""", Ct);
        var save = Task.Run(() => SaveAsync(hero, 30), Ct);
        await WaitForLockedAsync();
        await tx.CommitAsync(Ct);

        (await save).Should().Be((25, 25));
    }

    private async Task WaitForLockedAsync()
    {
        await using var db = pg.NewContext();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        limit.CancelAfter(TimeSpan.FromSeconds(30));
        while (await db.Database.SqlQuery<int>(
                   $"""
                   SELECT count(*)::int AS "Value" FROM pg_stat_activity
                    WHERE wait_event_type = 'Lock' AND datname = current_database()
                   """).SingleAsync(limit.Token) < 1)
        {
            await Task.Yield();
        }
    }
}
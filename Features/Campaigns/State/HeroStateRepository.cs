using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>
/// A hero's state as read; <see cref="CampaignId"/> is null for a practice hero. In a fight the stored hit points are those
/// from before it; <see cref="HpFromFight"/> says that the ones here are the fight's own.
/// </summary>
public sealed record HeroNowRead(HeroNow Now, bool InFight, long? CampaignId, bool HpFromFight = false);

/// <summary>The outcome of a step. <see cref="Now"/> is null only when the change is not allowed.</summary>
public sealed record HeroStepResult(HeroNow? Now, StepRefusal Refusal);

/// <summary>
/// Reads and changes a hero's state. Row-level security decides who may do either; a step holds the hero's row while the
/// rule checks the limit, so two presses at once both count and neither overwrites the other.
/// </summary>
public sealed partial class HeroStateRepository(
    IDbContextFactory<AppDbContext> dbf, IClassDataSource classes, TimeProvider time, ILiveAnnouncer? live = null,
    ILogger<HeroStateRepository>? logger = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    /// <summary>Null when the hero is hidden or gone.</summary>
    public async Task<HeroNowRead?> ReadAsync(long heroId, CancellationToken ct)
    {
        HeroInfo? hero;
        HeroState state;
        bool inFight;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            hero = await HeroAsync(db, heroId, ct);
            if (hero is null) return null;
            state = await db.HeroStates.AsNoTracking().FirstOrDefaultAsync(s => s.HeroId == heroId, ct)
                    ?? new HeroState { HeroId = heroId };
            inFight = await InFightAsync(db, heroId, ct);
        }

        var dice = await HitDiceAsync(hero, ct);
        return new HeroNowRead(HeroStateRules.Read(hero.Sheet, state, dice), inFight, hero.CampaignId);
    }

    /// <summary>Takes one step. A look-only session throws <c>LookOnlyException</c>.</summary>
    public async Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
    {
        // The books are asked before the row is locked, never while it is.
        IReadOnlyDictionary<string, int?> dice;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var hero = await HeroAsync(db, heroId, ct);
            if (hero is null) return new HeroStepResult(null, StepRefusal.NotAllowed);
            dice = await HitDiceAsync(hero, ct);
        }

        var result = new HeroStepResult(null, StepRefusal.NotAllowed);
        var written = await _write.RunInTransactionAsync(
            async db =>
            {
                // Set on every way through, so nothing is left of a try that lost its connection.
                result = new HeroStepResult(null, StepRefusal.NotAllowed);

                // Row-level security gives no row to lock to someone who may not change it.
                var rows = await db.HeroStates
                    .FromSql($"""SELECT * FROM "HeroStates" WHERE "HeroId" = {heroId} FOR UPDATE""")
                    .AsTracking().ToListAsync(ct);
                var row = rows.SingleOrDefault();
                var hero = row is null ? null : await HeroAsync(db, heroId, ct);
                if (row is null || hero is null) return Change.Nothing<long?>();

                if (step.ChangesHp && await InFightAsync(db, heroId, ct))
                {
                    result = new HeroStepResult(HeroStateRules.Read(hero.Sheet, row, dice), StepRefusal.InFight);
                    return Change.Nothing<long?>();
                }

                var (next, refusal) = HeroStateRules.Apply(hero.Sheet, row, step, dice);
                result = new HeroStepResult(HeroStateRules.Read(hero.Sheet, next, dice), refusal);
                if (refusal != StepRefusal.None) return Change.Nothing<long?>();

                row.CurrentHp = next.CurrentHp;
                row.TempHp = next.TempHp;
                row.UsedSlots = next.UsedSlots;
                row.UsedPactSlots = next.UsedPactSlots;
                row.SpentHitDice = next.SpentHitDice;
                row.Exhaustion = next.Exhaustion;
                db.ChangeTracker.DetectChanges();
                if (!db.ChangeTracker.HasChanges()) return Change.Nothing<long?>();

                row.UpdatedAt = time.GetUtcNow().UtcDateTime;
                await db.SaveChangesAsync(ct);
                return Change.Done(hero.CampaignId);
            },
            campaignId => campaignId is { } c
                ? [LiveSignal.Campaign(c, CampaignPart.Party, heroId)]
                : LiveSignal.None("a practice hero has no campaign to tell"),
            ct);

        return written is Refused or Conflict ? new HeroStepResult(null, StepRefusal.NotAllowed) : result;
    }

    private sealed record HeroInfo(long Id, long? CampaignId, DndVersion Edition, CharacterSheet Sheet);

    /// <summary>The hero with its newest sheet; null when the user cannot see it.</summary>
    private static async Task<HeroInfo?> HeroAsync(AppDbContext db, long heroId, CancellationToken ct)
    {
        var hero = await db.Heroes.AsNoTracking().FirstOrDefaultAsync(h => h.Id == heroId, ct);
        if (hero is null) return null;

        var edition = hero.CampaignId is { } campaignId
            ? await db.Campaigns.AsNoTracking().Where(c => c.Id == campaignId)
                .Select(c => (DndVersion?)c.Edition).FirstOrDefaultAsync(ct)
            : hero.PracticeEdition;
        var sheet = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id)
            .Select(s => s.Sheet).FirstOrDefaultAsync(ct);
        return new HeroInfo(hero.Id, hero.CampaignId, edition ?? DndVersion.Edition2014, sheet ?? new CharacterSheet());
    }

    private static Task<bool> InFightAsync(AppDbContext db, long heroId, CancellationToken ct) =>
        db.Database.SqlQuery<bool>($"""SELECT app_hero_in_fight({heroId}) AS "Value" """).SingleAsync(ct);

    /// <summary>The Hit Die of each of the hero's classes, from the class entry; null where the books give none.</summary>
    private async Task<IReadOnlyDictionary<string, int?>> HitDiceAsync(HeroInfo hero, CancellationToken ct)
    {
        var dice = new Dictionary<string, int?>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in hero.Sheet.Classes.Select(c => c.Class).Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            if (!dice.ContainsKey(name))
                dice[name] = await HitDieAsync(hero, name, ct);
        }

        return dice;
    }

    /// <summary>A search that is down makes the die unknown, so slots, hit points and exhaustion keep working.</summary>
    private async Task<int?> HitDieAsync(HeroInfo hero, string className, CancellationToken ct)
    {
        try
        {
            return (await classes.GetClassAsync(className, hero.Edition, ct))?.Fields.Hd?.Faces;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            if (logger is not null) LogHitDieUnknown(logger, hero.Id);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "A Hit Die of hero {HeroId} could not be looked up")]
    private static partial void LogHitDieUnknown(ILogger logger, long heroId);
}

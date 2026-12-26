using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>
/// A hero's state as read; <see cref="CampaignId"/> is null for a practice hero. In a fight the stored hit points are those
/// from before it; <see cref="HpFromFight"/> says that the ones here are the fight's own, and
/// <see cref="FightMaxHalved"/> that exhaustion halved the fight's maximum.
/// </summary>
public sealed record HeroNowRead(
    HeroNow Now, bool InFight, long? CampaignId, bool HpFromFight = false, HeroRestRead? Rest = null,
    bool FightMaxHalved = false, WeightBook? Weights = null);

/// <summary>The outcome of a step. <see cref="Now"/> is null only when the change is not allowed.</summary>
/// <param name="FightNotTold">The step is saved, but the running fight did not take the changed hit point maximum.</param>
/// <param name="Charge">What the last charge of an item did, when the step spent it.</param>
public sealed record HeroStepResult(
    HeroNow? Now, StepRefusal Refusal, bool FightNotTold = false, ChargeRoll? Charge = null);

/// <summary>
/// Reads and changes a hero's state. Row-level security decides who may do either; a step holds the hero's row while the
/// rule checks the limit, so two presses at once both count and neither overwrites the other.
/// </summary>
public sealed class HeroStateRepository(
    IDbContextFactory<AppDbContext> dbf, IClassDataSource classes, IFeatureUseSource uses, IRandomSource random,
    TimeProvider time, ILiveAnnouncer? live = null, ILogger<HeroStateRepository>? logger = null,
    IFightHeroMax? fights = null, IItemWeightSource? weights = null, IItemChargeSource? charges = null,
    IBastionBonusSource? bonuses = null, IBastionDataSource? bastions = null)
{
    private readonly CampaignWriter _write = new(dbf, live);
    private readonly IFightHeroMax? _fights = fights;

    /// <summary>Null when the hero is hidden or gone.</summary>
    public async Task<HeroNowRead?> ReadAsync(long heroId, CancellationToken ct)
    {
        HeroInfo? hero;
        HeroState state;
        bool inFight;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
            if (hero is null) return null;
            state = await HeroStateAccess.StateAsync(db, heroId, ct);
            inFight = await HeroStateAccess.InFightAsync(db, heroId, ct);
        }

        var books = await HeroStateAccess.BooksAsync(classes, uses, logger, hero, ct, charges, bonuses);
        ExtraDieChoice? extraDie;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            extraDie = await HeroStateAccess.ExtraDieAsync(db, hero, books.Uses, ct);
            if (books.Bonuses is not null && bastions is not null)
                books = books with { Facilities = await HeroStateAccess.BastionFacilitiesAsync(db, bastions, logger, hero, ct) };
        }
        var book = weights is null ? null : await weights.GetAsync(ct);
        return new HeroNowRead(HeroStateRules.Read(hero.Seen, state, books), inFight, hero.CampaignId,
            Rest: RestReads.Of(hero, state, books, inFight, new LongRestOptions(), extraDie), Weights: book);
    }

    /// <summary>Takes one step. A look-only session throws <c>LookOnlyException</c>.</summary>
    public async Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct)
    {
        // The books are asked before the row is locked, never while it is.
        HeroBooks books;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
            if (hero is null) return new HeroStepResult(null, StepRefusal.NotAllowed);
            books = await HeroStateAccess.BooksAsync(classes, uses, logger, hero, ct, charges, bonuses);
        }

        var result = new HeroStepResult(null, StepRefusal.NotAllowed);
        (long CampaignId, HeroMaxChange Change)? follow = null; // the running fight's part of the step
        var written = await _write.RunInTransactionAsync(
            async db =>
            {
                // Set on every way through, so nothing is left of a try that lost its connection.
                result = new HeroStepResult(null, StepRefusal.NotAllowed);
                follow = null;

                var row = await HeroStateAccess.LockAsync(db, heroId, ct);
                // A dead hero's row can't be locked by anyone, so the hero is read either way.
                var hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
                if (hero is { Standing: HeroStanding.Dead })
                {
                    var stored = await HeroStateAccess.StateAsync(db, heroId, ct);
                    result = new HeroStepResult(HeroStateRules.Read(hero.Seen, stored, books), StepRefusal.Dead);
                    return Change.Nothing<long?>();
                }

                if (row is null || hero is null) return Change.Nothing<long?>();

                if (step.WaitsForFight && await HeroStateAccess.InFightAsync(db, heroId, ct))
                {
                    result = new HeroStepResult(HeroStateRules.Read(hero.Seen, row, books), StepRefusal.InFight);
                    return Change.Nothing<long?>();
                }

                // The row is the hero's owner's to change too, but a boon is the DMs' to take away.
                if (step is HeroStep.DropBoon && !await HeroStateAccess.RunsHeroAsync(db, hero.CampaignId, ct))
                {
                    result = new HeroStepResult(HeroStateRules.Read(hero.Seen, row, books), StepRefusal.NotAllowed);
                    return Change.Nothing<long?>();
                }

                // Dice are the server's, rolled while the row is held, so two presses never both roll for one thing.
                var taken = step switch
                {
                    HeroStep.StartWait wait => wait with
                    {
                        Rests = Roll(FeatureUseRules.WaitDice(hero.Sheet, books.Uses, wait.Key)),
                    },
                    HeroStep.SpendCharge spend => ItemChargeRules.WithDice(
                        hero.Sheet, row, books, spend, size => random.Next(1, size + 1)),
                    _ => step,
                };
                var (next, refusal) = HeroStateRules.Apply(hero.Sheet, row, taken, books);
                // Read before the save, which changes the row.
                var charge = refusal == StepRefusal.None && taken is HeroStep.SpendCharge last
                    ? ItemChargeRules.LastRoll(hero.Sheet, row, books, last)
                    : null;
                result = new HeroStepResult(
                    HeroStateRules.Read(hero.Seen, next, books), refusal, Charge: charge);
                if (refusal != StepRefusal.None) return Change.Nothing<long?>();

                var saved = await HeroStateAccess.SaveAsync(db, row, next, time, ct);

                // Told also when nothing changed: the fight may have missed an earlier step, and following twice is harmless.
                if (step is HeroStep.RaiseExhaustion or HeroStep.LowerExhaustion or HeroStep.SetExhaustion
                    && hero.CampaignId is { } campaign && await HeroStateAccess.InFightAsync(db, heroId, ct))
                {
                    // The time was set under the row's lock, so it gives the order of two steps.
                    var halved = ExhaustionRules.HalvesMaxHp(hero.Edition, next.Exhaustion);
                    follow = (campaign, new HeroMaxChange(halved, row.UpdatedAt));
                }

                return saved ? Change.Done(hero.CampaignId) : Change.Nothing<long?>();
            },
            campaignId => campaignId is { } c
                ? [LiveSignal.Campaign(c, CampaignPart.Party, heroId)]
                : LiveSignal.None("a practice hero has no campaign to tell"),
            ct);

        if (written is Refused or Conflict) return new HeroStepResult(null, StepRefusal.NotAllowed);
        if (follow is { } f && _fights is not null && !await _fights.FollowAsync(f.CampaignId, heroId, f.Change))
            return result with { FightNotTold = true };
        return result;
    }

    /// <summary>The long rests a wait lasts, rolled here; 0 for a wait without dice.</summary>
    private int Roll((int Count, int Size)? dice) =>
        dice is { } d ? Enumerable.Range(0, d.Count).Sum(_ => random.Next(1, d.Size + 1)) : 0;
}
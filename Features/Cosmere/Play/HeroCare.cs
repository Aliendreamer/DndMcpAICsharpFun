using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>What the player chose as an injury's effect: a row of the book's suggestions, the roll of its die, or own words.</summary>
/// <param name="Suggestion">The place in the handbook's list.</param>
public sealed record EffectChoice(int? Suggestion = null, bool Roll = false, string? Own = null);

/// <summary>
/// Conditions, injuries and rests of Cosmere heroes. Whoever may change a hero's health may do these: its owner, and the
/// Owner and Co-DMs of its campaign, as the database decides. Dice are rolled here, and what is saved follows from what is
/// stored at that moment.
/// </summary>
public sealed class HeroCare(CosmereHeroes books, CosmereHeroRepository heroes, IRandomSource random)
{
    public const int LongestEffect = 100;
    public const string InjuryLabel = "Injury roll";
    public const string NoSuchCondition = "This condition isn't in the book.";
    public const string NoSuchInjury = "This injury isn't there any more.";
    public const string NoEffect = "Choose an effect, or write your own.";
    public const string TooManyInjuries = "The hero has too many injuries. Remove a healed one first.";
    public const string NoDie = "The book's recovery die of this hero isn't known.";
    public const string RestIsOpen = "The recovery die is rolled already. Give it out and finish the rest.";
    public const string NoRest = "There is no short rest to finish.";
    public const string TooMuch = "That is more than the recovery die gave.";
    public const string Changed = "The hero changed meanwhile. Look at it and press again.";
    public const string NobodyRests = "Nobody rests.";
    public const string CantHelp = "This hero can't help: it has to be another active hero of the campaign.";

    public const string HelperRests = "This hero has rolled for its own rest, so it can't help.";
    public const string InjuredMeanwhile = "An injury was rolled meanwhile. Look at the injuries before you roll another.";
    public const string EffectIsChosen = "This injury has its effect already.";

    /// <summary>With the campaign's id, the advisory lock of its short rest rolls.</summary>
    private const int RestLock = 7009;

    private sealed record Patient(CosmereHero Hero, HeroRulebook Book, WorkedSheet Worked)
    {
        public PlayRules Rules => Book.Rules.Play;
    }

    /// <summary>Either what is saved, or why nothing is.</summary>
    private sealed record Step(HeroValues? After, string? Problem = null, PlayEntry? Entry = null);

    public Task<HeroSaved> GiveAsync(long userId, long heroId, string condition, int amount, string? note, CancellationToken ct) =>
        OneAsync(userId, heroId, (p, now) =>
            p.Book.Records.GetValueOrDefault(condition)?.Kind != HeroRecords.Condition || note?.Trim().Length > AilmentRules.LongestNote
                ? new(null, NoSuchCondition)
                : new(now.Values with { Play = AilmentRules.Give(now.Values.Play, p.Rules, condition, amount, note) }), ct);

    public Task<HeroSaved> TakeAsync(long userId, long heroId, string condition, int amount, CancellationToken ct) =>
        OneAsync(userId, heroId, (p, now) =>
            new(now.Values with { Play = AilmentRules.Take(now.Values.Play, p.Rules, condition, amount) }), ct);

    /// <summary>Rolls an injury and gives it to the hero; its effect is chosen afterwards.</summary>
    /// <param name="newest">The newest injury the page showed, so the player and the DM don't roll the same one twice.</param>
    public async Task<(HeroSaved Saved, InjuryRoll? Roll)> InjureAsync(long userId, long heroId, Guid? newest, CancellationToken ct)
    {
        InjuryRoll? roll = null;
        var saved = await OneAsync(userId, heroId, (p, now) =>
        {
            var play = now.Values.Play;
            if (play.Injuries.LastOrDefault()?.Id != newest) return new(null, InjuredMeanwhile);
            var hurt = AilmentRules.Injuries(play, now.Day);
            // The healed ones stay as long as there is room, since a day set back brings them back.
            if (hurt.Count >= AilmentRules.MostInjuries) return new(null, TooManyInjuries);
            var kept = play.Injuries.Count >= AilmentRules.MostInjuries ? hurt : play.Injuries;
            var made = InjuryRolls.Roll(p.Rules.Injuries, hurt.Count, InjuryRolls.WornDeflect(p.Hero.Version.Sheet, p.Book), random);
            roll = made;
            var payload = new RollLogPayload(
                "d20", made.Text, made.Total, [], [], nameof(RollMode.Normal), p.Hero.Hero.Name, InjuryLabel, HeroId: heroId);
            return new(
                now.Values with { Play = play with { Injuries = [.. kept, new(Guid.NewGuid(), made.Row.Id, now.Day, made.Days)] } }, null,
                new(CampaignLogKind.Roll, InjuryLabel, JsonSerializer.Serialize(payload)));
        }, ct);
        return (saved, saved.Problems.Count == 0 ? roll : null);
    }

    public Task<HeroSaved> ChooseEffectAsync(long userId, long heroId, Guid injury, EffectChoice choice, CancellationToken ct) =>
        OneAsync(userId, heroId, (p, now) =>
        {
            var play = now.Values.Play;
            if (play.Injuries.FirstOrDefault(i => i.Id == injury) is not { } chosen) return new(null, NoSuchInjury);
            if (chosen.Effect is not null) return new(null, EffectIsChosen);
            var effects = p.Rules.Injuries.Effects;
            InjuryEffect? effect = null;
            if (choice.Roll)
            {
                var face = random.Next(1, p.Rules.Injuries.EffectDie + 1);
                effect = effects.FirstOrDefault(e => e.From <= face && face <= e.To);
            }
            else if (choice.Suggestion is { } place)
            {
                effect = effects.ElementAtOrDefault(place);
            }

            var name = effect?.Name ?? choice.Own?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > LongestEffect) return new(null, NoEffect);
            return new(now.Values with
            {
                Play = play with
                {
                    Injuries =
                    [
                        .. play.Injuries.Select(i => i.Id != injury ? i
                            : i with { Effect = name, Condition = effect?.Condition, Amount = effect?.Amount ?? 0 }),
                    ],
                },
            });
        }, ct);

    /// <summary>Takes an injury away, healed by something else or a mistake.</summary>
    public Task<HeroSaved> HealAsync(long userId, long heroId, Guid injury, CancellationToken ct) =>
        OneAsync(userId, heroId, (_, now) => now.Values.Play.Injuries.All(i => i.Id != injury)
            ? new(null, NoSuchInjury)
            : new(now.Values with
            {
                Play = now.Values.Play with { Injuries = [.. now.Values.Play.Injuries.Where(i => i.Id != injury)] },
            }), ct);

    /// <summary>Begins a short rest: the recovery die is rolled once and kept until it is given out.</summary>
    /// <param name="helperId">Another active hero of the campaign, whose skill is added.</param>
    public async Task<HeroSaved> RollRestAsync(long userId, long heroId, long? helperId, CancellationToken ct)
    {
        var (helper, refusal) = await HelperAsync(heroId, helperId, ct);
        if (refusal is not null) return new([refusal]);
        var saved = await OneAsync(userId, heroId, (p, now) => Roll(p, now, helper), ct,
            OneRestAtATime([heroId], helperId, why => refusal = why, ct));
        return refusal is null ? saved : new([refusal]);
    }

    /// <summary>
    /// Holds the campaign's short rest rolls one at a time, then asks again who helps and who rests: two presses at once
    /// would each see the other's hero free. A player may not lock another player's hero, so the campaign is locked.
    /// </summary>
    private Func<AppDbContext, long, Task<bool>> OneRestAtATime(
        IReadOnlyCollection<long> resting, long? helperId, Action<string> refuse, CancellationToken ct) => async (db, campaign) =>
    {
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({RestLock}, {(int)campaign})", ct);
        var refusal = (await HelperAsync(resting.First(), helperId, ct)).Refusal ?? await HelpingAsync(resting, ct);
        if (refusal is null) return true;
        refuse(refusal);
        return false;
    };

    private Step Roll(Patient p, PlayNow now, RestHelper? helper) =>
        now.Values.Play.Rest is not null ? new(null, RestIsOpen)
        : CosmereRestRules.RecoveryDie(p.Worked) is not { } size ? new(null, NoDie)
        : new(now.Values with { Play = now.Values.Play with { Rest = CosmereRestRules.Roll(size, helper, random) } });

    /// <summary>Whether the hero helps with a short rest of one of these that is still open. A dead hero's rest can't
    /// be finished, so it keeps nobody busy; a former hero still rests.</summary>
    public static bool Helps(CosmereHero hero, IEnumerable<CosmereHero> party) =>
        party.Any(h => h.Hero.Standing != HeroStanding.Dead && h.State.Play.Rest?.HelperId == hero.Hero.Id);

    /// <summary>The refusal when one of these heroes helps another one's rest, which is still open: it recovers nothing itself.</summary>
    private async Task<string?> HelpingAsync(IReadOnlyCollection<long> heroIds, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroIds.First(), ct) is not { Hero.CampaignId: { } campaign }) return null;
        var party = await heroes.InCampaignAsync(campaign, ct);
        return party.FirstOrDefault(h => heroIds.Contains(h.Hero.Id) && Helps(h, party)) is { } helping
            ? $"{helping.Hero.Name} helps with a short rest that is still open, so {helping.Hero.Name} doesn't roll."
            : null;
    }

    /// <summary>Rolls the recovery die of several heroes of one campaign, all or nobody. Who rolled already keeps that roll,
    /// and the helper doesn't roll.</summary>
    public async Task<HeroSaved> RollPartyAsync(long userId, IReadOnlyCollection<long> heroIds, long? helperId, CancellationToken ct)
    {
        List<long> ids = [.. heroIds.Where(id => id != helperId).Distinct().Order()];
        if (ids.Count == 0) return new([NobodyRests]);
        var (helper, refusal) = await HelperAsync(ids[0], helperId, ct);
        if (refusal is not null) return new([refusal]);
        var (resting, unread) = await PatientsAsync(ids, ct);
        if (unread is not null) return new([unread]);

        string? problem = null;
        var saved = await heroes.PlayAsync(userId, ids, now =>
        {
            var after = new Dictionary<long, HeroValues>();
            problem = RestIsOpen; // unless someone still has to roll
            foreach (var p in resting.Where(p => now[p.Hero.Hero.Id].Values.Play.Rest is null))
            {
                var step = Roll(p, now[p.Hero.Hero.Id], helper);
                if (step.After is not { } values)
                {
                    problem = $"{p.Hero.Hero.Name}: {step.Problem}";
                    return null;
                }

                after[p.Hero.Hero.Id] = values;
            }

            if (after.Count == 0) return null;
            problem = null;
            return new(after);
        }, ct, OneRestAtATime(ids, helperId, why => problem = why, ct));
        return saved ? HeroSaved.Done : new([problem ?? HeroDesk.Gone]);
    }

    /// <summary>Gives the rolled number out to health and focus and ends the short rest.</summary>
    public Task<HeroSaved> FinishRestAsync(long userId, long heroId, int health, int focus, CancellationToken ct) =>
        OneAsync(userId, heroId, (p, now) =>
            now.Values.Play.Rest is null ? new(null, NoRest)
            : CosmereRestRules.Finish(now.Values, p.Worked, health, focus) is not { } result ? new(null, TooMuch)
            : new(result.After, null, Entry(RestKind.Short, [(p, result.Gain)])), ct);

    /// <summary>A long rest of one hero, or of several of one campaign: all of them or nobody.</summary>
    /// <param name="shown">Each hero's stamp as the page showed it, so a second press doesn't rest twice.</param>
    public async Task<HeroSaved> LongRestAsync(long userId, IReadOnlyDictionary<long, DateTime> shown, CancellationToken ct)
    {
        if (shown.Count == 0) return new([NobodyRests]);
        var (resting, unread) = await PatientsAsync(shown.Keys, ct);
        if (unread is not null) return new([unread]);

        string? problem = null;
        var saved = await heroes.PlayAsync(userId, [.. shown.Keys], now =>
        {
            problem = now.Any(n => n.Value.UpdatedAt != shown[n.Key]) ? Changed : null;
            if (problem is not null) return null;
            var results = resting.ToDictionary(p => p.Hero.Hero.Id, p => CosmereRestRules.Long(now[p.Hero.Hero.Id].Values, p.Worked, p.Rules));
            return new(
                results.ToDictionary(r => r.Key, r => r.Value.After),
                Entry(RestKind.Long, [.. resting.Select(p => (p, results[p.Hero.Hero.Id].Gain))]));
        }, ct);
        return saved ? HeroSaved.Done : new([problem ?? HeroDesk.Gone]);
    }

    /// <summary>What a long rest would give the hero now.</summary>
    public static RestGain Preview(CosmereHero hero, HeroRulebook book) => CosmereRestRules.Long(
        new(hero.State.Health, hero.State.Focus, hero.State.Investiture, hero.State.Money) { Play = hero.State.Play },
        CosmereSheetRules.Work(hero.Version.Sheet, book), book.Rules.Play).Gain;

    private static PlayEntry Entry(RestKind kind, IReadOnlyList<(Patient Hero, RestGain Gain)> rested) => new(
        CampaignLogKind.Rest, RestLog.Title(kind),
        RestLog.Write(new RestLogPayload(kind, [.. rested.Select(r => new RestLogHero(r.Hero.Hero.Hero.Id, r.Hero.Hero.Hero.Name, null, r.Gain))])));

    private async Task<(RestHelper? Helper, string? Refusal)> HelperAsync(long heroId, long? helperId, CancellationToken ct)
    {
        if (helperId is not { } id) return (null, null);
        if (id == heroId || await heroes.GetAsync(heroId, ct) is not { Hero.CampaignId: { } campaign }) return (null, CantHelp);
        var (helper, refusal) = await PatientAsync(id, ct);
        if (helper is null) return (null, refusal);
        if (helper.Hero.State.Play.Rest is not null) return (null, HelperRests);
        return helper.Hero.Hero.CampaignId != campaign || helper.Hero.Hero.Standing != HeroStanding.Active
            ? (null, CantHelp)
            : (new(id, helper.Hero.Hero.Name, helper.Worked.Skills.FirstOrDefault(s => s.Name == helper.Rules.HelpSkill)?.Modifier ?? 0), null);
    }

    private async Task<(Patient? Patient, string? Refusal)> PatientAsync(long heroId, CancellationToken ct)
    {
        if (await heroes.GetAsync(heroId, ct) is not { } hero) return (null, HeroDesk.Gone);
        if (hero.Version.Sheet.Unreadable) return (null, HeroDesk.Unreadable);
        return await books.RulebookAsync(hero.Hero.World!.Value, ct) is { } book
            ? (new(hero, book, CosmereSheetRules.Work(hero.Version.Sheet, book)), null)
            : (null, CosmereHeroes.NoBook);
    }

    /// <summary>All of them, or why one of them can't be read.</summary>
    private async Task<(IReadOnlyList<Patient> Patients, string? Refusal)> PatientsAsync(IEnumerable<long> heroIds, CancellationToken ct)
    {
        var patients = new List<Patient>();
        foreach (var id in heroIds)
        {
            var (patient, refusal) = await PatientAsync(id, ct);
            if (patient is null) return ([], refusal);
            patients.Add(patient);
        }

        return (patients, null);
    }

    private async Task<HeroSaved> OneAsync(
        long userId, long heroId, Func<Patient, PlayNow, Step> step, CancellationToken ct, Func<AppDbContext, long, Task<bool>>? may = null)
    {
        var (patient, refusal) = await PatientAsync(heroId, ct);
        if (patient is null) return new([refusal!]);
        string? problem = null;
        var saved = await heroes.PlayAsync(userId, [heroId], now =>
        {
            var next = step(patient, now[heroId]);
            problem = next.Problem;
            return next.After is { } after ? new(new Dictionary<long, HeroValues> { [heroId] = after }, next.Entry) : null;
        }, ct, may);
        return saved ? HeroSaved.Done : new([problem ?? HeroDesk.Gone]);
    }
}
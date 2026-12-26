using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// The result of building an encounter toward a target <see cref="Difficulty"/>: the shared
/// Assessor's rating of the final monster set, whether the target band was actually reached,
/// — when it wasn't — an explanatory <see cref="Note"/>, and the resolved <see cref="PartyLevels"/>
/// actually used for the build (so callers that only pass a campaignId/heroes can still surface
/// the concrete levels, e.g. in a campaign-log payload).
/// </summary>
public sealed record BuiltEncounter(
    EncounterAssessment Assessment,
    bool FullyMatched,
    string? Note,
    IReadOnlyList<int> PartyLevels,
    [property: System.Text.Json.Serialization.JsonIgnore] string? Environment = null)
{
    /// <summary><see cref="Note"/> with the edition's own band names, for the page. The tools answer with
    /// <see cref="Note"/>, so this one is never serialized.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ShownNote { get; init; }
}

/// <summary>
/// Builds an encounter toward a target difficulty band by greedily adding monster candidates and
/// re-rating the running set with the shared <see cref="EncounterAssessor"/> after every addition,
/// so a build can never disagree with what <see cref="EncounterAssessor.Assess"/> would report for
/// the very same monster list. Re-assessing after each addition also folds the 2014 monster-count
/// multiplier (which can jump the assessed band the moment a new monster is added) into the
/// stopping condition itself, instead of requiring the caller to reason about it separately.
/// A 2024 budget is a maximum: there the build goes on while the total stays within the target's budget.
/// </summary>
public sealed class EncounterGenerator(
    IEncounterMonsterSource source, EncounterAssessor assessor, Features.Dice.IRandomSource? random = null)
{
    private readonly Features.Dice.IRandomSource _random = random ?? new Features.Dice.CryptoRandomSource();

    /// <summary>An environment needs this many fitting candidates before it is picked automatically.</summary>
    private const int MinCandidatesForAutoEnvironment = 3;

    private static bool IsAutoEnvironmentEligible(string env) =>
        !env.Equals("underwater", StringComparison.OrdinalIgnoreCase)
        && !env.StartsWith("planar", StringComparison.OrdinalIgnoreCase);

    private static bool Lists(MonsterRef m, string env) =>
        m.Environments?.Any(e => e.Equals(env, StringComparison.OrdinalIgnoreCase)) == true;

    private List<T> Shuffled<T>(IEnumerable<T> items)
    {
        var list = items.ToList();
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = _random.Next(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }

    /// <summary>Hard cap on monsters in a generated encounter — bounds the greedy loop.</summary>
    private const int MaxMonsters = 15;

    /// <summary>How many candidates to request from the source per build.</summary>
    private const int CandidateLimit = 50;

    /// <summary>With variety every monster that fits is fetched and shuffled, then cut back to
    /// <see cref="CandidateLimit"/>: cut before the shuffle, the same first ones would come up every time.</summary>
    private const int WholePool = int.MaxValue;

    /// <summary>
    /// Builds an encounter for <paramref name="partyLevels"/> toward <paramref name="target"/>.
    /// </summary>
    /// <param name="crLte">Optional CR upper bound for candidates; derived from the target
    /// difficulty band's own XP budget when omitted (see the derivation comment in the body).</param>
    /// <param name="crGte">Optional CR lower bound for candidates; a fixed low floor when omitted.</param>
    public async Task<BuiltEncounter> BuildAsync(
        IReadOnlyList<int> partyLevels,
        Difficulty target,
        DndVersion ed,
        string? theme,
        double? crLte,
        double? crGte,
        CancellationToken ct,
        string? environment = null,
        bool variety = false)
    {
        ArgumentNullException.ThrowIfNull(partyLevels);
        if (partyLevels.Count == 0)
        {
            throw new ArgumentException("Party must have at least one member.", nameof(partyLevels));
        }

        // 2024 has no Deadly band — EncounterMath.Classify never returns Difficulty.Deadly for
        // Edition2024, its top band is Hard. Left unclamped, a Deadly target under 2024 is
        // unsatisfiable: the greedy loop below would never see current.Difficulty == target and
        // would run all the way to MaxMonsters/candidate exhaustion, returning a misleading
        // "only N candidates" scarcity note instead of the true best-effort Hard result. Clamping
        // here targets the real top 2024 band; 2014 (which does have Deadly) is untouched.
        var effectiveTarget = ed == DndVersion.Edition2024 && target == Difficulty.Deadly
            ? Difficulty.Hard
            : target;

        // Default per-monster CR ceiling: when the caller doesn't pin one down, derive it from
        // the TARGET band's own total-party XP budget rather than from the party's average level.
        // The old avg-level cap (Math.Max(1, avgLevel)) excludes the single strong monster that
        // would naturally fill a Hard/Deadly encounter for a high-level party — a solo boss's
        // 2014 monster-count multiplier is 1.0, so its raw XP is its adjusted XP — so the build
        // silently fell back to a lower band instead of reaching the one requested. Picking the
        // highest CR whose EncounterMath.CrToXp does not exceed the target band's budget lets one
        // monster nearly fill the band without blowing past it (the greedy loop below still adds
        // more if one monster undershoots, and the overshoot guard still prevents exceeding the
        // target when there IS a band above it to overshoot into).
        // effectiveCrGte keeps a fixed, low floor (CR 1/8) rather than one scaled to party level:
        // low enough that low-target bands (built from several weak monsters) aren't starved of
        // candidates, but above CR 0 so the pool isn't dominated by zero-XP fodder.
        var budget = EncounterMath.PartyBudget(partyLevels, ed);
        var bandIndex = Math.Clamp((int)effectiveTarget - 1, 0, budget.Length - 1);
        var effectiveCrLte = crLte ?? EncounterMath.HighestCrAtOrBelowXp(budget[bandIndex]);
        var effectiveCrGte = crGte ?? 0.125;

        // A 2024 budget is a maximum the total must not pass; 2014 bands have no upper end of their own.
        int? maxXp = ed == DndVersion.Edition2024 ? budget[bandIndex] : null;

        // Each bound above falls back to its OWN independent default, so a caller who pins down
        // only one of crLte/crGte can end up with an inverted range once the other bound
        // defaults: e.g. a low-level party at a low difficulty derives a low default crLte, and
        // an explicit high crGte (the MCP tool's minCr) then exceeds it. Passed straight to the
        // source, that inverted range silently returns zero candidates and produces a confusing
        // "0 candidate(s) in CR [gte, lte]" note instead of honoring the caller's explicit bound.
        // Policy: if BOTH bounds were caller-supplied and are still inverted, that is invalid
        // caller input — fail loudly rather than degrade silently. If only ONE bound was
        // caller-supplied, widen/lower the DEFAULTED bound to meet it, so the explicit bound is
        // always honored (this can also fire when both bounds defaulted to an inverted pair —
        // e.g. an extremely small budget — in which case the floor is lowered to match).
        if (effectiveCrGte > effectiveCrLte)
        {
            if (crGte is not null && crLte is not null)
            {
                throw new ArgumentException("minCr cannot exceed maxCr.", nameof(crGte));
            }

            if (crGte is not null)
            {
                effectiveCrLte = effectiveCrGte;
            }
            else
            {
                effectiveCrGte = effectiveCrLte;
            }
        }

        // The environment is passed to the source so it filters before its own cut.
        var askedEnvironment = string.IsNullOrWhiteSpace(environment) ? null : environment.Trim();
        var fetchLimit = variety ? WholePool : CandidateLimit;
        IReadOnlyList<MonsterRef> candidates = await source.FindAsync(
            ed, effectiveCrGte, effectiveCrLte, theme, srdOnly: false, fetchLimit, ct, askedEnvironment);

        // Variety: shuffled per build so a rebuild (Reroll) differs; the greedy fit below is order-sensitive only on ties.
        if (variety)
            candidates = Shuffled(candidates);

        // One terrain per encounter: the asked environment, else (variety only) a shared one picked at random.
        string? usedEnvironment = null;
        var hasTheme = !string.IsNullOrWhiteSpace(theme);
        if (askedEnvironment is not null)
        {
            usedEnvironment = askedEnvironment;
            candidates = [.. candidates.Where(c => Lists(c, usedEnvironment))];

            if (candidates.Count == 0)
            {
                return new BuiltEncounter(
                    assessor.Assess(partyLevels, [], ed),
                    FullyMatched: false,
                    hasTheme
                        ? $"No monsters match \"{theme!.Trim()}\" in the {usedEnvironment} environment at this level."
                        : $"No monsters live in the {usedEnvironment} environment at this level.",
                    partyLevels,
                    usedEnvironment);
            }
        }
        else if (variety && candidates.Count > 0)
        {
            usedEnvironment = PickEnvironment(candidates, partyLevels, effectiveTarget, maxXp, ed);
            if (usedEnvironment is not null)
                candidates = [.. candidates.Where(c => Lists(c, usedEnvironment))];
        }

        if (candidates.Count > CandidateLimit)
            candidates = [.. candidates.Take(CandidateLimit)];

        if (hasTheme && candidates.Count == 0)
        {
            return new BuiltEncounter(
                assessor.Assess(partyLevels, [], ed),
                FullyMatched: false,
                $"No monsters match \"{theme!.Trim()}\" at this level.",
                partyLevels);
        }

        var build = Greedy(candidates, partyLevels, effectiveTarget, maxXp, ed, int.MaxValue);

        // A 2024 budget is a maximum, so the strongest first pick can leave no room to get into the target band
        // although smaller monsters would fill it. Then the weaker first picks are tried too.
        if (maxXp is not null && build.Assessment.Difficulty != effectiveTarget)
        {
            foreach (var anchorCap in candidates.Select(c => c.Xp).Distinct().OrderDescending())
            {
                var retry = Greedy(candidates, partyLevels, effectiveTarget, maxXp, ed, anchorCap);
                if (retry.Assessment.Difficulty == effectiveTarget)
                {
                    build = retry;
                    break;
                }

                if (retry.Assessment.TotalMonsterXp > build.Assessment.TotalMonsterXp)
                    build = retry;
            }
        }

        var (current, overshootBlocked, overshootBand) = build;
        var count = current.Monsters.Count;
        var fullyMatched = current.Difficulty == effectiveTarget;
        string? NoteWith(Func<Difficulty, string> name) => fullyMatched
            ? null
            : overshootBlocked
                ? (maxXp is not null && overshootBand <= effectiveTarget
                      ? $"Couldn't reach {name(effectiveTarget)} without going over the budget of {maxXp} XP; "
                      : $"Couldn't reach {name(effectiveTarget)} without overshooting to {(overshootBand is { } band ? name(band) : "")}; ") +
                  $"best achievable is {name(current.Difficulty)} with {count} monster(s)."
                : $"Only {candidates.Count} candidate(s) in CR [{effectiveCrGte:0.###}, {effectiveCrLte:0.###}]; " +
                  $"best achievable is {name(current.Difficulty)} with {count} monster(s).";

        return new BuiltEncounter(current, fullyMatched, NoteWith(d => d.ToString()), partyLevels, usedEnvironment)
        {
            ShownNote = NoteWith(d => DifficultyNames.Of(d, ed)),
        };
    }

    /// <summary>One greedy build. <paramref name="overshootBlocked"/> and <paramref name="OvershootBand"/> say why it
    /// stopped: every eligible candidate would overshoot (with the lowest band one would reach), or not (the pool was
    /// empty or the cap was hit).</summary>
    private sealed record Build(EncounterAssessment Assessment, bool OvershootBlocked, Difficulty? OvershootBand);

    /// <summary>A rating past the target band or, in 2024, XP over the target's budget (<paramref name="maxXp"/>).</summary>
    private static bool Overshoots(EncounterAssessment a, Difficulty target, int? maxXp) =>
        a.Difficulty > target || a.TotalMonsterXp > maxXp;

    /// <summary>
    /// Bounded greedy with re-selection (no candidate is removed, so the same monster can be picked multiple times →
    /// quantity). The loop runs at most <see cref="MaxMonsters"/> times because each iteration either adds exactly one
    /// monster or breaks. 2014 stops on reaching the target band; 2024 (<paramref name="maxXp"/> set) keeps spending
    /// the budget while anything fits. Anchor-then-fill shape: the first pick is the single highest-XP candidate that
    /// does not overshoot (the boss), at most <paramref name="anchorCap"/> XP; after that the eligible pool narrows to
    /// candidates strictly cheaper than the anchor (the minions), falling back to the full pool when nothing is cheaper
    /// so a same-CR pool still stacks into a uniform swarm.
    /// </summary>
    private Build Greedy(
        IReadOnlyList<MonsterRef> candidates, IReadOnlyList<int> partyLevels, Difficulty target, int? maxXp,
        DndVersion ed, int anchorCap)
    {
        var selected = new List<MonsterRef>();
        var current = assessor.Assess(partyLevels, selected, ed);

        // The XP of the first successful pick. Until it is set, the anchor is still being chosen.
        int? anchorXp = null;
        var overshootBlocked = false;
        Difficulty? overshootBand = null;

        while ((maxXp is not null || current.Difficulty != target) && selected.Count < MaxMonsters)
        {
            IEnumerable<MonsterRef> eligible = anchorXp is null
                ? candidates.Where(c => c.Xp <= anchorCap)
                : candidates.Any(c => c.Xp < anchorXp.Value)
                    ? candidates.Where(c => c.Xp < anchorXp.Value)
                    : candidates;

            MonsterRef? bestCandidate = null;
            EncounterAssessment? bestAssessment = null;
            Difficulty? roundOvershootBand = null;

            foreach (var candidate in eligible)
            {
                var trial = new List<MonsterRef>(selected) { candidate };
                var trialAssessment = assessor.Assess(partyLevels, trial, ed);

                if (Overshoots(trialAssessment, target, maxXp))
                {
                    if (roundOvershootBand is null || trialAssessment.Difficulty < roundOvershootBand)
                    {
                        roundOvershootBand = trialAssessment.Difficulty;
                    }

                    continue;
                }

                if (bestAssessment is null || trialAssessment.AdjustedXp > bestAssessment.AdjustedXp)
                {
                    bestCandidate = candidate;
                    bestAssessment = trialAssessment;
                }
            }

            if (bestCandidate is null || bestAssessment is null)
            {
                // No monster could be added this round. If there were candidates at all, every one
                // would have overshot the target; if the pool was empty, this is scarcity.
                overshootBlocked = candidates.Count > 0;
                overshootBand = roundOvershootBand;
                break;
            }

            selected.Add(bestCandidate);
            anchorXp ??= bestCandidate.Xp; // the first successful pick becomes the anchor
            current = bestAssessment;
        }

        return new Build(current, overshootBlocked, overshootBand);
    }

    /// <summary>Picks, at random, an environment (never underwater or planar) that at least three candidates
    /// list and that fit the budget on their own; null when none qualifies.</summary>
    private string? PickEnvironment(
        IReadOnlyList<MonsterRef> candidates, IReadOnlyList<int> partyLevels, Difficulty target, int? maxXp, DndVersion ed)
    {
        var fitting = candidates
            .Where(c => !Overshoots(assessor.Assess(partyLevels, [c], ed), target, maxXp))
            .ToList();

        var qualifying = fitting
            .SelectMany(c => (c.Environments ?? []).Select(e => e.Trim().ToLowerInvariant()).Distinct())
            .Where(e => e.Length > 0 && IsAutoEnvironmentEligible(e))
            .GroupBy(e => e)
            .Where(g => g.Count() >= MinCandidatesForAutoEnvironment)
            .Select(g => g.Key)
            .Order(StringComparer.Ordinal)
            .ToList();

        return qualifying.Count == 0 ? null : qualifying[_random.Next(0, qualifying.Count)];
    }
}
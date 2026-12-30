using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="Marked">False for one that only opens the way to a marked one.</param>
/// <param name="Earliest">The level it could be had at if nothing else were marked.</param>
/// <param name="Waits">What no level gives: a goal, an Ideal, or a word of the GM.</param>
public sealed record PathTalent(CosmereRecord Record, bool Marked, int Earliest, IReadOnlyList<string> Waits);

/// <param name="Ranks">The skills and attributes to raise at this level, each with what it has then.</param>
public sealed record PathLevel(int Level, IReadOnlyDictionary<string, int> Ranks, IReadOnlyList<PathTalent> Talents);

/// <summary>The way to the marked talents.</summary>
/// <param name="Levels">The levels that do something for them, the next one first.</param>
/// <param name="Problems">What can't be had, or not together.</param>
/// <param name="After">The sheet at the end of the way, every goal on it reached.</param>
public sealed record BuildPlan(IReadOnlyList<PathLevel> Levels, IReadOnlyList<string> Problems, CosmereSheet After);

/// <summary>In which order a hero can get the talents its player marked. Pure: a proposal, and it takes nothing.</summary>
public static class BuildPath
{
    private sealed record Way(IReadOnlyList<PathLevel> Levels, IReadOnlyDictionary<string, IReadOnlyList<string>> Without, CosmereSheet After)
    {
        public bool Has(CosmereRecord talent) => !Without.ContainsKey(talent.Id);

        public int LevelOf(string talent) => Levels.First(l => l.Talents.Any(t => t.Record.Id == talent)).Level;
    }

    public static BuildPlan Of(CosmereSheet sheet, HeroRulebook book, int? era)
    {
        var now = new TalentRules(sheet, book, era);
        var marked = sheet.Marked.Distinct().Take(HeroEditRules.MostMarked).Select(id => book.Records.GetValueOrDefault(id)).OfType<CosmereRecord>()
            .Where(r => r.Kind == HeroRecords.Talent && !now.Judge(r).Taken).ToList();
        if (marked.Count == 0) return new([], [], sheet);

        var alone = marked.ToDictionary(m => m.Id, m => Walk(sheet, [m], book, era));
        var can = marked.Where(m => alone[m.Id].Has(m)).ToList();
        var way = Walk(sheet, can, book, era);
        var left = can.Where(m => !way.Has(m)).ToList();
        // What gets no place takes no rank from the others either.
        if (left.Count > 0) way = Walk(sheet, [.. can.Except(left)], book, era);

        List<string> problems = [.. marked.Except(can).Select(m => $"{m.Name} can't be had: {string.Join("; ", alone[m.Id].Without[m.Id])}.")];
        foreach (var one in left)
        {
            var against = can.Where(o => o != one && Walk(sheet, [o, one], book, era) is var both && !(both.Has(o) && both.Has(one))).ToList();
            if (against.Count == 0) problems.Add($"{one.Name} doesn't fit with the others.");
            problems.AddRange(against.Where(o => !left.Contains(o) || left.IndexOf(o) > left.IndexOf(one))
                .Select(o => $"{one.Name} and {o.Name} can't both be had."));
        }

        return new BuildPlan(
            [
                .. way.Levels.Select(l => l with
                {
                    Talents = [.. l.Talents.Select(t => t.Marked ? t with { Earliest = alone[t.Record.Id].LevelOf(t.Record.Id) } : t)],
                }),
            ],
            [.. problems.Distinct()], way.After);
    }

    // Level by level: a level's ranks and talents are used at that level or not at all, since none can be saved.
    private static Way Walk(CosmereSheet sheet, IReadOnlyList<CosmereRecord> goals, HeroRulebook book, int? era)
    {
        var now = new TalentRules(sheet, book, era);
        var wanted = goals.Select(g => g.Id).ToHashSet(StringComparer.Ordinal);
        var without = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        List<CosmereRecord> left = [];
        foreach (var goal in goals)
        {
            if (Chain(goal, left, wanted, now, book, []) is { } chain) left.AddRange(chain);
            else without[goal.Id] = now.Never(goal) is { Count: > 0 } never ? never : ["nothing this hero can take opens it"];
        }

        var powers = left.SelectMany(now.PowersFor).Distinct().ToList();
        var state = Storied(sheet, powers, book, era);
        List<PathLevel> levels = [];
        for (var level = sheet.Level + 1; left.Count > 0 && level <= HeroLevels.Last; level++)
        {
            var row = book.Levels[level];
            state = state with { Level = level };
            var bonus = SheetCheck.BonusAt(state, book, level).ToList();
            var (ranks, talents) = (row.RankOrTalent ? 0 : row.SkillRanks, row.Talents);
            var (either, points) = (row.RankOrTalent, row.AttributePoints);
            Dictionary<string, int> raised = [];
            List<PathTalent> taken = [];
            while (true)
            {
                var rules = new TalentRules(state, book, era);
                if (Raise(state, left, rules, ranks > 0 ? row.HighestRank : 0, points > 0, book) is var (what, to))
                {
                    raised[what] = to;
                    if (AttributeOf(what, book) is { } attribute)
                    {
                        state = state with { Attributes = More(state.Attributes, attribute) };
                        points--;
                    }
                    else
                    {
                        state = state with { SkillRanks = More(state.SkillRanks, what) };
                        ranks--;
                    }

                    continue;
                }

                var free = left.Where(t => rules.Judge(t).Free).ToList();
                // A bonus takes only some talents, so it is used first.
                var next = free.FirstOrDefault(t => bonus.Any(takes => takes(t)));
                if (next is not null) bonus.Remove(bonus.First(takes => takes(next)));
                else if (talents > 0 && free.Count > 0) (next, talents) = (free[0], talents - 1);

                if (next is not null)
                {
                    taken.Add(new PathTalent(next, wanted.Contains(next.Id), level, Waits(next, state, sheet, book, era)));
                    left.Remove(next);
                    state = Storied(state with { Talents = [.. state.Talents, new TakenTalent(next.Id, level)] }, powers, book, era);
                }
                else if (either && talents == row.Talents) (either, ranks, talents) = (false, row.SkillRanks, 0);
                else break;
            }

            if (raised.Count > 0 || taken.Count > 0) levels.Add(new PathLevel(level, raised, taken));
        }

        var end = new TalentRules(state, book, era);
        foreach (var talent in left)
            without[talent.Id] = end.Judge(talent).Missing is { Count: > 0 } missing ? missing : ["no level gives a talent for it"];
        // One that opens the way and gets no place closes it for the goal behind it, which is left over too.
        return new Way(levels, without, state);
    }

    // The talent with all that must be taken before it, in order; null when there is no way. Of several ways the one with
    // the fewest talents nobody asked for.
    private static List<CosmereRecord>? Chain(
        CosmereRecord talent, IReadOnlyList<CosmereRecord> have, IReadOnlySet<string> wanted, TalentRules now, HeroRulebook book, HashSet<string> open)
    {
        // One of the same name in another path counts as this one.
        if (have.Any(h => HeroRecords.Full(h.Name) == HeroRecords.Full(talent.Name)) || now.Judge(talent).Taken) return [];
        if (now.Never(talent).Count > 0 || now.Excluded(talent, have) || !open.Add(talent.Id)) return null;
        List<CosmereRecord> chain = [];
        foreach (var any in now.Before(talent))
        {
            var shortest = any.Select(id => Chain(book.Records[id], [.. have, .. chain], wanted, now, book, open)).OfType<List<CosmereRecord>>()
                .OrderBy(c => c.Count(t => !wanted.Contains(t.Id))).ThenBy(c => c.Count)
                // Several trees share names, and the hero may have only one of the powers.
                .ThenBy(c => c.Count == 0 || c[^1].Tree() == talent.Tree() ? 0 : 1).FirstOrDefault();
            if (shortest is null)
            {
                open.Remove(talent.Id);
                return null;
            }

            chain.AddRange(shortest);
        }

        open.Remove(talent.Id);
        return [.. chain, talent];
    }

    // One rank or point more in what the first talent still lacks and this level can give.
    private static (string What, int To)? Raise(
        CosmereSheet state, List<CosmereRecord> left, TalentRules rules, int highestRank, bool points, HeroRulebook book)
    {
        if (highestRank == 0 && !points) return null;
        var have = TalentRules.Scores(state, book);
        foreach (var any in left.SelectMany(rules.Ranks))
        {
            if (any.Any(n => have.GetValueOrDefault(n.Skill) >= n.Rank)) continue;
            var nearest = any.Where(n => have.ContainsKey(n.Skill)).OrderBy(n => n.Rank - have[n.Skill]).Select(n => n.Skill).FirstOrDefault();
            if (nearest is null) continue;
            var can = AttributeOf(nearest, book) is { } attribute
                ? points && state.Attributes.GetValueOrDefault(attribute) < SheetCheck.Highest(state, book, attribute)
                : have[nearest] < highestRank;
            if (can) return (nearest, have[nearest] + 1);
        }

        return null;
    }

    private static CosmereAttribute? AttributeOf(string name, HeroRulebook book) =>
        book.Skills.All(s => s.Name != name) && Enum.TryParse<CosmereAttribute>(name, true, out var attribute) ? attribute : null;

    private static Dictionary<T, int> More<T>(IReadOnlyDictionary<T, int> have, T what) where T : notnull =>
        new(have) { [what] = have.GetValueOrDefault(what) + 1 };

    // The sheet with every goal reached and every Ideal spoken; a power still to be chosen is one the plan needs.
    private static CosmereSheet Storied(CosmereSheet sheet, IReadOnlyList<string> needed, HeroRulebook book, int? era)
    {
        var full = sheet with { Ideals = book.Rules.Ideals.Count };
        var powers = full.Powers.Select(p => p.Name).ToList();
        foreach (var gain in CosmereSheetRules.Active(full, book.Rules).SelectMany(e => e.Powers ?? []))
        {
            var open = gain.Of.Where(p => !powers.Contains(p) && SheetCheck.InEra(book, p, era)).ToList();
            if (gain.Choose is not { } choose)
            {
                powers.AddRange(open);
                continue;
            }

            var chosen = powers.Count(gain.Of.Contains);
            powers.AddRange(open.Where(needed.Contains).Take(choose - chosen));
            // The goal of a power is reached only when there is one.
            if (!powers.Any(gain.Of.Contains)) powers.AddRange(open.Take(1));
        }

        return full with { Powers = [.. powers.Select(p => new CosmerePower(p, true))] };
    }

    private static IReadOnlyList<string> Waits(CosmereRecord talent, CosmereSheet state, CosmereSheet sheet, HeroRulebook book, int? era)
    {
        var judged = new TalentRules(state, book, era).Judge(talent);
        var ideal = Enumerable.Range(sheet.Ideals, Math.Max(0, state.Ideals - sheet.Ideals + 1))
            .First(i => i >= state.Ideals || new TalentRules(state with { Ideals = i }, book, era).Judge(talent).Free);
        return
        [
            .. ideal > sheet.Ideals ? [$"Ideal {ideal}"] : Array.Empty<string>(),
            .. new TalentRules(state with { Powers = sheet.Powers }, book, era).Judge(talent).Missing,
            .. judged.AskGm,
        ];
    }
}
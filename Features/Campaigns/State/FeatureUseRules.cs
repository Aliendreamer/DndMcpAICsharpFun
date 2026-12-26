using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>What the books say about one hero's limits, asked before its row is locked.</summary>
public sealed record HeroBooks(
    IReadOnlyDictionary<string, int?> HitDice, IReadOnlyList<FeatureUse> Uses, DndVersion Edition,
    ItemChargeBook? Items = null)
{
    /// <summary>What Bastions give, and the day of the hero's campaign it is measured by.</summary>
    public BastionBonusBook? Bonuses { get; init; }

    public int Day { get; init; } = 1;

    /// <summary>The names of the facilities of the hero's Bastions in its campaign; read for a rest only.</summary>
    public IReadOnlyList<string> Facilities { get; init; } = [];
}

/// <summary>A counter as the page shows it. <see cref="Max"/> null is unlimited. The key of an own counter is its id.
/// <see cref="WaitRests"/> long rests or <see cref="WaitDays"/> days keep it empty; <see cref="CanWait"/> says that the
/// book gives a special use that starts such a wait.</summary>
public sealed record HeroCounter(
    string Key, string Name, string Source, int Left, int? Max, UsesBack ShortRest, UsesBack LongRest, bool Own,
    int WaitRests = 0, int? WaitDays = null, bool CanWait = false);

/// <summary><see cref="WithoutCount"/> names the limited features whose number the books do not give.</summary>
public sealed record HeroFeatures(IReadOnlyList<HeroCounter> Counters, IReadOnlyList<string> WithoutCount);

/// <summary>
/// The rules of a hero's counters, pure: which entries of the book list hold for a sheet, how many uses each gives, and
/// what a step does. Maximums are worked out from the sheet each time; a stored number above one counts as the maximum.
/// </summary>
public static partial class FeatureUseRules
{
    public const int MaxOwnCounters = 20, MaxOwnName = 60, MaxOwnUses = 99;

    public static HeroFeatures Read(CharacterSheet sheet, HeroState state, IReadOnlyList<FeatureUse> uses)
    {
        var counters = Rules(sheet, uses).Select(rule =>
        {
            var spent = state.UsedFeatures.GetValueOrDefault(rule.Key) ?? new FeatureSpent(0);
            var days = spent.WaitDays ? rule.WaitDays : null;
            var waiting = spent.WaitRests > 0 || days is not null;
            var left = rule.Max is not { } max ? 0 : waiting ? 0 : max - Math.Clamp(spent.Used, 0, max);
            return new HeroCounter(
                rule.Key, rule.Name, rule.Source, left, rule.Max, rule.ShortRest, rule.LongRest, false,
                Math.Max(0, spent.WaitRests), days, !waiting && (rule.WaitDice is not null || rule.WaitDays is not null));
        }).ToList();

        counters.AddRange(state.OwnCounters.Select(own => new HeroCounter(
            own.Id, own.Name, "", own.Max - Math.Clamp(own.Used, 0, own.Max), own.Max, own.ShortRest, own.LongRest, true)));

        var unknown = Applicable(sheet, uses).Where(a => a.Use.Use.Kind == FeatureUseKind.Unknown)
            .Select(a => a.Use.Use.Feature).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return new HeroFeatures(counters, unknown);
    }

    /// <summary>The dice of the wait after a counter's special use; null when its wait is not rolled.</summary>
    public static (int Count, int Size)? WaitDice(CharacterSheet sheet, IReadOnlyList<FeatureUse> uses, string key) =>
        Dice(Rules(sheet, uses).FirstOrDefault(r => r.Key == key)?.WaitDice);

    internal static StepRefusal Apply(CharacterSheet sheet, HeroState next, HeroStep step, IReadOnlyList<FeatureUse> uses) =>
        step switch
        {
            HeroStep.SpendUse s => Spend(sheet, next, s.Key, s.Amount, uses),
            HeroStep.RestoreUse s => Restore(sheet, next, s.Key, s.Amount, uses),
            HeroStep.StartWait s => StartWait(sheet, next, s.Key, s.Rests, uses),
            HeroStep.AddOwnCounter s => AddOwn(next, s),
            HeroStep.ChangeOwnCounter s => ChangeOwn(next, s),
            HeroStep.RemoveOwnCounter s => next.OwnCounters.RemoveAll(c => c.Id == s.Id) > 0
                ? StepRefusal.None
                : StepRefusal.NothingLeft,
            _ => throw new ArgumentOutOfRangeException(nameof(step), step, "Unknown step."),
        };

    // ---- which entries hold ----

    /// <summary>An entry that holds for the sheet, with the level it counts: the class's, or the hero's for a species or
    /// a feat.</summary>
    internal sealed record AppliedUse(FeatureUse Use, int Level)
    {
        /// <summary>Which taking of a feat that can be taken more than once.</summary>
        public int Taking { get; init; } = 1;

        /// <summary>The feature as the page names it; a repeated feat says which taking it is.</summary>
        public string Name { get; init; } = Use.Use.Feature;
    }

    /// <summary>In the order of the page: classes and subclasses as the sheet lists them, then species and feats.</summary>
    internal static IReadOnlyList<AppliedUse> Applicable(CharacterSheet sheet, IReadOnlyList<FeatureUse> uses)
    {
        var (species, subrace, text) = SpeciesOf(sheet);
        var feats = FeatsOf(sheet);
        var found = new List<(int Order, AppliedUse Use)>();
        foreach (var use in uses)
        {
            if (use.EntityType == EntityType.Feat)
            {
                if (sheet.Level >= use.Use.Level)
                {
                    // A Halfling's trait "Lucky" typed by hand is not the feat Lucky.
                    var trait = use.Use.NotFor?.Any(IsSpecies) == true;
                    found.AddRange(Takings(use, feats.Where(f => f.Sure || !trait), sheet.Level)
                        .Select(taking => (sheet.Classes.Count + 1, taking)));
                }

                continue;
            }

            var (order, level) = use.EntityType switch
            {
                EntityType.Class => InClasses(sheet, c => Same(c.Class, use.EntityName)),
                EntityType.Subclass => InClasses(
                    sheet, c => Same(c.Subclass, use.EntityName) && Same(c.Class, use.ClassName)),
                EntityType.Race => IsSpecies(use.EntityName) && !OtherLineage(use, species, subrace) && !Replaced(use)
                    ? (sheet.Classes.Count, sheet.Level)
                    : (0, 0),
                EntityType.Subrace => Same(subrace, use.EntityName) || Same(text, use.EntityName)
                    ? (sheet.Classes.Count, sheet.Level)
                    : (0, 0),
                _ => (0, 0),
            };
            if (level > 0 && level >= use.Use.Level) found.Add((order, new AppliedUse(use, level)));
        }

        return [.. found.OrderBy(f => f.Order).ThenBy(f => f.Use.Use.Use.Level).Select(f => f.Use)];

        // "Hill Dwarf" and "Wood Elf" typed as the species are still a Dwarf and an Elf.
        bool IsSpecies(string name) =>
            Same(species, name) || Same(text, name) || species.EndsWith($" {name}", StringComparison.OrdinalIgnoreCase);

        // The hero's variant has another trait in this one's place.
        bool Replaced(FeatureUse use) =>
            use.Use.NotFor?.Any(name => Same(species, name) || Same(subrace, name) || Same(text, name)) == true;
    }

    private static (int Order, int Level) InClasses(CharacterSheet sheet, Func<ClassLevel, bool> match)
    {
        var index = sheet.Classes.FindIndex(c => match(c));
        return index < 0 ? (0, 0) : (index, sheet.Classes[index].Level);
    }

    private static bool Same(string? written, string? name) =>
        written is not null && name is not null
        && string.Equals(written.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase);

    private static (string Species, string? Subrace, string Text) SpeciesOf(CharacterSheet sheet)
    {
        var text = (string.IsNullOrWhiteSpace(sheet.Origin?.Species) ? sheet.Race : sheet.Origin.Species).Trim();
        var (species, subrace) = SpeciesText.Split(text);
        return (species.Trim(), subrace?.Trim(), text);
    }

    /// <summary>A species entry whose feature ends in "(X)" belongs to that lineage: it is left out only when the sheet
    /// names another one.</summary>
    private static bool OtherLineage(FeatureUse use, string species, string? subrace)
    {
        var feature = use.Use.Feature;
        var open = feature.LastIndexOf('(');
        if (open < 0 || !feature.EndsWith(')')) return false;

        var wanted = feature[(open + 1)..^1];
        var named = subrace ?? (Same(species, use.EntityName) ? null : species);
        return !string.IsNullOrEmpty(named)
               && !wanted.Contains(named, StringComparison.OrdinalIgnoreCase)
               && !named.Contains(wanted, StringComparison.OrdinalIgnoreCase);
    }

    // "Feat, Rogue 4" and "Origin feat", not "Halfling feature".
    [GeneratedRegex(@"\bfeat\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex FeatWord();

    /// <summary>What may be the hero's feats: the origin feat and the features that are no species trait or background
    /// feature, each with the choice in brackets apart ("Magic Initiate", "Cleric"). The origin feat usually stands among
    /// the features too and then counts once. Sure: the sheet says that it is a feat.</summary>
    private static List<(string Name, string? Choice, bool Sure)> FeatsOf(CharacterSheet sheet)
    {
        var names = sheet.Features
            .Where(f => !f.Description.StartsWith(HeroCreationService.SpeciesTraitMark, StringComparison.Ordinal)
                        && !f.Description.StartsWith(HeroCreationService.BackgroundFeatureMark, StringComparison.Ordinal))
            .Select(f => (Name: f.Name.Trim(), Sure: FeatWord().IsMatch(f.Description)))
            .ToList();
        if (sheet.Origin?.OriginFeat?.Trim() is { Length: > 0 } origin && !names.Any(n => Same(n.Name, origin)))
            names.Insert(0, (origin, true));
        return
        [
            .. names.Select(n =>
            {
                var (name, choice) = SpeciesText.Split(n.Name);
                return (name, choice, n.Sure);
            }),
        ];
    }

    /// <summary>One entry for a feat, or one for each time it was taken when the book lets it repeat. The first keeps the
    /// plain key, so a later taking never moves what is spent.</summary>
    private static IEnumerable<AppliedUse> Takings(
        FeatureUse use, IEnumerable<(string Name, string? Choice, bool Sure)> feats, int level)
    {
        var takings = feats.Where(f => Same(f.Name, use.EntityName)).ToList();
        if (takings.Count == 0) yield break;
        if (!use.Use.Repeats)
        {
            yield return new AppliedUse(use, level);
            yield break;
        }

        for (var i = 0; i < takings.Count; i++)
        {
            var which = takings[i].Choice is { } choice ? $" ({choice})" : takings.Count > 1 ? $" {i + 1}" : "";
            yield return new AppliedUse(use, level)
            {
                Taking = i + 1,
                Name = use.Use.Feature.Replace(use.EntityName, use.EntityName + which, StringComparison.Ordinal),
            };
        }
    }

    // ---- counters of the books ----

    private sealed record CounterRule(
        string Key, string Name, string Source, int? Max, UsesBack ShortRest, UsesBack LongRest, string? WaitDice,
        int? WaitDays);

    /// <summary>One rule a counter: changes laid over their counter, then each pool made one.</summary>
    private static List<CounterRule> Rules(CharacterSheet sheet, IReadOnlyList<FeatureUse> uses)
    {
        var applied = Applicable(sheet, uses);
        var changes = applied.Where(a => a.Use.Use.Kind == FeatureUseKind.Change).Select(a => a.Use.Use).ToList();
        var rules = new List<CounterRule>();
        foreach (var one in applied.Where(a => a.Use.Use.Kind == FeatureUseKind.Counter))
        {
            var (use, level) = one;
            var entry = use.Use;
            var key = entry.Pool ?? entry.Key;
            if (one.Taking > 1) key = $"{key}#{one.Taking}";
            if (entry.Count is not { } count || !TryMax(sheet, count, level, out var max)) continue;

            var shortRest = entry.ShortRest ?? new UsesBack();
            var longRest = entry.LongRest ?? new UsesBack();
            var (waitDice, waitDays) = (entry.WaitDice, entry.WaitDays);
            foreach (var change in changes.Where(c => c.Changes == entry.Key))
            {
                shortRest = change.ShortRest ?? shortRest;
                longRest = change.LongRest ?? longRest;
                waitDice = change.WaitDice ?? waitDice;
                waitDays = change.WaitDays ?? waitDays;
            }

            var rule = new CounterRule(
                key, one.Name, use.EntityName, max, shortRest, longRest, waitDice, waitDays);
            var at = rules.FindIndex(r => r.Key == rule.Key);
            if (at < 0) rules.Add(rule);
            else rules[at] = Join(rules[at], rule);
        }

        return rules;
    }

    /// <summary>Two entries of one pool are one counter: the higher maximum counts.</summary>
    private static CounterRule Join(CounterRule first, CounterRule second)
    {
        var higher = (second.Max ?? int.MaxValue) > (first.Max ?? int.MaxValue) ? second : first;
        return higher with
        {
            Source = first.Source == second.Source ? first.Source : $"{first.Source}, {second.Source}",
            ShortRest = Most(first.ShortRest, second.ShortRest),
            LongRest = Most(first.LongRest, second.LongRest),
        };
    }

    private static UsesBack Most(UsesBack a, UsesBack b) => new(a.All || b.All, Math.Max(a.Number, b.Number));

    /// <summary>False when the count comes only by level and no level of it is reached yet; <paramref name="max"/> null is
    /// unlimited.</summary>
    private static bool TryMax(CharacterSheet sheet, UseCount count, int level, out int? max)
    {
        max = null;
        var byLevel = 0;
        if (count.ByLevel is { } table)
        {
            var reached = table.Keys.Where(l => l <= level).ToList();
            if (reached.Count == 0) return false;
            byLevel = table[reached.Max()];
            if (byLevel == FeatureUseColumns.Unlimited) return true;
        }

        var sum = count.Number + byLevel + count.PerLevel * level + count.Proficiency * sheet.ProficiencyBonus
                  + (count.Ability is { } ability ? Modifier(sheet, ability) : 0);
        max = Math.Max(count.Least, sum);
        return true;
    }

    /// <summary>A score of 0 is one nobody filled in.</summary>
    private static int Modifier(CharacterSheet sheet, string ability)
    {
        var score = ability.ToLowerInvariant() switch
        {
            "str" => sheet.Strength,
            "dex" => sheet.Dexterity,
            "con" => sheet.Constitution,
            "int" => sheet.Intelligence,
            "wis" => sheet.Wisdom,
            "cha" => sheet.Charisma,
            _ => 0,
        };
        return score > 0 ? CharacterSheet.Modifier(score) : 0;
    }

    private static (int Count, int Size)? Dice(string? text)
    {
        var parts = text?.Split('d');
        return parts is [var count, var size] && int.TryParse(count, out var c) && int.TryParse(size, out var s)
               && c is > 0 and <= 20 && s is > 1 and <= 100
            ? (c, s)
            : null;
    }

    // ---- steps ----

    private static bool Valid(int amount) => amount is > 0 and <= HeroStateRules.MaxAmount;

    private static StepRefusal Spend(
        CharacterSheet sheet, HeroState next, string key, int amount, IReadOnlyList<FeatureUse> uses)
    {
        if (!Valid(amount)) return StepRefusal.InvalidAmount;
        if (next.OwnCounters.FindIndex(c => c.Id == key) is var at and >= 0)
        {
            var own = next.OwnCounters[at];
            var spentOwn = Math.Clamp(own.Used, 0, own.Max);
            if (amount > own.Max - spentOwn) return StepRefusal.NothingLeft;
            next.OwnCounters[at] = own with { Used = spentOwn + amount };
            return StepRefusal.None;
        }

        if (Rules(sheet, uses).FirstOrDefault(r => r.Key == key) is not { } rule) return StepRefusal.NothingLeft;
        if (rule.Max is not { } max) return StepRefusal.None; // unlimited: nothing to keep
        var spent = next.UsedFeatures.GetValueOrDefault(key) ?? new FeatureSpent(0);
        var used = Math.Clamp(spent.Used, 0, max);
        if (Waiting(spent, rule) || amount > max - used) return StepRefusal.NothingLeft;
        next.UsedFeatures[key] = new FeatureSpent(used + amount);
        return StepRefusal.None;
    }

    /// <summary>Giving back by hand also ends a wait.</summary>
    private static StepRefusal Restore(
        CharacterSheet sheet, HeroState next, string key, int amount, IReadOnlyList<FeatureUse> uses)
    {
        if (!Valid(amount)) return StepRefusal.InvalidAmount;
        if (next.OwnCounters.FindIndex(c => c.Id == key) is var at and >= 0)
        {
            var own = next.OwnCounters[at];
            var spentOwn = Math.Clamp(own.Used, 0, own.Max);
            if (spentOwn == 0) return StepRefusal.AlreadyFull;
            next.OwnCounters[at] = own with { Used = Math.Max(0, spentOwn - amount) };
            return StepRefusal.None;
        }

        if (Rules(sheet, uses).FirstOrDefault(r => r.Key == key) is not { Max: { } max } rule)
            return StepRefusal.AlreadyFull;
        var spent = next.UsedFeatures.GetValueOrDefault(key) ?? new FeatureSpent(0);
        var used = Waiting(spent, rule) ? max : Math.Clamp(spent.Used, 0, max);
        if (used == 0) return StepRefusal.AlreadyFull;
        if (used <= amount) next.UsedFeatures.Remove(key);
        else next.UsedFeatures[key] = new FeatureSpent(used - amount);
        return StepRefusal.None;
    }

    /// <summary>Refused while waiting, so a second press cannot roll the wait again.</summary>
    private static StepRefusal StartWait(
        CharacterSheet sheet, HeroState next, string key, int rests, IReadOnlyList<FeatureUse> uses)
    {
        if (Rules(sheet, uses).FirstOrDefault(r => r.Key == key) is not { Max: { } max } rule
            || (rule.WaitDice is null && rule.WaitDays is null)
            || Waiting(next.UsedFeatures.GetValueOrDefault(key) ?? new FeatureSpent(0), rule))
        {
            return StepRefusal.NothingLeft;
        }

        if (rule.WaitDice is null)
        {
            next.UsedFeatures[key] = new FeatureSpent(max, WaitDays: true);
            return StepRefusal.None;
        }

        if (Dice(rule.WaitDice) is not { } dice || rests < dice.Count || rests > dice.Count * dice.Size)
            return StepRefusal.InvalidAmount;
        next.UsedFeatures[key] = new FeatureSpent(max, rests);
        return StepRefusal.None;
    }

    private static bool Waiting(FeatureSpent spent, CounterRule rule) =>
        spent.WaitRests > 0 || (spent.WaitDays && rule.WaitDays is not null);

    // ---- own counters ----

    internal static string NewOwnId() => Guid.NewGuid().ToString("N");

    /// <summary>Why an own counter's definition cannot be kept; <see cref="StepRefusal.None"/> when it can.</summary>
    internal static StepRefusal CheckOwn(string name, int max, UsesBack shortRest, UsesBack longRest)
    {
        if (name.Length is 0 or > MaxOwnName || name.Any(char.IsControl)) return StepRefusal.BadName;
        return max is < 1 or > MaxOwnUses || shortRest.Number is < 0 or > MaxOwnUses
                                          || longRest.Number is < 0 or > MaxOwnUses
            ? StepRefusal.InvalidAmount
            : StepRefusal.None;
    }

    private static StepRefusal AddOwn(HeroState next, HeroStep.AddOwnCounter step)
    {
        var name = step.Name.Trim();
        var refusal = CheckOwn(name, step.Max, step.ShortRest, step.LongRest);
        if (refusal != StepRefusal.None) return refusal;
        if (next.OwnCounters.Count >= MaxOwnCounters) return StepRefusal.TooMany;
        next.OwnCounters.Add(new OwnCounter(NewOwnId(), name, step.Max, step.ShortRest, step.LongRest, 0));
        return StepRefusal.None;
    }

    private static StepRefusal ChangeOwn(HeroState next, HeroStep.ChangeOwnCounter step)
    {
        if (next.OwnCounters.FindIndex(c => c.Id == step.Id) is not (var at and >= 0)) return StepRefusal.NothingLeft;
        var name = step.Name.Trim();
        var refusal = CheckOwn(name, step.Max, step.ShortRest, step.LongRest);
        if (refusal != StepRefusal.None) return refusal;
        next.OwnCounters[at] = new OwnCounter(
            step.Id, name, step.Max, step.ShortRest, step.LongRest, Math.Clamp(next.OwnCounters[at].Used, 0, step.Max));
        return StepRefusal.None;
    }
}
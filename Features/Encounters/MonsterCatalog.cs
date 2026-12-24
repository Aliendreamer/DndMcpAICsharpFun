using System.Globalization;

using DndMcpAICsharpFun.Domain;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// The monsters the manual picker offers, per rules edition: read from <see cref="IEncounterMonsterSource.ListAllAsync"/>
/// once and kept in the cache (the list is a full scan of the entity store, so it is not read on every keystroke).
/// An empty list is kept only briefly: it may come from a half-loaded store.
/// </summary>
public sealed class MonsterCatalog(IEncounterMonsterSource source, IFusionCache cache)
{
    public const string CacheName = "encounter-monsters";
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
    private static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);

    public Task<IReadOnlyList<MonsterRef>> GetAsync(DndVersion ed, CancellationToken ct) =>
        cache.GetOrSetAsync<IReadOnlyList<MonsterRef>>($"encounter-monsters:{ed}", async (ctx, token) =>
        {
            var all = await source.ListAllAsync(ed, token);
            var list = MonsterFilter.Distinct(all);
            ctx.Options.Duration = list.Count == 0 ? EmptyDuration : CacheDuration;
            return list;
        }, token: ct).AsTask();
}

/// <summary>The pure filters of the monster picker: environment, CR range and name, always sorted by CR then name.</summary>
public static class MonsterFilter
{
    /// <summary>The challenge ratings of the range selects: 0, 1/8, 1/4, 1/2, then 1 to 30.</summary>
    public static readonly IReadOnlyList<double> CrSteps = [0, 0.125, 0.25, 0.5, .. Enumerable.Range(1, 30).Select(i => (double)i)];

    /// <summary>One entry per name and CR (the same creature printed in several books), sorted by CR then name.</summary>
    public static IReadOnlyList<MonsterRef> Distinct(IEnumerable<MonsterRef> monsters) =>
        [.. monsters
            .GroupBy(m => (m.Name.Trim().ToLowerInvariant(), m.Cr))
            .Select(g => g.First())
            .OrderBy(m => m.Cr).ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)];

    // The 2024 books write "Any" for a creature found everywhere: no place to choose.
    private const string AnyHabitat = "any";

    /// <summary>The environments any of the monsters lives in, sorted.</summary>
    public static IReadOnlyList<string> Environments(IEnumerable<MonsterRef> monsters) =>
        [.. monsters.SelectMany(m => m.Environments ?? [])
            .Select(e => e.Trim().ToLowerInvariant()).Where(e => e.Length > 0 && e != AnyHabitat).Distinct().Order(StringComparer.Ordinal)];

    /// <summary>The creature types present in the monsters (lowercase, sorted): the theme choices.</summary>
    public static IReadOnlyList<string> Types(IEnumerable<MonsterRef> monsters) =>
        [.. monsters.Select(m => m.CreatureType?.Trim().ToLowerInvariant()).Where(t => !string.IsNullOrEmpty(t)).Distinct().Order(StringComparer.Ordinal)!];

    /// <summary>
    /// The monsters matching every filter that is set: an environment (empty or null is Any), a CR range
    /// (inclusive, either end open) and a name text (every word of it must start a word of the name or be inside it).
    /// </summary>
    public static IReadOnlyList<MonsterRef> Apply(
        IEnumerable<MonsterRef> monsters, string? environment, double? crMin, double? crMax, string? name, string? creatureType = null)
    {
        var kind = string.IsNullOrWhiteSpace(creatureType) ? null : creatureType.Trim();
        var env = string.IsNullOrWhiteSpace(environment) ? null : environment.Trim();
        var words = (name ?? "").Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
        return [.. monsters
            .Where(m => env is null || (m.Environments?.Any(e => e.Equals(env, StringComparison.OrdinalIgnoreCase)) ?? false))
            .Where(m => kind is null || string.Equals(m.CreatureType, kind, StringComparison.OrdinalIgnoreCase))
            .Where(m => crMin is null || m.Cr >= crMin)
            .Where(m => crMax is null || m.Cr <= crMax)
            .Where(m => words.All(w => m.Name.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(m => m.Cr).ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>"Harpy · CR 1 · XP 200 · AC 11 · HP 38"; AC and HP are left out when the stat block has none.</summary>
    public static string Label(MonsterRef m)
    {
        var s = $"{m.Name} · CR {MonsterGrouping.CrText(m.Cr)} · XP {m.Xp.ToString(CultureInfo.InvariantCulture)}";
        if (m.Ac is { } ac) s += $" · AC {ac}";
        if (m.AverageHp > 0) s += $" · HP {m.AverageHp}";
        return s;
    }
}

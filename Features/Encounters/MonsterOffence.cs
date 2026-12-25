using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One attack of a monster's routine: its attack bonus, the average damage when it hits and, when read, the dice to roll ("1d8+3 + 1d6").</summary>
public sealed record MonsterAttack(int ToHit, double Damage, string? Dice = null);

/// <summary>What a monster does in a round, read from its stat block: the attacks of its best routine.</summary>
public sealed record MonsterOffence(IReadOnlyList<MonsterAttack> Attacks);

/// <summary>Average of dice text such as "1d8+3" or "2d6 + 1d4 + 2"; null when it holds no dice.</summary>
public static partial class DiceAverage
{
    [GeneratedRegex(@"(\d+)d(\d+)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Dice();

    [GeneratedRegex(@"([+\-\u2212])\s*(\d+)(?!\s*d\d)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Flat();

    public static double? Of(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || !Dice().IsMatch(text)) return null;
        var total = Dice().Matches(text).Sum(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)
            * (int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) + 1) / 2.0);
        foreach (Match m in Flat().Matches(text))
        {
            var n = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            total += m.Groups[1].Value == "+" ? n : -n;
        }
        return total;
    }
}

/// <summary>
/// Reads a monster's attack routine from the action text of its stat block, as our books print it ("+4 to hit … 7 (1d10 + 2)
/// piercing damage") or with 5etools' {@hit}/{@damage} tags: every action with an attack bonus is an attack whose damage is
/// all its damage dice (an "or" alternative for two hands is cut);
/// Multiattack names how many of which attack ("two attacks: one with its bite and one with its claws", "two Scimitar attacks")
/// or only a count ("makes three attacks", then the best single attack is used). Actions that need a saving throw (breath
/// weapons) are not counted. Null means nothing readable: the estimate then uses the CR table and marks the monster.
/// </summary>
public static partial class MonsterOffenceParser
{
    private const string MultiattackName = "Multiattack";

    // "{@hit 4}", "+4 to hit" (2014) and "Melee Attack Roll: +4" (2024).
    [GeneratedRegex(@"\{@hit\s+(?<bonus>-?\d+)\}|(?<bonus>[+\-\u2212]\s*\d+)\s+to\s+hit\b|\bAttack\s+Roll:\s*(?<bonus>[+\-\u2212]\s*\d+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Hit();

    // "{@damage 1d10 + 2}" and "7 (1d10 + 2) piercing damage".
    [GeneratedRegex(@"\{@(?:damage|dice)\s+(?<dice>[^}|]+)[^}]*\}|\(\s*(?<dice>\d+d\d+[^(){}]*)\)\s*(?:[\w,]+\s+){0,5}damage\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Damage();

    [GeneratedRegex(@"\bor\s+\d+\s*\(\s*(?:\{@damage|\d+d\d)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OrAlternative();

    [GeneratedRegex(@"makes?\s+(?<count>\w+)\s+(?:(?<kind>\w+)\s+)?attacks?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MakesCount();

    [GeneratedRegex(@"\{@\w+\s([^|}]+)[^}]*\}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tag();

    private static readonly Dictionary<string, int> Numbers = new(StringComparer.OrdinalIgnoreCase)
    {
        ["a"] = 1,
        ["an"] = 1,
        ["one"] = 1,
        ["two"] = 2,
        ["three"] = 3,
        ["four"] = 4,
        ["five"] = 5,
        ["six"] = 6,
        ["seven"] = 7,
        ["eight"] = 8,
        ["nine"] = 9,
        ["ten"] = 10,
    };

    // What an attack's text begins with: "Melee Weapon Attack", "Melee or Ranged Weapon Attack", "{@atk mw,rw}", "{@atkr m}".
    [GeneratedRegex(@"\{@atkr?\s+(?<codes>[^}]+)\}|\b(?<kinds>Melee(?:\s+or\s+Ranged)?|Ranged)\s+(?:(?:Weapon|Spell)\s+)?Attack\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AttackKind();

    private const string Melee = "melee";
    private const string Ranged = "ranged";

    private sealed record NamedAttack(string Name, MonsterAttack Attack, bool IsMelee, bool IsRanged);

    public static MonsterOffence? Parse(MonsterFields? fields)
    {
        if (fields?.Action is not { Count: > 0 } actions) return null;
        var attacks = new List<NamedAttack>();
        string? multiattack = null;
        foreach (var block in actions)
        {
            var raw = string.Join(' ', (block.Entries ?? []).Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()));
            if (string.Equals(Base(block.Name), MultiattackName, StringComparison.OrdinalIgnoreCase)) { multiattack = Plain(raw); continue; }
            if (Attack(raw) is not { } attack) continue;
            var kind = AttackKind().Match(raw);
            var codes = kind.Groups["codes"].Value;
            var kinds = kind.Groups["kinds"].Value;
            attacks.Add(new NamedAttack(Base(block.Name), attack,
                codes.Contains('m') || kinds.Contains(Melee, StringComparison.OrdinalIgnoreCase),
                codes.Contains('r') || kinds.Contains(Ranged, StringComparison.OrdinalIgnoreCase)));
        }
        if (attacks.Count == 0) return null;
        var best = attacks.MaxBy(a => a.Attack.Damage)!.Attack;
        if (multiattack is null) return new MonsterOffence([best]);

        var routine = Named(multiattack, attacks);
        if (routine.Count == 0 && MakesCount().Match(multiattack) is { Success: true } m && Numbers.TryGetValue(m.Groups["count"].Value, out var n))
        {
            // "makes two melee attacks" is not two shots with its stronger bow.
            var ofKind = m.Groups["kind"].Value.ToLowerInvariant() switch
            {
                Melee => attacks.Where(a => a.IsMelee),
                Ranged => attacks.Where(a => a.IsRanged),
                _ => attacks,
            };
            routine = [.. Enumerable.Repeat(ofKind.MaxBy(a => a.Attack.Damage)?.Attack ?? best, n)];
        }
        return new MonsterOffence(routine.Count > 0 ? routine : [best]);
    }

    private static MonsterAttack? Attack(string raw)
    {
        if (Hit().Match(raw) is not { Success: true } hit) return null;
        var text = raw;
        if (OrAlternative().Match(text) is { Success: true } alt) text = text[..alt.Index];
        var parts = Damage().Matches(text).Select(m => m.Groups["dice"].Value.Trim()).Where(d => DiceAverage.Of(d) is not null).ToList();
        var damage = parts.Sum(d => DiceAverage.Of(d) ?? 0);
        var bonus = hit.Groups["bonus"].Value.Replace(" ", "").Replace('\u2212', '-');
        return damage > 0 ? new MonsterAttack(int.Parse(bonus, CultureInfo.InvariantCulture), damage, string.Join(" + ", parts)) : null;
    }

    /// <summary>The attacks a Multiattack text names, each repeated as often as it says.</summary>
    private static List<MonsterAttack> Named(string text, List<NamedAttack> attacks)
    {
        var routine = new List<MonsterAttack>();
        foreach (var a in attacks)
        {
            var stem = Regex.Escape(a.Name.ToLowerInvariant().TrimEnd('s'));
            if (stem.Length == 0) continue;
            // "one with its bite", "two with its claws" (2014) and "two Scimitar attacks", "one Bite attack" (2024).
            var rx = new Regex(
                $@"\b(\w+)\s+(?:(?:melee|ranged)\s+)?(?:(?:with|using)\s+(?:its|his|her|their|the|a|an)?\s*{stem}s?\b|{stem}s?\s+attacks?\b)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            if (rx.Match(text) is { Success: true } m && Numbers.TryGetValue(m.Groups[1].Value, out var n))
                routine.AddRange(Enumerable.Repeat(a.Attack, n));
        }
        return routine;
    }

    private static string Base(string name)
    {
        var paren = name.IndexOf('(', StringComparison.Ordinal);
        return (paren > 0 ? name[..paren] : name).Trim().TrimEnd('.');
    }

    private static string Plain(string raw) => Tag().Replace(raw, "$1");
}

/// <summary>Reads the attack routines of the monsters an encounter holds from the entity store; a monster it cannot read is left out.</summary>
public sealed class MonsterOffenceLoader(IEntityRetrievalService entities, ILogger<MonsterOffenceLoader> logger)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>How long to wait for the lookup before giving up.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(5);

    public async Task<IReadOnlyDictionary<string, MonsterOffence>> LoadAsync(IReadOnlyCollection<string> ids, CancellationToken ct)
    {
        var result = new Dictionary<string, MonsterOffence>(StringComparer.Ordinal);
        if (ids.Count == 0) return result;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(Timeout);
        IReadOnlyDictionary<string, EntityFullResult> found;
        try
        {
            found = await entities.GetByIdsAsync([.. ids.Distinct(StringComparer.Ordinal)], limit.Token).WaitAsync(limit.Token);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Reading monster attacks failed for {Ids}", string.Join(',', ids));
            return result;
        }
        foreach (var (id, full) in found)
        {
            try
            {
                var fields = full.Envelope.Fields.ValueKind == JsonValueKind.Object ? full.Envelope.Fields.Deserialize<MonsterFields>(Json) : null;
                if (MonsterOffenceParser.Parse(fields) is { } offence) result[id] = offence;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException)
            {
                logger.LogWarning(ex, "Reading the attacks of {Id} failed", id);
            }
        }
        return result;
    }
}
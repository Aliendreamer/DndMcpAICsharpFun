using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>Finds the weapon data (category, damage dice, finesse, ranged) of the weapons in a hero's equipment, in the
/// entity store. An equipment text matches every weapon name it contains as whole words, ignoring case, singular or
/// plural, the longest name first ("Light crossbow and 20 bolts" is a Light Crossbow); both orders of "Crossbow, light"
/// match, and a magic bonus beside the name ("Longsword +1", "+1 Longsword") gives a magic variant. The edition's weapon
/// list is cached for an hour; an empty list only briefly.</summary>
public sealed partial class WeaponLookup(
    IEntityRetrievalService retrieval, IFusionCache cache, TimeSpan? emptyDuration = null, ILogger<WeaponLookup>? logger = null)
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "The weapon list could not be read; rolls show a bonus unknown for now")]
    private static partial void LogStoreFailed(ILogger logger, Exception ex);

    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);
    public static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);
    public const string CacheName = "dice";

    private const int ListCap = 0;
    private const string FinesseCode = "F";
    private const string AmmunitionCode = "A";
    private const string TwoHandedCode = "2H";
    private const string RangedWeaponType = "R";
    private const string Phb2014 = "PHB";
    private const string Phb2024 = "XPHB";

    private static readonly Regex Word = new(@"[A-Za-z]+|\+\d+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    private readonly TimeSpan _emptyDuration = emptyDuration ?? EmptyDuration;

    /// <summary>One way a weapon is written: its words and the weapon.</summary>
    private sealed record Alias(string[] Words, WeaponInfo Weapon);

    private static string Key(DndVersion edition) => $"dice:weapons:{edition}:v3";

    /// <summary>The weapons the equipment names, in the order they are named, each once. Unknown text gives nothing.</summary>
    public async Task<IReadOnlyList<WeaponInfo>> ForEquipmentAsync(
        IReadOnlyList<string> equipment, DndVersion edition, CancellationToken ct)
    {
        var aliases = await AliasesAsync(edition, ct);
        var found = new List<WeaponInfo>();
        foreach (var item in equipment)
            foreach (var weapon in Match(item, aliases))
                if (!found.Any(f => string.Equals(f.Name, weapon.Name, StringComparison.OrdinalIgnoreCase)))
                    found.Add(weapon);
        return found;
    }

    private static List<WeaponInfo> Match(string text, IReadOnlyList<Alias> aliases)
    {
        var words = Word.Matches(text).Select(m => m.Value.ToLowerInvariant()).ToArray();
        var used = new bool[words.Length];
        var hits = new List<(int At, WeaponInfo Weapon)>();
        foreach (var alias in aliases)
            for (var i = 0; i + alias.Words.Length <= words.Length; i++)
            {
                if (!IsAt(words, used, i, alias.Words)) continue;
                for (var k = 0; k < alias.Words.Length; k++) used[i + k] = true;
                var after = i + alias.Words.Length;
                var bonus = after < words.Length ? Bonus(words[after]) : 0;
                if (bonus == 0 && i > 0) bonus = Bonus(words[i - 1]);
                hits.Add((i, bonus == 0 ? alias.Weapon
                    : alias.Weapon with { Name = MagicVariantName.Compose(alias.Weapon.Name, bonus), MagicBonus = bonus }));
            }
        return [.. hits.OrderBy(h => h.At).Select(h => h.Weapon)];
    }

    private static bool IsAt(string[] words, bool[] used, int at, string[] name)
    {
        for (var k = 0; k < name.Length; k++)
        {
            var w = words[at + k];
            if (used[at + k] || !(w == name[k] || w == name[k] + "s" || w == name[k] + "es")) return false;
        }
        return true;
    }

    private static int Bonus(string word) => word.StartsWith('+') ? MagicVariantName.Split("x " + word).Bonus : 0;

    private async Task<IReadOnlyList<Alias>> AliasesAsync(DndVersion edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<Alias>>(Key(edition), async (ctx, token) =>
        {
            var loaded = await LoadAsync(edition, token);
            if (loaded.Count == 0) ctx.Options.Duration = _emptyDuration;
            return loaded;
        }, options => options.SetDuration(CacheDuration), token: ct) ?? [];

    private async Task<IReadOnlyList<Alias>> LoadAsync(DndVersion edition, CancellationToken ct)
    {
        var ed = edition.ToString();
        var phb = edition == DndVersion.Edition2024 ? Phb2024 : Phb2014;
        IReadOnlyList<EntityEnvelope> rows;
        try
        {
            rows = await retrieval.ListFullAsync(
                new EntitySearchQuery("", EntityType.Weapon, null, ed, null, null, null, null, null, null, null, ListCap), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            // The entity store is down: no weapons ("bonus unknown"), asked again after the short empty duration.
            if (logger is not null) LogStoreFailed(logger, ex);
            return [];
        }
        // The same weapon in several books: the edition's Player's Handbook row, then a fixed order by source.
        var chosen = rows
            .Where(r => r.Type == EntityType.Weapon && string.Equals(r.Edition, ed, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => string.Equals(r.SourceBook, phb, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(r => r.SourceBook, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Id, StringComparer.Ordinal)
            .Select(r => (Row: r, Weapon: Parse(r)))
            .Where(x => x.Weapon is not null)
            .DistinctBy(x => x.Weapon!.Name, StringComparer.OrdinalIgnoreCase);
        var aliases = new List<Alias>();
        foreach (var (row, weapon) in chosen)
            foreach (var name in new[] { weapon!.Name, row.Name }.Distinct(StringComparer.OrdinalIgnoreCase))
                aliases.Add(new Alias([.. Word.Matches(name).Select(m => m.Value.ToLowerInvariant())], weapon));
        return [.. aliases.OrderByDescending(a => a.Words.Length).ThenByDescending(a => a.Words.Sum(w => w.Length))];
    }

    /// <summary>A weapon envelope as a <see cref="WeaponInfo"/>; null when it has no damage (a Net).</summary>
    public static WeaponInfo? Parse(EntityEnvelope e)
    {
        var f = e.Fields;
        if (f.ValueKind != JsonValueKind.Object) return null;
        var damage = Text(f, "dmg1");
        if (string.IsNullOrWhiteSpace(damage)) return null;
        var category = string.Equals(Text(f, "weaponCategory"), "martial", StringComparison.OrdinalIgnoreCase)
            ? "Martial" : "Simple";
        var codes = Codes(f);
        var ranged = codes.Contains(AmmunitionCode) || string.Equals(Text(f, "type"), RangedWeaponType, StringComparison.OrdinalIgnoreCase);
        return new WeaponInfo(NaturalOrder(e.Name), category, damage.Trim(), codes.Contains(FinesseCode), ranged,
            TwoHanded: codes.Contains(TwoHandedCode));
    }

    // "Crossbow, light" is "Light Crossbow"; any "X, Y" name is "Y X".
    private static string NaturalOrder(string name)
    {
        var parts = name.Split(',', 2, StringSplitOptions.TrimEntries);
        if (parts.Length < 2 || parts[0].Length == 0 || parts[1].Length == 0) return name.Trim();
        var second = parts[1];
        return char.ToUpperInvariant(second[0]) + second[1..] + " " + parts[0];
    }

    // Property codes are plain ("F") or tagged ("F|XPHB").
    private static HashSet<string> Codes(JsonElement f)
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (f.TryGetProperty("property", out var p) && p.ValueKind == JsonValueKind.Array)
            foreach (var item in p.EnumerateArray())
            {
                var raw = item.ValueKind == JsonValueKind.String ? item.GetString()
                    : item.ValueKind == JsonValueKind.Object && item.TryGetProperty("uid", out var uid) ? uid.GetString() : null;
                if (!string.IsNullOrWhiteSpace(raw)) codes.Add(raw.Split('|')[0].Trim());
            }
        return codes;
    }

    private static string? Text(JsonElement f, string name) =>
        f.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>Finds the weapon data (category, damage dice, finesse, ranged) of the weapons in a hero's equipment, in the
/// entity store. The edition's weapon list is cached for an hour.</summary>
public sealed class WeaponLookup(IEntityRetrievalService retrieval, IFusionCache cache)
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);
    public const string CacheName = "dice";

    private const int ListCap = 0;
    private const string FinesseCode = "F";
    private const string AmmunitionCode = "A";
    private const string RangedWeaponType = "R";

    private static string Key(DndVersion edition) => $"dice:weapons:{edition}:v1";

    /// <summary>The weapons the equipment names: exact name, case-insensitive, ignoring a trailing "(…)" and the order of
    /// "Crossbow, light" / "Light Crossbow". Unknown names are left out.</summary>
    public async Task<IReadOnlyList<WeaponInfo>> ForEquipmentAsync(
        IReadOnlyList<string> equipment, DndVersion edition, CancellationToken ct)
    {
        var weapons = await WeaponsAsync(edition, ct);
        var byName = weapons.ToDictionary(w => Canonical(w.Name), StringComparer.OrdinalIgnoreCase);
        var found = new List<WeaponInfo>();
        foreach (var item in equipment)
            if (byName.TryGetValue(Canonical(item), out var weapon) && !found.Contains(weapon))
                found.Add(weapon);
        return found;
    }

    private async Task<IReadOnlyList<WeaponInfo>> WeaponsAsync(DndVersion edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<WeaponInfo>>(Key(edition), async (_, token) =>
        {
            var ed = edition.ToString();
            var rows = await retrieval.ListFullAsync(
                new EntitySearchQuery("", EntityType.Weapon, null, ed, null, null, null, null, null, null, null, ListCap), token);
            return [.. rows
                .Where(r => r.Type == EntityType.Weapon && string.Equals(r.Edition, ed, StringComparison.OrdinalIgnoreCase))
                .Select(Parse)
                .OfType<WeaponInfo>()
                .DistinctBy(w => w.Name, StringComparer.OrdinalIgnoreCase)];
        }, options => options.SetDuration(CacheDuration), token: ct) ?? [];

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
        return new WeaponInfo(NaturalOrder(e.Name), category, damage.Trim(), codes.Contains(FinesseCode), ranged);
    }

    // "Crossbow, light" is "Light Crossbow"; any "X, Y" name is "Y X".
    private static string NaturalOrder(string name)
    {
        var parts = name.Split(',', 2, StringSplitOptions.TrimEntries);
        if (parts.Length < 2 || parts[0].Length == 0 || parts[1].Length == 0) return name.Trim();
        var second = parts[1];
        return char.ToUpperInvariant(second[0]) + second[1..] + " " + parts[0];
    }

    private static string Canonical(string name)
    {
        var text = name.Trim();
        var open = text.IndexOf('(');
        if (open > 0 && text.EndsWith(')')) text = text[..open].TrimEnd();
        return NaturalOrder(text).ToLowerInvariant();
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
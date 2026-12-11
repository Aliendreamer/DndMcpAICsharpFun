using System.Collections.Frozen;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Chat;

public static partial class EntryCardBuilder
{
    private static readonly FrozenDictionary<string, string> DamageTypes = new Dictionary<string, string>
    {
        ["A"] = "acid",
        ["B"] = "bludgeoning",
        ["C"] = "cold",
        ["F"] = "fire",
        ["I"] = "poison",
        ["L"] = "lightning",
        ["N"] = "necrotic",
        ["O"] = "force",
        ["P"] = "piercing",
        ["R"] = "radiant",
        ["S"] = "slashing",
        ["T"] = "thunder",
        ["Y"] = "psychic",
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<string, string> WeaponProperties = new Dictionary<string, string>
    {
        ["A"] = "Ammunition",
        ["AF"] = "Ammunition (firearm)",
        ["BF"] = "Burst fire",
        ["F"] = "Finesse",
        ["H"] = "Heavy",
        ["L"] = "Light",
        ["LD"] = "Loading",
        ["R"] = "Reach",
        ["RLD"] = "Reload",
        ["S"] = "Special",
        ["T"] = "Thrown",
        ["V"] = "Versatile",
        ["2H"] = "Two-handed",
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<string, string> ItemKinds = new Dictionary<string, string>
    {
        ["$A"] = "Art object",
        ["$G"] = "Gemstone",
        ["FD"] = "Food and drink",
        ["TG"] = "Trade good",
        ["INS"] = "Instrument",
        ["AT"] = "Artisan's tools",
        ["EXP"] = "Explosive",
        ["SCF"] = "Spellcasting focus",
        ["$C"] = "Coin",
        ["TAH"] = "Tack and harness",
        ["MNT"] = "Mount",
        ["T"] = "Tools",
        ["SHP"] = "Vehicle",
        ["VEH"] = "Vehicle",
        ["GS"] = "Gaming set",
        ["A"] = "Ammunition",
        ["AF"] = "Ammunition",
        ["G"] = "Adventuring gear",
        ["LA"] = "Armor",
        ["MA"] = "Armor",
        ["HA"] = "Armor",
        ["S"] = "Shield",
    }.ToFrozenDictionary();

    private static readonly Regex RangeForm = new(@"^\d+(/\d+)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static Parts MagicItemParts(JsonElement f)
    {
        var parts = new Parts(Str(f, "type") is { } type ? Capital(type) : "Magic item");
        parts.Fact("Rarity", Str(f, "rarity") is { } rarity ? Capital(rarity) : null);
        parts.Fact("Attunement", Prop(f, "reqAttune") switch
        {
            { ValueKind: JsonValueKind.True } => "Required",
            { ValueKind: JsonValueKind.String } v when v.GetString()?.Trim() is { Length: > 0 } who => $"Required {who}",
            _ => null,
        });
        parts.Detail("Charges", Text(f, "charges"));
        parts.Detail("Recharge", Str(f, "recharge"));
        parts.Section(null, Blocks(Prop(f, "entries")));
        parts.Section("Variants", Items(f, "variants")
            .Where(v => v.ValueKind == JsonValueKind.Object && Str(v, "name") is not null && Str(v, "rarity") is not null)
            .Select(v => new CardBlock(Str(v, "name"), Capital(Str(v, "rarity")!))));
        return parts;
    }

    private static Parts WeaponParts(JsonElement f)
    {
        var ranged = Str(f, "type") is { } t && Code(t) == "R";
        var words = new List<string>();
        if (Str(f, "weaponCategory") is { } category) words.Add(category.ToLowerInvariant());
        if (ranged) words.Add("ranged");
        words.Add("weapon");
        var parts = new Parts(Capital(string.Join(' ', words)));

        var damageType = Str(f, "dmgType") is { } d && DamageTypes.TryGetValue(Code(d).ToUpperInvariant(), out var named) ? named : null;
        parts.Fact("Damage", Text(f, "dmg1") is { } dice ? (damageType is null ? dice : $"{dice} {damageType}") : null);

        parts.Detail("Range", Str(f, "range") is { } range ? (RangeForm.IsMatch(range) ? range + " ft." : range) : null);
        parts.Detail("Properties", string.Join(", ", Strings(f, "property")
            .Select(p => WeaponProperties.TryGetValue(Code(p).ToUpperInvariant(), out var name) ? name : null)
            .OfType<string>()));
        parts.Detail("Versatile", Text(f, "dmg2"));
        parts.Detail("Reload", Text(f, "reload"));
        parts.Detail("Cost", Cost(f));
        parts.Detail("Weight", Weight(f));
        parts.Section(null, Blocks(Prop(f, "entries")));
        return parts;
    }

    private static Parts ArmorParts(JsonElement f)
    {
        var type = Str(f, "type") is { } t ? Code(t).ToUpperInvariant() : null;
        var kind = type switch { "LA" => "Light armor", "MA" => "Medium armor", "HA" => "Heavy armor", "S" => "Shield", _ => "Armor" };
        var parts = new Parts(kind);
        if (Int(f, "ac") is { } ac)
        {
            var n = ac.ToString(Inv);
            parts.Fact("AC", type switch
            {
                "LA" => $"{n} + Dex",
                "MA" => $"{n} + Dex (max 2)",
                "S" => Signed(ac),
                _ => n,
            });
        }
        parts.Detail("Strength", Text(f, "strength"));
        parts.Detail("Stealth", Flag(f, "stealth") ? "Disadvantage" : null);
        parts.Detail("Cost", Cost(f));
        parts.Detail("Weight", Weight(f));
        parts.Section(null, Blocks(Prop(f, "entries")));
        return parts;
    }

    private static Parts ItemParts(JsonElement f)
    {
        var kind = Str(f, "type") is { } t && ItemKinds.TryGetValue(Code(t), out var named) ? named : "Item";
        var parts = new Parts(kind);
        parts.Fact("Cost", Cost(f));
        parts.Fact("Weight", Weight(f));
        parts.Section(null, Blocks(Prop(f, "entries")));
        return parts;
    }
}
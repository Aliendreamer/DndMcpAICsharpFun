using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;

using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace DndMcpAICsharpFun.Tools.GapAudit.Sources;

/// <summary>Reads the YAML packs of the Foundry dnd5e system (<c>packs/_source</c>). CC-BY-4.0 content only.</summary>
public static class FoundrySource
{
    private const string OpenLicence = "CC-BY-4.0";
    private const string Container = "_container.yml";

    private static readonly string[] Gear = ["weapon", "equipment", "consumable", "loot", "container", "tool"];

    private static readonly (string Folder, string[] Kinds)[] Folders =
    [
        ("items", Gear), ("equipment24", Gear), ("tradegoods", Gear),
        ("spells", ["spell"]), ("spells24", ["spell"]),
        ("monsters", ["npc"]), ("actors24", ["npc"]),
        ("feats24", ["feat"]),
        ("races", ["race"]), ("origins24", ["race", "background"]),
        ("classes", ["class", "subclass"]), ("classes24", ["class", "subclass"]),
        ("backgrounds", ["background"]),
    ];

    private static readonly string[] ArmorKinds = ["light", "medium", "heavy", "shield"];

    private static readonly string[] Abilities = ["str", "dex", "con", "int", "wis", "cha"];

    public static SourceRead Read(string directory)
    {
        var entries = new List<SourceEntry>();
        var contents = new List<SourceEntry>();
        var skipped = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (folder, kinds) in Folders)
        {
            var root = Path.Combine(directory, folder);
            if (!Directory.Exists(root))
                continue;

            foreach (var path in Directory.EnumerateFiles(root, "*.yml", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                if (Path.GetFileName(path) == "_folder.yml")
                    continue;

                YamlNode? document;
                try
                {
                    using var reader = File.OpenText(path);
                    var yaml = new YamlStream();
                    yaml.Load(reader);
                    document = yaml.Documents.Count > 0 ? yaml.Documents[0].RootNode : null;
                }
                catch (YamlException)
                {
                    skipped.Count("file that is not readable YAML");
                    continue;
                }

                if (Read(document, kinds, skipped) is { } entry)
                {
                    var holder = Path.GetDirectoryName(path)!;
                    var inside = Path.GetFileName(path) != Container && File.Exists(Path.Combine(holder, Container));
                    (inside ? contents : entries).Add(entry);
                }
            }
        }

        // A container's folder holds copies of what is in it; a copy counts only when the thing is nowhere else.
        var alone = entries.Select(e => (e.Edition, e.Type, e.Name)).ToHashSet();
        foreach (var copy in contents)
        {
            if (alone.Add((copy.Edition, copy.Type, copy.Name)))
                entries.Add(copy);
            else
                skipped.Count("copy of an item inside a container");
        }

        return new SourceRead(entries, skipped);
    }

    private static SourceEntry? Read(YamlNode? document, string[] kinds, Dictionary<string, int> skipped)
    {
        var name = Text(document, "name");
        var kind = Text(document, "type");
        if (name is null || kind is null || !kinds.Contains(kind))
        {
            skipped.Count("document of another kind in a read folder");
            return null;
        }

        var system = Child(document, "system");
        if (Text(system, "source", "license") != OpenLicence)
        {
            skipped.Count("entry without a CC-BY-4.0 licence");
            return null;
        }

        DndVersion? edition = Text(system, "source", "rules") switch
        {
            "2014" => DndVersion.Edition2014,
            "2024" => DndVersion.Edition2024,
            _ => null,
        };
        if (edition is null)
        {
            skipped.Count("entry without an edition");
            return null;
        }

        var values = new FieldValues();
        var mapped = new List<string> { "description", "source" };
        var type = kind switch
        {
            "spell" => Spell(system, values, mapped),
            "npc" => Monster(system, values, mapped),
            "class" => Class(system, values, mapped),
            "subclass" => EntityType.Subclass,
            "race" => EntityType.Race,
            "background" => EntityType.Background,
            "feat" => EntityType.Feat,
            _ => Item(name, kind, system, values, mapped),
        };
        NotCompared(system, "", mapped, values);

        return new SourceEntry(
            SourceId.Foundry, edition.Value, type, name, null, null, values.Fields, [.. values.NotCompared]);
    }

    private static EntityType Item(string name, string kind, YamlNode? system, FieldValues values, List<string> mapped)
    {
        mapped.AddRange(["weight", "price", "rarity", "attunement", "uses"]);

        // An equipment pack's weight here is that of the empty pack; ours is the pack with its contents.
        if (kind == "container" && name.EndsWith(" Pack", StringComparison.Ordinal))
            values.NotCompared.Add("weight of an equipment pack without its contents");
        // 0 is how the packs write "none".
        else if (Text(system, "weight", "units") == "lb" && Shapes.Number(Text(system, "weight", "value")) is { } pounds and > 0)
            values.Put("weight", pounds);
        if (Shapes.Number(Text(system, "price", "value")) is { } amount)
            values.Put("value", Shapes.Copper(amount, Text(system, "price", "denomination")));

        var rarity = Text(system, "rarity") switch
        {
            null => null,
            "veryRare" => "very rare",
            var other => other,
        };
        values.Put("rarity", rarity);
        if (Text(system, "attunement") == "required")
            values.Put("reqAttune", (bool?)true);

        // Only a magic item has charges: a lamp's use, or a potion's one drink, is none.
        if (rarity is not null && kind != "consumable")
        {
            values.Put("charges", Shapes.Whole(Text(system, "uses", "max")));
            if (Text(system, "uses", "max") is { } max && Shapes.Whole(max) is null)
                values.NotCompared.Add("uses.max that is a formula");
            if (Child(Child(system, "uses"), "recovery") is YamlSequenceNode recovery)
                values.Put("recharge", recovery.Children.Select(r => Recharge(Text(r, "period"))).FirstOrDefault(r => r is not null));
        }

        if (rarity is not null)
            return EntityType.MagicItem;
        if (kind == "weapon")
            return EntityType.Weapon;
        return ArmorKinds.Contains(Text(system, "type", "value")) ? EntityType.Armor : EntityType.Item;
    }

    private static string? Recharge(string? period) => period switch
    {
        "dawn" => "dawn",
        "dusk" => "dusk",
        "lr" => "restLong",
        "sr" => "restShort",
        _ => null,
    };

    private static EntityType Spell(YamlNode? system, FieldValues values, List<string> mapped)
    {
        mapped.AddRange(["level", "school"]);
        values.Put("level", Shapes.Whole(Text(system, "level")));
        values.Put("school", Shapes.School(Text(system, "school")));
        return EntityType.Spell;
    }

    private static EntityType Monster(YamlNode? system, FieldValues values, List<string> mapped)
    {
        mapped.AddRange(["abilities", "attributes.hp", "attributes.ac", "details.cr"]);
        var hp = Child(Child(system, "attributes"), "hp");
        if (Shapes.Whole(Text(hp, "max")) is { } average and > 0)
        {
            values.Put("hp", Text(hp, "formula") is { } formula
                ? (object)new { average, formula }
                : new { average });
        }

        // "flat" is the printed number only when the armour class is not worked out from armour worn.
        if (Shapes.Whole(Text(system, "attributes", "ac", "flat")) is { } ac
            && Text(system, "attributes", "ac", "calc") is null or "flat" or "natural")
            values.Put("ac", new[] { ac });
        values.Put("cr", Shapes.Challenge(Text(system, "details", "cr")));
        foreach (var ability in Abilities)
            values.Put(ability, Shapes.Whole(Text(system, "abilities", ability, "value")));
        return EntityType.Monster;
    }

    private static EntityType Class(YamlNode? system, FieldValues values, List<string> mapped)
    {
        mapped.AddRange(["hd", "hitDice"]);
        values.Put("hd", Shapes.HitDie(Text(system, "hd", "denomination") ?? Text(system, "hitDice")));
        return EntityType.Class;
    }

    // The groups a monster's keys sit in are listed key by key.
    private static void NotCompared(YamlNode? node, string prefix, List<string> mapped, FieldValues values)
    {
        if (node is not YamlMappingNode map)
            return;

        foreach (var (keyNode, child) in map.Children)
        {
            var key = prefix + ((YamlScalarNode)keyNode).Value;
            if (mapped.Contains(key))
                continue;
            if (prefix.Length == 0 && key is "attributes" or "details" or "traits")
                NotCompared(child, key + ".", mapped, values);
            else
                values.NotCompared.Add(key);
        }
    }

    private static YamlNode? Child(YamlNode? node, string key) =>
        node is YamlMappingNode map && map.Children.TryGetValue(new YamlScalarNode(key), out var child) ? child : null;

    // The text at a path of keys; null when it is missing, empty or not one value.
    private static string? Text(YamlNode? node, params string[] path)
    {
        foreach (var key in path)
            node = Child(node, key);

        return node is YamlScalarNode { Value: { Length: > 0 } value } scalar
            && !(scalar.Style == ScalarStyle.Plain && value is "null" or "~")
                ? value
                : null;
    }
}
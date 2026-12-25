using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Tools.GapAudit.Sources;

/// <summary>
/// Reads the XML of the Aurora elements: <c>core</c> and <c>supplements</c>, no playtest material. Only the names and
/// the <c>setters</c> are kept; a description is only asked whether it speaks of charges.
/// </summary>
public static partial class AuroraSource
{
    private static readonly string[] Folders = ["core", "supplements"];

    private static readonly Dictionary<string, EntityType> Types = new(StringComparer.Ordinal)
    {
        ["Item"] = EntityType.Item,
        ["Magic Item"] = EntityType.MagicItem,
        ["Weapon"] = EntityType.Weapon,
        ["Armor"] = EntityType.Armor,
        ["Spell"] = EntityType.Spell,
        ["Companion"] = EntityType.Monster,
        ["Class"] = EntityType.Class,
        ["Archetype"] = EntityType.Subclass,
        ["Race"] = EntityType.Race,
        ["Sub Race"] = EntityType.Subrace,
        ["Background"] = EntityType.Background,
        ["Feat"] = EntityType.Feat,
    };

    private static readonly string[] Rarities = ["common", "uncommon", "rare", "very rare", "legendary", "artifact", "varies"];

    private static readonly Dictionary<string, string> Abilities = new(StringComparer.Ordinal)
    {
        ["strength"] = "str",
        ["dexterity"] = "dex",
        ["constitution"] = "con",
        ["intelligence"] = "int",
        ["wisdom"] = "wis",
        ["charisma"] = "cha",
    };

    [GeneratedRegex(@"^(\d+)(?:\s*\(([^)]*)\))?$")]
    private static partial Regex NumberAndNote();

    public static SourceRead Read(string directory)
    {
        var entries = new List<SourceEntry>();
        var packs = new HashSet<SourceEntry>(ReferenceEqualityComparer.Instance);
        var skipped = new Dictionary<string, int>(StringComparer.Ordinal);

        // A downloaded file may not make the reader fetch or expand anything.
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        foreach (var root in Folders.Select(f => Path.Combine(directory, f)).Where(Directory.Exists))
        {
            foreach (var path in Directory.EnumerateFiles(root, "*.xml", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                XDocument document;
                try
                {
                    using var reader = XmlReader.Create(path, settings);
                    document = XDocument.Load(reader);
                }
                catch (XmlException)
                {
                    skipped.Count("file that is not readable XML, or has a DTD");
                    continue;
                }

                foreach (var element in document.Root!.Elements("element"))
                {
                    if (Read(element, skipped) is not { } entry)
                        continue;

                    entries.Add(entry);
                    if (element.Elements("setters").Elements("set")
                        .Any(s => (string?)s.Attribute("name") == "category" && s.Value.Trim() == "Equipment Packs"))
                        packs.Add(entry);
                }
            }
        }

        DropFillerWeights(entries, packs, skipped);
        return new SourceRead(entries, skipped, Shapes.FoldersNotRead(directory, Folders, "*.xml"));
    }

    // Packs hold different things, so one weight for every pack of a book is a filler and not a fact.
    private static void DropFillerWeights(List<SourceEntry> entries, HashSet<SourceEntry> packs, Dictionary<string, int> skipped)
    {
        var filler = packs
            .Where(p => p.Fields.ContainsKey("weight"))
            .GroupBy(p => p.Books[0], StringComparer.Ordinal)
            .Where(g => g.Count() >= 3 && g.Select(p => p.Fields["weight"].GetDecimal()).Distinct().Count() == 1)
            .SelectMany(g => g)
            .ToHashSet();
        for (var i = 0; i < entries.Count; i++)
        {
            if (!filler.Contains(entries[i]))
                continue;

            var fields = entries[i].Fields.Where(f => f.Key != "weight").ToDictionary(StringComparer.Ordinal);
            entries[i] = entries[i] with { Fields = fields };
            skipped.Count("pack weight that is the same for every pack of its book (filler)");
        }
    }

    private static SourceEntry? Read(XElement element, Dictionary<string, int> skipped)
    {
        var name = (string?)element.Attribute("name");
        var book = ((string?)element.Attribute("source"))?.Replace('’', '\'').Trim();
        if (!Types.TryGetValue((string?)element.Attribute("type") ?? "", out var type))
        {
            skipped.Count("element of a type that is not read");
            return null;
        }

        if (string.IsNullOrWhiteSpace(name) || book is null || book == "Internal")
        {
            skipped.Count("element without a name or a book");
            return null;
        }

        var values = new FieldValues();
        var charged = Shapes.SpeaksOfCharges(element.Element("description")?.Value);
        foreach (var setter in element.Elements("setters").Elements("set"))
        {
            var key = (string?)setter.Attribute("name") ?? "";
            if (!Map(type, key, setter, charged, values))
                values.NotCompared.Add(key);
        }

        var edition = book.EndsWith("(2024)", StringComparison.Ordinal) || book.EndsWith("(2025)", StringComparison.Ordinal)
            ? DndVersion.Edition2024
            : DndVersion.Edition2014;
        var race = type == EntityType.Subrace ? element.Element("supports")?.Value.Trim() : null;
        return new SourceEntry(
            SourceId.Aurora, edition, type, name.Trim(), race, [book],
            values.Fields, [.. values.NotCompared]);
    }

    /// <summary>False = the setter has no field of ours, or a value we can't read.</summary>
    private static bool Map(EntityType type, string key, XElement setter, bool charged, FieldValues values)
    {
        var text = setter.Value.Trim();
        var gear = type is EntityType.Item or EntityType.MagicItem or EntityType.Weapon or EntityType.Armor;
        switch (key)
        {
            // 0 is how the files write "none".
            case "weight" when gear && Shapes.Number((string?)setter.Attribute("lb")) is { } pounds:
                if (pounds > 0)
                    values.Put("weight", pounds);
                return true;
            case "cost" when gear && Shapes.Number(text) is { } amount:
                values.Put("value", Shapes.Copper(amount, (string?)setter.Attribute("currency")));
                return true;
            case "rarity" when gear && Rarities.Contains(text.ToLowerInvariant()):
                values.Put("rarity", text.ToLowerInvariant());
                return true;
            case "attunement" when gear && bool.TryParse(text, out var attunement):
                if (attunement)
                    values.Put("reqAttune", (bool?)true);
                return true;
            case "charges" when gear && Shapes.Whole(text) is { } charges and > 0:
                if (charged)
                    values.Put("charges", (int?)charges);
                else
                    values.Put("uses", text);
                return true;
            case "level" when type == EntityType.Spell && Shapes.Whole(text) is { } level:
                values.Put("level", (int?)level);
                return true;
            case "school" when type == EntityType.Spell && Shapes.School(text) is { } school:
                values.Put("school", school);
                return true;
            case "isRitual" when type == EntityType.Spell && bool.TryParse(text, out var ritual):
                values.Put("ritual", (bool?)ritual);
                return true;
            case "isConcentration" when type == EntityType.Spell && bool.TryParse(text, out var concentration):
                values.Put("concentration", (bool?)concentration);
                return true;
            case "hp" when type == EntityType.Monster && NumberAndNote().Match(text) is { Success: true } hp:
                var average = Shapes.Whole(hp.Groups[1].Value)!.Value;
                values.Put("hp", hp.Groups[2].Success ? (object)new { average, formula = hp.Groups[2].Value } : new { average });
                return true;
            // The note of an armour class is where it comes from: "12 (natural armor)".
            case "ac" when type == EntityType.Monster && NumberAndNote().Match(text) is { Success: true } ac:
                values.Put("ac", new[] { Shapes.Whole(ac.Groups[1].Value)!.Value });
                return true;
            case "challenge" when type == EntityType.Monster && Shapes.Challenge(text) is { } rating:
                values.Put("cr", rating);
                return true;
            case var ability when type == EntityType.Monster && Abilities.TryGetValue(ability, out var field)
                && Shapes.Whole(text) is { } score:
                values.Put(field, (int?)score);
                return true;
            case "hd" when type == EntityType.Class && Shapes.HitDie(text) is { } die:
                values.Put("hd", die);
                return true;
            default:
                return false;
        }
    }
}
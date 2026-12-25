using System.Globalization;

using Acornima;
using Acornima.Ast;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Tools.GapAudit.Sources;

/// <summary>
/// Reads the JavaScript of MPMB's character sheet and of the imports made for it. The files are parsed to a syntax
/// tree and never run: only values written out as they are count.
/// </summary>
public static class MpmbSource
{
    private const string NotLiteral = "value that is code, a pattern or worked out";
    private const string NotAnObject = "entry that is not an object of values";

    private static readonly Dictionary<string, EntityType> Lists = new(StringComparer.Ordinal)
    {
        ["SpellsList"] = EntityType.Spell,
        ["MagicItemsList"] = EntityType.MagicItem,
        ["GearList"] = EntityType.Item,
        ["AmmoList"] = EntityType.Item,
        ["PacksList"] = EntityType.Item,
        ["WeaponsList"] = EntityType.Weapon,
        ["ArmourList"] = EntityType.Armor,
        ["CreatureList"] = EntityType.Monster,
        ["ClassList"] = EntityType.Class,
    };

    private static readonly string[] SheetFiles =
        ["ListsSpells.js", "ListsMagicItems.js", "ListsGear.js", "ListsCreatures.js", "ListsClasses.js"];

    private static readonly Dictionary<string, string> CoreTags = new(StringComparer.Ordinal)
    {
        ["P"] = "phb14",
        ["D"] = "dmg14",
        ["M"] = "mm14",
        ["PHB24"] = "phb24",
        ["DMG24"] = "dmg24",
        ["MM24"] = "mm24",
    };

    private static readonly string[] Rarities = ["common", "uncommon", "rare", "very rare", "legendary", "artifact", "varies"];

    private static readonly string[] Abilities = ["str", "dex", "con", "int", "wis", "cha"];

    /// <summary>The published books of the imports repository: <c>pub_*.js</c> of the two WotC folders.</summary>
    public static SourceRead ReadImports(string directory)
    {
        var files = new[] { ("WotC 5e", false), ("WotC 2024", true) }
            .Select(f => (Folder: Path.Combine(directory, f.Item1), Revised: f.Item2))
            .Where(f => Directory.Exists(f.Folder))
            .SelectMany(f => Directory.EnumerateFiles(f.Folder, "pub_*.js")
                .Order(StringComparer.Ordinal)
                .Select(p => (Path: p, f.Revised)));
        return Read(SourceId.MpmbImports, files);
    }

    /// <summary>The lists the record sheet ships with (<c>_variables/Lists*.js</c>).</summary>
    public static SourceRead ReadSheet(string directory) => Read(
        SourceId.MpmbSheet,
        SheetFiles.Select(f => (Path: Path.Combine(directory, "_variables", f), Revised: false)).Where(f => File.Exists(f.Path)));

    private static SourceRead Read(SourceId source, IEnumerable<(string Path, bool Revised)> files)
    {
        var entries = new List<SourceEntry>();
        var skipped = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (path, revised) in files)
        {
            Script script;
            try
            {
                script = new Parser().ParseScript(File.ReadAllText(path));
            }
            catch (ParseErrorException)
            {
                skipped.Count("file that is not readable JavaScript");
                continue;
            }

            foreach (var (list, value) in ListEntries(script))
            {
                if (value is not ObjectExpression entry)
                    skipped.Count(NotAnObject);
                else if (Entry(source, Lists[list], entry, revised, skipped) is { } read)
                    entries.Add(read);
            }
        }

        return new SourceRead(entries, skipped);
    }

    // The two ways a list is filled: `var Base_XList = { "key": {…} }` and `XList["key"] = {…}`.
    private static IEnumerable<(string List, Node Value)> ListEntries(Script script)
    {
        foreach (var statement in script.Body)
        {
            if (statement is VariableDeclaration declaration)
            {
                foreach (var declarator in declaration.Declarations)
                {
                    if (declarator is { Id: Identifier id, Init: ObjectExpression list } && ListName(id.Name) is { } name)
                    {
                        foreach (var property in list.Properties.OfType<Property>())
                            yield return (name, property.Value);
                    }
                }
            }
            else if (statement is ExpressionStatement
            {
                Expression: AssignmentExpression { Left: MemberExpression { Object: Identifier target } } assignment,
            } && ListName(target.Name) is { } name)
            {
                yield return (name, assignment.Right);
            }
        }
    }

    private static string? ListName(string variable)
    {
        var name = variable.StartsWith("Base_", StringComparison.Ordinal) ? variable["Base_".Length..] : variable;
        return Lists.ContainsKey(name) ? name : null;
    }

    private static SourceEntry? Entry(
        SourceId source, EntityType type, ObjectExpression entry, bool revised, Dictionary<string, int> skipped)
    {
        var properties = new Dictionary<string, object?>(StringComparer.Ordinal);
        var keys = new List<string>();
        foreach (var property in entry.Properties.OfType<Property>())
        {
            var key = property.Key switch
            {
                Identifier identifier => identifier.Name,
                Literal literal => Convert.ToString(literal.Value, CultureInfo.InvariantCulture),
                _ => null,
            };
            if (key is null)
                continue;

            keys.Add(key);
            if (TryLiteral(property.Value, out var value))
                properties[key] = value;
            else
                skipped.Count(NotLiteral);
        }

        if (properties.GetValueOrDefault("name") is not string { Length: > 0 } name)
        {
            skipped.Count("entry without a name");
            return null;
        }

        var tags = Tags(properties.GetValueOrDefault("source"));
        var edition = revised || tags.Any(t => t.EndsWith("24", StringComparison.Ordinal))
            ? DndVersion.Edition2024
            : DndVersion.Edition2014;
        var values = new FieldValues();
        Map(type, properties, values);
        foreach (var key in keys.Where(k => k is not ("name" or "source") && !Mapped(type, k, values)))
            values.NotCompared.Add(key);

        return new SourceEntry(
            source, edition, type, name, null, tags.Select(CoreTags.GetValueOrDefault).FirstOrDefault(s => s is not null),
            values.Fields, [.. values.NotCompared]);
    }

    // A source is ["P", 241] or a list of them.
    private static List<string> Tags(object? source) => source switch
    {
        List<object?> { Count: > 0 } list when list[0] is string tag => [tag],
        List<object?> list => [.. list.OfType<List<object?>>().Where(p => p.Count > 0).Select(p => p[0]).OfType<string>()],
        _ => [],
    };

    private static bool Mapped(EntityType type, string key, FieldValues values) => key switch
    {
        "weight" or "rarity" or "level" or "school" or "ac" or "hp" or "die" => values.Has(key == "die" ? "hd" : key),
        "challengeRating" => values.Has("cr"),
        "scores" => values.Has("str"),
        _ => false,
    };

    private static void Map(EntityType type, Dictionary<string, object?> entry, FieldValues values)
    {
        switch (type)
        {
            case EntityType.Item or EntityType.MagicItem or EntityType.Weapon or EntityType.Armor:
                // With an amount the weight is of one of them, not of what is named.
                // Below a hundredth of a pound is how the lists write "nothing".
                if (entry.GetValueOrDefault("weight") is double pounds and >= 0.01 && !entry.ContainsKey("amount"))
                    values.Put("weight", Shapes.Number(pounds.ToString("0.####", CultureInfo.InvariantCulture)));
                if (entry.GetValueOrDefault("rarity") is string rarity && Rarities.Contains(rarity.ToLowerInvariant()))
                    values.Put("rarity", rarity.ToLowerInvariant());
                break;
            case EntityType.Spell:
                values.Put("level", Whole(entry, "level"));
                values.Put("school", Shapes.School(entry.GetValueOrDefault("school") as string));
                break;
            case EntityType.Monster:
                if (Whole(entry, "ac") is { } ac)
                    values.Put("ac", new[] { ac });
                if (Whole(entry, "hp") is { } average)
                    values.Put("hp", new { average });
                values.Put("cr", Shapes.Challenge(Convert.ToString(entry.GetValueOrDefault("challengeRating"), CultureInfo.InvariantCulture)));
                if (entry.GetValueOrDefault("scores") is List<object?> { Count: 6 } scores)
                {
                    for (var i = 0; i < Abilities.Length; i++)
                        values.Put(Abilities[i], scores[i] is double score ? (int?)score : null);
                }

                break;
            case EntityType.Class:
                values.Put("hd", Shapes.HitDie(Convert.ToString(entry.GetValueOrDefault("die"), CultureInfo.InvariantCulture)));
                break;
        }
    }

    private static int? Whole(Dictionary<string, object?> entry, string key) =>
        entry.GetValueOrDefault(key) is double number && number >= 0 && number == Math.Truncate(number) ? (int)number : null;

    /// <summary>A text, a number, a yes or no, nothing, or a list or object of these.</summary>
    private static bool TryLiteral(Node node, out object? value)
    {
        value = null;
        switch (node)
        {
            case RegExpLiteral:
                return false;
            case Literal literal:
                value = literal.Value;
                return true;
            case UnaryExpression { Argument: Literal { Value: double number } } minus when minus.Operator == Operator.UnaryNegation:
                value = -number;
                return true;
            case ArrayExpression array:
                var list = new List<object?>();
                foreach (var element in array.Elements)
                {
                    object? item = null;
                    if (element is not null && !TryLiteral(element, out item))
                        return false;
                    list.Add(item);
                }

                value = list;
                return true;
            case ObjectExpression map:
                return map.Properties.All(p => p is Property property && TryLiteral(property.Value, out _));
            default:
                return false;
        }
    }
}
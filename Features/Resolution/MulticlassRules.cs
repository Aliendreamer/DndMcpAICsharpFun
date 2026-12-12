using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>
/// Deterministic multiclass rules for ANY class combination (caster or not), read from the class data in the
/// books: the ability-score prerequisites to take a class as a multiclass, and the reduced proficiencies it
/// grants (PHB "Multiclassing"). The 2014 books carry them in the class's <c>multiclassing</c> field
/// (<c>requirements</c>, <c>proficienciesGained</c>); the 2024 books give the primary ability in
/// <c>primaryAbility</c> and the same <c>proficienciesGained</c>. No rule is hard-coded here: a class whose
/// fields are missing has no rules ("multiclass rules for X aren't in the books on file"). No spellcasting.
/// </summary>
public static partial class MulticlassRules
{
    public sealed record PrereqResult(bool Allowed, string Reason);

    /// <summary>One ability score the rule asks for ("Strength", 13).</summary>
    public sealed record AbilityRequirement(string Ability, int Minimum);

    /// <summary>A "choose N skills from this list" grant.</summary>
    public sealed record SkillPick(int Count, IReadOnlyList<string> From);

    /// <summary>A "choose N tools of this kind" grant ("musical instrument").</summary>
    public sealed record ToolPick(string Kind, int Count);

    /// <summary>What a class asks for and gives when it is taken as a multiclass. <c>Requirement</c> is a list of
    /// any-of groups; each group is an all-of set of ability scores. Proficiency names are lower-case as the rule prints them.</summary>
    public sealed record MulticlassInfo(
        IReadOnlyList<IReadOnlyList<AbilityRequirement>> Requirement,
        IReadOnlyList<string> Armor, IReadOnlyList<string> Weapons, IReadOnlyList<string> Tools,
        SkillPick? Skills, IReadOnlyList<ToolPick> ToolPicks);

    private static readonly IReadOnlyList<string> KnownClasses2014 =
    [
        "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
        "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard", "Artificer",
    ];

    private static readonly IReadOnlyList<string> KnownClasses2024 =
    [
        "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin",
        "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard",
    ];

    /// <summary>The class names the app offers for the edition (the hero-editor and creation dropdowns, the data
    /// warm-up). It is a roster only; every rule about a class comes from its book data.</summary>
    public static IReadOnlyList<string> KnownClassesFor(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? KnownClasses2024 : KnownClasses2014;

    // ---------------------------------------------------------------- reading the books

    /// <summary>The multiclass rules of a class from its entity fields, or null when the books carry no ability
    /// requirement for it.</summary>
    public static MulticlassInfo? Parse(ClassFields? fields, DndVersion edition)
    {
        if (fields is null) return null;
        // 2014 reads multiclassing.requirements only (a class whose multiclassing has none has no requirement);
        // without the multiclassing field the books have no rules for it. 2024 reads primaryAbility.
        List<IReadOnlyList<AbilityRequirement>> groups;
        if (edition == DndVersion.Edition2024)
        {
            groups = FromPrimaryAbility(fields.PrimaryAbility);
            if (groups.Count == 0) groups = FromRequirements(fields.Multiclassing);
            if (groups.Count == 0) return null;
        }
        else
        {
            if (fields.Multiclassing is not { ValueKind: JsonValueKind.Object }) return null;
            groups = FromRequirements(fields.Multiclassing);
        }

        var armor = new List<string>();
        var weapons = new List<string>();
        var tools = new List<string>();
        SkillPick? skills = null;
        var picks = new List<ToolPick>();
        if (fields.Multiclassing is { ValueKind: JsonValueKind.Object } m
            && m.TryGetProperty("proficienciesGained", out var gained) && gained.ValueKind == JsonValueKind.Object)
        {
            foreach (var a in Strings(gained, "armor"))
                armor.Add(a.ToLowerInvariant() switch
                {
                    "shield" or "shields" => "shields",
                    var x when x.EndsWith("armor", StringComparison.Ordinal) => x,
                    var x => x + " armor",
                });
            foreach (var w in Strings(gained, "weapons"))
                weapons.Add(w.ToLowerInvariant() is "simple" or "martial" ? $"{w.ToLowerInvariant()} weapons" : w.ToLowerInvariant());
            if (gained.TryGetProperty("skills", out var skillArr) && skillArr.ValueKind == JsonValueKind.Array)
                foreach (var entry in skillArr.EnumerateArray())
                {
                    if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("choose", out var choose)) continue;
                    var count = choose.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
                    var from = Strings(choose, "from").Select(s => s.ToLowerInvariant()).ToList();
                    skills = new SkillPick(count, from);
                    break;
                }
            if (gained.TryGetProperty("toolProficiencies", out var toolArr) && toolArr.ValueKind == JsonValueKind.Array)
                foreach (var entry in toolArr.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object))
                    foreach (var prop in entry.EnumerateObject())
                    {
                        if (prop.Value.ValueKind == JsonValueKind.True) tools.Add(prop.Name.ToLowerInvariant());
                        else if (prop.Value.ValueKind == JsonValueKind.Number && prop.Name.StartsWith("any", StringComparison.Ordinal))
                            picks.Add(new ToolPick(PickKind(prop.Name), prop.Value.GetInt32()));
                    }
        }
        return new MulticlassInfo(groups, armor, weapons, tools, skills, picks);
    }

    /// <summary>"anyMusicalInstrument" becomes "musical instrument".</summary>
    private static string PickKind(string key) =>
        TitleSplit().Replace(key[3..], " $1").Trim().ToLowerInvariant() is { Length: > 0 } k ? k : "tool";

    [GeneratedRegex("(?<!^)([A-Z])")]
    private static partial Regex TitleSplit();

    [GeneratedRegex(@"\{@\w+ ([^}]*)\}")]
    private static partial Regex Tag();

    /// <summary>A 5etools tag such as "{@item shortsword|phb|shortswords}" as its shown text.</summary>
    private static string CleanTag(string s) => Tag().Replace(s, m =>
    {
        var parts = m.Groups[1].Value.Split('|');
        return parts.Length >= 3 && parts[2].Length > 0 ? parts[2] : parts[0];
    });

    /// <summary>The string items of an array property; an object item such as druid's shield note counts as its "proficiency".</summary>
    private static IEnumerable<string> Strings(JsonElement obj, string property)
    {
        if (!obj.TryGetProperty(property, out var arr) || arr.ValueKind != JsonValueKind.Array) yield break;
        foreach (var e in arr.EnumerateArray())
        {
            if (e.ValueKind == JsonValueKind.String) yield return CleanTag(e.GetString()!);
            else if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty("proficiency", out var p) && p.ValueKind == JsonValueKind.String)
                yield return p.GetString()!;
        }
    }

    private static string? AbilityName(string key) => key.ToLowerInvariant() switch
    {
        "str" => "Strength", "dex" => "Dexterity", "con" => "Constitution",
        "int" => "Intelligence", "wis" => "Wisdom", "cha" => "Charisma",
        _ => null,
    };

    /// <summary>2014 <c>multiclassing.requirements</c>: <c>{"cha":13}</c>, <c>{"str":13,"cha":13}</c> (all of them) or
    /// <c>{"or":[{"str":13,"dex":13}]}</c> (any one of the listed scores).</summary>
    private static List<IReadOnlyList<AbilityRequirement>> FromRequirements(JsonElement? multiclassing)
    {
        var groups = new List<IReadOnlyList<AbilityRequirement>>();
        if (multiclassing is not { ValueKind: JsonValueKind.Object } m
            || !m.TryGetProperty("requirements", out var req) || req.ValueKind != JsonValueKind.Object)
            return groups;
        var all = new List<AbilityRequirement>();
        var any = new List<AbilityRequirement>();
        foreach (var p in req.EnumerateObject())
        {
            if (p.Name == "or" && p.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var option in p.Value.EnumerateArray().Where(o => o.ValueKind == JsonValueKind.Object))
                    foreach (var q in option.EnumerateObject())
                        if (AbilityName(q.Name) is { } a && q.Value.ValueKind == JsonValueKind.Number)
                            any.Add(new AbilityRequirement(a, q.Value.GetInt32()));
            }
            else if (AbilityName(p.Name) is { } ability && p.Value.ValueKind == JsonValueKind.Number)
                all.Add(new AbilityRequirement(ability, p.Value.GetInt32()));
        }
        if (any.Count == 0)
        {
            if (all.Count > 0) groups.Add(all);
            return groups;
        }
        groups.AddRange(any.Select(a => (IReadOnlyList<AbilityRequirement>)[.. all, a]));
        return groups;
    }

    /// <summary>2024 <c>primaryAbility</c>: <c>[{"str":true},{"dex":true}]</c> is Strength or Dexterity;
    /// <c>[{"str":true,"cha":true}]</c> is both. The 2024 rule asks for 13 in it.</summary>
    private static List<IReadOnlyList<AbilityRequirement>> FromPrimaryAbility(JsonElement? primary)
    {
        var groups = new List<IReadOnlyList<AbilityRequirement>>();
        if (primary is not { ValueKind: JsonValueKind.Array } arr) return groups;
        foreach (var option in arr.EnumerateArray().Where(o => o.ValueKind == JsonValueKind.Object))
        {
            var group = option.EnumerateObject()
                .Where(p => p.Value.ValueKind == JsonValueKind.True)
                .Select(p => AbilityName(p.Name)).OfType<string>()
                .Select(a => new AbilityRequirement(a, 13)).ToList();
            if (group.Count > 0) groups.Add(group);
        }
        return groups;
    }

    /// <summary>The rules of each named class, loaded from the class data (a class the books lack maps to null).</summary>
    public static async Task<Func<string, MulticlassInfo?>> LoadAsync(
        IClassDataSource? data, IEnumerable<string> classes, DndVersion edition, CancellationToken ct)
    {
        var infos = new Dictionary<string, MulticlassInfo?>(StringComparer.OrdinalIgnoreCase);
        if (data is not null)
        {
            // All the classes at once: on a cold cache each is a store round trip.
            var names = classes.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var loaded = await Task.WhenAll(names.Select(async name => Parse((await data.GetClassAsync(name, edition, ct))?.Fields, edition)));
            for (var i = 0; i < names.Count; i++) infos[names[i]] = loaded[i];
        }
        return name => infos.GetValueOrDefault(name);
    }

    // ---------------------------------------------------------------- the rules

    private static int Score(CharacterSheet s, string ability) => ability switch
    {
        "Strength" => s.Strength, "Dexterity" => s.Dexterity, "Constitution" => s.Constitution,
        "Intelligence" => s.Intelligence, "Wisdom" => s.Wisdom, _ => s.Charisma,
    };

    private static bool Met(MulticlassInfo info, CharacterSheet sheet) =>
        info.Requirement.Count == 0 || info.Requirement.Any(group => group.All(r => Score(sheet, r.Ability) >= r.Minimum));

    public static string NotOnFile(string @class) => $"multiclass rules for {@class} aren't in the books on file";

    /// <summary>Whether the hero may take a first level in <paramref name="class"/>: the ability scores of the new class AND of
    /// every class the hero already has (2014 PHB p.163; 2024: the primary ability of each).</summary>
    public static PrereqResult CanMulticlassInto(string @class, CharacterSheet sheet, Func<string, MulticlassInfo?> info)
    {
        var target = info(@class);
        if (target is null) return new PrereqResult(false, $"{char.ToUpperInvariant(NotOnFile(@class)[0])}{NotOnFile(@class)[1..]}.");
        if (!Met(target, sheet))
            return new PrereqResult(false, $"Requires {Requirement(target)}.");
        foreach (var current in sheet.Classes.Select(c => c.Class).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (info(current) is not { } currentInfo) continue;
            if (!Met(currentInfo, sheet))
                return new PrereqResult(false, $"Requires {Requirement(currentInfo)} for your current {current} levels.");
        }
        return new PrereqResult(true, "");
    }

    /// <summary>The prerequisite as the rule prints it ("Dexterity 13 and Wisdom 13", "Strength 13 or Dexterity 13").</summary>
    public static string Requirement(MulticlassInfo info) =>
        info.Requirement.Count == 0 ? "no ability score" : string.Join(" or ", info.Requirement.Select(g => string.Join(" and ", g.Select(r => $"{r.Ability} {r.Minimum}"))));

    /// <summary>What the class grants as a multiclass, as the rule prints it, picks included ("one skill of your choice").</summary>
    public static IReadOnlyList<string> Proficiencies(MulticlassInfo info)
    {
        var list = new List<string>();
        list.AddRange(info.Armor);
        list.AddRange(info.Weapons);
        list.AddRange(info.Tools);
        if (info.Skills is { } s) list.Add($"{Number(s.Count)} skill{(s.Count == 1 ? "" : "s")} of your choice");
        foreach (var t in info.ToolPicks) list.Add($"{Number(t.Count)} {t.Kind} of your choice");
        return list;
    }

    private static string Number(int n) => n switch { 1 => "one", 2 => "two", 3 => "three", _ => n.ToString() };
}

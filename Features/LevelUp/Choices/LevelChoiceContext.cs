using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>Everything the plan of one level works out before the first choice is asked. Read only.</summary>
internal sealed class LevelChoiceContext(IClassDataSource data)
{
    /// <summary>The hero before this level.</summary>
    public required CharacterSheet Sheet { get; init; }

    /// <summary>The class name as it was asked for; the option lists use it.</summary>
    public required string ClassName { get; init; }

    public required ClassData Class { get; init; }
    public required int ClassLevel { get; init; }
    public required int TotalLevel { get; init; }
    public required DndVersion Edition { get; init; }

    /// <summary>The planner's answer. Its features leave out a subclass picked in this step; see <see cref="Gains"/>.</summary>
    public required LevelUpDelta Delta { get; init; }

    /// <summary>The class and subclass features of this level, also of a subclass picked in this step.</summary>
    public required IReadOnlyList<FeatureGain> Gains { get; init; }

    /// <summary>The subclass held, or picked in this step; empty when there is none.</summary>
    public required string SubclassName { get; init; }

    /// <summary>Its data; null when there is none or it is not on file.</summary>
    public required SubclassFields? Subclass { get; init; }

    public required SubclassSpellTable? SubclassTable { get; init; }

    /// <summary>The class as a spellcaster after this level, with the subclass that counts for casting.</summary>
    public required ClassLevel CasterClass { get; init; }

    public ProgressionRow? Row => Class.Table.FirstOrDefault(r => r.Level == ClassLevel);

    public ProgressionRow? PreviousRow => Class.Table.FirstOrDefault(r => r.Level == ClassLevel - 1);

    /// <summary>How much a progression table column grows at this level.</summary>
    public int Diff(Func<ProgressionRow, int?> column) =>
        (Row is { } row ? column(row) ?? 0 : 0) - (PreviousRow is { } previous ? column(previous) ?? 0 : 0);

    public int HighestSpellLevel => SpellAccess.For(CasterClass, Edition).HighestLevel;

    public bool IsCaster => HighestSpellLevel > 0;

    public bool IsThirdCaster => MulticlassSpellcasting.Classify(CasterClass) == CasterType.Third;

    /// <summary>Third casters pick from the Wizard list; null = the class's own list.</summary>
    public string? SpellListClass => IsThirdCaster ? "Wizard" : null;

    /// <summary>Class tables keep priority; a class whose table has no spell columns (Fighter, Rogue) reads its subclass
    /// data.</summary>
    public bool SpellsFromSubclass =>
        !Class.Table.Any(r => r.Cantrips is not null || r.SpellsKnown is not null || r.Prepared is not null)
        && (SubclassTable is not null || IsThirdCaster);

    /// <summary>A 2024 hero takes an Epic Boon here, in place of the ability increase.</summary>
    public bool EpicBoonDue => Edition == DndVersion.Edition2024
        && (ClassLevel == 19 || Delta.FeaturesGained.Any(f => f.Name.Contains("Epic Boon", StringComparison.OrdinalIgnoreCase)));

    /// <summary>The book's picks for this class, when the hero takes it while already having another; null otherwise.</summary>
    public MulticlassRules.MulticlassInfo? Multiclassing() =>
        Sheet.Classes.Count > 0
        && !Sheet.Classes.Any(c => string.Equals(c.Class, ClassName, StringComparison.OrdinalIgnoreCase))
            ? MulticlassRules.Parse(Class.Fields, Edition)
            : null;

    /// <summary>The skill pick of the hero's very first class: how many, and from which.</summary>
    public (int Count, IReadOnlyList<string> From) ClassSkills()
    {
        if (Class.Fields.StartingProficiencies is not { ValueKind: JsonValueKind.Object } obj
            || !obj.TryGetProperty("skills", out var skills) || skills.ValueKind != JsonValueKind.Array)
            return (0, []);
        foreach (var entry in skills.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object) continue;
            // {"any": 3}, a Bard's: that many of all skills.
            if (entry.TryGetProperty("any", out var any) && any.ValueKind == JsonValueKind.Number)
                return (any.GetInt32(), RetrievalOriginData.AllSkills);
            if (!entry.TryGetProperty("choose", out var choose)) continue;
            var count = choose.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
            var from = choose.TryGetProperty("from", out var f) && f.ValueKind == JsonValueKind.Array
                ? f.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).ToList()
                : [];
            return (count, from);
        }
        return (0, []);
    }

    /// <summary>True when a class feature of this level names the pick (the planner's marker).</summary>
    public bool Asks(string marker) => Delta.OpenChoices.Any(o =>
        o.Kind == OpenChoiceKind.ClassSpecific && o.Label.Contains(marker, StringComparison.OrdinalIgnoreCase));

    /// <summary>The new picks the subclass's <c>optionalfeatureProgression</c> gives at this level, by feature type code
    /// (Battle Master maneuvers), also for a subclass picked in this step.</summary>
    public IEnumerable<(string Code, int Count)> SubclassPicks()
    {
        if (Subclass?.OptionalfeatureProgression is not { ValueKind: JsonValueKind.Array } entries) yield break;
        foreach (var entry in entries.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("progression", out var progression)) continue;
            // The table holds the total known at each level, so the pick is the difference.
            var count = Total(progression, ClassLevel) - Total(progression, ClassLevel - 1);
            if (count <= 0) continue;
            foreach (var code in ClassDataSource.FeatureTypes(entry))
                yield return (code, count);
        }

        // 5etools writes the totals by level as {"3": 3, "7": 5} or as one number per level.
        static int Total(JsonElement progression, int level)
        {
            if (progression.ValueKind == JsonValueKind.Array)
                return level >= 1 && level <= progression.GetArrayLength() ? progression[level - 1].GetInt32() : 0;
            if (progression.ValueKind != JsonValueKind.Object) return 0;
            return progression.EnumerateObject()
                .Select(p => (Level: int.TryParse(p.Name, out var l) ? l : int.MaxValue, Value: p.Value.GetInt32()))
                .Where(p => p.Level <= level)
                .OrderBy(p => p.Level)
                .Select(p => p.Value)
                .LastOrDefault();
        }
    }

    /// <summary>The count of the first subclass pick whose code starts with <paramref name="prefix"/>; null: none.</summary>
    public int? SubclassPick(string prefix) => SubclassPicks()
        .Where(p => p.Code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        .Select(p => (int?)p.Count)
        .FirstOrDefault();

    /// <param name="listClass">The class whose list is read, when it is not <see cref="ClassName"/>.</param>
    public Task<IReadOnlyList<CitedOption>> OptionsAsync(
        ChoiceListKind kind, CancellationToken ct, int spellLevel = 0, string? listClass = null) =>
        data.OptionsAsync(kind, listClass ?? ClassName, spellLevel, Edition, ct);

    /// <summary>Offered feats and named picks the hero already has and the corpus does not mark repeatable.</summary>
    public IReadOnlyList<string> Owned(IReadOnlyList<CitedOption> options) =>
    [
        .. options.Where(o => !o.Repeatable
                && Sheet.Features.Any(f => string.Equals(f.Name, o.Name, StringComparison.OrdinalIgnoreCase)))
            .Select(o => o.Name),
    ];
}

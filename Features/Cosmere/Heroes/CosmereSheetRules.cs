using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>One world's handbook as the heroes' rules need it.</summary>
/// <param name="Skills">Every hero's skills with their attribute, in the book's order.</param>
/// <param name="Records">The entries a sheet may name, by id.</param>
public sealed record HeroRulebook(
    HeroRules Rules, LevelTable Levels, IReadOnlyList<SkillGain> Skills, IReadOnlyDictionary<string, CosmereRecord> Records)
{
    /// <summary>The book's talents, found once: the rules ask for them again and again.</summary>
    internal TalentIndex Talents { get; } = new([.. Records.Values.Where(r => r.Kind == HeroRecords.Talent)]);

    /// <exception cref="FormatException">The book's entries don't give what a hero needs.</exception>
    public static HeroRulebook Of(HeroRules rules, IReadOnlyList<CosmereRecord> records)
    {
        var levels = records.FirstOrDefault(r => r.Kind == LevelTable.Kind) ?? throw new FormatException("The book has no level table.");
        return new(rules, LevelTable.Of(levels),
            [
                .. records.Where(r => r.Kind == HeroRecords.Skill).Select(r => new SkillGain(
                    r.Name, Enum.Parse<CosmereAttribute>(r.Fields.GetProperty("attribute").GetString() ?? ""))),
            ],
            records.ToDictionary(r => r.Id, StringComparer.Ordinal));
    }
}

/// <summary>A book's talents by the names their conditions link them with.</summary>
internal sealed class TalentIndex(IReadOnlyList<CosmereRecord> all)
{
    private readonly ILookup<string, CosmereRecord> _full = all.ToLookup(t => HeroRecords.Full(t.Name), StringComparer.Ordinal);
    private readonly ILookup<string, CosmereRecord> _plain = all.ToLookup(t => HeroRecords.Plain(t.Name), StringComparer.Ordinal);
    private readonly ILookup<string, CosmereRecord> _trees = all.ToLookup(t => t.Tree(), StringComparer.Ordinal);

    public IEnumerable<CosmereRecord> Named(string name) => _full[HeroRecords.Full(name)];

    /// <summary>Those of the name without its addition in brackets.</summary>
    public IEnumerable<CosmereRecord> Alike(string name) => _plain[HeroRecords.Plain(name)];

    public IEnumerable<CosmereRecord> OfTree(string tree) => _trees[tree];
}

/// <summary>The kinds of entries heroes are made of.</summary>
public static class HeroRecords
{
    public const string Skill = "skill";
    public const string Talent = "talent";
    public const string Ancestry = "ancestry";
    public const string Culture = "culture";
    public const string Armor = "armor";
    public const string Weapon = "weapon";
    public const string Equipment = "equipment";
    public const string Fabrial = "fabrial";
    public const string Kit = "starting-kit";
    public const string Form = "singer-form";
    public const string ReadyMade = "hero";
    public const string Condition = "condition";

    /// <summary>The names a talent's entry or tree gives, by the words a reader compares: no key in brackets, one apostrophe.</summary>
    public static string Plain(string name)
    {
        var bracket = name.IndexOf(" (", StringComparison.Ordinal);
        return Full(bracket < 0 ? name : name[..bracket]);
    }

    /// <summary>The whole name, key and all, by which two talents are the same.</summary>
    public static string Full(string name) => name.Replace('’', '\'').Trim().ToLowerInvariant();

    /// <summary>The era the entry belongs to; null for all.</summary>
    public static int? Era(this CosmereRecord record) =>
        record.Fields.TryGetProperty("era", out var era) && era.ValueKind == System.Text.Json.JsonValueKind.Number ? era.GetInt32() : null;

    public static string Tree(this CosmereRecord talent) =>
        talent.Fields.TryGetProperty("tree", out var tree) ? tree.GetString() ?? "" : "";
}

/// <param name="Amount">Null when the book says it in words.</param>
public sealed record WorkedNumber(int? Amount, string Text);

/// <param name="Ranks">All ranks that count, those a talent adds included.</param>
/// <param name="OwnRanks">Those without a studied one, which opens no talent.</param>
public sealed record WorkedSkill(string Name, CosmereAttribute Attribute, int Ranks, int Modifier, int OwnRanks);

/// <param name="Reminders">Sentences of the hero's talents and form that hold only at times, so they are not counted.</param>
public sealed record WorkedSheet(
    int Tier, IReadOnlyDictionary<CosmereAttribute, int> Attributes,
    IReadOnlyDictionary<CosmereNumber, WorkedNumber> Numbers, IReadOnlyList<WorkedSkill> Skills,
    IReadOnlyList<CosmereExpertise> Expertises, IReadOnlyList<string> Reminders);

/// <summary>What follows from a hero's choices by the book. Pure, and nothing of it is stored.</summary>
public static class CosmereSheetRules
{
    private const string DeflectValue = "deflectValue";

    /// <summary>A number's name in words.</summary>
    public static string Title(this CosmereNumber number) => number switch
    {
        CosmereNumber.PhysicalDefense => "Physical defense",
        CosmereNumber.CognitiveDefense => "Cognitive defense",
        CosmereNumber.SpiritualDefense => "Spiritual defense",
        CosmereNumber.RecoveryDie => "Recovery die",
        _ => number.ToString(),
    };

    public static WorkedSheet Work(CosmereSheet sheet, HeroRulebook book)
    {
        var held = Held(sheet, book.Rules);
        var effects = Active(sheet, book.Rules);
        var tier = book.Levels[sheet.Level].Tier;

        var attributes = Enum.GetValues<CosmereAttribute>().ToDictionary(
            a => a,
            a => sheet.Attributes.GetValueOrDefault(a)
                 + effects.SelectMany(e => e.Attributes ?? []).Where(c => c.Attribute == a).Sum(c => c.By));

        return new WorkedSheet(
            tier, attributes, Numbers(sheet, book, effects, attributes, tier), Skills(sheet, book, effects, attributes),
            Expertises(sheet, effects), [.. held.Where(e => e.Conditional).Select(e => e.Says).Distinct()]);
    }

    /// <summary>The effects that count now.</summary>
    internal static List<HeroEffect> Active(CosmereSheet sheet, HeroRules rules) =>
        [.. Held(sheet, rules).Where(e => !e.Conditional)];

    /// <summary>What the hero's talents, form and gifts do: once for each time the hero has one of them.</summary>
    private static List<HeroEffect> Held(CosmereSheet sheet, HeroRules rules)
    {
        string[] sources = [.. sheet.Talents.Select(t => t.Id), .. sheet.Gifts, .. sheet.Form is { } form ? [form] : Array.Empty<string>()];
        return [.. sources.SelectMany(s => rules.Effects.Where(e => e.Records.Contains(s) && e.AfterIdeal <= sheet.Ideals))];
    }

    private static Dictionary<CosmereNumber, WorkedNumber> Numbers(
        CosmereSheet sheet, HeroRulebook book, List<HeroEffect> effects,
        Dictionary<CosmereAttribute, int> attributes, int tier)
    {
        var changes = effects.SelectMany(e => e.Numbers ?? []).ToList();
        int Added(CosmereNumber number) => sheet.Adjustments.GetValueOrDefault(number) + changes
            .Where(c => c.Number == number && !c.InsteadOfArmor)
            .Sum(c => c.By * c.Per switch { Per.Once => 1, Per.Level => sheet.Level, Per.Tier => tier, _ => throw new InvalidOperationException() });
        static WorkedNumber Plain(int amount) => new(Math.Max(0, amount), Math.Max(0, amount).ToString());

        var numbers = new Dictionary<CosmereNumber, WorkedNumber>
        {
            [CosmereNumber.Health] =
                Plain(book.Levels.Health(sheet.Level, attributes[CosmereAttribute.Strength]) + Added(CosmereNumber.Health)),
            [CosmereNumber.Deflect] = Plain(Deflect(sheet, book, changes) + Added(CosmereNumber.Deflect)),
        };
        foreach (var rule in book.Rules.Numbers)
        {
            var scores = rule.Attributes.Select(a => attributes[a]);
            numbers[rule.Number] = rule.Unlocked && !effects.Any(e => e.Unlocks == rule.Number)
                ? Plain(0)
                : Plain(rule.Base + (rule.HigherOf ? scores.Max() : scores.Sum()) + Added(rule.Number));
        }

        foreach (var rule in book.Rules.Steps)
        {
            var score = attributes[rule.Attribute];
            var row = rule.Rows.LastOrDefault(r => r.From <= score) ?? rule.Rows[0];
            var added = Added(rule.Number);
            numbers[rule.Number] = row.Amount is not { } amount || added == 0
                ? new WorkedNumber(row.Amount, row.Text)
                : new WorkedNumber(amount + added, row.Text.Replace(amount.ToString(), (amount + added).ToString()));
        }

        return numbers;
    }

    // Armour gives its value while it is worn, one suit at a time; a form's own does not add to it.
    private static int Deflect(CosmereSheet sheet, HeroRulebook book, List<NumberChange> changes) => sheet.Equipment
        .Where(i => i is { Worn: true, RecordId: not null })
        .Select(i => DeflectOf(book.Records.GetValueOrDefault(i.RecordId!)))
        .Concat(changes.Where(c => c is { Number: CosmereNumber.Deflect, InsteadOfArmor: true }).Select(c => c.By))
        .DefaultIfEmpty(0).Max();

    internal static int DeflectOf(CosmereRecord? armour) =>
        armour is not null && armour.Fields.TryGetProperty(DeflectValue, out var value) && int.TryParse(value.GetString(), out var deflect)
            ? deflect
            : 0;

    private static List<WorkedSkill> Skills(
        CosmereSheet sheet, HeroRulebook book, List<HeroEffect> effects, Dictionary<CosmereAttribute, int> attributes)
    {
        var gained = effects.SelectMany(e => e.Skills ?? []).ToList();
        var studied = sheet.StudiedSkills.Take(effects.Sum(e => e.Study?.Skills ?? 0)).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. book.Skills.Concat(gained.DistinctBy(s => s.Name).Where(g => book.Skills.All(s => s.Name != g.Name))).Select(skill =>
            {
                var own = sheet.SkillRanks.GetValueOrDefault(skill.Name) + (gained.Any(g => g.Name == skill.Name) ? 1 : 0);
                var ranks = own + (studied.Contains(skill.Name) ? 1 : 0);
                return new WorkedSkill(skill.Name, skill.Attribute, ranks, attributes[skill.Attribute] + ranks, own);
            }),
        ];
    }

    private static List<CosmereExpertise> Expertises(CosmereSheet sheet, List<HeroEffect> effects) =>
    [
        .. sheet.Expertises
            .Concat(effects.SelectMany(e => e.Expertises ?? []).Where(g => g.Name is not null)
                .Select(g => new CosmereExpertise(g.Kinds[0], g.Name!)))
            .Concat(sheet.Talents.SelectMany(t => t.Expertises ?? []))
            .Concat(sheet.StudiedExpertises.Take(effects.Sum(e => e.Study?.Expertises ?? 0)))
            .Distinct(),
    ];
}
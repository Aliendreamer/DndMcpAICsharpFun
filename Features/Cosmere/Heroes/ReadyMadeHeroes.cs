using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="Unread">What the page prints and the handbook doesn't explain, in the page's words.</param>
public sealed record ReadyMadeHero(string Id, string Name, CosmereSheet Sheet, int Money, IReadOnlyList<string> Unread);

/// <summary>
/// Reads the character sheets some books print as the choices behind them. The numbers of the page are not taken over:
/// they follow from the choices, and a test compares them with the page.
/// </summary>
public static partial class ReadyMadeHeroes
{
    private sealed record PrintedTalent(string Name, string Text);

    private sealed record PrintedSkill(string Name, int Modifier, int Ranks);

    public static ReadyMadeHero Read(CosmereRecord hero, HeroRulebook book, CosmereWorld world)
    {
        var unread = new List<string>();
        var records = book.Records.Values;
        var level = hero.Fields.GetProperty("level").GetInt32();
        var printedPaths = Text(hero, "paths");
        var paths = book.Rules.Paths.Where(p => Word(printedPaths, p.Name)).ToList();
        var start = paths.FirstOrDefault(p => p.CanStart);
        if (start is null) unread.Add(printedPaths);
        var ancestry = records.FirstOrDefault(r => r.Kind == HeroRecords.Ancestry && Same(r.Name, Text(hero, "ancestry")));
        if (ancestry is null) unread.Add(Text(hero, "ancestry"));

        var printedTalents = List(hero, "talents")
            .Select(t => new PrintedTalent(Text(t, "name"), Text(t, "text"))).ToList();
        var form = records.FirstOrDefault(r => r.Kind == HeroRecords.Form && printedTalents.Any(t =>
            t.Text.Contains($"{r.Name} (current)", StringComparison.OrdinalIgnoreCase)));
        var talents = Talents(printedTalents, book, paths, ancestry, level, unread);

        // Spoken once its goal is reached: a later one can't be spoken before it.
        var goals = List(hero, "goals").Select(g => Goal(g.GetString() ?? "")).ToList();
        var ideals = book.Rules.Ideals
            .TakeWhile(i => goals.Any(g => g.Marks == CosmereGoal.Reached && g.Text.StartsWith(i.Says, StringComparison.Ordinal))).Count();

        var sheet = new CosmereSheet
        {
            World = world,
            Level = level,
            Ancestry = ancestry?.Id ?? "",
            StartingPath = start?.Name ?? "",
            Talents = talents,
            Form = form?.Id,
            Ideals = ideals,
            Purpose = Text(hero, "purpose"),
            Obstacle = Text(hero, "obstacle"),
            Goals = goals,
            Connections = Text(hero, "connections"),
            Notes = hero.Text,
            Equipment = Equipment(hero, book),
        };
        sheet = sheet with { Attributes = Attributes(hero, book, sheet) };
        sheet = Skills(hero, book, sheet, start, printedTalents, unread);
        sheet = Expertises(hero, book, sheet, printedTalents);
        return new(hero.Id, hero.Name, sheet, hero.Fields.TryGetProperty("marks", out var marks) ? marks.GetInt32() : 0, unread);
    }

    // The page names a talent without its tree: it is one of the hero's own paths or ancestry, else of a path a bonus
    // talent may come from.
    private static List<TakenTalent> Talents(
        IReadOnlyList<PrintedTalent> printed, HeroRulebook book, IReadOnlyList<HeroPath> paths, CosmereRecord? ancestry, int level,
        List<string> unread)
    {
        var own = paths.SelectMany(p => p.Trees)
            .Concat(book.Rules.Ancestries.Where(a => a.Record == ancestry?.Id && a.Tree is not null).Select(a => a.Tree!))
            .ToHashSet(StringComparer.Ordinal);
        var heroic = book.Rules.Paths.Where(p => p.Kind == PathKind.Heroic).SelectMany(p => p.Trees).ToHashSet(StringComparer.Ordinal);
        var orders = paths.Select(p => p.Name).ToList();
        var found = new List<string>();
        foreach (var talent in printed)
        {
            var named = book.Records.Values
                .Where(r => r.Kind == HeroRecords.Talent && HeroRecords.Plain(r.Name) == HeroRecords.Plain(talent.Name)).ToList();
            var chosen = named.Where(r => own.Contains(r.Tree())).ToList();
            if (chosen.Count == 0) chosen = [.. named.Where(r => heroic.Contains(r.Tree()))];
            if (chosen.Count > 1) // the same talent of several paths, such as each order's first one
                chosen = [.. chosen.Where(r => orders.Any(o => Word(talent.Name, o) && r.Tree() == o)).DefaultIfEmpty(chosen[0])];
            if (chosen.Count == 1) found.Add(chosen[0].Id);
            // An action or a surge that comes with a talent stands in the page's list too.
            else if (!book.Records.Values.Any(r => r.Kind is "action" or "surge" && Same(r.Name, talent.Name))) unread.Add(talent.Name);
        }

        // The page doesn't say when each was taken: what everyone starts with first, then one a level in the page's order.
        var first = book.Levels[1].Talents + book.Rules.Ancestries
            .Where(a => a.Record == ancestry?.Id)
            .Sum(a => a.Talents.Count + a.Bonus.Count(b => b.Levels.Contains(1)));
        var starting = paths.FirstOrDefault(p => p.CanStart)?.KeyTalent;
        var given = book.Rules.Ancestries.Where(a => a.Record == ancestry?.Id).SelectMany(a => a.Talents).ToList();
        return
        [
            .. found.Distinct().OrderBy(id => id == starting ? 0 : given.Contains(id) ? 1 : 2)
                .Select((id, i) => new TakenTalent(id, Math.Clamp(i - first + 2, 1, level))),
        ];
    }

    // What a form or a talent adds is printed with the rest.
    private static Dictionary<CosmereAttribute, int> Attributes(CosmereRecord hero, HeroRulebook book, CosmereSheet sheet)
    {
        var added = CosmereSheetRules.Work(sheet, book).Attributes;
        var printed = hero.Fields.GetProperty("attributes");
        return Enum.GetValues<CosmereAttribute>().ToDictionary(
            a => a, a => printed.GetProperty(a.ToString().ToLowerInvariant()).GetInt32() - added[a]);
    }

    private static CosmereSheet Skills(
        CosmereRecord hero, HeroRulebook book, CosmereSheet sheet, HeroPath? start, IReadOnlyList<PrintedTalent> talents,
        List<string> unread)
    {
        var printed = new List<PrintedSkill>();
        foreach (var line in List(hero, "skills").Select(s => s.GetString() ?? ""))
        {
            if (SkillLine().Match(line) is not { Success: true } match) unread.Add(line);
            else printed.Add(new(match.Groups["name"].Value, Int(match.Groups["modifier"].Value), Int(match.Groups["ranks"].Value)));
        }

        // The talent that lets skills be studied names them in brackets, after the expertise.
        var study = StudyOf(book, sheet);
        var names = book.Skills.Select(s => s.Name).ToHashSet(StringComparer.Ordinal);
        var studied = study.Skills == 0 ? [] : talents.SelectMany(t => InBrackets().Matches(t.Text))
            .Select(m => Names(m.Groups[1].Value)).FirstOrDefault(found => found.Count > 0 && found.All(names.Contains)) ?? [];

        var before = CosmereSheetRules.Work(sheet with { StudiedSkills = studied }, book);
        var ranks = printed.ToDictionary(p => p.Name, p => p.Ranks - (before.Skills.FirstOrDefault(s => s.Name == p.Name)?.Ranks ?? 0));

        // A rank whose own number doesn't have it is a misprint when the hero would have too many.
        var allowed = book.Levels.Until(sheet.Level).Sum(r => r.SkillRanks) + (start?.StartingSkill is null ? 0 : 1);
        foreach (var skill in printed.Where(p => p.Ranks > 0))
        {
            if (ranks.Values.Sum() <= allowed) break;
            var attribute = before.Skills.FirstOrDefault(s => s.Name == skill.Name)?.Attribute;
            if (attribute is { } a && skill.Modifier == before.Attributes[a]) ranks[skill.Name] = 0;
        }

        return sheet with { StudiedSkills = studied, SkillRanks = ranks.Where(r => r.Value > 0).ToDictionary() };
    }

    private static CosmereSheet Expertises(
        CosmereRecord hero, HeroRulebook book, CosmereSheet sheet, IReadOnlyList<PrintedTalent> talents)
    {
        var given = CosmereSheetRules.Work(sheet, book).Expertises;
        var printed = List(hero, "expertises")
            .Select(e => ExpertiseLine().Match(Text(e, "name")))
            .SelectMany(m => Names(m.Groups["names"].Value).Select(n => new CosmereExpertise(KindOf(m.Groups["kind"].Value, n, book), n)))
            .Where(e => !given.Any(g => Same(g.Name, e.Name)))
            .ToList();

        var study = StudyOf(book, sheet);
        var studied = printed.Where(e => talents.Any(t => InBrackets().Matches(t.Text).Any(m => Same(m.Groups[1].Value, e.Name))))
            .Take(study.Expertises).ToList();
        printed.RemoveAll(studied.Contains);

        // What a talent lets the player choose is kept with the talent.
        var taken = new List<TakenTalent>();
        foreach (var talent in sheet.Talents)
        {
            var chosen = new List<CosmereExpertise>();
            foreach (var gain in book.Rules.Effects.Where(e => !e.Conditional && e.Records.Contains(talent.Id))
                         .SelectMany(e => e.Expertises ?? []).Where(g => g.Name is null))
            {
                if (printed.FirstOrDefault(e => gain.Kinds.Contains(e.Kind) && (gain.Of is null || gain.Of.Contains(e.Name))) is not { } one) continue;
                chosen.Add(one);
                printed.Remove(one);
            }

            taken.Add(chosen.Count > 0 ? talent with { Expertises = chosen } : talent);
        }

        return sheet with { Talents = taken, Expertises = printed, StudiedExpertises = studied };
    }

    private static (int Skills, int Expertises) StudyOf(HeroRulebook book, CosmereSheet sheet)
    {
        var study = CosmereSheetRules.Active(sheet, book.Rules).Where(e => e.Study is not null).Select(e => e.Study!).ToList();
        return (study.Sum(s => s.Skills), study.Sum(s => s.Expertises));
    }

    private static ExpertiseKind KindOf(string printed, string name, HeroRulebook book)
    {
        if (Enum.TryParse<ExpertiseKind>(printed, ignoreCase: true, out var kind)) return kind;
        bool Is(string record) => book.Records.Values.Any(r => r.Kind == record && Same(r.Name, name));
        return Is(HeroRecords.Culture) ? ExpertiseKind.Cultural
            : Is(HeroRecords.Weapon) ? ExpertiseKind.Weapon
            : Is(HeroRecords.Armor) ? ExpertiseKind.Armor
            : ExpertiseKind.Utility;
    }

    // Worn is the armour with the highest deflect value: the page prints that one's.
    private static List<CosmereItem> Equipment(CosmereRecord hero, HeroRulebook book)
    {
        var armour = book.Records.Values.Where(r => r.Kind == HeroRecords.Armor).OrderByDescending(r => r.Name.Length).ToList();
        var items = List(hero, "equipment").Select(e => e.GetString() ?? "")
            .Where(l => !l.EndsWith(':') && !l.StartsWith('('))
            .Select(line =>
            {
                var printed = DeflectLine().Match(line);
                var suit = !printed.Success ? null : armour.FirstOrDefault(a =>
                    CosmereSheetRules.DeflectOf(a) == Int(printed.Groups[1].Value) && Word(line, a.Name));
                return (Item: new CosmereItem(line, RecordId: suit?.Id), Deflect: suit is null ? 0 : CosmereSheetRules.DeflectOf(suit));
            }).ToList();
        var worn = items.Where(i => i.Item.RecordId is not null).OrderByDescending(i => i.Deflect).Select(i => i.Item).FirstOrDefault();
        return [.. items.Select(i => ReferenceEquals(i.Item, worn) ? i.Item with { Worn = true } : i.Item)];
    }

    private static CosmereGoal Goal(string printed) =>
        GoalLine().Match(printed) is { Success: true } goal
            ? new(goal.Groups[1].Value.Trim(), Math.Min(CosmereGoal.Reached, Int(goal.Groups[2].Value)))
            : new(printed, 0);

    private static IReadOnlyList<string> Names(string text) =>
        [.. text.Split([", ", " and "], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

    // "Knives" and "Knife" are one expertise.
    private static bool Same(string a, string b) => One(a) == One(b);

    private static string One(string name)
    {
        var plain = HeroRecords.Plain(name);
        return plain.EndsWith("ves", StringComparison.Ordinal) ? plain[..^3] + "fe" : plain.TrimEnd('s');
    }

    private static bool Word(string text, string name) =>
        Regex.IsMatch(text, $@"\b{Regex.Escape(name)}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static int Int(string digits) => digits.Length == 0 ? 0 : int.Parse(digits, CultureInfo.InvariantCulture);

    private static string Text(CosmereRecord record, string field) => Text(record.Fields, field);

    private static string Text(JsonElement of, string field) =>
        of.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : "";

    private static IEnumerable<JsonElement> List(CosmereRecord record, string field) =>
        record.Fields.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.Array ? value.EnumerateArray() : [];

    [GeneratedRegex(@"^(?<name>.+?) (?<modifier>\d+)(?: \((?<ranks>\d+) ranks?\))?$")]
    private static partial Regex SkillLine();

    [GeneratedRegex(@"^(?<names>.+?)(?: \((?<kind>\w+)\))?$")]
    private static partial Regex ExpertiseLine();

    [GeneratedRegex(@"\(([^()]+)\)")]
    private static partial Regex InBrackets();

    [GeneratedRegex(@"\(Deflect (\d+)")]
    private static partial Regex DeflectLine();

    [GeneratedRegex(@"^(.+?)\.?\s*\((\d) of \d\)$")]
    private static partial Regex GoalLine();
}
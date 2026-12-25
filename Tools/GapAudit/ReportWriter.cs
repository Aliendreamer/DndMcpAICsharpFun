using System.Text;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit.Sources;

namespace DndMcpAICsharpFun.Tools.GapAudit;

/// <summary>
/// The markdown report. It is committed to a public repository: of a source it shows entity names and short facts,
/// never prose, code or a local path. Same input, same text.
/// </summary>
public static class ReportWriter
{
    private const int LongestSample = 40;
    private const int Samples = 3;

    private static (string Title, string Licence) About(SourceId source) => source switch
    {
        SourceId.Foundry => ("Foundry dnd5e", "content CC-BY-4.0, credit required; code MIT"),
        SourceId.Aurora => ("Aurora elements", "no licence stated; facts only"),
        SourceId.MpmbImports => ("MPMB imports (safety-orange)", "no licence stated; facts only"),
        SourceId.MpmbSheet => ("MPMB record sheet", "GPL-3.0, facts only"),
        _ => throw new ArgumentOutOfRangeException(nameof(source)),
    };

    public static string Write(
        IReadOnlyList<OurEntity> corpus, IReadOnlyList<(SourceId Source, SourceRead Read)> sources, AuditArgs options)
    {
        var report = new StringBuilder();
        void Line(string text = "") => report.Append(text).Append('\n');

        Line("# Canonical data gaps");
        Line();
        Line("Written by `Tools/GapAudit`; run it again instead of editing this file. Nothing was filled: filling a gap is a later decision, per field.");
        Line();
        Line($"- Left out of our book files: {string.Join(", ", OurCorpus.LeftOut.Select(s => $"`{s}`"))}. Declined entities are not compared.");
        Line("- Feature use counts and prose are not compared.");
        Line("- **same**: we hold this value. **added**: the source holds it and we do not. **differs**: we hold another value; which side is right was not checked.");
        Line("- **elsewhere**: we hold it in a list of the book file. **removed**: a review set our field to nothing.");
        Line("- **our book prints ours**: of the entries that differ, those whose value stands in the text of our book (hit points, armour class, challenge rating, spell school).");
        Line("- **charges**: only where the source's own text speaks of charges. Any other count of uses is **uses**, how often a day or in all.");
        if (options.Types.Count > 0)
            Line($"- Only these types: {string.Join(", ", options.Types.Order())}.");
        if (options.Fields.Count > 0)
            Line($"- Only these fields: {string.Join(", ", options.Fields.Order(StringComparer.Ordinal).Select(Escape))}.");
        Line();
        Line("## Licences");
        Line();
        Line("| source | licence |");
        Line("| --- | --- |");
        foreach (var (source, _) in sources)
            Line($"| {About(source).Title} | {About(source).Licence} |");

        // A short book key of one source may be named only in another's files (the record sheet uses the imports' keys).
        var titles = sources.SelectMany(s => s.Read.BookTitles)
            .GroupBy(t => t.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.Ordinal);
        foreach (var (source, read) in sources)
            Source(Line, corpus, source, read, titles, options);

        return report.ToString();
    }

    private static void Source(
        Action<string> line, IReadOnlyList<OurEntity> corpus, SourceId source, SourceRead read,
        IReadOnlyDictionary<string, string> titles, AuditArgs options)
    {
        var title = About(source).Title;
        var match = Matcher.Match(corpus, read.Entries, titles);
        bool Wanted(EntityType type) => options.Types.Count == 0 || options.Types.Contains(type);
        var pairs = match.Pairs.Where(p => Wanted(p.Ours.Envelope.Type)).ToList();
        var unmatched = match.Unmatched.Where(e => Wanted(e.Type)).ToList();
        var ambiguous = match.Ambiguous.Where(e => Wanted(e.Type)).ToList();

        line("");
        line($"## {title}");
        line("");
        line($"Licence: {About(source).Licence}.");
        line("");
        line($"### {title}: matching");
        line("");
        line("A matched entry counts under our type, the others under the source's.");
        line("");
        line("| type | matched | unmatched | ambiguous |");
        line("| --- | --- | --- | --- |");
        var types = pairs.Select(p => p.Ours.Envelope.Type)
            .Concat(unmatched.Select(e => e.Type))
            .Concat(ambiguous.Select(e => e.Type))
            .Distinct()
            .Order();
        foreach (var type in types)
        {
            line($"| {type} | {pairs.Count(p => p.Ours.Envelope.Type == type)} | {unmatched.Count(e => e.Type == type)} "
                + $"| {ambiguous.Count(e => e.Type == type)} |");
        }

        Fields(line, source, title, pairs, options);
        NotCompared(line, title, [.. pairs.Select(p => (p.Ours.Envelope.Type, p.Theirs)),
            .. unmatched.Concat(ambiguous).Select(e => (e.Type, e))], read);
        Reasons(line, title, corpus, unmatched, ambiguous);
        Names(line, $"{title}: unmatched", "We have no entity of this name, type and edition.", unmatched);
        Names(line, $"{title}: ambiguous", "We have several and nothing says which.", ambiguous);
    }

    // Not entries the books are missing but names written another way: a rule says which way, where it can.
    private static void Reasons(
        Action<string> line, string title, IReadOnlyList<OurEntity> corpus, List<SourceEntry> unmatched,
        List<SourceEntry> ambiguous)
    {
        line("");
        line($"### {title}: why entries did not match");
        line("");
        var ours = new NameIndex(corpus);
        var rows = unmatched.Select(e => (e.Type, Reason: ours.Reason(e)))
            .Concat(ambiguous.Select(e => (e.Type, Reason: "two or more of our entities have the name (two books print it) and the source's book does not decide")))
            .GroupBy(r => r)
            .OrderBy(g => g.Key.Type)
            .ThenByDescending(g => g.Count())
            .ThenBy(g => g.Key.Reason, StringComparer.Ordinal)
            .ToList();
        if (rows.Count == 0)
        {
            line("None.");
            return;
        }

        line("| type | entries | reason |");
        line("| --- | --- | --- |");
        foreach (var group in rows)
            line($"| {group.Key.Type} | {group.Count()} | {group.Key.Reason} |");
    }

    // Fields one source often holds a filler or a worked-out number in, with why: shown apart from the gaps.
    private static string? Unreliable(SourceId source, EntityType type, string field) => (source, type, field) switch
    {
        (SourceId.Foundry, EntityType.MagicItem, "weight") =>
            "many magic items carry a filler or the weight of the base item, not a printed weight",
        (SourceId.Foundry, EntityType.Monster, "ac") => "the number is set for the system's own sum, not copied from the page",
        (SourceId.Aurora, EntityType.Item, "weight") => "some entries carry one figure given to a whole group",
        _ => null,
    };

    private sealed record Row(OurEntity Ours, SourceEntry Theirs, string Field, FieldState State, bool Printed);

    private static void Fields(
        Action<string> line, SourceId source, string title, List<(OurEntity Ours, SourceEntry Theirs)> pairs, AuditArgs options)
    {
        var compared = pairs
            .SelectMany(p => FieldComparer.Compare(p.Ours, p.Theirs)
                .Where(r => options.Fields.Count == 0 || options.Fields.Contains(r.Field))
                .Select(r => new Row(p.Ours, p.Theirs, r.Field, r.State,
                    r.State == FieldState.Disagree && OurText.Prints(p.Ours, r.Field))))
            // Two entries of a source for one thing are one row; when one of them agrees there is no gap.
            .GroupBy(r => (r.Ours.Envelope.Id, r.Field))
            .Select(g => g.OrderBy(r => r.State == FieldState.Agree ? 0 : 1).First())
            .ToList();
        // A magic item's "value" is the source's estimate by its rarity: no book prints a price to be missing.
        static bool Estimate(Row r) => r.Ours.Envelope.Type == EntityType.MagicItem && r.Field == "value";
        var estimates = compared.Count(Estimate);
        var rows = compared
            .Where(r => !Estimate(r))
            .GroupBy(r => (r.Ours.Envelope.Type, r.Field))
            .Select(g => (g.Key.Type, g.Key.Field, All: g.ToList()))
            .OrderByDescending(g => g.All.Count(r => r.State == FieldState.Added))
            .ThenByDescending(g => g.All.Count(r => r.State == FieldState.Disagree))
            .ThenBy(g => g.Type)
            .ThenBy(g => g.Field, StringComparer.Ordinal)
            .ToList();

        line("");
        line($"### {title}: fields");
        line("");
        if (estimates > 0)
        {
            line($"This source gives a value for {estimates} magic item{(estimates == 1 ? "" : "s")}: an estimate by rarity, "
                + "not a price a book prints, so it is not compared.");
            line("");
        }

        if (rows.Count == 0)
        {
            line("No field was compared.");
            return;
        }

        Table(line, [.. rows.Where(g => Unreliable(source, g.Type, g.Field) is null)]);
        var doubtful = rows.Where(g => Unreliable(source, g.Type, g.Field) is not null).ToList();
        if (doubtful.Count == 0)
            return;

        line("");
        line($"### {title}: fields this source is unreliable for");
        line("");
        line("Check every one on the page before using it.");
        line("");
        foreach (var (type, field, _) in doubtful)
            line($"- {type} {Escape(field)}: {Unreliable(source, type, field)}.");
        line("");
        Table(line, doubtful);
    }

    private static void Table(Action<string> line, List<(EntityType Type, string Field, List<Row> All)> rows)
    {
        if (rows.Count == 0)
        {
            line("None.");
            return;
        }

        line("| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |");
        line("| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |");
        foreach (var (type, field, all) in rows)
        {
            int Count(FieldState state) => all.Count(r => r.State == state);

            // What our book does not print comes first: those are the ones worth a look.
            string Sample(FieldState state, Func<Row, string> text) => string.Join("; ", all
                .Where(r => r.State == state)
                .OrderBy(r => r.Printed)
                .ThenBy(r => r.Ours.Envelope.Name, StringComparer.Ordinal)
                .ThenBy(r => r.Ours.Envelope.Id, StringComparer.Ordinal)
                .Select(r => Escape(r.Ours.Envelope.Name) + Edition(r.Theirs.Edition) + text(r))
                .Distinct(StringComparer.Ordinal)
                .Take(Samples));

            var added = Sample(FieldState.Added, r => " = " + Value(field, r.Theirs.Fields[field]));
            var differs = Sample(FieldState.Disagree, r =>
                $": ours {Value(field, Held(r.Ours, field))}, theirs {Value(field, r.Theirs.Fields[field])}"
                + (r.Printed ? " (our book prints it so)" : ""));
            // An empty cell is written "-", which the markdown linter accepts.
            line($"| {type} | {Escape(field)} | {Count(FieldState.Agree)} | {Count(FieldState.Added)} | {Count(FieldState.Disagree)} "
                + $"| {all.Count(r => r.Printed)} | {Count(FieldState.HeldElsewhere)} | {Count(FieldState.RemovedByReview)} "
                + $"| {(added.Length == 0 ? "-" : added)} | {(differs.Length == 0 ? "-" : differs)} |");
        }
    }

    private static JsonElement Held(OurEntity ours, string field) =>
        ours.Envelope.Fields.TryGetProperty(field, out var value) ? value : ours.FileListValues[field];

    // A short fact as text; anything longer may be prose and is not shown.
    private static string Value(string field, JsonElement value)
    {
        var text = field switch
        {
            "hp" when value.ValueKind == JsonValueKind.Object && value.TryGetProperty("average", out var average) =>
                value.TryGetProperty("formula", out var formula) ? $"{average} ({formula})" : $"{average}",
            // An armour class with its origin is shown as its number.
            "ac" when value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0
                && value[0].ValueKind == JsonValueKind.Object && value[0].TryGetProperty("ac", out var first) => $"[{first}]",
            "hd" when value.ValueKind == JsonValueKind.Object && value.TryGetProperty("faces", out var faces) => $"d{faces}",
            // Written again: the raw text of our files is spread over lines.
            _ => value.ValueKind == JsonValueKind.String ? value.GetString()! : JsonSerializer.Serialize(value),
        };
        return text.Length <= LongestSample && !text.Contains('\n') ? Escape(text) : "(long)";
    }

    private static void NotCompared(
        Action<string> line, string title, List<(EntityType Type, SourceEntry Entry)> entries,
        SourceRead read)
    {
        line("");
        line($"### {title}: read, not compared");
        line("");
        line("Keys of the source that have no field of ours here, and values left out with the reason, "
            + "with the number of entries that hold them.");
        line("");
        line("| type | keys (entries) |");
        line("| --- | --- |");
        foreach (var group in entries.GroupBy(e => e.Type).OrderBy(g => g.Key))
        {
            var keys = group.SelectMany(e => e.Entry.NotCompared)
                .GroupBy(k => k, StringComparer.Ordinal)
                .OrderByDescending(k => k.Count())
                .ThenBy(k => k.Key, StringComparer.Ordinal)
                .Select(k => $"{Escape(k.Key)} ({k.Count()})")
                .ToList();
            if (keys.Count > 0)
                line($"| {group.Key} | {string.Join(", ", keys)} |");
        }

        Counts("Left unread:", read.Skipped);
        Counts("Never opened (folders and lists of the source that hold things we did not look at):", read.NotRead);

        void Counts(string heading, IReadOnlyDictionary<string, int> counts)
        {
            if (counts.Count == 0)
                return;

            line("");
            line(heading);
            line("");
            foreach (var (reason, count) in counts.OrderBy(s => s.Key, StringComparer.Ordinal))
                line($"- {Escape(reason)}: {count}");
        }
    }

    private static void Names(Action<string> line, string heading, string what, List<SourceEntry> entries)
    {
        line("");
        line($"### {heading}");
        line("");
        line(entries.Count == 0 ? "None." : what);
        if (entries.Count == 0)
            return;

        line("");
        foreach (var group in entries.GroupBy(e => (e.Type, e.Edition)).OrderBy(g => g.Key.Type).ThenBy(g => g.Key.Edition))
        {
            var names = group.Select(e => e.Name).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
            line($"- **{group.Key.Type}{Edition(group.Key.Edition)}** ({names.Count}): {string.Join("; ", names.Select(Escape))}");
        }
    }

    private static string Edition(DndVersion edition) => edition == DndVersion.Edition2024 ? " [2024]" : "";

    private static string Escape(string text)
    {
        var escaped = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (c is '\\' or '`' or '*' or '_' or '[' or ']' or '<' or '>' or '|' or '#')
                escaped.Append('\\');
            escaped.Append(c is '\r' or '\n' or '\t' ? ' ' : c);
        }

        return escaped.ToString();
    }
}
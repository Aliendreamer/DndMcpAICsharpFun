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

        foreach (var (source, read) in sources)
            Source(Line, corpus, source, read, options);

        return report.ToString();
    }

    private static void Source(
        Action<string> line, IReadOnlyList<OurEntity> corpus, SourceId source, SourceRead read, AuditArgs options)
    {
        var title = About(source).Title;
        var match = Matcher.Match(corpus, read.Entries);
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

        Fields(line, title, pairs, options);
        NotCompared(line, title, [.. pairs.Select(p => (p.Ours.Envelope.Type, p.Theirs)),
            .. unmatched.Concat(ambiguous).Select(e => (e.Type, e))], read.Skipped);
        Names(line, $"{title}: unmatched", "We have no entity of this name, type and edition.", unmatched);
        Names(line, $"{title}: ambiguous", "We have several and nothing says which.", ambiguous);
    }

    private static void Fields(
        Action<string> line, string title, List<(OurEntity Ours, SourceEntry Theirs)> pairs, AuditArgs options)
    {
        var rows = pairs
            .SelectMany(p => FieldComparer.Compare(p.Ours, p.Theirs)
                .Where(r => options.Fields.Count == 0 || options.Fields.Contains(r.Field))
                .Select(r => (p.Ours, p.Theirs, r.Field, r.State)))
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
        if (rows.Count == 0)
        {
            line("No field was compared.");
            return;
        }

        line("| type | field | same | added | differs | elsewhere | removed | samples added | samples differing |");
        line("| --- | --- | --- | --- | --- | --- | --- | --- | --- |");
        foreach (var (type, field, all) in rows)
        {
            int Count(FieldState state) => all.Count(r => r.State == state);

            string Sample(FieldState state, Func<OurEntity, SourceEntry, string> text) => string.Join("; ", all
                .Where(r => r.State == state)
                .OrderBy(r => r.Ours.Envelope.Name, StringComparer.Ordinal)
                .ThenBy(r => r.Ours.Envelope.Id, StringComparer.Ordinal)
                .Select(r => Escape(r.Ours.Envelope.Name) + Edition(r.Theirs.Edition) + text(r.Ours, r.Theirs))
                .Distinct(StringComparer.Ordinal)
                .Take(Samples));

            var added = Sample(FieldState.Added, (_, theirs) => " = " + Value(field, theirs.Fields[field]));
            var differs = Sample(FieldState.Disagree, (ours, theirs) =>
                $": ours {Value(field, Held(ours, field))}, theirs {Value(field, theirs.Fields[field])}");
            // An empty cell is written "-", which the markdown linter accepts.
            line($"| {type} | {Escape(field)} | {Count(FieldState.Agree)} | {Count(FieldState.Added)} | {Count(FieldState.Disagree)} "
                + $"| {Count(FieldState.HeldElsewhere)} | {Count(FieldState.RemovedByReview)} "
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
        IReadOnlyDictionary<string, int> skipped)
    {
        line("");
        line($"### {title}: read, not compared");
        line("");
        line("Keys of the source that have no field of ours here, with the number of entries that hold them.");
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

        if (skipped.Count == 0)
            return;

        line("");
        line("Left unread:");
        line("");
        foreach (var (reason, count) in skipped.OrderBy(s => s.Key, StringComparer.Ordinal))
            line($"- {Escape(reason)}: {count}");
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
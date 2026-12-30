using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DndMcpAICsharpFun.Features.Cosmere;

/// <summary>Lays what people decided over what the reading gave. Pure: the files are not changed.</summary>
public static class RecordOverlay
{
    public static OverlayResult Apply(CosmereRecordsFile read, RecordOverrides overrides)
    {
        var corrections = overrides.Corrections.ToLookup(c => c.RecordId, StringComparer.Ordinal);
        var approvals = overrides.Approvals.ToDictionary(a => a.RecordId, StringComparer.Ordinal);
        var ids = read.Records.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);

        return new(
            [.. read.Records.Select(r => Review(r, [.. corrections[r.Id]], approvals.GetValueOrDefault(r.Id)))],
            [
                .. overrides.Corrections.Where(c => !ids.Contains(c.RecordId)).Select(c => new GoneOverride(c.RecordId, c.Field)),
                .. overrides.Approvals.Where(a => !ids.Contains(a.RecordId)).Select(a => new GoneOverride(a.RecordId, null)),
            ],
            read);
    }

    /// <summary>What an approval remembers of a record as read, so a changed one asks again.</summary>
    public static string Seen(CosmereRecord record) =>
        Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(record, CosmereJson.Options)));

    /// <summary>Whether two records shared this id and got a number by their order, which a new reading may change.</summary>
    public static bool IsTwin(string id)
    {
        var dash = id.LastIndexOf('-');
        return dash >= 0 && dash < id.Length - 1 && id.AsSpan(dash + 1).IndexOfAnyExceptInRange('0', '9') < 0;
    }

    /// <summary>What a save compares: the record as read and the corrections of it.</summary>
    public static string Shown(CosmereRecord read, IEnumerable<RecordCorrection> corrections) =>
        Seen(read) + Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            corrections.Where(c => c.RecordId == read.Id).OrderBy(c => c.Field, StringComparer.Ordinal).ToList(),
            CosmereJson.Options)));

    /// <summary>The value of a part that can be corrected; null when the record has no such part.</summary>
    public static JsonElement? Value(CosmereRecord record, string field)
    {
        if (field == RecordFields.Name) return JsonSerializer.SerializeToElement(record.Name);
        if (field == RecordFields.Text) return JsonSerializer.SerializeToElement(record.Text);
        return field.StartsWith(RecordFields.Prefix, StringComparison.Ordinal)
               && record.Fields.TryGetProperty(field[RecordFields.Prefix.Length..], out var value)
            ? value
            : null;
    }

    private static ReviewedRecord Review(
        CosmereRecord read, IReadOnlyList<RecordCorrection> corrections, RecordApproval? approval)
    {
        var shown = read;
        var questions = read.Questions.ToList();
        foreach (var correction in corrections)
        {
            var now = Value(read, correction.Field);
            // Still what was read then (also: still left out), or already what is right: nothing to ask. Anything else
            // is a new reading. A numbered id may name another record now, so it asks whenever the record differs.
            var same = now is { } value
                ? JsonElement.DeepEquals(value, correction.Read) || JsonElement.DeepEquals(value, correction.Value)
                : correction.Read.ValueKind == JsonValueKind.Null;
            if (!same || correction.Seen is not null && correction.Seen != Seen(read))
                questions.Add(new CosmereQuestion(RecordChecks.Changed, read.Page, correction.Field));
            shown = With(shown, correction.Field, correction.Value);
        }

        if (approval is not null)
        {
            if (approval.Seen == Seen(read)) questions.Clear();
            else questions.Add(new CosmereQuestion(RecordChecks.Changed, read.Page, RecordChecks.Approval));
        }

        return new(shown with { Questions = questions }, corrections, approval, Shown(read, corrections));
    }

    /// <summary>
    /// The fields the reader left out of a record that other records of its kind have, each with a value that shows its
    /// shape. A field whose shape those records don't agree on is not offered.
    /// </summary>
    public static IReadOnlyDictionary<string, JsonElement> MissingFields(
        IReadOnlyList<CosmereRecord> all, CosmereRecord record) =>
        all.Where(r => r.Kind == record.Kind && r.Id != record.Id)
            .SelectMany(r => r.Fields.EnumerateObject())
            .Where(p => !record.Fields.TryGetProperty(p.Name, out _))
            .GroupBy(p => p.Name, p => p.Value)
            .Where(values => values.Select(v => Shape(v.ValueKind)).Distinct().Count() == 1)
            .ToDictionary(values => RecordFields.Prefix + values.Key, values => values.First());

    private static JsonValueKind Shape(JsonValueKind kind) =>
        kind == JsonValueKind.False ? JsonValueKind.True : kind;

    private static CosmereRecord With(CosmereRecord record, string field, JsonElement value)
    {
        if (field == RecordFields.Name) return record with { Name = value.GetString()! };
        if (field == RecordFields.Text) return record with { Text = value.GetString()! };

        var fields = JsonObject.Create(record.Fields)!;
        fields[field[RecordFields.Prefix.Length..]] = JsonNode.Parse(value.GetRawText());
        return record with { Fields = JsonSerializer.SerializeToElement(fields) };
    }
}
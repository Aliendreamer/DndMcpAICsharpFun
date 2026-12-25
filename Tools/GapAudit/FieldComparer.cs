using System.Globalization;
using System.Text.Json;

namespace DndMcpAICsharpFun.Tools.GapAudit;

public enum FieldState
{
    Agree,
    Added,
    Disagree,
    HeldElsewhere,
    RemovedByReview,
}

/// <summary>Says for every field a source holds whether we hold the same, something else or nothing.</summary>
public static class FieldComparer
{
    public static IReadOnlyList<(string Field, FieldState State)> Compare(OurEntity ours, SourceEntry theirs)
    {
        var rows = new List<(string, FieldState)>();
        foreach (var (field, their) in theirs.Fields.OrderBy(f => f.Key, StringComparer.Ordinal))
        {
            if (IsEmpty(their))
                continue;

            // A rule in words ("5 plus five times your level") is no number: the two can't be compared.
            if (field == "hp" && Held(ours, field) is { ValueKind: JsonValueKind.Object } words && words.TryGetProperty("special", out _))
                continue;

            if (Held(ours, field) is { } our)
                rows.Add((field, Same(field, our, their) ? FieldState.Agree : FieldState.Disagree));
            // A flag nobody set reads as not set: a source saying "no" adds nothing.
            else if (their.ValueKind == JsonValueKind.False)
                continue;
            else if (ours.Removed.Contains(field))
                rows.Add((field, FieldState.RemovedByReview));
            else if (ours.FileListValues.TryGetValue(field, out var listed))
                rows.Add((field, field == "startingEquipment" ? FieldState.HeldElsewhere
                    : Same(field, listed, their) ? FieldState.Agree : FieldState.Disagree));
            else
                rows.Add((field, FieldState.Added));
        }

        return rows;
    }

    private static JsonElement? Held(OurEntity ours, string field) =>
        ours.Envelope.Fields.ValueKind == JsonValueKind.Object
        && ours.Envelope.Fields.TryGetProperty(field, out var value)
        && !IsEmpty(value)
            ? value
            : null;

    private static bool IsEmpty(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Undefined or JsonValueKind.Null => true,
        JsonValueKind.String => value.GetString()!.Length == 0,
        JsonValueKind.Array => value.GetArrayLength() == 0,
        JsonValueKind.Object => !value.EnumerateObject().Any(),
        _ => false,
    };

    // Our files write a few fields in more than one shape; a source writes only the plain one.
    private static bool Same(string field, JsonElement our, JsonElement their) => field switch
    {
        // A source says only that attunement is needed; we may also say by whom.
        "reqAttune" when their.ValueKind == JsonValueKind.True => our.ValueKind != JsonValueKind.False,
        "ac" => SameValue(FirstArmorClass(our), FirstArmorClass(their)),
        "cr" when our.ValueKind == JsonValueKind.Object && our.TryGetProperty("cr", out var rating) => SameValue(rating, their),
        _ => SameValue(our, their),
    };

    private static JsonElement FirstArmorClass(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0)
            value = value[0];
        return value.ValueKind == JsonValueKind.Object && value.TryGetProperty("ac", out var number) ? number : value;
    }

    private static bool SameValue(JsonElement our, JsonElement their)
    {
        if (Number(our) is { } a && Number(their) is { } b)
            return a == b;

        if (our.ValueKind != their.ValueKind)
            return false;

        switch (their.ValueKind)
        {
            case JsonValueKind.String:
                return string.Equals(our.GetString(), their.GetString(), StringComparison.OrdinalIgnoreCase);
            case JsonValueKind.Array:
                var left = our.EnumerateArray().ToList();
                var right = their.EnumerateArray().ToList();
                if (left.Count != right.Count)
                    return false;
                if (left.Concat(right).All(v => v.ValueKind == JsonValueKind.String))
                {
                    left = [.. left.OrderBy(v => v.GetString(), StringComparer.OrdinalIgnoreCase)];
                    right = [.. right.OrderBy(v => v.GetString(), StringComparer.OrdinalIgnoreCase)];
                }

                return left.Zip(right).All(p => SameValue(p.Item1, p.Item2));
            // What they write of an object must be what we write; "2d8+2" and "2d8 + 2" are one formula.
            case JsonValueKind.Object:
                return their.EnumerateObject().All(p =>
                    our.TryGetProperty(p.Name, out var value)
                    && (p.Name == "formula" && value.ValueKind == JsonValueKind.String
                        ? WithoutSpaces(value) == WithoutSpaces(p.Value)
                        : SameValue(value, p.Value)));
            default:
                return true;
        }
    }

    private static string WithoutSpaces(JsonElement text) =>
        text.GetString()!.Replace(" ", "", StringComparison.Ordinal).ToLowerInvariant();

    private static decimal? Number(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Number => value.GetDecimal(),
        JsonValueKind.String when decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) => number,
        _ => null,
    };
}
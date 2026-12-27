using System.Text;
using System.Text.Json;

namespace DndMcpAICsharpFun.Features.Cosmere.Search;

/// <summary>What of a record is searched and shown: its words, with every field.</summary>
public static class CosmereText
{
    /// <summary>A line of an index says only where to look: it has nothing to find.</summary>
    public static bool IsSearchable(CosmereRecord record) =>
        !string.IsNullOrWhiteSpace(record.Text)
        || record.Fields.EnumerateObject().Any(f => f.Name is not ("pages" or "see"));

    public static string Of(CosmereRecord record) =>
        string.Join('\n',
        [
            record.Name,
            string.Join(" > ", record.Place.Prepend(record.Kind)),
            .. record.Fields.EnumerateObject().Select(f => $"{Label(f.Name)}: {FieldText(f.Value)}"),
            record.Text,
        ]).TrimEnd();

    /// <summary>Lists, rows and objects in words; a shape it does not know stays as its JSON.</summary>
    public static string FieldText(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                return value.GetString()!;
            case JsonValueKind.True:
                return "yes";
            case JsonValueKind.False:
                return "no";
            case JsonValueKind.Object:
                return string.Join("; ", value.EnumerateObject().Select(f => $"{Label(f.Name)}: {FieldText(f.Value)}"));
            case JsonValueKind.Array:
                var items = value.EnumerateArray().ToList();
                if (items.Count == 0) return "none";
                if (items.All(IsScalar)) return string.Join(", ", items.Select(FieldText));
                if (items.All(i => i.ValueKind == JsonValueKind.Array))
                    return string.Join('\n', items.Select(row => string.Join(" | ", row.EnumerateArray().Select(FieldText))));
                return items.All(i => i.ValueKind == JsonValueKind.Object)
                    ? string.Join('\n', items.Select(FieldText))
                    : value.GetRawText();
            default:
                return value.GetRawText();
        }
    }

    private static bool IsScalar(JsonElement value) =>
        value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False;

    // "purchasePrice" reads "Purchase price".
    private static string Label(string key)
    {
        var label = new StringBuilder(key.Length + 4);
        foreach (var letter in key)
        {
            if (label.Length == 0) label.Append(char.ToUpperInvariant(letter));
            else if (char.IsUpper(letter)) label.Append(' ').Append(char.ToLowerInvariant(letter));
            else label.Append(letter);
        }
        return label.ToString();
    }
}
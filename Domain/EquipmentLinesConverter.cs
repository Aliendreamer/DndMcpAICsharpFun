using System.Text.Json;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

/// <summary>Reads equipment saved as plain names (equal names become one line) or as lines, and writes a line that says no
/// more than its name as that name. A broken value inside a line is mended or the line dropped, never thrown on: a sheet
/// that throws is unreadable.</summary>
public sealed class EquipmentLinesConverter : JsonConverter<List<EquipmentLine>>
{
    public override bool HandleNull => true;

    public override List<EquipmentLine> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var lines = new List<EquipmentLine>();
        if (reader.TokenType == JsonTokenType.Null) return lines;
        if (reader.TokenType != JsonTokenType.StartArray) throw new JsonException("Equipment is not a list.");

        var named = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var name = reader.GetString()!;
                if (string.IsNullOrWhiteSpace(name)) continue;
                // A plain name is always an open line: a secret one is written as a line.
                if (!named.TryGetValue(name.Trim(), out var at))
                {
                    named[name.Trim()] = lines.Count;
                    lines.Add(new EquipmentLine(name));
                }
                else if (lines[at].Quantity < EquipmentLine.MaxQuantity)
                    lines[at] = lines[at] with { Quantity = lines[at].Quantity + 1 };
            }
            else if (reader.TokenType == JsonTokenType.StartObject)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                if (ReadLine(doc.RootElement) is { } line) lines.Add(line);
            }
            else reader.Skip();
        }
        return lines;
    }

    private static EquipmentLine? ReadLine(JsonElement element)
    {
        string? name = null;
        var quantity = 1;
        var carried = true;
        decimal? weight = null;
        var secret = false;
        foreach (var p in element.EnumerateObject())
        {
            if (Is(p, nameof(EquipmentLine.Name)))
                name = p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() : null;
            else if (Is(p, nameof(EquipmentLine.Quantity))) quantity = Quantity(p.Value);
            else if (Is(p, nameof(EquipmentLine.Carried))) carried = p.Value.ValueKind != JsonValueKind.False;
            else if (Is(p, nameof(EquipmentLine.Weight))) weight = Weight(p.Value);
            // A broken mark hides rather than shows.
            else if (Is(p, nameof(EquipmentLine.Secret))) secret = p.Value.ValueKind != JsonValueKind.False;
        }
        return string.IsNullOrWhiteSpace(name) ? null : new EquipmentLine(name, quantity, carried, weight, secret);
    }

    private static bool Is(JsonProperty p, string name) => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase);

    private static int Quantity(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var d)
            ? (int)Math.Clamp(d, 1, EquipmentLine.MaxQuantity)
            : 1;

    // A negative number is unknown, not 0: an unknown weight is named, a 0 is not.
    private static decimal? Weight(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Number) return null;
        if (value.TryGetDecimal(out var weight)) return weight < 0 ? null : Math.Min(weight, EquipmentLine.MaxWeight);
        return value.TryGetDouble(out var d) && d > 0 ? EquipmentLine.MaxWeight : null;
    }

    public override void Write(Utf8JsonWriter writer, List<EquipmentLine> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var line in value)
        {
            if (line is { Quantity: 1, Carried: true, Weight: null, Secret: false })
            {
                writer.WriteStringValue(line.Name);
                continue;
            }
            writer.WriteStartObject();
            writer.WriteString(nameof(EquipmentLine.Name), line.Name);
            writer.WriteNumber(nameof(EquipmentLine.Quantity), line.Quantity);
            writer.WriteBoolean(nameof(EquipmentLine.Carried), line.Carried);
            if (line.Weight is { } weight) writer.WriteNumber(nameof(EquipmentLine.Weight), weight);
            if (line.Secret) writer.WriteBoolean(nameof(EquipmentLine.Secret), true);
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }
}
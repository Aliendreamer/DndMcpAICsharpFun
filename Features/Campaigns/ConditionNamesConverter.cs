using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>Conditions in a stored payload, by name. A name the app does not know, or anything else in their place, is
/// left out, so that one odd entry never breaks the history.</summary>
public sealed class ConditionNamesConverter : JsonConverter<IReadOnlyList<Condition>>
{
    public override IReadOnlyList<Condition> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var conditions = new List<Condition>();
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            reader.Skip();
            return conditions;
        }

        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                reader.Skip();
                continue;
            }

            var name = reader.GetString();
            if (Enum.TryParse<Condition>(name, out var condition)
                && string.Equals(condition.ToString(), name, StringComparison.Ordinal))
                conditions.Add(condition);
        }

        return conditions;
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<Condition> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var condition in value) writer.WriteStringValue(condition.ToString());
        writer.WriteEndArray();
    }
}
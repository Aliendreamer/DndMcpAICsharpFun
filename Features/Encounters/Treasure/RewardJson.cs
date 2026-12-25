using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>
/// A reward as its jsonb column holds it. JSON that can't be read becomes <see cref="EncounterReward.Unreadable"/>, and that
/// is written as something that can't be read either, so it never turns into "No reward". Nothing is logged: a reward is
/// the DM's secret.
/// </summary>
public static class RewardJson
{
    private const string UnreadableText = "false";

    private static readonly JsonSerializerOptions Options =
        new() { Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) } };

    public static string Write(EncounterReward reward) =>
        reward.IsUnreadable ? UnreadableText : JsonSerializer.Serialize(reward, Options);

    public static EncounterReward Read(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<EncounterReward>(json, Options) is
            { Coins: not null, Valuables: not null, Items: not null } reward
                && reward.Valuables.All(v => v?.Name is not null) && reward.Items.All(i => i?.Name is not null)
                && TreasureRules.Check(reward) is null
                    ? reward
                    : EncounterReward.Unreadable;
        }
        catch (JsonException)
        {
            return EncounterReward.Unreadable;
        }
    }

    /// <summary>Compares rewards by what is stored.</summary>
    public static ValueComparer<EncounterReward?> Comparer { get; } = new(
        (a, b) => Text(a) == Text(b),
        v => Text(v).GetHashCode(StringComparison.Ordinal),
        v => v == null ? null : Read(Write(v)));

    private static string Text(EncounterReward? reward) => reward is null ? "" : Write(reward);
}
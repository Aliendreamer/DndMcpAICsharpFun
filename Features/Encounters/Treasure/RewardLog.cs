using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>What one hero got in coins.</summary>
public sealed record RewardLogHero(long HeroId, string Hero, Coins Coins);

/// <summary>What a given reward leaves in the campaign's log; each item handed out is a gift entry of its own.</summary>
/// <param name="NotGiven">The items no hero got.</param>
public sealed record RewardLogPayload(
    string Encounter, IReadOnlyList<RewardLogHero> Heroes, IReadOnlyList<RewardValuable> Valuables,
    IReadOnlyList<string> NotGiven, bool FromStory = false);

/// <summary>A given reward in words. Pure.</summary>
public static class RewardLog
{
    /// <summary>Null, or an exception as the other log payloads throw, when the entry can't be read.</summary>
    public static LogText? Read(string payloadJson)
    {
        if (JsonSerializer.Deserialize<RewardLogPayload>(payloadJson) is not
            { Encounter: { } encounter, Heroes: { } heroes, Valuables: { } valuables, NotGiven: { } notGiven })
            return null;

        // A story's session may have no title.
        var parts = new List<string>();
        if (encounter.Length > 0) parts.Add(encounter);
        parts.AddRange(heroes.Select(h => $"{h.Hero} {Text(h.Coins)}"));
        parts.AddRange(valuables.Select(v => $"{v.Name} ×{v.Count} ({v.Worth} gp each)"));
        if (notGiven.Count > 0) parts.Add($"not handed out: {string.Join(", ", notGiven)}");
        return new LogText("Reward", string.Join(" · ", parts));
    }

    /// <summary>"51 gp 3 sp", the most valuable first.</summary>
    public static string Text(Coins coins) => string.Join(" ", Enum.GetValues<Coin>().Reverse()
        .Where(c => coins.Of(c) > 0).Select(c => $"{coins.Of(c)} {Short(c)}"));

    private static string Short(Coin coin) => coin switch
    {
        Coin.Copper => "cp",
        Coin.Silver => "sp",
        Coin.Electrum => "ep",
        Coin.Gold => "gp",
        Coin.Platinum => "pp",
        _ => throw new ArgumentOutOfRangeException(nameof(coin), coin, "Unknown coin."),
    };
}
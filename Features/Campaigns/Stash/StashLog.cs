using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Campaigns.Stash;

public enum StashMove { In, Out, ToHero }

/// <summary>What a change of the stash leaves in the campaign's log.</summary>
/// <param name="Coins">What moved, never what a hero's purse holds.</param>
/// <param name="Hero">The receiver of <see cref="StashMove.ToHero"/>.</param>
public sealed record StashLogPayload(
    [property: JsonConverter(typeof(JsonStringEnumConverter<StashMove>))] StashMove Move,
    Coins Coins, IReadOnlyList<StashItem> Items, string? Hero, bool FromStory = false);

/// <summary>A stash entry in words. Pure.</summary>
public static class StashLog
{
    /// <summary>Null, or an exception as the other log payloads throw, when the entry can't be read.</summary>
    public static LogText? Read(string payloadJson)
    {
        if (JsonSerializer.Deserialize<StashLogPayload>(payloadJson) is not { Coins: { } coins, Items: { } items } entry)
            return null;
        var parts = new List<string>();
        if (coins != new Coins()) parts.Add(RewardLog.Text(coins));
        parts.AddRange(items.Select(i => i.Quantity == 1 ? i.Name : $"{i.Quantity} × {i.Name}"));
        if (parts.Count == 0) return null;

        var what = string.Join(", ", parts);
        var detail = entry.Move switch
        {
            StashMove.In => $"put in {what}",
            StashMove.Out => $"took out {what}",
            StashMove.ToHero when entry.Hero is { } hero => $"{hero} got {what}",
            _ => null,
        };
        return detail is null ? null : new LogText("Party stash", detail);
    }
}
using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>What one hero handed another, as the database functions write it: an item or coins, never both.</summary>
public sealed record HandOverLogPayload(
    long FromHeroId, string From, long ToHeroId, string To, string? Item, int Quantity,
    [property: JsonConverter(typeof(JsonStringEnumConverter<Coin>))] Coin? Coin);

/// <summary>A hand-over in words. Pure.</summary>
public static class HandOverLog
{
    /// <summary>Null, or an exception as the other log payloads throw, when the entry can't be read.</summary>
    public static LogText? Read(string payloadJson)
    {
        if (JsonSerializer.Deserialize<HandOverLogPayload>(payloadJson) is not { From: { } from, To: { } to } gift)
            return null;
        var what = gift switch
        {
            { Coin: { } coin } => RewardLog.Text(new Coins().With(coin, gift.Quantity)),
            { Item: { } item } => gift.Quantity == 1 ? item : $"{gift.Quantity} × {item}",
            _ => null,
        };
        return what is null ? null : new LogText("Handed over", $"{from} gave {to} {what}");
    }
}
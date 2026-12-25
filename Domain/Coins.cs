using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

public enum Coin { Copper, Silver, Electrum, Gold, Platinum }

/// <summary>A hero's money: how many pieces of each kind, each from 0 to <see cref="Max"/>.</summary>
public sealed record Coins(
    [property: JsonPropertyName("copper")] int Copper = 0,
    [property: JsonPropertyName("silver")] int Silver = 0,
    [property: JsonPropertyName("electrum")] int Electrum = 0,
    [property: JsonPropertyName("gold")] int Gold = 0,
    [property: JsonPropertyName("platinum")] int Platinum = 0)
{
    public const int Max = 1_000_000;
    public const int PerPound = 50;

    [JsonIgnore] public int Total => Copper + Silver + Electrum + Gold + Platinum;

    [JsonIgnore] public decimal Pounds => (decimal)Total / PerPound;

    public int Of(Coin coin) => coin switch
    {
        Coin.Copper => Copper,
        Coin.Silver => Silver,
        Coin.Electrum => Electrum,
        Coin.Gold => Gold,
        Coin.Platinum => Platinum,
        _ => throw new ArgumentOutOfRangeException(nameof(coin), coin, "Unknown coin."),
    };

    public Coins With(Coin coin, int number) => coin switch
    {
        Coin.Copper => this with { Copper = number },
        Coin.Silver => this with { Silver = number },
        Coin.Electrum => this with { Electrum = number },
        Coin.Gold => this with { Gold = number },
        Coin.Platinum => this with { Platinum = number },
        _ => throw new ArgumentOutOfRangeException(nameof(coin), coin, "Unknown coin."),
    };
}